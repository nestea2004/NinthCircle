using System.Globalization;
using System.Text.RegularExpressions;
using ACE.Entity.Enum;
using DatReaderWriter;
using DatReaderWriter.Options;
using DatReaderWriter.Types;

// NinthCircle client patcher
// Adds the level 9 spells to a retail client_portal.dat so the client can show them
// (spellbook, favorites bar, enchantment icons). Each IX spell is a copy of its VIII spell:
// same icon, school, category, components and effects, with the name, mana, duration
// and description numbers worked out the same way the server mod does (IX = VIII + (VIII - VII)).
// Power stays at the VIII value so the client files the spells under the VIII spellbook filter.
//
// Usage: dotnet run -- <folder with client_portal.dat> [--dry-run]

const string NameSuffix = " IX";    //NinthCircleSettings.NameSuffix
const double MinDuration = 10800;   //NinthCircleSettings.MinDuration (seconds)
const double EffectScale = 1.75;    //NinthCircleSettings.EffectScale. Use 0 if you set it to null in the mod

//Same list as NinthCircleSettings.Spells, including its StatModVal overrides (the last number). Keep the two in step.
Ninth[] spells =
[
        new(SpellId.StrengthSelf7, SpellId.StrengthSelf8, 9001, 80),
        new(SpellId.EnduranceSelf7, SpellId.EnduranceSelf8, 9002, 80),
        new(SpellId.CoordinationSelf7, SpellId.CoordinationSelf8, 9003, 80),
        new(SpellId.QuicknessSelf7, SpellId.QuicknessSelf8, 9004, 80),
        new(SpellId.FocusSelf7, SpellId.FocusSelf8, 9005, 80),
        new(SpellId.WillpowerSelf7, SpellId.WillpowerSelf8, 9006, 80),
        new(SpellId.WarMagicMasterySelf7, SpellId.WarMagicMasterySelf8, 9007, 80),
        new(SpellId.LifeMagicMasterySelf7, SpellId.LifeMagicMasterySelf8, 9008, 80),
        new(SpellId.CreatureEnchantmentMasterySelf7, SpellId.CreatureEnchantmentMasterySelf8, 9009, 80),
        new(SpellId.ItemEnchantmentMasterySelf7, SpellId.ItemEnchantmentMasterySelf8, 9010, 80),
        new(SpellId.VoidMagicMasterySelf7, SpellId.VoidMagicMasterySelf8, 9011, 80),
        new(SpellId.InvulnerabilitySelf7, SpellId.InvulnerabilitySelf8, 9012, 80),
        new(SpellId.ImpregnabilitySelf7, SpellId.ImpregnabilitySelf8, 9013, 80),
        new(SpellId.MagicResistanceSelf7, SpellId.MagicResistanceSelf8, 9014, 80),
        new(SpellId.HeavyWeaponsMasterySelf7, SpellId.HeavyWeaponsMasterySelf8, 9015, 80),
        new(SpellId.LightWeaponsMasterySelf7, SpellId.LightWeaponsMasterySelf8, 9016, 80),
        new(SpellId.FinesseWeaponsMasterySelf7, SpellId.FinesseWeaponsMasterySelf8, 9017, 80),
        new(SpellId.MissileWeaponsMasterySelf7, SpellId.MissileWeaponsMasterySelf8, 9018, 80),
        new(SpellId.TwoHandedMasterySelf7, SpellId.TwoHandedMasterySelf8, 9019, 80),
        new(SpellId.HealingMasterySelf7, SpellId.HealingMasterySelf8, 9020, 80),
        new(SpellId.ManaMasterySelf7, SpellId.ManaMasterySelf8, 9021, 80),
        new(SpellId.ArcaneEnlightenmentSelf7, SpellId.ArcaneEnlightenmentSelf8, 9022, 80),
        new(SpellId.ArmorSelf7, SpellId.ArmorSelf8, 9023, 500),
        new(SpellId.FireProtectionSelf7, SpellId.FireProtectionSelf8, 9024, 85),
        new(SpellId.ColdProtectionSelf7, SpellId.ColdProtectionSelf8, 9025, 85),
        new(SpellId.AcidProtectionSelf7, SpellId.AcidProtectionSelf8, 9026, 85),
        new(SpellId.LightningProtectionSelf7, SpellId.LightningProtectionSelf8, 9027, 85),
        new(SpellId.BladeProtectionSelf7, SpellId.BladeProtectionSelf8, 9028, 85),
        new(SpellId.PiercingProtectionSelf7, SpellId.PiercingProtectionSelf8, 9029, 85),
        new(SpellId.BludgeonProtectionSelf7, SpellId.BludgeonProtectionSelf8, 9030, 85),
        new(SpellId.HealSelf7, SpellId.HealSelf8, 9031),
        new(SpellId.RevitalizeSelf7, SpellId.RevitalizeSelf8, 9032),
        new(SpellId.ManaBoostSelf7, SpellId.ManaBoostSelf8, 9033),
        new(SpellId.RegenerationSelf7, SpellId.RegenerationSelf8, 9034),
        new(SpellId.RejuvenationSelf7, SpellId.RejuvenationSelf8, 9035),
        new(SpellId.ManaRenewalSelf7, SpellId.ManaRenewalSelf8, 9036),
        new(SpellId.HealthToManaSelf7, SpellId.HealthToManaSelf8, 9072, Transfer: true),
        new(SpellId.HealthToStaminaSelf7, SpellId.HealthToStaminaSelf8, 9073, Transfer: true),
        new(SpellId.ManaToHealthSelf7, SpellId.ManaToHealthSelf8, 9074, Transfer: true),
        new(SpellId.ManaToStaminaSelf7, SpellId.ManaToStaminaSelf8, 9075, Transfer: true),
        new(SpellId.StaminaToHealthSelf7, SpellId.StaminaToHealthSelf8, 9076, Transfer: true),
        new(SpellId.StaminaToManaSelf7, SpellId.StaminaToManaSelf8, 9077, Transfer: true),
        new(SpellId.BloodDrinkerSelf7, SpellId.BloodDrinkerSelf8, 9037),
        new(SpellId.DefenderSelf7, SpellId.DefenderSelf8, 9038),
        new(SpellId.HeartSeekerSelf7, SpellId.HeartSeekerSelf8, 9039),
        new(SpellId.SwiftKillerSelf7, SpellId.SwiftKillerSelf8, 9040),
        new(SpellId.SpiritDrinkerSelf7, SpellId.SpiritDrinkerSelf8, 9041),
        new(SpellId.HermeticLinkSelf7, SpellId.HermeticLinkSelf8, 9042),
        new(SpellId.Impenetrability7, SpellId.Impenetrability8, 9043, 500),
        new(SpellId.BladeBane7, SpellId.BladeBane8, 9044),
        new(SpellId.PiercingBane7, SpellId.PiercingBane8, 9045),
        new(SpellId.BludgeonBane7, SpellId.BludgeonBane8, 9046),
        new(SpellId.FlameBane7, SpellId.FlameBane8, 9047),
        new(SpellId.FrostBane7, SpellId.FrostBane8, 9048),
        new(SpellId.AcidBane7, SpellId.AcidBane8, 9049),
        new(SpellId.LightningBane7, SpellId.LightningBane8, 9050),
        new(SpellId.FlameBolt7, SpellId.FlameBolt8, 9051),
        new(SpellId.FrostBolt7, SpellId.FrostBolt8, 9052),
        new(SpellId.AcidStream7, SpellId.AcidStream8, 9053),
        new(SpellId.LightningBolt7, SpellId.LightningBolt8, 9054),
        new(SpellId.ForceBolt7, SpellId.ForceBolt8, 9055),
        new(SpellId.WhirlingBlade7, SpellId.WhirlingBlade8, 9056),
        new(SpellId.ShockWave7, SpellId.ShockWave8, 9057),
        new(SpellId.FlameStreak7, SpellId.FlameStreak8, 9058),
        new(SpellId.FrostStreak7, SpellId.FrostStreak8, 9059),
        new(SpellId.AcidStreak7, SpellId.AcidStreak8, 9060),
        new(SpellId.LightningStreak7, SpellId.LightningStreak8, 9061),
        new(SpellId.ForceStreak7, SpellId.ForceStreak8, 9062),
        new(SpellId.WhirlingBladeStreak7, SpellId.WhirlingBladeStreak8, 9063),
        new(SpellId.ShockwaveStreak7, SpellId.ShockwaveStreak8, 9064),
        new(SpellId.FlameArc7, SpellId.FlameArc8, 9065),
        new(SpellId.FrostArc7, SpellId.FrostArc8, 9066),
        new(SpellId.AcidArc7, SpellId.AcidArc8, 9067),
        new(SpellId.LightningArc7, SpellId.LightningArc8, 9068),
        new(SpellId.ForceArc7, SpellId.ForceArc8, 9069),
        new(SpellId.BladeArc7, SpellId.BladeArc8, 9070),
        new(SpellId.ShockArc7, SpellId.ShockArc8, 9071),
        new(SpellId.StrengthOther7, SpellId.StrengthOther8, 9078, 80),
        new(SpellId.EnduranceOther7, SpellId.EnduranceOther8, 9079, 80),
        new(SpellId.CoordinationOther7, SpellId.CoordinationOther8, 9080, 80),
        new(SpellId.QuicknessOther7, SpellId.QuicknessOther8, 9081, 80),
        new(SpellId.FocusOther7, SpellId.FocusOther8, 9082, 80),
        new(SpellId.WillpowerOther7, SpellId.WillpowerOther8, 9083, 80),
        new(SpellId.WarMagicMasteryOther7, SpellId.WarMagicMasteryOther8, 9084, 80),
        new(SpellId.LifeMagicMasteryOther7, SpellId.LifeMagicMasteryOther8, 9085, 80),
        new(SpellId.CreatureEnchantmentMasteryOther7, SpellId.CreatureEnchantmentMasteryOther8, 9086, 80),
        new(SpellId.ItemEnchantmentMasteryOther7, SpellId.ItemEnchantmentMasteryOther8, 9087, 80),
        new(SpellId.VoidMagicMasteryOther7, SpellId.VoidMagicMasteryOther8, 9088, 80),
        new(SpellId.InvulnerabilityOther7, SpellId.InvulnerabilityOther8, 9089, 80),
        new(SpellId.ImpregnabilityOther7, SpellId.ImpregnabilityOther8, 9090, 80),
        new(SpellId.MagicResistanceOther7, SpellId.MagicResistanceOther8, 9091, 80),
        new(SpellId.HeavyWeaponsMasteryOther7, SpellId.HeavyWeaponsMasteryOther8, 9092, 80),
        new(SpellId.LightWeaponsMasteryOther7, SpellId.LightWeaponsMasteryOther8, 9093, 80),
        new(SpellId.FinesseWeaponsMasteryOther7, SpellId.FinesseWeaponsMasteryOther8, 9094, 80),
        new(SpellId.MissileWeaponsMasteryOther7, SpellId.MissileWeaponsMasteryOther8, 9095, 80),
        new(SpellId.TwoHandedMasteryOther7, SpellId.TwoHandedMasteryOther8, 9096, 80),
        new(SpellId.HealingMasteryOther7, SpellId.HealingMasteryOther8, 9097, 80),
        new(SpellId.ManaMasteryOther7, SpellId.ManaMasteryOther8, 9098, 80),
        new(SpellId.ArcaneEnlightenmentOther7, SpellId.ArcaneEnlightenmentOther8, 9099, 80),
        new(SpellId.ArmorOther7, SpellId.ArmorOther8, 9100, 500),
        new(SpellId.FireProtectionOther7, SpellId.FireProtectionOther8, 9101, 85),
        new(SpellId.ColdProtectionOther7, SpellId.ColdProtectionOther8, 9102, 85),
        new(SpellId.AcidProtectionOther7, SpellId.AcidProtectionOther8, 9103, 85),
        new(SpellId.LightningProtectionOther7, SpellId.LightningProtectionOther8, 9104, 85),
        new(SpellId.BladeProtectionOther7, SpellId.BladeProtectionOther8, 9105, 85),
        new(SpellId.PiercingProtectionOther7, SpellId.PiercingProtectionOther8, 9106, 85),
        new(SpellId.BludgeonProtectionOther7, SpellId.BludgeonProtectionOther8, 9107, 85),
        new(SpellId.HealOther7, SpellId.HealOther8, 9108),
        new(SpellId.RevitalizeOther7, SpellId.RevitalizeOther8, 9109),
        new(SpellId.ManaBoostOther7, SpellId.ManaBoostOther8, 9110),
        new(SpellId.RegenerationOther7, SpellId.RegenerationOther8, 9111),
        new(SpellId.RejuvenationOther7, SpellId.RejuvenationOther8, 9112),
        new(SpellId.ManaRenewalOther7, SpellId.ManaRenewalOther8, 9113),
        new(SpellId.HealthToManaOther7, SpellId.HealthToManaOther8, 9114, Transfer: true),
        new(SpellId.HealthToStaminaOther7, SpellId.HealthToStaminaOther8, 9115, Transfer: true),
        new(SpellId.ManaToHealthOther7, SpellId.ManaToHealthOther8, 9116, Transfer: true),
        new(SpellId.ManaToStaminaOther7, SpellId.ManaToStaminaOther8, 9117, Transfer: true),
        new(SpellId.StaminaToHealthOther7, SpellId.StaminaToHealthOther8, 9118, Transfer: true),
        new(SpellId.StaminaToManaOther7, SpellId.StaminaToManaOther8, 9119, Transfer: true),
        new(SpellId.BloodDrinkerOther7, SpellId.BloodDrinkerOther8, 9120),
        new(SpellId.DefenderOther7, SpellId.DefenderOther8, 9121),
        new(SpellId.HeartSeekerOther7, SpellId.HeartSeekerOther8, 9122),
        new(SpellId.SwiftKillerOther7, SpellId.SwiftKillerOther8, 9123),
        new(SpellId.SpiritDrinkerOther7, SpellId.SpiritDrinkerOther8, 9124),
        new(SpellId.HermeticLinkOther7, SpellId.HermeticLinkOther8, 9125),
];

if (args.Length < 1)
{
    Console.WriteLine("Usage: dotnet run -- <folder with client_portal.dat> [--dry-run]");
    return 1;
}

var dryRun = args.Contains("--dry-run");
var datPath = Directory.Exists(args[0]) ? Path.Combine(args[0], "client_portal.dat") : args[0];
if (!File.Exists(datPath))
{
    Console.WriteLine($"Not found: {datPath}");
    return 1;
}

if (!dryRun)
{
    var backup = datPath + ".before-ninthcircle";
    if (!File.Exists(backup))
    {
        File.Copy(datPath, backup);
        Console.WriteLine($"Backed up the original to {backup}");
    }
    else
        Console.WriteLine($"Backup already exists, keeping it: {backup}");
}

using var portal = new PortalDatabase(datPath, dryRun ? DatAccessType.Read : DatAccessType.ReadWrite);
var table = portal.SpellTable ?? throw new Exception("Could not read the spell table (0x0E00000E)");

//Every spell gets its own DisplayOrder. Copying the VIII value gives two spells the same slot,
//and the client can drop one of them from the spellbook. Put each IX spell in the first free slot after its VIII spell.
var ninthIds = spells.Select(x => x.Id).ToHashSet();
var usedOrders = table.Spells.Where(x => !ninthIds.Contains(x.Key)).Select(x => x.Value.DisplayOrder).ToHashSet();

int added = 0, updated = 0, skipped = 0;
foreach (var s in spells)
{
    if (!table.Spells.TryGetValue((uint)s.Template, out var eight))
    {
        Console.WriteLine($"  skip {s.Id}: {s.Template} ({(uint)s.Template}) is not in this dat");
        skipped++;
        continue;
    }
    SpellBase? seven = table.Spells.GetValueOrDefault((uint)s.Previous);

    var nine = Copy(eight);
    nine.MetaSpellId = s.Id;
    nine.Name = FamilyName(eight.Name.Value) + NameSuffix;
    nine.Description = NextDescription(eight.Description.Value, seven?.Description.Value, s.Id, s.Shows, EffectScale, s.Transfer);
    nine.BaseMana = NextU(eight.BaseMana, seven?.BaseMana);
    //The client works out a spell's level from Power and has no level 9 filter, so a IX Power (500+)
    //hides the spell from every spellbook filter. Keep the VIII Power on the client so the spells list
    //under VIII. The server mod still uses the real IX Power for casting.
    nine.Power = eight.Power;
    if (eight.Duration > 0)
        nine.Duration = Math.Max(MinDuration, Next(eight.Duration, seven?.Duration));
    nine.DisplayOrder = eight.DisplayOrder + 1;
    while (usedOrders.Contains(nine.DisplayOrder))
        nine.DisplayOrder++;
    usedOrders.Add(nine.DisplayOrder);
    //Icon, School, Category, Components etc. stay exactly as the VIII spell

    if (table.Spells.ContainsKey(s.Id)) updated++; else added++;
    table.Spells[s.Id] = nine;

    Console.WriteLine($"  {s.Id} {nine.Name,-40} icon 0x{nine.Icon:X8} (from {eight.Name}), mana {nine.BaseMana}, power {nine.Power}, order {nine.DisplayOrder}");
    Console.WriteLine($"        {nine.Description}");
}

Console.WriteLine($"{added} added, {updated} updated, {skipped} skipped");

if (dryRun)
{
    Console.WriteLine("Dry run, nothing written.");
    return 0;
}

var result = portal.TryWriteFile(table);
if (!result.Success)
{
    Console.WriteLine($"Write failed: {result.Error}. The backup is untouched.");
    return 1;
}
Console.WriteLine($"Wrote {datPath}");
return 0;

static SpellBase Copy(SpellBase b) => new()
{
    Name = b.Name.Value,
    Description = b.Description.Value,
    Components = b.Components.ToList(),
    School = b.School,
    Icon = b.Icon,
    Category = b.Category,
    Bitfield = b.Bitfield,
    BaseMana = b.BaseMana,
    BaseRangeConstant = b.BaseRangeConstant,
    BaseRangeMod = b.BaseRangeMod,
    Power = b.Power,
    SpellEconomyMod = b.SpellEconomyMod,
    FormulaVersion = b.FormulaVersion,
    ComponentLoss = b.ComponentLoss,
    MetaSpellType = b.MetaSpellType,
    MetaSpellId = b.MetaSpellId,
    Duration = b.Duration,
    DegradeModifier = b.DegradeModifier,
    DegradeLimit = b.DegradeLimit,
    PortalLifetime = b.PortalLifetime,
    CasterEffect = b.CasterEffect,
    TargetEffect = b.TargetEffect,
    FizzleEffect = b.FizzleEffect,
    RecoveryInterval = b.RecoveryInterval,
    RecoveryAmount = b.RecoveryAmount,
    DisplayOrder = b.DisplayOrder,
    NonComponentTargetType = b.NonComponentTargetType,
    ManaMod = b.ManaMod,
};

//Same as NinthCircle.FamilyName on the server, so client and server names match
static string FamilyName(string name)
{
    const string incant = "Incantation of ";
    if (name.StartsWith(incant))
        return name[incant.Length..];
    if (name.StartsWith("Aura of " + incant))
        return "Aura of " + name[("Aura of " + incant).Length..];
    return Regex.Replace(name, @"\s+(VIII|Incantation)$", "");
}

//"...by 45 points" (VII) and "...by 50 points" (VIII) -> "...by 55 points" (IX).
//Only used when the VII and VIII texts are worded the same apart from their numbers.
static string NextDescription(string eight, string? seven, uint id, double? shows, double scale, bool transfer = false)
{
    var number = new Regex(@"\d+(?:\.\d+)?");
    if (seven is null)
        return eight;

    var n8 = number.Matches(eight);
    var n7 = number.Matches(seven);
    if (n8.Count != n7.Count || number.Replace(eight, "#") != number.Replace(seven, "#"))
    {
        Console.WriteLine($"  note {id}: VII and VIII descriptions are worded differently, keeping the VIII text");
        return eight;
    }

    //An overridden value replaces the one number that changes from VII to VIII
    var changing = Enumerable.Range(0, n8.Count).Count(k => n8[k].Value != n7[k].Value);
    if (shows is not null && changing != 1)
        Console.WriteLine($"  note {id}: can't tell which number to set to {shows}, using the VII -> VIII step");

    int i = 0;
    return number.Replace(eight, m =>
    {
        var a = double.Parse(n7[i].Value, CultureInfo.InvariantCulture);
        var b = double.Parse(m.Value, CultureInfo.InvariantCulture);
        i++;
        var next = b + (b - a);
        if (a == b || next <= 0)
            return m.Value;
        if (shows is not null && changing == 1)
            return shows.Value.ToString(CultureInfo.InvariantCulture);
        //Same as the mod's EffectScale: the VIII number times the scale (a "65%" bonus scales as a bonus)
        if (scale > 0)
            next = transfer && b <= 100 ? 100 - (100 - b) / scale : b * scale;
        var decimals = m.Value.Contains('.') ? m.Value.Length - m.Value.IndexOf('.') - 1 : 0;
        return Math.Round(next, decimals).ToString("F" + decimals, CultureInfo.InvariantCulture);
    });
}

static double Next(double eight, double? seven) => seven is null ? eight : eight + (eight - seven.Value);
static uint NextU(uint eight, uint? seven) => (uint)Math.Max(0, Math.Round(Next(eight, seven)));

//Shows: the value the server mod uses in place of the VII -> VIII step (its StatModVal override), as shown in the description
//Transfer: vital transfer spell. The mod divides its loss by EffectScale and multiplies its cap, so "gives 75%" and "maximum of 350" move that way
record Ninth(SpellId Previous, SpellId Template, uint Id, double? Shows = null, bool Transfer = false);
