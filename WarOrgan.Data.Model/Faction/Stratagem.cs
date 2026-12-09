using WarOrgan.Model.Abstraction;

namespace WarOrgan.Model.Faction;

public class Stratagem : ISearchableModel
{
    public string Name { get; set; } = "Unknown";
    public string Category { get; set; } = "Unknown";

    /// <summary>Optional UI accent color (HTML hex, e.g. #2E86AB) used to distinguish stratagems by detachment.</summary>
    public string? DisplayColor { get; set; }

    /// <summary>Detachment that owns this stratagem; null for core stratagems.</summary>
    public string? DetachmentName { get; set; }
    public int CPCost { get; set; }

    public string Phase { get; set; } = "Unknown";
    public string When { get; set; } = "Unknown";
    public string? Target { get; set; }
    public string Effect { get; set; } = "Unknown";
    public string? Restrictions { get; set; }
    public List<StratagemOption>? Options { get; set; }
}
