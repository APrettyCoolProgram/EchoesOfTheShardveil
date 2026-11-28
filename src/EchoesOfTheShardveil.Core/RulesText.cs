// 261128_code
// 261128_documentation

using System.Globalization;
using System.Runtime.CompilerServices;

namespace EchoesOfTheShardveil.Core;

/// <summary>Turns a card's rules data into player-facing text, using the keyword and ability catalogs in AppData.</summary>
public sealed class RulesText
{
    private static readonly CardKeyword[] Keywords =
        [.. Enum.GetValues<CardKeyword>().Where(keyword => keyword != CardKeyword.None)];
    private static readonly string[] CapitalTypeNames =
        [.. Enum.GetNames<CardType>().Select(name => name.ToUpperInvariant())];
    // Card faces are drawn every frame. An entry lasts as long as its card does.
    private readonly ConditionalWeakTable<CardDefinition, string> summaries = [];
    private readonly Lazy<Dictionary<string, KeywordText>> catalog;
    private readonly Lazy<AbilityTextCatalog> abilities;
    private readonly int startingHealth;

    /// <summary>Creates a text builder for one format.</summary>
    /// <param name="format">The format whose starting Health is filled into the text.</param>
    public RulesText(DuelFormat format)
    {
        ArgumentNullException.ThrowIfNull(format);
        startingHealth = format.StartingHealth;
        catalog = new(LoadKeywords);
        abilities = new(LoadAbilities);
    }

    /// <summary>
    /// Reads the keyword and ability catalogs now, so a screen reports a broken file when it opens instead of
    /// failing while it draws.
    /// </summary>
    /// <exception cref="InvalidDataException">A catalog is invalid or incomplete.</exception>
    /// <exception cref="IOException">A catalog cannot be read.</exception>
    public void LoadCatalogs()
    {
        _ = catalog.Value;
        _ = abilities.Value;
    }

    /// <summary>Writes the full rules of a card for the inspector.</summary>
    /// <param name="card">The card to describe.</param>
    /// <returns>One sentence for each keyword, followed by one for each ability.</returns>
    public IEnumerable<string> Describe(CardDefinition card)
    {
        foreach (var keyword in Keywords)
        {
            if (card.HasKeyword(keyword))
            {
                var text = catalog.Value[keyword.ToString()];
                yield return $"{text.Name} - {ExpandStartingHealth(text.ReminderText)}";
            }
        }

        foreach (var ability in card.Abilities)
        {
            yield return AbilityRule(ability);
        }
    }

    /// <summary>Writes a card's type, followed by its subtype if it has one.</summary>
    /// <param name="card">The card.</param>
    /// <returns>The type line shown in card details.</returns>
    public static string TypeLine(CardDefinition card) =>
        card.Subtype is { Length: > 0 } subtype ? $"{card.Type} / {subtype}" : card.Type.ToString();

    /// <summary>Gets a card type's name in capitals, as printed on a card face.</summary>
    /// <param name="type">The card type.</param>
    /// <returns>The name.</returns>
    public static string CapitalTypeName(CardType type) => CapitalTypeNames[(int)type];

    /// <summary>Writes the short text printed on a card face.</summary>
    /// <param name="card">The card to summarize.</param>
    /// <returns>The keyword names, or a short description of the card's effects.</returns>
    public string Summarize(CardDefinition card) => summaries.GetValue(card, BuildSummary);

    /// <summary>Builds the text that <see cref="Summarize"/> keeps for a card.</summary>
    /// <param name="card">The card to summarize.</param>
    /// <returns>The keyword names, or a short description of the card's effects.</returns>
    private string BuildSummary(CardDefinition card)
    {
        if (card.Keywords != CardKeyword.None)
        {
            return string.Join(", ", Keywords.Where(card.HasKeyword)
                .Select(keyword => catalog.Value[keyword.ToString()].Name));
        }

        return string.Join(" / ", card.Abilities.Select(ability =>
            ExpandAbilityText(abilities.Value.Actions[ability.Action].ShortText, ability)));
    }

    /// <summary>Reads the display catalog and checks that every engine keyword has an entry.</summary>
    /// <returns>The catalog keyed by the engine keyword ID.</returns>
    private static Dictionary<string, KeywordText> LoadKeywords()
    {
        var path = AppDataJson.PathFor("Rule", "Keyword.eotsrule");
        var loaded = AppDataJson.Load<Dictionary<string, KeywordText>>(path);
        foreach (var keyword in Keywords)
        {
            if (!loaded.TryGetValue(keyword.ToString(), out var text) || text is null ||
                string.IsNullOrWhiteSpace(text.Name) || string.IsNullOrWhiteSpace(text.ReminderText))
            {
                throw new InvalidDataException($"'{path}' is missing display text for '{keyword}'.");
            }
        }
        return loaded;
    }

    /// <summary>The player-facing text for one keyword.</summary>
    /// <param name="Name">The display name.</param>
    /// <param name="ReminderText">The rule reminder shown in the inspector.</param>
    private sealed record KeywordText(string Name, string ReminderText);

    /// <summary>Explains an ability, including when it resolves.</summary>
    /// <param name="ability">The ability.</param>
    /// <returns>One line of rules text.</returns>
    private string AbilityRule(CardAbility ability)
    {
        var texts = abilities.Value;
        var trigger = ExpandAbilityText(texts.Triggers[ability.Trigger], ability);
        var action = texts.Actions[ability.Action];
        var template = ability.Amount == 1
            ? action.SingularReminderText ?? action.ReminderText
            : action.ReminderText;
        return $"{trigger} - {ExpandAbilityText(template, ability)}";
    }

    /// <summary>Replaces the supported tokens in an ability display template.</summary>
    /// <param name="template">The text from the ability catalog.</param>
    /// <param name="ability">The ability whose values are shown.</param>
    /// <returns>The formatted text.</returns>
    private string ExpandAbilityText(string template, CardAbility ability) =>
        ExpandStartingHealth(template
            .Replace("{amount}", ability.Amount.ToString(CultureInfo.InvariantCulture), StringComparison.Ordinal)
            .Replace("{cost}", ability.Cost.ToString(CultureInfo.InvariantCulture), StringComparison.Ordinal)
            .Replace("{target}", abilities.Value.Targets[ability.Target], StringComparison.Ordinal));

    /// <summary>Fills the starting Health of the active format into display text.</summary>
    /// <param name="template">The text from a display catalog.</param>
    /// <returns>The formatted text.</returns>
    private string ExpandStartingHealth(string template) =>
        template.Replace("{startingHealth}", startingHealth.ToString(CultureInfo.InvariantCulture),
            StringComparison.Ordinal);

    /// <summary>Reads ability display text and verifies that each engine identifier has a label or template.</summary>
    /// <returns>The complete ability catalog.</returns>
    private static AbilityTextCatalog LoadAbilities()
    {
        var path = AppDataJson.PathFor("Rule", "Ability.eotsrule");
        var loaded = AppDataJson.Load<AbilityTextCatalog>(path);
        if (loaded.Triggers is null || loaded.Targets is null || loaded.Actions is null ||
            Enum.GetValues<AbilityTrigger>().Any(trigger =>
                !loaded.Triggers.TryGetValue(trigger, out var text) || string.IsNullOrWhiteSpace(text)) ||
            Enum.GetValues<AbilityTarget>().Any(target =>
                !loaded.Targets.TryGetValue(target, out var text) || string.IsNullOrWhiteSpace(text)) ||
            Enum.GetValues<AbilityAction>().Any(action =>
                !loaded.Actions.TryGetValue(action, out var text) || text is null ||
                string.IsNullOrWhiteSpace(text.ReminderText) || string.IsNullOrWhiteSpace(text.ShortText)))
        {
            throw new InvalidDataException($"'{path}' must provide display text for every ability trigger, target and action.");
        }

        return loaded;
    }

    /// <summary>The ability display text, indexed by engine identifiers.</summary>
    /// <param name="Triggers">Labels for when an effect resolves.</param>
    /// <param name="Targets">Phrases for what an effect applies to.</param>
    /// <param name="Actions">Templates for what an effect does.</param>
    private sealed record AbilityTextCatalog(
        Dictionary<AbilityTrigger, string> Triggers,
        Dictionary<AbilityTarget, string> Targets,
        Dictionary<AbilityAction, AbilityActionText> Actions);

    /// <summary>The full and condensed descriptions of an action.</summary>
    /// <param name="ReminderText">The full description shown in the inspector.</param>
    /// <param name="ShortText">The condensed description shown on a card face.</param>
    /// <param name="SingularReminderText">Optional full description for an amount of one.</param>
    private sealed record AbilityActionText(string ReminderText, string ShortText, string? SingularReminderText = null);
}
