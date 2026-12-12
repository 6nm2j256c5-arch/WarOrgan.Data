namespace WarOrgan.Model.UserData;

public class ModelWargearRef
{
    public int ModelCount { get; set; }
    public string ModelName { get; set; } = "Unknown"; // Not an ID: a unit can have multiple instances of the same model with different wargear.
    public List<string> Wargear { get; set; } = new();

    /// <summary>
    /// Zero-based index of the selected starting ModelWargear set in the matching
    /// ModelComposition.Wargear list. Null is retained for older saved rosters.
    /// </summary>
    public int? WargearSetIndex { get; set; }

    /// <summary>
    /// Slot-aware selections. This supplements the legacy flattened Wargear list
    /// so identical item IDs selected from different option groups remain distinct.
    /// </summary>
    public List<ModelWargearOptionRef> OptionSelections { get; set; } = new();

    public override string ToString() => $"{ModelName}({ModelCount}): [{string.Join(", ", Wargear)}]";
}
