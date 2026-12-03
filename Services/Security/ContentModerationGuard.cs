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

            var ch = char.ToLowerInvariant(rawCh) switch
            {
                '0' => 'o',
                '1' or '!' or '|' => 'i',
                '3' => 'e',
                '4' or '@' => 'a',
                '5' or '$' => 's',
                '7' => 't',
                '*' or '_' or '-' or '.' => ' ',
                _ => char.ToLowerInvariant(rawCh)
            };
            sb.Append(ch);
        }

        var collapsed = RepeatedCharRegex.Replace(sb.ToString(), "$1$1");
        return Regex.Replace(collapsed, @"\s+", " ", RegexOptions.None, TimeSpan.FromSeconds(1)).Trim();
    }
}
