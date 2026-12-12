using WarOrgan.Model.Faction;
using WarOrgan.Model.Unit;

namespace WarOrgan.Model.Faction;

public class FactionRoster
{
    public string Name { get; set; } = "Unknown";
    public List<WarOrgan.Model.Unit.Unit> Units { get; set; } = new List<WarOrgan.Model.Unit.Unit>();
    public List<Detachment> Detachments { get; set; } = new List<Detachment>();
    public List<UnitInfoSection> ArmyRules { get; set; } = new List<UnitInfoSection>();

    /// <summary>
    /// Default maximum number of selections for named units in this faction roster.
    /// A selected detachment can override a matching UnitId with its own limit.
    /// </summary>
    public List<ArmyListLimit> ArmyListLimits { get; set; } = new();
}
