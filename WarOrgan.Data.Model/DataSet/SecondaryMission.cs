namespace WarOrgan.Model.DataSet;

/// <summary>
/// A mission card or mission entry belonging to the active mission deck.
/// Full rules text is supplied by the dataset; the app is responsible for
/// presenting the description in an expandable section in the roster viewer.
/// </summary>
public class SecondaryMission
{
    public string Name { get; set; } = "Unknown";

    /// <summary>Mission classification, for example Fixed or Tactical.</summary>
    public string? Type { get; set; }

    /// <summary>Complete mission-card description and scoring instructions.</summary>
    public string Description { get; set; } = string.Empty;

    /// <summary>Optional source identifier matching dataset source metadata.</summary>
    public string? SourceId { get; set; }

    public string? SourceVersion { get; set; }
    public string? EffectiveDate { get; set; }
}
