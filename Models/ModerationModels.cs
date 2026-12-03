namespace ISourceKO.Models;

public enum ModerationDecision
{
    Allow = 0,
    Block = 1,
    Review = 2
}

public record ModerationResult(
    bool IsAllowed,
    ModerationDecision Decision,
    string? Reason = null,
    IReadOnlyList<string>? FlaggedCategories = null,
    bool UsedAiLayer = false)
{
    public static ModerationResult Allowed(bool usedAiLayer = false)
        => new(true, ModerationDecision.Allow, null, Array.Empty<string>(), usedAiLayer);

    public static ModerationResult Blocked(string reason, IReadOnlyList<string>? categories = null, bool usedAiLayer = false)
        => new(false, ModerationDecision.Block, reason, categories ?? Array.Empty<string>(), usedAiLayer);
}
