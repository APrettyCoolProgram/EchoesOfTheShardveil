// 261129_code
// 261129_documentation

using System.Numerics;
using EchoesOfTheShardveil.Core;
using EchoesOfTheShardveil.Desktop;

namespace EchoesOfTheShardveil.Tests.Desktop;

/// <summary>Checks that the AppData shipped with the game loads and is usable.</summary>
public sealed class ShippedContentTests
{
    /// <summary>The configured matchup creates a duel with named Leaders.</summary>
    [Fact]
    public void ConfiguredMatchupStarts()
    {
        var duel = MatchSetup.CreateDuel();

        Assert.Equal(DuelPhase.Mulligan, duel.Phase);
        Assert.False(string.IsNullOrWhiteSpace(duel.View(0, 0).Leader.Name));
        Assert.False(string.IsNullOrWhiteSpace(duel.View(1, 0).Leader.Name));
        Assert.True(OpponentProfile.Current.CardsToKeepWhenFeeding >= 0);
    }

    /// <summary>The opponent's character folder supplies a name, a portrait and the deck the profile names.</summary>
    [Fact]
    public void OpponentCharacterFilesExist()
    {
        Assert.False(string.IsNullOrWhiteSpace(MatchOpponent.LoadLeader().Name));
        Assert.True(File.Exists(AppDataJson.ResolveReference(MatchOpponent.Portrait)));
        Assert.True(File.Exists(AppDataJson.ResolveReference(MatchOpponent.Deck)));
    }

    /// <summary>Each side's playmat comes from its character file, as an embedded image or a file in AppData.</summary>
    [Fact]
    public void CharactersSupplyTheirPlaymats()
    {
        foreach (var playmat in new[] { MatchSetup.Current.Player.Playmat, MatchOpponent.Playmat })
        {
            Assert.False(string.IsNullOrWhiteSpace(playmat));
            Assert.True(playmat.StartsWith("embedded:", StringComparison.Ordinal) ||
                File.Exists(AppDataJson.ResolveReference(playmat)), playmat);
        }
    }

    /// <summary>Both starter decks have the format's size and respect the copy limit.</summary>
    /// <param name="opponent">Whether to check the opponent's deck.</param>
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void StarterDeckIsLegal(bool opponent)
    {
        var deck = StarterDecks.Create(opponent);

        Assert.Equal(MatchFormats.Active.DeckSize, deck.Count);
        Assert.False(MatchFormats.Active.ExceedsCopyLimit(deck));
        Assert.All(deck, card => Assert.True(Duel.IsPlayableCard(card, MatchFormats.Active), card.Id));
    }

    /// <summary>Every card has a face summary and rules text with all placeholders filled in.</summary>
    [Fact]
    public void EveryCardHasRulesText()
    {
        CardRulesText.LoadCatalogs();

        Assert.All(CardSet.Load("Biollante").Values, card =>
        {
            var rules = CardRulesText.Describe(card).ToArray();
            var summary = CardRulesText.Summarize(card);

            Assert.Equal(BitOperations.PopCount((uint)card.Keywords) + card.Abilities.Count, rules.Length);
            Assert.All(rules.Append(summary), line => Assert.DoesNotContain('{', line));
            Assert.True(rules.Length == 0 || !string.IsNullOrWhiteSpace(summary), card.Id);
        });
    }
}
