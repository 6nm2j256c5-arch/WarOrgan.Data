namespace WarOrgan.Model.UserData;

/// <summary>
/// Identifies one applied selection from a specific ModelWargear option group.
/// Indices are zero-based and scoped to the owning UnitRef and ModelWargearRef.
/// A separate instance is stored for every application when an option has Max &gt; 1.
/// </summary>
public class ModelWargearOptionRef
{
    /// <summary>Zero-based index in the owning ModelWargear.Options list.</summary>
    public int OptionIndex { get; set; }

    /// <summary>Zero-based index in that option group's Options alternatives.</summary>
    public int ChoiceIndex { get; set; }

    /// <summary>Items granted by this application, preserving repeated IDs.</summary>
    public List<string> Items { get; set; } = new();
}
