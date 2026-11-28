// 261128_code
// 261128_documentation

using EchoesOfTheShardveil.Core;

namespace EchoesOfTheShardveil.Desktop;

/// <summary>Loads the current matchup's starter decks through the Core deck loader.</summary>
internal static class StarterDecks
{
    private static readonly Lazy<StarterDeck> Player = new(() =>
        StarterDeckLoader.Load(MatchSetup.Current.Player.Deck, MatchFormats.Active));
    private static readonly Lazy<StarterDeck> Opponent = new(() =>
        StarterDeckLoader.Load(MatchSetup.Current.Opponent.Deck, MatchFormats.Active));

    /// <summary>Creates a copy of the requested starter deck.</summary>
    /// <param name="opponentDeck">Whether to use the opponent's deck recipe.</param>
    /// <returns>The cards in recipe order, including copies.</returns>
    public static IReadOnlyList<CardDefinition> Create(bool opponentDeck = false) =>
        (CardDefinition[])(opponentDeck ? Opponent.Value : Player.Value).Cards.Clone();

    /// <summary>Gets the playable card pool from the sets named in the player recipe.</summary>
    public static IReadOnlyList<(string Set, CardDefinition Card)> PlayerPool => Player.Value.Pool;
}
