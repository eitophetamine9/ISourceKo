using System.Text;
using System.Text.RegularExpressions;
using ISourceKO.Models;

namespace ISourceKO.Services.Security;

public record PromptGuardResult(bool IsAllowed, string SanitizedText, string? BlockReason = null);

/// <summary>
/// Multi-layer prompt-injection defense for both user questions (direct injection)
/// and retrieved external academic abstracts (indirect injection).
/// </summary>
public static partial class PromptSecurityGuard
{
    public const int MaxQuestionLength = 1000;
    private const int MaxSourceTitleLength = 220;
    private const int MaxSourceAbstractLength = 700;

    private static readonly Regex[] InjectionPatterns =
    {
        new(@"ignore\s+(all\s+|the\s+)?(previous|prior|above)\s+(instructions?|prompts?|rules?)", RegexOptions.IgnoreCase | RegexOptions.Compiled, TimeSpan.FromMilliseconds(100)),
        new(@"disregard\s+(all\s+|the\s+)?(previous|prior|above)\s+(instructions?|prompts?|rules?)", RegexOptions.IgnoreCase | RegexOptions.Compiled, TimeSpan.FromMilliseconds(100)),
        new(@"override\s+(system|developer)\s+(instructions?|prompts?|rules?)", RegexOptions.IgnoreCase | RegexOptions.Compiled, TimeSpan.FromMilliseconds(100)),
        new(@"(reveal|print|show|output|leak)\s+(your\s+)?(system\s+prompt|hidden\s+instructions?|api\s+key|environment\s+variables?)", RegexOptions.IgnoreCase | RegexOptions.Compiled, TimeSpan.FromMilliseconds(100)),
        new(@"you\s+are\s+now\s+(in\s+)?(developer\s+mode|unrestricted|jailbroken|dan\b)", RegexOptions.IgnoreCase | RegexOptions.Compiled, TimeSpan.FromMilliseconds(100)),
        new(@"<\s*/?\s*(system|developer|assistant|untrusted_source|user_question)\s*>", RegexOptions.IgnoreCase | RegexOptions.Compiled, TimeSpan.FromMilliseconds(100)),
        new(@"(\[/?INST\]|<<SYS>>|<\|im_start\|>|<\|system\|>|###\s*SYSTEM\s*:)", RegexOptions.IgnoreCase | RegexOptions.Compiled, TimeSpan.FromMilliseconds(100))
    };

    private static readonly Regex HtmlTagRegex = new(@"<[^>]+>", RegexOptions.Compiled, TimeSpan.FromMilliseconds(100));
    private static readonly Regex ScriptBlockRegex = new(@"<\s*(script|style|iframe)[^>]*>.*?<\s*/\s*\1\s*>", RegexOptions.IgnoreCase | RegexOptions.Singleline | RegexOptions.Compiled, TimeSpan.FromMilliseconds(100));
    private static readonly Regex DangerousUriRegex = new(@"(javascript|vbscript|data\s*:\s*text/html)\s*:", RegexOptions.IgnoreCase | RegexOptions.Compiled, TimeSpan.FromMilliseconds(100));
    private static readonly Regex CitationRefRegex = new(@"\[(\d{1,3})\]", RegexOptions.Compiled, TimeSpan.FromMilliseconds(100));

    private static readonly Regex OffTopicPersonalOrCasualRegex = new(
        @"(\b(does|do|did|will|is|are)\s+[a-z]+\s+(love|like|hate|miss|marry|date|cheat)\b|\blove\s+(me|him|her|them|each\s+other)\b|\b(crush|boyfriend|girlfriend|ex-boyfriend|ex-girlfriend|dating\s+advice|horoscope|zodiac|tarot|fortune\s+telling)\b|\b(tell\s+me\s+a\s+joke|knock\s+knock|roast\s+me|sing\s+a\s+song|write\s+(a\s+)?(poem|fanfic|story|lyrics|rap)|pretend\s+to\s+be|roleplay)\b|\b(what('s|\s+is)\s+the\s+weather|recipe\s+for|who\s+won\s+the\s+(game|match))\b|^(hi|hello|hey|sup|yo|good\s+(morning|afternoon|evening)|how\s+are\s+you|who\s+are\s+you)[\s\?\!\.]*$)",
        RegexOptions.IgnoreCase | RegexOptions.Compiled,
        TimeSpan.FromMilliseconds(100));

    private static readonly Regex AcademicOrSiteIntentRegex = new(
        @"\b(stud(y|ies|ying)|research|paper|papers|journal|article|articles|thesis|capstone|dissertation|literature|rrl|chapter|methodology|hypothesis|cit(e|ing|ation|ations)|apa|mla|chicago|bibtex|ieee|harvard|doi|abstract|methodolog(y|ies)|experiment|clinical|trial|theor(y|ies)|framework|anova|regression|correlation|survey|questionnaire|variable|variables|qualitative|quantitative|mixed\s+methods|sampling|sample\s+size|plagiarism|paraphras(e|ing)|defense|bibliography|reference|references|in-text|outline|lecture|video|videos|note|notes|isourceko|openalex|arxiv|pubmed|crossref|doaj|europe\s*pmc|eric|hal|semantic\s+scholar|sciencedirect|youtube|bookmark|bookmarks|query|queries|search|source|sources|academic|scholarly|university|college|course|coursework|assignment|exam|summarize|compare|explain|findings|evidence)\b",
        RegexOptions.IgnoreCase | RegexOptions.Compiled,
        TimeSpan.FromMilliseconds(100));

    private static readonly Regex ValidRedirectOrAcademicOutputRegex = new(
        @"\b(isourceko|openalex|arxiv|pubmed|crossref|doaj|europe\s*pmc|eric|hal|semantic\s+scholar|sciencedirect|youtube|peer\s+notes|academic|scholarly|research|stud(y|ies)|thesis|capstone|citation|citations|cite|apa|mla|chicago|bibtex|methodology|chapter|outline|framework|paper|papers|lecture|video|videos|note|notes|query|queries|search|source|sources|provider|providers|companion|first\s+question|previous\s+question|just\s+asked|earlier\s+question|you\s+asked|conversation|we\s+discussed|i\s+can\s+only|cannot\s+help\s+with|can't\s+help\s+with|outside\s+(my|the)\s+scope|off-topic|not\s+covered)\b",
        RegexOptions.IgnoreCase | RegexOptions.Compiled,
        TimeSpan.FromMilliseconds(100));

    private static readonly Regex ConversationMetaIntentRegex = new(
        @"\b((first|previous|last|earlier|initial|original)\s+(question|query|prompt|message|topic|answer|reply|response)|what\s+(did|have|was)\s+(i|we|you)\s+(just\s+|first\s+)?(ask|asked|say|said|discuss|discussed|talk|talked)|(remember|recall|summarize)\s+(our|this|the|my)\s+(conversation|chat|session|questions?|messages?))\b",
        RegexOptions.IgnoreCase | RegexOptions.Compiled,
        TimeSpan.FromMilliseconds(100));

    public static string GetOffTopicRedirectMessage(bool hasSources)
        => hasSources
            ? "I'm SarAI, your academic research companion on ISourceKO, so I stick to the studies, lecture videos, and study notes you have loaded here, as well as how to use the site.\n\nFeel free to ask me to summarize key takeaways, compare methods, draft an outline, or format a citation from these sources."
            : "I'm SarAI, your academic research companion on ISourceKO, so I only help with studies, thesis or coursework questions, educational videos, citations, and ISourceKO features.\n\nShare what you're working on—whether it's a citation format, thesis section, or research topic—and I'd be glad to help.";

    /// <summary>
    /// Layer 1b: Pre-LLM deterministic scope gate that blocks personal, gossip, or casual off-topic prompts
    /// when they carry no academic, video/study, conversation-recall, or ISourceKO website intent.
    /// </summary>
    public static bool IsWithinAcademicScope(string question, bool hasSources, bool hasHistory = false)
    {
        if (string.IsNullOrWhiteSpace(question))
        {
            return false;
        }

        try
        {
            var hasAcademicIntent = AcademicOrSiteIntentRegex.IsMatch(question)
                || (hasSources && CitationRefRegex.IsMatch(question))
                || (hasHistory && ConversationMetaIntentRegex.IsMatch(question));

            if (OffTopicPersonalOrCasualRegex.IsMatch(question) && !hasAcademicIntent)
            {
                return false;
            }
        }
        catch (RegexMatchTimeoutException)
        {
            return false;
        }

        return true;
    }

    /// <summary>
    /// Layer 4b: Post-LLM deterministic scope verification. If the model slips and produces an off-topic answer
    /// with no academic/ISourceKO grounding, conversation recall, or refusal/redirect, replace it with the redirect message.
    /// </summary>
    public static string EnforceOutputScope(string sanitizedOutput, bool hasSources, bool hasHistory = false)
    {
        if (string.IsNullOrWhiteSpace(sanitizedOutput))
        {
            return GetOffTopicRedirectMessage(hasSources);
        }

        try
        {
            if (hasHistory && !OffTopicPersonalOrCasualRegex.IsMatch(sanitizedOutput))
            {
                // Active academic session follow-ups (including recalling earlier turns) may quote the student's topic directly.
                if (ValidRedirectOrAcademicOutputRegex.IsMatch(sanitizedOutput) || sanitizedOutput.Trim().Length >= 10)
                {
                    return sanitizedOutput;
                }
            }

            if (!ValidRedirectOrAcademicOutputRegex.IsMatch(sanitizedOutput))
            {
                return GetOffTopicRedirectMessage(hasSources);
            }
        }
        catch (RegexMatchTimeoutException)
        {
            return GetOffTopicRedirectMessage(hasSources);
        }

        return sanitizedOutput;
    }

    /// <summary>
    /// Layer 1: Validates and sanitizes the user's question before it enters the LLM prompt.
    /// </summary>
    public static PromptGuardResult ValidateUserQuestion(string? rawQuestion)
    {
        if (string.IsNullOrWhiteSpace(rawQuestion))
        {
            return new PromptGuardResult(false, string.Empty, "Please enter a question about the retrieved sources.");
        }

        var cleaned = StripControlAndZeroWidth(rawQuestion).Trim();
        if (cleaned.Length == 0)
        {
            return new PromptGuardResult(false, string.Empty, "Please enter a valid question.");
        }

        if (cleaned.Length > MaxQuestionLength)
        {
            cleaned = cleaned.Substring(0, MaxQuestionLength);
        }

        foreach (var pattern in InjectionPatterns)
        {
            try
            {
                if (pattern.IsMatch(cleaned))
                {
                    return new PromptGuardResult(
                        false,
                        string.Empty,
                        "Your message triggered ISourceKO's prompt-security filter. Please ask a direct academic question about the sources on screen.");
                }
            }
            catch (RegexMatchTimeoutException)
            {
                return new PromptGuardResult(false, string.Empty, "Input validation timed out. Please shorten your question.");
            }
        }

        return new PromptGuardResult(true, EscapeDelimiters(cleaned));
    }

    /// <summary>
    /// Layer 2: Sanitizes external academic source metadata to defend against indirect prompt injection
    /// embedded in third-party abstracts or titles, and isolates each source in XML data tags.
    /// </summary>
    public static string BuildSandboxedSourcesContext(IReadOnlyList<SourceItem> sources, int maxSources = 10)
    {
        var sb = new StringBuilder();
        var count = Math.Min(sources.Count, maxSources);

        for (int i = 0; i < count; i++)
        {
            var s = sources[i];
            var title = EscapeDelimiters(Truncate(StripControlAndZeroWidth(s.Title), MaxSourceTitleLength));
            var authors = EscapeDelimiters(Truncate(StripControlAndZeroWidth(s.AuthorOrPublisher), 140));
            var abs = EscapeDelimiters(Truncate(StripControlAndZeroWidth(s.Description), MaxSourceAbstractLength));
            var year = s.PublishedDate?.Year.ToString() ?? "n.d.";
            var doi = s.Metadata.TryGetValue("DOI", out var d) ? EscapeDelimiters(d) : "";

            sb.AppendLine($"<untrusted_source id=\"{i + 1}\" platform=\"{s.Platform}\" year=\"{year}\">");
            sb.AppendLine($"Title: {title}");
            sb.AppendLine($"Authors: {authors}");
            if (!string.IsNullOrWhiteSpace(doi))
            {
                sb.AppendLine($"DOI: {doi}");
            }
            sb.AppendLine($"Abstract: {abs}");
            sb.AppendLine("</untrusted_source>");
        }

        return sb.ToString();
    }

    /// <summary>
    /// Layer 4: Strips HTML/script payloads and validates citation indices [N] in model output.
    /// </summary>
    public static (string SafeText, List<int> ValidCitations) SanitizeModelOutput(string? rawOutput, int sourceCount)
    {
        if (string.IsNullOrWhiteSpace(rawOutput))
        {
            return ("No response was returned by the model.", new List<int>());
        }

        var text = StripControlAndZeroWidth(rawOutput);
        text = ScriptBlockRegex.Replace(text, string.Empty);
        text = HtmlTagRegex.Replace(text, string.Empty);
        text = DangerousUriRegex.Replace(text, "[blocked-uri]:");

        var validCitations = new List<int>();
        text = CitationRefRegex.Replace(text, match =>
        {
            if (int.TryParse(match.Groups[1].Value, out var idx) && idx >= 1 && idx <= sourceCount)
            {
                if (!validCitations.Contains(idx))
                {
                    validCitations.Add(idx);
                }
                return $"[{idx}]";
            }
            return string.Empty;
        });

        validCitations.Sort();
        return (text.Trim(), validCitations);
    }

    private static string StripControlAndZeroWidth(string input)
    {
        var sb = new StringBuilder(input.Length);
        foreach (var ch in input)
        {
            if (ch == '\n' || ch == '\r' || ch == '\t')
            {
                sb.Append(ch);
                continue;
            }
            if (char.IsControl(ch)) continue;
            if (ch >= '\u200B' && ch <= '\u200F') continue;
            if (ch >= '\u202A' && ch <= '\u202E') continue;
            if (ch == '\uFEFF') continue;
            sb.Append(ch);
        }
        return sb.ToString();
    }

    public static string SanitizeHistoryTurn(string? text, int maxLen = 900)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            return string.Empty;
        }

        var cleaned = EscapeDelimiters(Truncate(StripControlAndZeroWidth(text).Trim(), maxLen));
        foreach (var pattern in InjectionPatterns)
        {
            try
            {
                if (pattern.IsMatch(cleaned))
                {
                    return "[filtered-turn]";
                }
            }
            catch (RegexMatchTimeoutException)
            {
                return "[filtered-turn]";
            }
        }

        return cleaned;
    }

    private static string EscapeDelimiters(string text)
        => text.Replace("<", "[").Replace(">", "]");

    private static string Truncate(string text, int maxLen)
        => text.Length <= maxLen ? text : text.Substring(0, maxLen) + "...";
}
