namespace WarOrgan.Model.DataSet;

/// <summary>
/// A mission card or mission entry belonging to the active mission deck.
/// Full rules text is supplied by the dataset; the app is responsible for
/// presenting the description in an expandable section in the roster viewer.
/// </summary>
public class SecondaryMission
{
    public string Name { get; set; } = "Unknown";

    /// <summary>Whether this card is eligible to be selected as a Fixed mission.</summary>
    public bool FixedEligible { get; set; }

    /// <summary>Whether this card can be drawn/used as a Tactical mission.</summary>
    public bool TacticalEligible { get; set; } = true;

    /// <summary>Complete mission-card description and scoring instructions.</summary>
    public string Description { get; set; } = string.Empty;

    /// <summary>Optional source identifier matching dataset source metadata.</summary>
    public string SourceId { get; set; } = string.Empty;

    public string SourceUrl { get; set; } = string.Empty;
    public string SourceVersion { get; set; } = string.Empty;
    public string EffectiveDate { get; set; } = string.Empty;
}
