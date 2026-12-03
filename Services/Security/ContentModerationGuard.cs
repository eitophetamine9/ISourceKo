using System.Text;
using System.Text.RegularExpressions;
using ISourceKO.Models;

namespace ISourceKO.Services.Security;

/// <summary>
/// Deterministic multi-rule moderation guard for peer-submitted study notes, external links, and comments.
/// </summary>
public static partial class ContentModerationGuard
{
    private static readonly Regex RepeatedCharRegex = new(@"(.)\1{2,}", RegexOptions.Compiled, TimeSpan.FromSeconds(1));

    private static readonly Regex ProfanityOrHarassmentRegex = new(
        @"\b(f+u+c+k+(?:ing|ed|er|s)?|s+h+i+t+(?:ty|ting|s)?|b+i+t+c+h+(?:es|ing)?|a+s+s+h+o+l+e+s?|b+a+s+t+a+r+d+s?|c+u+n+t+s?|d+i+c+k+h+e+a+d+s?|m+o+t+h+e+r+f+u+c+k+\w*|w+h+o+r+e+s?|s+l+u+t+s?|r+e+t+a+r+d+\w*|k+i+l+l+\s+y+o+u+r+s+e+l+f|k+y+s+|g+o+\s+d+i+e+)\b",
        RegexOptions.IgnoreCase | RegexOptions.Compiled,
        TimeSpan.FromSeconds(1));

    private static readonly Regex ExplicitOrNsfwRegex = new(
        @"\b(p+o+r+n+(?:o|ography|hub)?|n+s+f+w+|h+e+n+t+a+i+|x+v+i+d+e+o+s+|o+n+l+y+f+a+n+s+|x+x+x+|s+e+x+t+i+n+g+|n+u+d+e+s+|e+r+o+t+i+c+a+|f+u+c+k+b+u+d+d+y+)\b",
        RegexOptions.IgnoreCase | RegexOptions.Compiled,
        TimeSpan.FromSeconds(1));

    public static ModerationResult ValidateTextContent(string? text, string fieldLabel = "content")
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            return ModerationResult.Allowed();
        }

        var normalized = NormalizeForScan(text);
        try
        {
            if (ProfanityOrHarassmentRegex.IsMatch(normalized))
            {
                return ModerationResult.Blocked(
                    $"Your {fieldLabel} appears to contain profanity or harassing language. Please keep peer contributions respectful and academic.",
                    new[] { "profanity_or_harassment" });
            }

            if (ExplicitOrNsfwRegex.IsMatch(normalized))
            {
                return ModerationResult.Blocked(
                    $"Your {fieldLabel} appears to contain sexually explicit or NSFW references that are not permitted in the study archive.",
                    new[] { "explicit_content" });
            }
        }
        catch (RegexMatchTimeoutException)
        {
            return ModerationResult.Blocked($"Validation timed out while inspecting {fieldLabel}. Please shorten the text and try again.");
        }

        return ModerationResult.Allowed();
    }

    private static readonly string[] BlockedUrlKeywords =
    {
        "pornhub", "xvideos", "xnxx", "onlyfans", "chaturbate", "redtube", "youporn", "hentai", "rule34",
        "bit.ly", "tinyurl.com", "grabify", "iplogger"
    };

    public static ModerationResult ValidateExternalUrl(string? url)
    {
        if (string.IsNullOrWhiteSpace(url))
        {
            return ModerationResult.Allowed();
        }

        var trimmed = url.Trim();
        if (!Uri.TryCreate(trimmed, UriKind.Absolute, out var uri) ||
            (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps))
        {
            return ModerationResult.Blocked(
                "External links must use a valid http:// or https:// web address.",
                new[] { "unsafe_url_scheme" });
        }

        var hostAndPath = $"{uri.Host}{uri.AbsolutePath}".ToLowerInvariant();
        if (BlockedUrlKeywords.Any(k => hostAndPath.Contains(k, StringComparison.OrdinalIgnoreCase)))
        {
            return ModerationResult.Blocked(
                "That external domain or link shortener is not permitted in the Peer Study Archive. Please share a direct academic or educational link.",
                new[] { "disallowed_url" });
        }

        return ModerationResult.Allowed();
    }

    private static readonly Regex ExcessiveCharacterRunRegex = new(@"(.)\1{9,}", RegexOptions.Compiled, TimeSpan.FromSeconds(1));

    public static bool IsSpamOrRepetition(string? text)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            return false;
        }

        var trimmed = text.Trim();
        if (ExcessiveCharacterRunRegex.IsMatch(trimmed))
        {
            return true;
        }

        var words = trimmed.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
        if (words.Length >= 8)
        {
            var uniqueCount = words.Distinct(StringComparer.OrdinalIgnoreCase).Count();
            if (uniqueCount <= 2)
            {
                return true;
            }
        }

        return false;
    }

    public static ModerationResult ValidateComment(string? author, string? text)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            return ModerationResult.Blocked("Please enter a comment before posting.", new[] { "empty_comment" });
        }

        if (IsSpamOrRepetition(text))
        {
            return ModerationResult.Blocked("Your comment looks like repetitive spam. Please share a constructive study note or question.", new[] { "spam" });
        }

        var authorCheck = ValidateTextContent(author, "name");
        if (!authorCheck.IsAllowed) return authorCheck;

        var textCheck = ValidateTextContent(text, "comment");
        if (!textCheck.IsAllowed) return textCheck;

        return ModerationResult.Allowed();
    }

    public static ModerationResult ValidateSubmission(StudentSubmission submission)
    {
        var fields = new (string? Value, string Label)[]
        {
            (submission.Title, "title"),
            (submission.Description, "description"),
            (submission.NoteContent, "study note content"),
            (submission.StudentName, "contributor name"),
            (submission.SchoolOrProgram, "school or program")
        };

        foreach (var (value, label) in fields)
        {
            if (IsSpamOrRepetition(value))
            {
                return ModerationResult.Blocked($"Your {label} looks like repetitive spam. Please provide clear study material.", new[] { "spam" });
            }

            var check = ValidateTextContent(value, label);
            if (!check.IsAllowed) return check;
        }

        if (submission.Tags is { Count: > 0 })
        {
            var tagCheck = ValidateTextContent(string.Join(", ", submission.Tags), "tags");
            if (!tagCheck.IsAllowed) return tagCheck;
        }

        var urlCheck = ValidateExternalUrl(submission.SourceUrl);
        if (!urlCheck.IsAllowed) return urlCheck;

        return ModerationResult.Allowed();
    }

    /// <summary>
    /// Strips control/zero-width characters and normalizes common leetspeak obfuscations
    /// for reliable moderation matching.
    /// </summary>
    public static string NormalizeForScan(string? input)
    {
        if (string.IsNullOrWhiteSpace(input))
        {
            return string.Empty;
        }

        var sb = new StringBuilder(input.Length);
        foreach (var rawCh in input)
        {
            if (char.IsControl(rawCh) && rawCh != '\n' && rawCh != '\r' && rawCh != '\t') continue;
            if (rawCh >= '\u200B' && rawCh <= '\u200F') continue;
            if (rawCh >= '\u202A' && rawCh <= '\u202E') continue;
            if (rawCh == '\uFEFF') continue;
            if (rawCh == '*' || rawCh == '_') continue;

            var ch = char.ToLowerInvariant(rawCh) switch
            {
                '0' => 'o',
                '1' or '!' or '|' => 'i',
                '3' => 'e',
                '4' or '@' => 'a',
                '5' or '$' => 's',
                '7' => 't',
                '-' or '.' => ' ',
                _ => char.ToLowerInvariant(rawCh)
            };
            sb.Append(ch);
        }

        var collapsed = RepeatedCharRegex.Replace(sb.ToString(), "$1$1");
        var spaced = Regex.Replace(collapsed, @"\s+", " ", RegexOptions.None, TimeSpan.FromSeconds(1)).Trim();
        // Join single-character spaced/dotted evasion like "f u c k" or "s.h.i.t" into whole words
        return Regex.Replace(
            spaced,
            @"\b(?:[a-z]\s+){2,}[a-z]\b",
            m => m.Value.Replace(" ", string.Empty),
            RegexOptions.None,
            TimeSpan.FromSeconds(1));
    }
}
