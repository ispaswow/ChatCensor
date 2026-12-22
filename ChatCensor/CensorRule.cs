using System;
using System.Text.RegularExpressions;

namespace ChatCensor;

public enum MatchMode
{
    /// <summary>Match the word only when it stands alone (word boundaries).</summary>
    WholeWord = 0,

    /// <summary>Match the word anywhere, even inside a larger word.</summary>
    Contains = 1,

    /// <summary>Treat the "Word" field as a raw regular expression.</summary>
    Regex = 2,
}

public enum RuleAction
{
    /// <summary>Replace every match with the Replacement text, then send.</summary>
    Replace = 0,

    /// <summary>Stop the whole message from being sent.</summary>
    Block = 1,
}

/// <summary>
/// A single censoring rule. Serialized straight into the plugin configuration.
/// </summary>
public class CensorRule
{
    public bool Enabled { get; set; } = true;

    /// <summary>The word (or regex pattern, in Regex mode) to look for.</summary>
    public string Word { get; set; } = string.Empty;

    public MatchMode MatchMode { get; set; } = MatchMode.WholeWord;

    public RuleAction Action { get; set; } = RuleAction.Replace;

    /// <summary>What a match is replaced with (Replace action only). May be empty.</summary>
    public string Replacement { get; set; } = "****";

    public bool CaseSensitive { get; set; } = false;

    private RegexOptions Options =>
        CaseSensitive ? RegexOptions.None : RegexOptions.IgnoreCase;

    /// <summary>Returns true if this rule matches anywhere in <paramref name="text"/>.</summary>
    public bool Matches(string text)
    {
        if (string.IsNullOrEmpty(Word) || string.IsNullOrEmpty(text))
            return false;

        try
        {
            return MatchMode switch
            {
                MatchMode.Contains => text.IndexOf(
                    Word,
                    CaseSensitive ? StringComparison.Ordinal : StringComparison.OrdinalIgnoreCase) >= 0,
                MatchMode.Regex => Regex.IsMatch(text, Word, Options),
                _ => Regex.IsMatch(text, $@"\b{Regex.Escape(Word)}\b", Options),
            };
        }
        catch (ArgumentException)
        {
            // Invalid user-supplied regex - treat as no match rather than crash.
            return false;
        }
    }

    /// <summary>Returns <paramref name="text"/> with every match replaced.</summary>
    public string ApplyReplacement(string text)
    {
        if (string.IsNullOrEmpty(Word) || string.IsNullOrEmpty(text))
            return text;

        // In non-regex modes, escape '$' in the replacement so it is treated
        // as a literal rather than a regex substitution token.
        var replacement = Replacement ?? string.Empty;

        try
        {
            return MatchMode switch
            {
                MatchMode.Contains => Regex.Replace(
                    text, Regex.Escape(Word), replacement.Replace("$", "$$"), Options),
                MatchMode.Regex => Regex.Replace(
                    text, Word, replacement, Options),
                _ => Regex.Replace(
                    text, $@"\b{Regex.Escape(Word)}\b", replacement.Replace("$", "$$"), Options),
            };
        }
        catch (ArgumentException)
        {
            return text;
        }
    }
}
