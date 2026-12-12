namespace WarOrgan.Model.Faction;

/// <summary>
/// Maximum number of unit selections allowed in an army list.
/// Roster-level limits are defaults; a selected detachment can override
/// the limit for the same UnitId.
/// </summary>
public class ArmyListLimit
{
    /// <summary>Exact unit identifier from the faction roster.</summary>
    public string UnitId { get; set; } = string.Empty;

    public int MaxUnits { get; set; }

    /// <summary>Optional human-readable explanation shown by the app.</summary>
    public string? Description { get; set; }
}
