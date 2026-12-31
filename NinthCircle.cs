using ACE.Database;
using ACE.DatLoader.Entity;

namespace CustomSpells;

/// <summary>
/// One level 9 spell, built from the VII (Previous) and VIII (Template) spells of the same family.
/// Every value it doesn't override is extrapolated as IX = VIII + (VIII - VII).
/// </summary>
public class NinthSpell
{
    public SpellId Previous { get; set; }
    public SpellId Template { get; set; }
    public uint Id { get; set; }

    //Optional overrides. Leave null to follow the VII -> VIII progression.
    public string? Name { get; set; }
    public float? StatModVal { get; set; }
    public int? BaseIntensity { get; set; }
    public int? Variance { get; set; }
    public int? Boost { get; set; }
    public int? BoostVariance { get; set; }
    public uint? Power { get; set; }
    public uint? BaseMana { get; set; }
    public double? Duration { get; set; }
    public float? Proportion { get; set; }
    public float? LossPercent { get; set; }
    public int? TransferCap { get; set; }
    public int? MaxPower { get; set; }

    /// <summary>
    /// Reaches the caster's whole fellowship. A Template that isn't a Fellowship spell itself is turned into one.
    /// The Fellowship trainer teaches these, not the Archmage.
    /// </summary>
    public bool Fellowship { get; set; }

    public NinthSpell() { }
    public NinthSpell(SpellId previous, SpellId template, uint id)
    {
        Previous = previous;
        Template = template;
        Id = id;
    }
}

public class NinthCircleSettings
{
    public bool Enabled { get; set; } = true;

    /// <summary>
    /// Power (casting difficulty) of every level 9 spell. Retail used 300 for VII and 400 for VIII.
    /// ACE reads a spell's level from its Power, so this is also registered as the level 9 threshold
    /// and must stay above 400. A spell entry's own Power setting still wins.
    /// </summary>
    public uint MinPower { get; set; } = 440;

    /// <summary>
    /// Appended to the family name taken from the VIII spell, ie. "Incantation of Strength Self" -> "Strength Self IX"
    /// </summary>
    public string NameSuffix { get; set; } = " IX";

    /// <summary>
    /// Effect values (stat mod, damage, variance, vital boost) are the VIII values times this, instead of VIII + (VIII - VII).
    /// Multipliers like regeneration scale their bonus (1.6 -> 1 + 0.6 * 1.75 = 2.05). An entry's own overrides still win.
    /// Set to null to use the VII -> VIII step.
    /// </summary>
    public float? EffectScale { get; set; } = 1.75f;

    /// <summary>
    /// Shortest duration in seconds for any level 9 spell that has one (10800 = 3 hours). An entry's own Duration still wins.
    /// </summary>
    public double MinDuration { get; set; } = 10800;

    /// <summary>
    /// Spell ids must stay below 65536 (the client spell update packet uses a ushort).
    /// If you change these, update the trainer NPC's TeachSpell actions to match.
    /// </summary>
    /// <summary>
    /// Trainer NPC built in memory, so it works without importing the SQL file
    /// </summary>
    public TrainerSettings Trainer { get; set; } = new();

    public List<NinthSpell> Spells { get; set; } = new()
    {
        // Creature: attributes. Fixed at +80 instead of following the VII -> VIII step
        new(SpellId.StrengthSelf7, SpellId.StrengthSelf8, 9001) { StatModVal = 80 },
        new(SpellId.EnduranceSelf7, SpellId.EnduranceSelf8, 9002) { StatModVal = 80 },
        new(SpellId.CoordinationSelf7, SpellId.CoordinationSelf8, 9003) { StatModVal = 80 },
        new(SpellId.QuicknessSelf7, SpellId.QuicknessSelf8, 9004) { StatModVal = 80 },
        new(SpellId.FocusSelf7, SpellId.FocusSelf8, 9005) { StatModVal = 80 },
        new(SpellId.WillpowerSelf7, SpellId.WillpowerSelf8, 9006) { StatModVal = 80 },
        // Creature: skill masteries
        new(SpellId.WarMagicMasterySelf7, SpellId.WarMagicMasterySelf8, 9007) { StatModVal = 80 },
        new(SpellId.LifeMagicMasterySelf7, SpellId.LifeMagicMasterySelf8, 9008) { StatModVal = 80 },
        new(SpellId.CreatureEnchantmentMasterySelf7, SpellId.CreatureEnchantmentMasterySelf8, 9009) { StatModVal = 80 },
        new(SpellId.ItemEnchantmentMasterySelf7, SpellId.ItemEnchantmentMasterySelf8, 9010) { StatModVal = 80 },
        new(SpellId.VoidMagicMasterySelf7, SpellId.VoidMagicMasterySelf8, 9011) { StatModVal = 80 },
        new(SpellId.InvulnerabilitySelf7, SpellId.InvulnerabilitySelf8, 9012) { StatModVal = 80 },
        new(SpellId.ImpregnabilitySelf7, SpellId.ImpregnabilitySelf8, 9013) { StatModVal = 80 },
        new(SpellId.MagicResistanceSelf7, SpellId.MagicResistanceSelf8, 9014) { StatModVal = 80 },
        new(SpellId.HeavyWeaponsMasterySelf7, SpellId.HeavyWeaponsMasterySelf8, 9015) { StatModVal = 80 },
        new(SpellId.LightWeaponsMasterySelf7, SpellId.LightWeaponsMasterySelf8, 9016) { StatModVal = 80 },
        new(SpellId.FinesseWeaponsMasterySelf7, SpellId.FinesseWeaponsMasterySelf8, 9017) { StatModVal = 80 },
        new(SpellId.MissileWeaponsMasterySelf7, SpellId.MissileWeaponsMasterySelf8, 9018) { StatModVal = 80 },
        new(SpellId.TwoHandedMasterySelf7, SpellId.TwoHandedMasterySelf8, 9019) { StatModVal = 80 },
        new(SpellId.HealingMasterySelf7, SpellId.HealingMasterySelf8, 9020) { StatModVal = 80 },
        new(SpellId.ManaMasterySelf7, SpellId.ManaMasterySelf8, 9021) { StatModVal = 80 },
        new(SpellId.ArcaneEnlightenmentSelf7, SpellId.ArcaneEnlightenmentSelf8, 9022) { StatModVal = 80 },
        // Life: armor and protections. Armor +500; StatModVal 0.15 = 85% less damage taken
        new(SpellId.ArmorSelf7, SpellId.ArmorSelf8, 9023) { StatModVal = 500 },
        new(SpellId.FireProtectionSelf7, SpellId.FireProtectionSelf8, 9024) { StatModVal = 0.15f },
        new(SpellId.ColdProtectionSelf7, SpellId.ColdProtectionSelf8, 9025) { StatModVal = 0.15f },
        new(SpellId.AcidProtectionSelf7, SpellId.AcidProtectionSelf8, 9026) { StatModVal = 0.15f },
        new(SpellId.LightningProtectionSelf7, SpellId.LightningProtectionSelf8, 9027) { StatModVal = 0.15f },
        new(SpellId.BladeProtectionSelf7, SpellId.BladeProtectionSelf8, 9028) { StatModVal = 0.15f },
        new(SpellId.PiercingProtectionSelf7, SpellId.PiercingProtectionSelf8, 9029) { StatModVal = 0.15f },
        new(SpellId.BludgeonProtectionSelf7, SpellId.BludgeonProtectionSelf8, 9030) { StatModVal = 0.15f },
        // Life: vitals
        new(SpellId.HealSelf7, SpellId.HealSelf8, 9031),
        new(SpellId.RevitalizeSelf7, SpellId.RevitalizeSelf8, 9032),
        new(SpellId.ManaBoostSelf7, SpellId.ManaBoostSelf8, 9033),
        new(SpellId.RegenerationSelf7, SpellId.RegenerationSelf8, 9034),
        new(SpellId.RejuvenationSelf7, SpellId.RejuvenationSelf8, 9035),
        new(SpellId.ManaRenewalSelf7, SpellId.ManaRenewalSelf8, 9036),
        // Life: vital transfers. Added after the first release, so they use the next free ids
        new(SpellId.HealthToManaSelf7, SpellId.HealthToManaSelf8, 9072),
        new(SpellId.HealthToStaminaSelf7, SpellId.HealthToStaminaSelf8, 9073),
        new(SpellId.ManaToHealthSelf7, SpellId.ManaToHealthSelf8, 9074),
        new(SpellId.ManaToStaminaSelf7, SpellId.ManaToStaminaSelf8, 9075),
        new(SpellId.StaminaToHealthSelf7, SpellId.StaminaToHealthSelf8, 9076),
        new(SpellId.StaminaToManaSelf7, SpellId.StaminaToManaSelf8, 9077),
        // Item: auras
        new(SpellId.BloodDrinkerSelf7, SpellId.BloodDrinkerSelf8, 9037),
        new(SpellId.DefenderSelf7, SpellId.DefenderSelf8, 9038),
        new(SpellId.HeartSeekerSelf7, SpellId.HeartSeekerSelf8, 9039),
        new(SpellId.SwiftKillerSelf7, SpellId.SwiftKillerSelf8, 9040),
        new(SpellId.SpiritDrinkerSelf7, SpellId.SpiritDrinkerSelf8, 9041),
        new(SpellId.HermeticLinkSelf7, SpellId.HermeticLinkSelf8, 9042),
        // Item: armor and banes
        new(SpellId.Impenetrability7, SpellId.Impenetrability8, 9043) { StatModVal = 500 },
        new(SpellId.BladeBane7, SpellId.BladeBane8, 9044),
        new(SpellId.PiercingBane7, SpellId.PiercingBane8, 9045),
        new(SpellId.BludgeonBane7, SpellId.BludgeonBane8, 9046),
        new(SpellId.FlameBane7, SpellId.FlameBane8, 9047),
        new(SpellId.FrostBane7, SpellId.FrostBane8, 9048),
        new(SpellId.AcidBane7, SpellId.AcidBane8, 9049),
        new(SpellId.LightningBane7, SpellId.LightningBane8, 9050),
        // War: bolts
        new(SpellId.FlameBolt7, SpellId.FlameBolt8, 9051),
        new(SpellId.FrostBolt7, SpellId.FrostBolt8, 9052),
        new(SpellId.AcidStream7, SpellId.AcidStream8, 9053),
        new(SpellId.LightningBolt7, SpellId.LightningBolt8, 9054),
        new(SpellId.ForceBolt7, SpellId.ForceBolt8, 9055),
        new(SpellId.WhirlingBlade7, SpellId.WhirlingBlade8, 9056),
        new(SpellId.ShockWave7, SpellId.ShockWave8, 9057),
        // War: streaks
        new(SpellId.FlameStreak7, SpellId.FlameStreak8, 9058),
        new(SpellId.FrostStreak7, SpellId.FrostStreak8, 9059),
        new(SpellId.AcidStreak7, SpellId.AcidStreak8, 9060),
        new(SpellId.LightningStreak7, SpellId.LightningStreak8, 9061),
        new(SpellId.ForceStreak7, SpellId.ForceStreak8, 9062),
        new(SpellId.WhirlingBladeStreak7, SpellId.WhirlingBladeStreak8, 9063),
        new(SpellId.ShockwaveStreak7, SpellId.ShockwaveStreak8, 9064),
        // War: arcs
        new(SpellId.FlameArc7, SpellId.FlameArc8, 9065),
        new(SpellId.FrostArc7, SpellId.FrostArc8, 9066),
        new(SpellId.AcidArc7, SpellId.AcidArc8, 9067),
        new(SpellId.LightningArc7, SpellId.LightningArc8, 9068),
        new(SpellId.ForceArc7, SpellId.ForceArc8, 9069),
        new(SpellId.BladeArc7, SpellId.BladeArc8, 9070),
        new(SpellId.ShockArc7, SpellId.ShockArc8, 9071),
        // "Other" versions of the self spells above, with the same boosts
        new(SpellId.StrengthOther7, SpellId.StrengthOther8, 9078) { StatModVal = 80 },
        new(SpellId.EnduranceOther7, SpellId.EnduranceOther8, 9079) { StatModVal = 80 },
        new(SpellId.CoordinationOther7, SpellId.CoordinationOther8, 9080) { StatModVal = 80 },
        new(SpellId.QuicknessOther7, SpellId.QuicknessOther8, 9081) { StatModVal = 80 },
        new(SpellId.FocusOther7, SpellId.FocusOther8, 9082) { StatModVal = 80 },
        new(SpellId.WillpowerOther7, SpellId.WillpowerOther8, 9083) { StatModVal = 80 },
        new(SpellId.WarMagicMasteryOther7, SpellId.WarMagicMasteryOther8, 9084) { StatModVal = 80 },
        new(SpellId.LifeMagicMasteryOther7, SpellId.LifeMagicMasteryOther8, 9085) { StatModVal = 80 },
        new(SpellId.CreatureEnchantmentMasteryOther7, SpellId.CreatureEnchantmentMasteryOther8, 9086) { StatModVal = 80 },
        new(SpellId.ItemEnchantmentMasteryOther7, SpellId.ItemEnchantmentMasteryOther8, 9087) { StatModVal = 80 },
        new(SpellId.VoidMagicMasteryOther7, SpellId.VoidMagicMasteryOther8, 9088) { StatModVal = 80 },
        new(SpellId.InvulnerabilityOther7, SpellId.InvulnerabilityOther8, 9089) { StatModVal = 80 },
        new(SpellId.ImpregnabilityOther7, SpellId.ImpregnabilityOther8, 9090) { StatModVal = 80 },
        new(SpellId.MagicResistanceOther7, SpellId.MagicResistanceOther8, 9091) { StatModVal = 80 },
        new(SpellId.HeavyWeaponsMasteryOther7, SpellId.HeavyWeaponsMasteryOther8, 9092) { StatModVal = 80 },
        new(SpellId.LightWeaponsMasteryOther7, SpellId.LightWeaponsMasteryOther8, 9093) { StatModVal = 80 },
        new(SpellId.FinesseWeaponsMasteryOther7, SpellId.FinesseWeaponsMasteryOther8, 9094) { StatModVal = 80 },
        new(SpellId.MissileWeaponsMasteryOther7, SpellId.MissileWeaponsMasteryOther8, 9095) { StatModVal = 80 },
        new(SpellId.TwoHandedMasteryOther7, SpellId.TwoHandedMasteryOther8, 9096) { StatModVal = 80 },
        new(SpellId.HealingMasteryOther7, SpellId.HealingMasteryOther8, 9097) { StatModVal = 80 },
        new(SpellId.ManaMasteryOther7, SpellId.ManaMasteryOther8, 9098) { StatModVal = 80 },
        new(SpellId.ArcaneEnlightenmentOther7, SpellId.ArcaneEnlightenmentOther8, 9099) { StatModVal = 80 },
        new(SpellId.ArmorOther7, SpellId.ArmorOther8, 9100) { StatModVal = 500 },
        new(SpellId.FireProtectionOther7, SpellId.FireProtectionOther8, 9101) { StatModVal = 0.15f },
        new(SpellId.ColdProtectionOther7, SpellId.ColdProtectionOther8, 9102) { StatModVal = 0.15f },
        new(SpellId.AcidProtectionOther7, SpellId.AcidProtectionOther8, 9103) { StatModVal = 0.15f },
        new(SpellId.LightningProtectionOther7, SpellId.LightningProtectionOther8, 9104) { StatModVal = 0.15f },
        new(SpellId.BladeProtectionOther7, SpellId.BladeProtectionOther8, 9105) { StatModVal = 0.15f },
        new(SpellId.PiercingProtectionOther7, SpellId.PiercingProtectionOther8, 9106) { StatModVal = 0.15f },
        new(SpellId.BludgeonProtectionOther7, SpellId.BludgeonProtectionOther8, 9107) { StatModVal = 0.15f },
        new(SpellId.HealOther7, SpellId.HealOther8, 9108),
        new(SpellId.RevitalizeOther7, SpellId.RevitalizeOther8, 9109),
        new(SpellId.ManaBoostOther7, SpellId.ManaBoostOther8, 9110),
        new(SpellId.RegenerationOther7, SpellId.RegenerationOther8, 9111),
        new(SpellId.RejuvenationOther7, SpellId.RejuvenationOther8, 9112),
        new(SpellId.ManaRenewalOther7, SpellId.ManaRenewalOther8, 9113),
        new(SpellId.HealthToManaOther7, SpellId.HealthToManaOther8, 9114),
        new(SpellId.HealthToStaminaOther7, SpellId.HealthToStaminaOther8, 9115),
        new(SpellId.ManaToHealthOther7, SpellId.ManaToHealthOther8, 9116),
        new(SpellId.ManaToStaminaOther7, SpellId.ManaToStaminaOther8, 9117),
        new(SpellId.StaminaToHealthOther7, SpellId.StaminaToHealthOther8, 9118),
        new(SpellId.StaminaToManaOther7, SpellId.StaminaToManaOther8, 9119),
        new(SpellId.BloodDrinkerOther7, SpellId.BloodDrinkerOther8, 9120),
        new(SpellId.DefenderOther7, SpellId.DefenderOther8, 9121),
        new(SpellId.HeartSeekerOther7, SpellId.HeartSeekerOther8, 9122),
        new(SpellId.SwiftKillerOther7, SpellId.SwiftKillerOther8, 9123),
        new(SpellId.SpiritDrinkerOther7, SpellId.SpiritDrinkerOther8, 9124),
        new(SpellId.HermeticLinkOther7, SpellId.HermeticLinkOther8, 9125),
        // Fellowship versions of the level 8 Fellowship spells every client has
        new(SpellId.CoordinationFellowship7, SpellId.CoordinationFellowship8, 9126) { Fellowship = true, StatModVal = 80 },
        new(SpellId.EnduranceFellowship7, SpellId.EnduranceFellowship8, 9127) { Fellowship = true, StatModVal = 80 },
        new(SpellId.FocusFellowship7, SpellId.FocusFellowship8, 9128) { Fellowship = true, StatModVal = 80 },
        new(SpellId.QuicknessFellowship7, SpellId.QuicknessFellowship8, 9129) { Fellowship = true, StatModVal = 80 },
        new(SpellId.SelfFellowship7, SpellId.SelfFellowship8, 9130) { Fellowship = true, StatModVal = 80 },
        new(SpellId.StrengthFellowship7, SpellId.StrengthFellowship8, 9131) { Fellowship = true, StatModVal = 80 },
        new(SpellId.AcidProtectionFellowship7, SpellId.AcidProtectionFellowship8, 9132) { Fellowship = true, StatModVal = 0.15f },
        new(SpellId.BladeProtectionFellowship7, SpellId.BladeProtectionFellowship8, 9133) { Fellowship = true, StatModVal = 0.15f },
        new(SpellId.BludgeonProtectionFellowship7, SpellId.BludgeonProtectionFellowship8, 9134) { Fellowship = true, StatModVal = 0.15f },
        new(SpellId.ColdProtectionFellowship7, SpellId.ColdProtectionFellowship8, 9135) { Fellowship = true, StatModVal = 0.15f },
        new(SpellId.FireProtectionFellowship7, SpellId.FireProtectionFellowship8, 9136) { Fellowship = true, StatModVal = 0.15f },
        new(SpellId.LightningProtectionFellowship7, SpellId.LightningProtectionFellowship8, 9137) { Fellowship = true, StatModVal = 0.15f },
        new(SpellId.PierceProtectionFellowship7, SpellId.PierceProtectionFellowship8, 9138) { Fellowship = true, StatModVal = 0.15f },
        new(SpellId.ManaRenewalFellowship7, SpellId.ManaRenewalFellowship8, 9139) { Fellowship = true },
        new(SpellId.RegenerationFellowship7, SpellId.RegenerationFellowship8, 9140) { Fellowship = true },
        new(SpellId.RejuvenationFellowship7, SpellId.RejuvenationFellowship8, 9141) { Fellowship = true },
        new(SpellId.CreatureEnchantmentMasteryFellow7, SpellId.CreatureEnchantmentMasteryFellow8, 9142) { Fellowship = true, StatModVal = 80 },
        new(SpellId.ImpregnabilityFellowship7, SpellId.ImpregnabilityFellowship8, 9143) { Fellowship = true, StatModVal = 80 },
        new(SpellId.InvulnerabilityFellowship7, SpellId.InvulnerabilityFellowship8, 9144) { Fellowship = true, StatModVal = 80 },
        new(SpellId.ItemEnchantmentMasteryFellow7, SpellId.ItemEnchantmentMasteryFellow8, 9145) { Fellowship = true, StatModVal = 80 },
        new(SpellId.LifeMagicMasteryFellow7, SpellId.LifeMagicMasteryFellow8, 9146) { Fellowship = true, StatModVal = 80 },
        new(SpellId.MagicResistanceFellowship7, SpellId.MagicResistanceFellowship8, 9147) { Fellowship = true, StatModVal = 80 },
        new(SpellId.ManaConversionMasteryFellow7, SpellId.ManaConversionMasteryFellow8, 9148) { Fellowship = true, StatModVal = 80 },
        new(SpellId.WarMagicMasteryFellow7, SpellId.WarMagicMasteryFellow8, 9149) { Fellowship = true, StatModVal = 80 },
        // Fellowship spells the game never had, made from self spells
        new(SpellId.HealSelf7, SpellId.HealSelf8, 9150) { Fellowship = true, Name = "Fellowship Heal IX" },
        new(SpellId.RevitalizeSelf7, SpellId.RevitalizeSelf8, 9151) { Fellowship = true, Name = "Fellowship Revitalize IX" },
        new(SpellId.ManaBoostSelf7, SpellId.ManaBoostSelf8, 9152) { Fellowship = true, Name = "Fellowship Mana Boost IX" },
        new(SpellId.ArmorSelf7, SpellId.ArmorSelf8, 9153) { Fellowship = true, Name = "Fellowship Armor IX", StatModVal = 500 },
        new(SpellId.HeavyWeaponsMasterySelf7, SpellId.HeavyWeaponsMasterySelf8, 9154) { Fellowship = true, Name = "Fellowship Heavy Weapon Mastery IX", StatModVal = 80 },
        new(SpellId.LightWeaponsMasterySelf7, SpellId.LightWeaponsMasterySelf8, 9155) { Fellowship = true, Name = "Fellowship Light Weapon Mastery IX", StatModVal = 80 },
        new(SpellId.FinesseWeaponsMasterySelf7, SpellId.FinesseWeaponsMasterySelf8, 9156) { Fellowship = true, Name = "Fellowship Finesse Weapon Mastery IX", StatModVal = 80 },
        new(SpellId.MissileWeaponsMasterySelf7, SpellId.MissileWeaponsMasterySelf8, 9157) { Fellowship = true, Name = "Fellowship Missile Weapon Mastery IX", StatModVal = 80 },
        new(SpellId.TwoHandedMasterySelf7, SpellId.TwoHandedMasterySelf8, 9158) { Fellowship = true, Name = "Fellowship Two Handed Combat Mastery IX", StatModVal = 80 },
        new(SpellId.VoidMagicMasterySelf7, SpellId.VoidMagicMasterySelf8, 9159) { Fellowship = true, Name = "Fellowship Void Magic Mastery IX", StatModVal = 80 },
        new(SpellId.SummoningMasterySelf7, SpellId.SummoningMasterySelf8, 9160) { Fellowship = true, Name = "Fellowship Summoning Mastery IX", StatModVal = 80 },
        new(SpellId.DispelAllBadSelf7, SpellId.DispelAllBadSelf8, 9161) { Fellowship = true, Name = "Fellowship Cleansing IX", MaxPower = 450 },
    };
}

public partial class PatchClass
{
    static uint originalMaxSpellLevel = SpellFormula.MaxSpellLevel;
    static readonly List<(NinthSpell Def, SpellCustomization Spell)> ninthSpells = new();

    static void SetupNinthCircle()
    {
        var settings = Settings.NinthCircle;
        if (settings is null || !settings.Enabled || settings.Spells.Count == 0)
            return;

        //Teach ACE that level 9 exists. Spell.Level walks MinPower from MaxSpellLevel downward.
        SpellFormula.MaxSpellLevel = Math.Max(originalMaxSpellLevel, 9u);
        SpellFormula.MinPower[9] = settings.MinPower;

        //A Settings.json saved by an older version doesn't list spells added since. Add any default spell whose id is missing.
        var missing = new NinthCircleSettings().Spells.Where(d => !settings.Spells.Any(x => x.Id == d.Id)).ToList();
        if (missing.Count > 0)
        {
            settings.Spells.AddRange(missing);
            ModManager.Log($"Level 9: added {missing.Count} new default spells ({string.Join(", ", missing.Select(x => x.Id))}) to the list from Settings.json");
        }

        ninthSpells.Clear();
        foreach (var def in settings.Spells)
        {
            try
            {
                var custom = BuildNinth(def, settings);
                if (custom is null)
                    continue;

                ninthSpells.Add((def, custom));
            }
            catch (Exception ex)
            {
                ModManager.Log($"Failed to build level 9 spell from {def.Template}: {ex.Message}", ModManager.LogLevel.Error);
            }
        }

        CustomizeSpells(ninthSpells.Select(x => x.Spell).ToList());

        //Extra mana for each fellow, as the game's own Fellowship spells have
        foreach (var (def, _) in ninthSpells.Where(x => x.Def.Fellowship))
            if (DatManager.PortalDat.SpellTable.Spells.TryGetValue(def.Id, out var spell) && spell.ManaMod == 0)
                spell.ManaMod = 10;

        ModManager.Log($"Created {ninthSpells.Count} level 9 spells (ids {settings.Spells.Min(x => x.Id)}-{settings.Spells.Max(x => x.Id)})");
    }

    static void TeardownNinthCircle()
    {
        SpellFormula.MaxSpellLevel = originalMaxSpellLevel;
        SpellFormula.MinPower.Remove(9);
    }

    static SpellCustomization? BuildNinth(NinthSpell def, NinthCircleSettings settings)
    {
        var seven = new Spell(def.Previous);
        var eight = new Spell(def.Template);

        if (eight._spellBase is null || eight._spell is null)
        {
            ModManager.Log($"Level 9: template {def.Template} not found, skipping", ModManager.LogLevel.Warn);
            return null;
        }
        if (seven._spellBase is null || seven._spell is null)
            ModManager.Log($"Level 9: {def.Previous} not found, {def.Template} values will be copied instead of extrapolated", ModManager.LogLevel.Warn);

        var sb7 = seven._spellBase;
        var sb8 = eight._spellBase;
        var db7 = seven._spell;
        var db8 = eight._spell;

        var name = def.Name ?? FamilyName(sb8.Name) + settings.NameSuffix;

        var c = new SpellCustomization(def.Template, (SpellId)def.Id, Name: name);

        //Casting requirements
        //Not extrapolated: VIII + (VIII - VII) would put every spell at 500
        c.Power = def.Power ?? Math.Max(settings.MinPower, sb8.Power + 1);
        c.BaseMana = def.BaseMana ?? NextU(sb8.BaseMana, sb7?.BaseMana);
        if (sb8.Duration > 0)
            c.Duration = def.Duration ?? Math.Max(settings.MinDuration, Next(sb8.Duration, sb7?.Duration));

        //Effect values
        c.StatModVal = def.StatModVal ?? NextF(db8.StatModVal, db7?.StatModVal);
        c.BaseIntensity = def.BaseIntensity ?? NextI(db8.BaseIntensity, db7?.BaseIntensity);
        c.Variance = def.Variance ?? NextI(db8.Variance, db7?.Variance);
        c.Boost = def.Boost ?? NextI(db8.Boost, db7?.Boost);
        c.BoostVariance = def.BoostVariance ?? NextI(db8.BoostVariance, db7?.BoostVariance);

        //Major boost: scale the VIII effect instead of taking one more VII -> VIII step
        if (settings.EffectScale is float k)
        {
            var multiplicative = ((db8.StatModType ?? 0) & (uint)EnchantmentTypeFlags.Multiplicative) != 0;
            if (def.StatModVal is null && db8.StatModVal is float v)
                c.StatModVal = (float)Math.Round(multiplicative ? 1 + (v - 1) * k : v * k, 4);
            if (def.BaseIntensity is null && db8.BaseIntensity is int baseIntensity)
                c.BaseIntensity = (int)Math.Round(baseIntensity * k);
            if (def.Variance is null && db8.Variance is int variance)
                c.Variance = (int)Math.Round(variance * k);
            if (def.Boost is null && db8.Boost is int boost)
                c.Boost = (int)Math.Round(boost * k);
            if (def.BoostVariance is null && db8.BoostVariance is int boostVariance)
                c.BoostVariance = (int)Math.Round(boostVariance * k);
        }

        //Vital transfers: the drain proportion stays at VIII, the amount given gets the boost and the cap is raised.
        //LossPercent can be negative (Incantations give back more than they take: -1.0 = 200%), so scale what's given, 1 - loss.
        if (db8.LossPercent is float loss8)
            c.LossPercent = def.LossPercent ?? (settings.EffectScale is float k2 ? (float)Math.Round(1 - (1 - loss8) * k2, 4) : NextF(loss8, db7?.LossPercent) ?? loss8);
        if (def.Proportion is not null)
            c.Proportion = def.Proportion;
        if (db8.TransferCap is int cap8 && cap8 > 0)
            c.TransferCap = def.TransferCap ?? (settings.EffectScale is float k3 ? (int)Math.Round(cap8 * k3) : NextI(cap8, db7?.TransferCap));

        //Variance shrinks from VII to VIII on war spells; never let it go negative
        if (c.Variance < 0) c.Variance = 0;

        //Projectiles and vital boosts store their max roll in StatModVal (ie. 142 + 62 = 204). Keep that consistent.
        if (def.StatModVal is null)
        {
            if (db8.BaseIntensity is > 0 && db8.StatModVal == db8.BaseIntensity + db8.Variance)
                c.StatModVal = c.BaseIntensity + c.Variance;
            else if (db8.Boost is not null && db8.Boost != 0 && db8.StatModVal == db8.Boost + db8.BoostVariance)
                c.StatModVal = c.Boost + c.BoostVariance;
        }

        //Protection-style multipliers (ie. 0.35 -> 0.32) must stay positive
        if (db8.StatModVal is > 0 and < 1 && c.StatModVal is <= 0.05f)
            c.StatModVal = 0.05f;

        if (def.MaxPower is not null)
            c.MaxPower = def.MaxPower;
        if (def.Fellowship)
            MakeFellowship(c, sb8);

        return c;
    }

    const uint FellowshipTalisman = 190;

    /// <summary>
    /// Turns a self spell into a Fellowship spell, the way the game's own differ from their self versions: spell type, flags, range
    /// and the talisman that ends the formula. ClientPatcher does the same.
    /// </summary>
    static void MakeFellowship(SpellCustomization c, SpellBase self)
    {
        var type = self.MetaSpellType switch
        {
            SpellType.Enchantment => SpellType.FellowEnchantment,
            SpellType.Boost => SpellType.FellowBoost,
            SpellType.Dispel => SpellType.FellowDispel,
            _ => self.MetaSpellType,
        };
        if (type == self.MetaSpellType)
            return; //already one

        c.MetaSpellType = type;
        c.Bitfield = ((SpellFlags)self.Bitfield | SpellFlags.FellowshipSpell) & ~SpellFlags.FastCast;
        c.BaseRangeConstant = 5;
        c.BaseRangeMod = 0.25f;
        c.Formula = self.Formula.SkipLast(1).Append(FellowshipTalisman).ToList();
    }

    /// <summary>
    /// "Incantation of Strength Self" -> "Strength Self", "Aura of Incantation of Blood Drinker Self" -> "Aura of Blood Drinker Self"
    /// </summary>
    static string FamilyName(string name)
    {
        const string incant = "Incantation of ";
        if (name.StartsWith(incant))
            return name[incant.Length..];
        if (name.StartsWith("Aura of " + incant))
            return "Aura of " + name[("Aura of " + incant).Length..];
        return Regex.Replace(name, @"\s+(VIII|Incantation)$", "");
    }

    static double Next(double eight, double? seven) => seven is null ? eight : eight + (eight - seven.Value);
    static uint NextU(uint eight, uint? seven) => (uint)Math.Max(0, Math.Round(Next(eight, seven)));
    static float? NextF(float? eight, float? seven) => eight is null ? null : (float)Math.Round(Next(eight.Value, seven), 4);
    static int? NextI(int? eight, int? seven) => eight is null ? null : (int)Math.Round(Next(eight.Value, seven));

    //Bolts, streaks, arcs etc. pick their particle intensity from the spell level and return 0 for anything above 8
    [HarmonyPostfix]
    [HarmonyPatch(typeof(SpellProjectile), nameof(SpellProjectile.GetProjectileScriptIntensity), new Type[] { typeof(ProjectileSpellType) })]
    public static void PostGetProjectileScriptIntensity(ProjectileSpellType spellType, ref SpellProjectile __instance, ref float __result)
    {
        if (spellType != ProjectileSpellType.Wall && __instance.Spell is not null && __instance.Spell.Level > 8)
            __result = 1.0f;
    }

    //ACE's /addspell only accepts ids in its SpellId enum, so it silently ignores 9001+
    [CommandHandler("learnninth", AccessLevel.Developer, CommandHandlerFlag.RequiresWorld, "Adds level 9 spells to your spellbook", "[spell id | all]")]
    public static void HandleLearnNinth(Session session, params string[] parameters)
    {
        var player = session.Player;
        var ids = Settings.NinthCircle.Spells.Select(x => x.Id).ToList();

        if (parameters.Length > 0 && !parameters[0].Equals("all", StringComparison.OrdinalIgnoreCase))
        {
            if (!uint.TryParse(parameters[0], out var id) || !ids.Contains(id))
            {
                player.SendMessage($"Not a level 9 spell id: {parameters[0]}. Use /ninthspells to list them.");
                return;
            }
            ids = new() { id };
        }

        foreach (var id in ids)
            player.LearnSpellWithNetworking(id, ids.Count == 1);

        if (ids.Count > 1)
            player.SendMessage($"Learned {ids.Count} level 9 spells.");
    }

    [CommandHandler("ninthspells", AccessLevel.Developer, CommandHandlerFlag.None, "Lists the generated level 9 spells and their values")]
    public static void HandleNinthSpells(Session session, params string[] parameters)
    {
        var sb = new StringBuilder($"\n{ninthSpells.Count} level 9 spells:");
        foreach (var (def, c) in ninthSpells)
        {
            var spell = new Spell(def.Id);
            sb.Append($"\n  {def.Id} {c.Name} (L{spell.Level}, power {c.Power}, mana {c.BaseMana}");
            if (c.Duration is not null) sb.Append($", {c.Duration}s");
            if (c.StatModVal is not null) sb.Append($", mod {c.StatModVal}");
            if (c.BaseIntensity is > 0) sb.Append($", dmg {c.BaseIntensity}-{c.BaseIntensity + c.Variance}");
            if (c.Boost is not null && c.Boost != 0) sb.Append($", boost {c.Boost}-{c.Boost + c.BoostVariance}");
            if (c.LossPercent is not null) sb.Append($", gives {1 - c.LossPercent:P0}");
            if (c.TransferCap is > 0) sb.Append($", cap {c.TransferCap}");
            sb.Append(')');
        }

        if (session?.Player is null)
            ModManager.Log(sb.ToString());
        else
            session.Player.SendMessage(sb.ToString());
    }
}
