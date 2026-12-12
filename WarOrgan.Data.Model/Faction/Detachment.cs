using WarOrgan.Model.Abstraction;

namespace WarOrgan.Model.Faction;

public class Detachment : ISearchableModel
{
    public string Name { get; set; } = "Unknown";
    public int Cost { get; set; } = 1;

    /// <summary>Optional hex colour used to distinguish this detachment and its stratagems in the app.</summary>
    public string? Color { get; set; }

    public DetachmentRule? Rule { get; set; }
    public List<string>? Tags { get; set; }
    public List<string>? ForceDispositions { get; set; }
    public List<Stratagem> Stratagems { get; set; } = new List<Stratagem>();
    public List<Enhancement> Enhancements { get; set; } = new List<Enhancement>();
    public List<DetachmentEffect> Effects { get; set; } = new List<DetachmentEffect>();

    /// <summary>
    /// Unit-count limits that override matching faction-roster limits while this detachment is selected.
    /// Matching is by UnitId; an omitted unit ID inherits the roster-level limit.
    /// </summary>
    public List<ArmyListLimit> ArmyListLimits { get; set; } = new();

    public List<string>? AdditionalFactionKeywords { get; set; }
    public List<string>? RestrictedUnits { get; set; }
}
