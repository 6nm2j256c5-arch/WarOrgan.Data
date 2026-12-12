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

    /// <summary>Whether the card is included in the Attacker's secondary mission deck.</summary>
    public bool AttackerEligible { get; set; } = true;

    /// <summary>Whether the card is included in the Defender's secondary mission deck.</summary>
    public bool DefenderEligible { get; set; } = true;

    /// <summary>Verified HTTPS URL for the card artwork, if a stable image asset is available.</summary>
    public string? CardImageUrl { get; set; }

    /// <summary>Complete mission-card description and scoring instructions.</summary>
    public string Description { get; set; } = string.Empty;

    /// <summary>Optional When Drawn instruction, separated for app presentation/search.</summary>
    public string? WhenDrawn { get; set; }

    /// <summary>Objective Action procedure(s), where the card defines an action.</summary>
    public List<string> ObjectiveActions { get; set; } = new();

    /// <summary>Scoring timing, conditions, VP values and caps in readable form.</summary>
    public string? Scoring { get; set; }

    /// <summary>Official errata and FAQ clarifications that apply to this mission card.</summary>
    public List<SecondaryMissionRuleNote> RuleNotes { get; set; } = new();

    /// <summary>Optional source identifier matching dataset source metadata.</summary>
    public string SourceId { get; set; } = string.Empty;

    public string SourceUrl { get; set; } = string.Empty;
    public string SourceVersion { get; set; } = string.Empty;
    public string EffectiveDate { get; set; } = string.Empty;
}
