namespace WarOrgan.Model.DataSet;

/// <summary>
/// An official erratum or FAQ clarification that modifies or explains how a
/// secondary mission card is played. Notes are informational rules text only;
/// they do not represent mission completion or game-state tracking.
/// </summary>
public class SecondaryMissionRuleNote
{
    /// <summary>Short heading identifying the clarification.</summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>Complete clarification text in readable form.</summary>
    public string Text { get; set; } = string.Empty;

    /// <summary>Stable source identifier matching dataset source metadata.</summary>
    public string SourceId { get; set; } = string.Empty;

    /// <summary>Verified HTTPS URL for the official errata or FAQ source.</summary>
    public string SourceUrl { get; set; } = string.Empty;

    /// <summary>Version of the official source document.</summary>
    public string SourceVersion { get; set; } = string.Empty;

    /// <summary>Effective or publication date of the clarification.</summary>
    public string EffectiveDate { get; set; } = string.Empty;

    /// <summary>Whether this clarification applies specifically to tournament/event play.</summary>
    public bool EventPlayOnly { get; set; }
}
