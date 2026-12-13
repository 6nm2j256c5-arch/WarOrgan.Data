using WarOrgan.Model.Faction;

namespace WarOrgan.Model.DataSet;

public class DataSetDefinition
{
    public const string FileName = "DataSetDefinition.json";

    /// <summary>
    /// The features supported by this dataset, sections of the UI will be hidden for unsupported features.
    /// </summary>
    public DataSetFeatures Features { get; set; }

    /// <summary>The list of all available factions.</summary>
    public List<FactionInfo> Factions { get; set; } = new();

    /// <summary>
    /// The core ability regexes that will be applied to Unit.CoreAbilities
    /// when the core abilities section is selected and information about these abilities is displayed.
    /// </summary>
    public List<RegAbility> CoreAbilities { get; set; } = new();

    /// <summary>
    /// The weapon ability regexes that will be applied to Weapon.Keywords
    /// when a weapon is selected and information about its keywords is displayed.
    /// </summary>
    public List<RegAbility> WeaponAbilities { get; set; } = new();

    /// <summary>The list of core stratagems available to all factions.</summary>
    public List<Stratagem> CoreStratagems { get; set; } = new();

    /// <summary>
    /// Secondary missions for the active mission deck. These are dataset-level content,
    /// not faction-specific roster entries. The app can render each description in an
    /// expandable section in the roster viewer.
    /// </summary>
    public List<SecondaryMission> SecondaryMissions { get; set; } = new();

    /// <summary>The set of valid list sizes.</summary>
    public List<BattleSizeDefinition> BattleSizeDefinitions { get; set; } = new();

    /// <summary>
    /// Category keys and their display order. A unit's optional CategoryOverride references
    /// one of these keys and routes that unit to exactly one display category without
    /// changing its game keywords.
    /// </summary>
    public List<CategoryKeyword> CategoryKeywords { get; set; } = new();
}
