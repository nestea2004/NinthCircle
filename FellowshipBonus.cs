using ACE.Database;
using ACE.DatLoader.Entity;
using ACE.Entity.Models;
using ACE.Server.WorldObjects.Managers;
using DbSpell = ACE.Database.Models.World.Spell;

namespace CustomSpells;

/// <summary>
/// What the Fellowship buffs of one level add on top of normal buffs
/// </summary>
/// <param name="Points">Added to the attribute or skill</param>
/// <param name="Protection">Percent less damage taken of what gets past the normal protection</param>
/// <param name="Armor">Added to natural armor (level 9 only, the game has no Fellowship armor spell)</param>
/// <param name="Recovery">Percent faster health, stamina or mana recovery</param>
public record FellowshipBonus(uint Level, float Points, float Protection, float Armor, float Recovery);

public class FellowshipBonusSettings
{
    /// <summary>
    /// Fellowship buffs add these numbers to normal buffs. When off, they have the strength of normal buffs and don't add to them.
    /// </summary>
    public bool Enabled { get; set; } = true;

    /// <summary>
    /// These win over any StatModVal the Fellowship buffs have elsewhere in Settings.json. A level left out keeps replacing normal buffs.
    /// The texts in ClientPatcher/Program.cs show the numbers of level 9; change them too.
    /// </summary>
    public List<FellowshipBonus> Levels { get; set; } = new()
    {
        new(4, 10, 5, 50, 10), new(5, 15, 7, 75, 15), new(6, 20, 10, 100, 20),
        new(7, 25, 12, 125, 25), new(8, 30, 15, 150, 30), new(9, 40, 20, 200, 40),
    };
}

/// <summary>
/// Of the buffs that share a category, only the strongest counts, on the server and in the client. Fellowship buffs share theirs with the
/// normal ones, so this gives them categories of their own, one for each stat. They then add to normal buffs, but not to each other.
/// The client takes the category from the server's message, not from its own files, so every client shows the right totals.
/// </summary>
public partial class PatchClass
{
    //Far above the game's own categories (up to 733) and below 0x8000, which marks cooldowns
    const uint FellowshipCategory = 1000;

    static readonly Dictionary<uint, (SpellBase Base, DbSpell Db)> spellsBeforeBonus = new();
    static readonly HashSet<uint> fellowshipBuffs = new();

    static FellowshipBonus? BonusOf(uint level) => Settings?.FellowshipBonus is { Enabled: true } s ? s.Levels.FirstOrDefault(x => x.Level == level) : null;

    /// <summary>
    /// In ACE's world database the level 8 Fellowship spells for skills are marked as attribute spells. Most then do nothing, and Melee Defense
    /// raises the Self attribute instead (both have key 6). The level 9 ones take this from level 8.
    /// </summary>
    static void FixFellowshipSkills()
    {
        foreach (var family in fellowshipFamilies.Where(x => x.Contains("Mastery") || x.StartsWith("Im") || x.StartsWith("In") || x.StartsWith("Magic")))
            for (uint level = 4; level <= 8; level++)
            {
                if (!Enum.TryParse<SpellId>(family + level, out var id) || DatabaseManager.World.GetCachedSpell((uint)id) is not { StatModType: uint type } spell || (type & (uint)EnchantmentTypeFlags.Attribute) == 0)
                    continue;
                var db = spell.Clone();
                db.StatModType = type & ~(uint)EnchantmentTypeFlags.Attribute | (uint)EnchantmentTypeFlags.Skill;
                DatabaseManager.World.spellCache[(uint)id] = db;
            }
    }

    static void SetupFellowshipBonus()
    {
        for (uint level = 4; level <= 9; level++)
        {
            foreach (var id in FellowshipSpells(level))
            {
                //Heals and the cleanse are no buffs. Inferno Ward (level 5 fire) is a plain Enchantment in the game's files, unlike all the others
                if (DatManager.PortalDat.SpellTable.Spells[id] is not { MetaSpellType: SpellType.FellowEnchantment or SpellType.Enchantment } oldBase || DatabaseManager.World.GetCachedSpell(id) is not { } oldDb)
                    continue;
                fellowshipBuffs.Add(id);
                if (BonusOf(level) is not { } bonus)
                    continue;

                var sb = oldBase.Clone();
                var db = oldDb.Clone();
                sb.Category = (SpellCategory)(FellowshipCategory + (uint)oldBase.Category);
                db.StatModVal = BonusValue(bonus, (EnchantmentTypeFlags)(oldDb.StatModType ?? 0), oldDb.StatModVal ?? 0);

                spellsBeforeBonus[id] = (oldBase, oldDb);
                DatManager.PortalDat.SpellTable.Spells[id] = sb;
                DatabaseManager.World.spellCache[id] = db;
            }
        }
        if (spellsBeforeBonus.Count > 0)
            ModManager.Log($"{spellsBeforeBonus.Count} Fellowship buffs add to normal buffs");
    }

    //Level 9 is built from level 8, so the game's values have to be back before anything is built again
    static void TeardownFellowshipBonus()
    {
        foreach (var (id, (sb, db)) in spellsBeforeBonus)
        {
            DatManager.PortalDat.SpellTable.Spells[id] = sb;
            DatabaseManager.World.spellCache[id] = db;
        }
        spellsBeforeBonus.Clear();
        fellowshipBuffs.Clear();
    }

    static float BonusValue(FellowshipBonus bonus, EnchantmentTypeFlags type, float normal)
    {
        if ((type & EnchantmentTypeFlags.Multiplicative) != 0)
            return normal < 1 ? 1 - bonus.Protection / 100 : 1 + bonus.Recovery / 100;
        return (type & EnchantmentTypeFlags.BodyArmorValue) != 0 ? bonus.Armor : bonus.Points;
    }

    /// <summary>
    /// What a level's buffs add, for the trainer. Empty when they don't add to normal ones
    /// </summary>
    static string BonusText(uint level) => BonusOf(level) is not { } b ? "" :
        $"+{b.Points} to attributes and skills, {(level == 9 ? $"+{b.Armor} armor, " : "")}{b.Protection}% less damage, {b.Recovery}% faster recovery";

    /// <summary>
    /// A buff cast before the numbers or the categories changed is brought up to date. Left alone, it would share its layer with
    /// the next cast of the same spell, and the character couldn't be saved.
    /// </summary>
    static void UpdateFellowshipBuffs(WorldObject target)
    {
        var buffs = target.Biota.PropertiesEnchantmentRegistry;
        if (buffs is null || fellowshipBuffs.Count == 0)
            return;

        target.BiotaDatabaseLock.EnterWriteLock();
        try
        {
            foreach (var buff in buffs)
            {
                if (buff.SpellId <= 0 || !fellowshipBuffs.Contains((uint)buff.SpellId))
                    continue;
                var spell = new Spell(buff.SpellId);
                var type = spell.StatModType | EnchantmentTypeFlags.Beneficial;
                if (buff.SpellCategory == spell.Category && buff.StatModValue == spell.StatModVal && buff.StatModType == type)
                    continue;
                buff.StatModType = type;
                buff.SpellCategory = spell.Category;
                buff.StatModValue = spell.StatModVal;
                target.ChangesDetected = true;
            }
        }
        finally
        {
            target.BiotaDatabaseLock.ExitWriteLock();
        }
    }

    //Before the client is told what buffs the character has
    [HarmonyPrefix]
    [HarmonyPatch(typeof(Player), nameof(Player.PlayerEnterWorld))]
    public static void PreFellowshipEnterWorld(Player __instance) => UpdateFellowshipBuffs(__instance);

    [HarmonyPrefix]
    [HarmonyPatch(typeof(EnchantmentManager), nameof(EnchantmentManager.Add))]
    public static void PreFellowshipAdd(EnchantmentManager __instance, Spell spell)
    {
        if (fellowshipBuffs.Contains(spell.Id))
            UpdateFellowshipBuffs(__instance.WorldObject);
    }
}
