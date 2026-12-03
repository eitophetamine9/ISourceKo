using ISourceKO.Models;
using ISourceKO.Models.Enums;
using ISourceKO.Services.Security;
using Xunit;

namespace ISourceKO.Tests;

public class ContentModerationGuardTests
{
    [Fact]
    public void ValidateTextContent_AllowsLegitimateAcademicContent()
    {
        var result = ContentModerationGuard.ValidateTextContent(
            "Quantitative analysis of cellular respiration and chromosome segregation under heat stress.",
            "description");

        Assert.True(result.IsAllowed);
        Assert.Equal(ModerationDecision.Allow, result.Decision);
    }

    [Theory]
    [InlineData("Complete f*u*c*k*i*n*g garbage notes")]
    [InlineData("sh1tty homework dump")]
    [InlineData("check out this nsfw nudes link")]
    public void ValidateTextContent_BlocksProfanityObfuscationAndNsfw(string unsafeText)
    {
        var result = ContentModerationGuard.ValidateTextContent(unsafeText, "title");

        Assert.False(result.IsAllowed);
        Assert.Equal(ModerationDecision.Block, result.Decision);
        Assert.False(string.IsNullOrWhiteSpace(result.Reason));
    }

    [Theory]
    [InlineData("javascript:alert(1)")]
    [InlineData("https://bit.ly/3xyz")]
    [InlineData("https://pornhub.com/video")]
    public void ValidateExternalUrl_BlocksUnsafeSchemesShortenersAndNsfwDomains(string badUrl)
    {
        var result = ContentModerationGuard.ValidateExternalUrl(badUrl);

        Assert.False(result.IsAllowed);
        Assert.Equal(ModerationDecision.Block, result.Decision);
    }

    [Fact]
    public void ValidateExternalUrl_AllowsTrustedAcademicLinks()
    {
        var result = ContentModerationGuard.ValidateExternalUrl("https://arxiv.org/abs/2301.00001");
        Assert.True(result.IsAllowed);
    }

    [Fact]
    public void ValidateComment_BlocksRepetitiveSpam()
    {
        var spam = "spam spam spam spam spam spam spam spam spam";
        var result = ContentModerationGuard.ValidateComment("Student", spam);

        Assert.False(result.IsAllowed);
        Assert.Contains("spam", result.FlaggedCategories!);
    }

    [Fact]
    public void ValidateSubmission_ChecksAllFieldsAndUrlTogether()
    {
        var clean = new StudentSubmission
        {
            Title = "Linear Algebra Eigenvalue Cheat Sheet",
            Description = "Step-by-step worked notes covering characteristic polynomials and diagonalization.",
            StudentName = "Maria Santos",
            Field = AcademicField.Mathematics,
            Type = SubmissionType.Link,
            SourceUrl = "https://ocw.mit.edu/courses/18-06-linear-algebra/"
        };

        Assert.True(ContentModerationGuard.ValidateSubmission(clean).IsAllowed);

        clean.SourceUrl = "http://tinyurl.com/fake";
        Assert.False(ContentModerationGuard.ValidateSubmission(clean).IsAllowed);
    }
}
