using ISourceKO.Models;

namespace ISourceKO.Services.Interfaces;

public record ChatTurnContext(string Question, string Answer);

public record ResearchAssistantResponse(
    bool Success,
    string Answer,
    List<int> CitedSourceIndices,
    string? ErrorMessage = null);

public interface IResearchAssistantService
{
    bool IsConfigured { get; }
    string ProviderName { get; }
    string ModelName { get; }

    Task<ResearchAssistantResponse> AskSourcesAsync(
        string question,
        IReadOnlyList<SourceItem> retrievedSources,
        IReadOnlyList<ChatTurnContext>? history = null,
        CancellationToken ct = default);
}
