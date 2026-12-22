namespace ChatCensor;

public enum FilterOutcome
{
    /// <summary>Send the message unchanged.</summary>
    Pass,

    /// <summary>Send the modified text instead.</summary>
    Replace,

    /// <summary>Do not send anything.</summary>
    Block,
}

public readonly struct FilterResult
{
    public FilterOutcome Outcome { get; }
    public string Text { get; }
    public string MatchedWord { get; }

    private FilterResult(FilterOutcome outcome, string text, string matchedWord)
    {
        Outcome = outcome;
        Text = text;
        MatchedWord = matchedWord;
    }

    public static FilterResult Pass() => new(FilterOutcome.Pass, string.Empty, string.Empty);
    public static FilterResult Replace(string text) => new(FilterOutcome.Replace, text, string.Empty);
    public static FilterResult Block(string word) => new(FilterOutcome.Block, string.Empty, word);
}

public class ChatFilter
{
    private readonly Configuration config;

    public ChatFilter(Configuration config)
    {
        this.config = config;
    }

    /// <summary>
    /// Decide what to do with an outgoing message. Block rules take precedence
    /// over Replace rules, so a message is never sent if any block word is present.
    /// </summary>
    public FilterResult Apply(string text)
    {
        if (!config.Enabled || string.IsNullOrEmpty(text))
            return FilterResult.Pass();

        // 1. Blocking rules win outright.
        foreach (var rule in config.Rules)
        {
            if (rule.Enabled && rule.Action == RuleAction.Block && rule.Matches(text))
                return FilterResult.Block(rule.Word);
        }

        // 2. Apply every replacement rule in order.
        var current = text;
        foreach (var rule in config.Rules)
        {
            if (rule.Enabled && rule.Action == RuleAction.Replace)
                current = rule.ApplyReplacement(current);
        }

        return current != text
            ? FilterResult.Replace(current)
            : FilterResult.Pass();
    }
}
