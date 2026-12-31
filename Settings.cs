namespace CustomSpells;


public class Settings
{
    //The sample spreadsheet isn't shipped with the mod, so this is off unless you add Spells.xlsx
    public bool AutoloadSpreadsheet { get; set; } = false;
    public string Spreadsheet { get; set; } = Path.Combine(Mod.Instance.ModPath, "Spells.xlsx");

    /// <summary>
    /// Custom Spells use a template, make modifications, then add the custom spell as the Id
    /// The sample's demo edits (Lesser Strength I, bludgeoning Acid Volley) were removed; see Readme.md for the format.
    /// </summary>
    public List<SpellCustomization> CustomSpells { get; set; } = new();

    public Dictionary<EquipmentSet, List<SetTier>> Sets { get; set; } = new();

    /// <summary>
    /// Level 9 spells extrapolated from each family's VII and VIII spells
    /// </summary>
    public NinthCircleSettings NinthCircle { get; set; } = new();

    /// <summary>
    /// Trainer who sells the Fellowship spells of levels 4 to 9
    /// </summary>
    public FellowshipTrainerSettings FellowshipTrainer { get; set; } = new();

    /// <summary>
    /// What Fellowship buffs add on top of normal buffs
    /// </summary>
    public FellowshipBonusSettings FellowshipBonus { get; set; } = new();
}

public record struct SetTier(uint NumEquipped, List<SpellId> Spells);
