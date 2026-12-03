using ISourceKO.Models;

namespace ISourceKO.Services.Interfaces;

public interface IContentModerationService
{
    bool IsAiModerationConfigured { get; }

    Task<ModerationResult> ModerateSubmissionAsync(StudentSubmission submission, CancellationToken ct = default);
    Task<ModerationResult> ModerateCommentAsync(string author, string text, CancellationToken ct = default);
    Task<ModerationResult> ModerateImageAsync(byte[] imageBytes, string contentType, string fileName, CancellationToken ct = default);
}
