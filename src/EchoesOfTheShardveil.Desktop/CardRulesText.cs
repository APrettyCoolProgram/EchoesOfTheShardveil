// 261128_code
// 261128_documentation

using EchoesOfTheShardveil.Core;

namespace EchoesOfTheShardveil.Desktop;

/// <summary>Turns a card's rules data into player-facing text for the active match format.</summary>
internal static class CardRulesText
{
    private static readonly Lazy<RulesText> Text = new(() => new RulesText(MatchFormats.Active));

    /// <summary>
    /// Reads the keyword and ability catalogs now, so a screen reports a broken file when it opens instead of
    /// failing while it draws.
    /// </summary>
    /// <exception cref="InvalidDataException">A catalog is invalid or incomplete.</exception>
    /// <exception cref="IOException">A catalog cannot be read.</exception>
    public static void LoadCatalogs() => Text.Value.LoadCatalogs();

    /// <summary>Writes the full rules of a card for the inspector.</summary>
    /// <param name="card">The card to describe.</param>
    /// <returns>One sentence for each keyword, followed by one for each ability.</returns>
    public static IEnumerable<string> Describe(CardDefinition card) => Text.Value.Describe(card);

    /// <summary>Writes a card's type, followed by its subtype if it has one.</summary>
    /// <param name="card">The card.</param>
    /// <returns>The type line shown in card details.</returns>
    public static string TypeLine(CardDefinition card) => RulesText.TypeLine(card);

    /// <summary>Gets a card type's name in capitals, as printed on a card face.</summary>
    /// <param name="type">The card type.</param>
    /// <returns>The name.</returns>
    public static string CapitalTypeName(CardType type) => RulesText.CapitalTypeName(type);

    /// <summary>Writes the short text printed on a card face.</summary>
    /// <param name="card">The card to summarize.</param>
    /// <returns>The keyword names, or a short description of the card's effects.</returns>
    public static string Summarize(CardDefinition card) => Text.Value.Summarize(card);
}
