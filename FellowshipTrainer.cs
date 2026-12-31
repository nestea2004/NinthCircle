using System.Collections.Concurrent;
using ACE.Database;

namespace CustomSpells;

public record FellowshipSet(uint Level, uint Price);

public class FellowshipTrainerPlace : TrainerLocation
{
    public string Name { get; set; } = "";
}

public class FellowshipTrainerSettings
{
    public bool Enabled { get; set; } = true;
    public uint WeenieClassId { get; set; } = 900901;
    public string Name { get; set; } = "Professor of Fellowship Magic";

    /// <summary>
    /// Price in pyreals for every spell of a level. Someone who already knows part of a level pays only for the rest.
    /// With the Bank mod, banked pyreals count too. Take a level off the list to stop selling it.
    /// </summary>
    public List<FellowshipSet> Levels { get; set; } = new()
    {
        new(4, 10_000), new(5, 25_000), new(6, 50_000), new(7, 100_000), new(8, 250_000), new(9, 500_000),
    };

    /// <summary>
    /// Where she stands. /fellowtrainer here [name] adds or moves one
    /// </summary>
    public List<FellowshipTrainerPlace> Places { get; set; } = new()
    {
        //In the hall behind the first door, looking at whoever comes in. The class trainer of the Classes mod and the Archmage stand beside her
        new() { Name = "Adventurer's Haven", Cell = 0x01AC0117, X = 33.5f, Y = -22f, Z = 0.005f, RotationZ = 0.7071f, RotationW = 0.7071f },
    };

    /// <summary>
    /// False in a Settings.json from when she stood in the towns: her places there, those set by hand too, give way to the Haven.
    /// The file itself changes only when a command saves it, which writes true
    /// </summary>
    public bool InHaven { get; set; }

    public void MoveToHaven()
    {
        if (InHaven)
            return;
        Places = new FellowshipTrainerSettings().Places;
        InHaven = true;
    }
}

/// <summary>
/// The Fellowship trainer sells the game's own Fellowship spells (levels 4 to 8) and the level 9 ones of this mod, one level at a time.
/// She exists only in memory, like the Archmage.
/// </summary>
public partial class PatchClass
{
    static readonly string[] fellowshipFamilies =
    {
        "CoordinationFellowship", "EnduranceFellowship", "FocusFellowship", "QuicknessFellowship", "SelfFellowship", "StrengthFellowship",
        "AcidProtectionFellowship", "BladeProtectionFellowship", "BludgeonProtectionFellowship", "ColdProtectionFellowship",
        "FireProtectionFellowship", "LightningProtectionFellowship", "PierceProtectionFellowship",
        "ManaRenewalFellowship", "RegenerationFellowship", "RejuvenationFellowship",
        "CreatureEnchantmentMasteryFellow", "ImpregnabilityFellowship", "InvulnerabilityFellowship", "ItemEnchantmentMasteryFellow",
        "LifeMagicMasteryFellow", "MagicResistanceFellowship", "ManaConversionMasteryFellow", "WarMagicMasteryFellow",
    };

    static Weenie? injectedFellowshipTrainer;
    static readonly ConcurrentDictionary<string, WorldObject> fellowshipTrainers = new();

    static FellowshipTrainerSettings? FellowshipTrainer => Settings?.FellowshipTrainer is { Enabled: true } t ? t : null;

    #region Weenie and spawning
    static void SetupFellowshipTrainer()
    {
        if (FellowshipTrainer is not { } t)
            return;

        injectedFellowshipTrainer = BuildFellowshipTrainer(t);
        InjectFellowshipTrainer();

        //The rest come when their landblock loads
        foreach (var place in t.Places)
            WorldManager.EnqueueAction(new ActionEventDelegate(() =>
            {
                var id = new LandblockId(place.Cell);
                if (LandblockManager.IsLoaded(id))
                    LandblockManager.GetLandblock(id, false).EnqueueAction(new ActionEventDelegate(() => PlaceFellowshipTrainer(place)));
            }));
    }

    static void TeardownFellowshipTrainer()
    {
        foreach (var name in fellowshipTrainers.Keys)
            if (fellowshipTrainers.TryRemove(name, out var trainer))
                WorldManager.EnqueueAction(new ActionEventDelegate(() => trainer.Destroy()));

        if (injectedFellowshipTrainer is { } weenie)
        {
            DatabaseManager.World.weenieCache.TryRemove(weenie.WeenieClassId, out _);
            DatabaseManager.World.weenieClassNameToClassIdCache.TryRemove(weenie.ClassName, out _);
            injectedFellowshipTrainer = null;
        }
    }

    static void InjectFellowshipTrainer()
    {
        if (injectedFellowshipTrainer is not { } weenie)
            return;
        DatabaseManager.World.weenieCache[weenie.WeenieClassId] = weenie;
        DatabaseManager.World.weenieClassNameToClassIdCache[weenie.ClassName] = weenie.WeenieClassId;
    }

    static Weenie BuildFellowshipTrainer(FellowshipTrainerSettings t)
    {
        //The Archmage's looks in another color. She has no emotes: FellowshipTrainerUsed does the talking
        var w = BuildTrainerWeenie(new TrainerSettings { WeenieClassId = t.WeenieClassId, Name = t.Name });
        w.ClassName = "fellowshipprofessor";
        w.PropertiesEmote = null;
        w.PropertiesString[PropertyString.Template] = "Professor";
        foreach (var worn in w.PropertiesCreateList)
            worn.Palette = 14;
        return w;
    }

    /// <summary>
    /// The place itself, then a little around it in case something already stands there
    /// </summary>
    static IEnumerable<Position> SpotsFor(FellowshipTrainerPlace at)
    {
        yield return new Position(at.Cell, at.X, at.Y, at.Z, at.RotationX, at.RotationY, at.RotationZ, at.RotationW);
        if ((at.Cell & 0xFFFF) >= 0x100)
            yield break; //indoors, where next to it may be a wall
        foreach (var far in new[] { 1.5f, 3f })
            for (var i = 0; i < 8; i++)
            {
                float x = at.X + far * MathF.Cos(i * MathF.PI / 4), y = at.Y + far * MathF.Sin(i * MathF.PI / 4);
                if (x is > 0 and < 192 && y is > 0 and < 192)
                    yield return new Position(at.Cell & 0xFFFF0000, x, y, at.Z, at.RotationX, at.RotationY, at.RotationZ, at.RotationW);
            }
    }

    static void PlaceFellowshipTrainer(FellowshipTrainerPlace at)
    {
        try
        {
            if (FellowshipTrainer is not { } t || !t.Places.Contains(at) || fellowshipTrainers.TryGetValue(at.Name, out var there) && !there.IsDestroyed)
                return;

            foreach (var spot in SpotsFor(at))
            {
                if (WorldObjectFactory.CreateNewWorldObject(t.WeenieClassId) is not { } trainer)
                    return;
                trainer.Location = spot;
                if (trainer.EnterWorld())
                {
                    fellowshipTrainers[at.Name] = trainer;
                    ModManager.Log($"Fellowship trainer: in {at.Name} at {spot.ToLOCString()}");
                    return;
                }
                trainer.Destroy();
            }
            ModManager.Log($"Fellowship trainer: she doesn't fit at {at.Name}. Stand somewhere better and use /fellowtrainer here {at.Name}", ModManager.LogLevel.Warn);
        }
        catch (Exception ex)
        {
            ModManager.Log($"Fellowship trainer: spawn failed at {at.Name}: {ex.Message}", ModManager.LogLevel.Error);
        }
    }

    [HarmonyPostfix]
    [HarmonyPatch(typeof(Landblock), "CreateWorldObjects")]
    public static void PostCreateWorldObjects(Landblock __instance)
    {
        if (injectedFellowshipTrainer is null || FellowshipTrainer is not { } t)
            return;
        foreach (var place in t.Places.Where(x => x.Cell >> 16 == __instance.Id.Landblock).ToList())
            __instance.EnqueueAction(new ActionEventDelegate(() => PlaceFellowshipTrainer(place)));
    }

    [HarmonyPostfix]
    [HarmonyPatch(typeof(WorldObject), nameof(WorldObject.IsDynamicThatShouldPersistToShard))]
    public static void PostFellowshipTrainerPersists(WorldObject __instance, ref bool __result)
    {
        if (__result && injectedFellowshipTrainer is { } weenie && __instance.WeenieClassId == weenie.WeenieClassId)
            __result = false;
    }
    #endregion

    #region Selling
    /// <summary>
    /// Every Fellowship spell of a level that this server has
    /// </summary>
    static List<uint> FellowshipSpells(uint level)
    {
        var ids = level == 9
            ? Settings.NinthCircle is { Enabled: true } ninth ? ninth.Spells.Where(x => x.Fellowship).Select(x => x.Id) : Enumerable.Empty<uint>()
            : fellowshipFamilies.Select(x => Enum.TryParse<SpellId>(x + level, out var id) ? (uint)id : 0);
        return ids.Where(DatManager.PortalDat.SpellTable.Spells.ContainsKey).ToList();
    }

    static List<uint> UnknownFellowshipSpells(Player player, uint level) => FellowshipSpells(level).Where(x => !player.SpellIsKnown(x)).ToList();

    /// <summary>
    /// The part of the price that the spells still missing come to
    /// </summary>
    static uint FellowshipPrice(FellowshipSet set, int missing, int all) => missing >= all ? set.Price : (uint)Math.Ceiling((double)set.Price * missing / all);

    static long Pyreals(Player player)
    {
        //With the Bank mod this counts banked pyreals too
        player.UpdateCoinValue();
        return player.CoinValue ?? 0;
    }

    [HarmonyPrefix]
    [HarmonyPatch(typeof(Creature), nameof(Creature.ActOnUse))]
    public static void FellowshipTrainerUsed(Creature __instance, WorldObject worldObject)
    {
        if (injectedFellowshipTrainer is not { } weenie || __instance.WeenieClassId != weenie.WeenieClassId || worldObject is not Player player)
            return;
        try
        {
            OfferFellowshipSpells(player);
        }
        catch (Exception ex)
        {
            ModManager.Log($"Fellowship trainer: {ex.Message}", ModManager.LogLevel.Error);
        }
    }

    static void OfferFellowshipSpells(Player player)
    {
        if (FellowshipTrainer is not { } t)
            return;

        var pyreals = Pyreals(player);
        var text = new StringBuilder("I teach spells that reach your whole fellowship.");
        if (Settings.FellowshipBonus is { Enabled: true })
            text.Append(" Their buffs add to the normal ones, but not to each other.");
        var offers = new Queue<FellowshipSet>();

        foreach (var set in t.Levels.OrderBy(x => x.Level))
        {
            var all = FellowshipSpells(set.Level);
            if (all.Count == 0)
                continue;
            var missing = all.Count(x => !player.SpellIsKnown(x));
            if (missing == 0)
            {
                text.Append($"\n  Level {set.Level}: you know all {all.Count}");
                continue;
            }
            var price = FellowshipPrice(set, missing, all.Count);
            text.Append($"\n  Level {set.Level}: {missing} spells for {price:N0} pyreals");
            if (price <= pyreals)
                offers.Enqueue(set);
        }

        if (offers.Count == 0)
            text.Append($"\nYou have {pyreals:N0} pyreals. Come back when there is something here you need and can pay for.");
        player.SendMessage(text.ToString());

        //From the lowest level they don't have yet, going up
        AskFellowshipLevel(player, offers);
    }

    static void AskFellowshipLevel(Player player, Queue<FellowshipSet> offers)
    {
        if (!offers.TryDequeue(out var set))
            return;

        var missing = UnknownFellowshipSpells(player, set.Level);
        var price = FellowshipPrice(set, missing.Count, FellowshipSpells(set.Level).Count);
        var adds = BonusText(set.Level);
        var question = $"Learn {missing.Count} level {set.Level} Fellowship spells for {price:N0} pyreals?" + (adds == "" ? "" : $"\n\nOn top of normal buffs: {adds}.") + (offers.Count > 0 ? $"\n\nNo shows level {offers.Peek().Level}." : "");

        if (!player.ConfirmationManager.EnqueueSend(new FellowshipConfirmation(player.Guid, () => BuyFellowshipSpells(player, set, price), () => AskFellowshipLevel(player, offers)), question))
            player.SendMessage("Answer the question you have open first.");
    }

    static void BuyFellowshipSpells(Player player, FellowshipSet set, uint price)
    {
        //Time has passed since the question
        var missing = UnknownFellowshipSpells(player, set.Level);
        if (missing.Count == 0 || FellowshipPrice(set, missing.Count, FellowshipSpells(set.Level).Count) != price)
            return;
        if (Pyreals(player) < price)
        {
            player.SendMessage($"You no longer have {price:N0} pyreals.");
            return;
        }
        if (price > 0 && player.SpendCurrency(Player.coinStackWcid, price, true) is null)
            return;

        foreach (var id in missing)
            player.LearnSpellWithNetworking(id, false);
        player.SendMessage($"You learn {missing.Count} level {set.Level} Fellowship spells.", ChatMessageType.Advancement);
    }

    sealed class FellowshipConfirmation(ObjectGuid player, Action yes, Action no) : Confirmation(player, ConfirmationType.Yes_No)
    {
        public override void ProcessConfirmation(bool response, bool timeout = false)
        {
            if (Player is null || timeout)
                return;
            if (response) yes();
            else no();
        }
    }
    #endregion

    [CommandHandler("fellowtrainer", AccessLevel.Developer, CommandHandlerFlag.RequiresWorld, "Places or removes a Fellowship trainer", "here <name> | remove <name>")]
    public static void HandleFellowshipTrainer(Session session, params string[] parameters)
    {
        var player = session.Player;
        var t = Settings.FellowshipTrainer;
        var arg = parameters.FirstOrDefault()?.ToLower();
        var name = string.Join(" ", parameters.Skip(1)).Trim();

        if (arg is not ("here" or "remove") || name == "")
        {
            player.SendMessage($"Usage: /fellowtrainer here <name> | remove <name>. The name is for you, such as a town's.\nNow: {string.Join(", ", t.Places.Select(x => x.Name))}");
            return;
        }

        var known = t.Places.RemoveAll(x => x.Name.Equals(name, StringComparison.OrdinalIgnoreCase)) > 0;
        if (arg == "remove" && !known)
        {
            player.SendMessage($"There is no Fellowship trainer called {name}.");
            return;
        }
        if (arg == "here")
        {
            var p = player.Location;
            t.Places.Add(new FellowshipTrainerPlace
            {
                Name = name, Cell = p.Cell, X = p.PositionX, Y = p.PositionY, Z = p.PositionZ,
                RotationX = p.RotationX, RotationY = p.RotationY, RotationZ = p.RotationZ, RotationW = p.RotationW,
            });
        }

        //Saving Settings.json makes the mod reload, which puts everyone in their place
        SaveSettings(player, arg == "here" ? $"A Fellowship trainer will stand here, called {name}." : $"The Fellowship trainer called {name} is gone.");
    }
}
