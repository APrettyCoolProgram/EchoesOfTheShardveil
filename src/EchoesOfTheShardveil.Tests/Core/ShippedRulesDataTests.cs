// 261129_code
// 261129_documentation

using System.Numerics;
using EchoesOfTheShardveil.Core;

namespace EchoesOfTheShardveil.Tests.Core;

/// <summary>Checks that the rules data shipped with Core loads without the desktop app.</summary>
public sealed class ShippedRulesDataTests
{
    private const string FormatReference = "Rule/BiollanteFormat.eotsr";

    /// <summary>The shipped format loads and describes a playable duel.</summary>
    [Fact]
    public void ShippedFormatLoads()
    {
        var format = FormatLoader.Load(FormatReference);

        Assert.True(format.DeckSize >= format.OpeningHandSize);
        Assert.True(format.MaxCopiesPerName > 0);
    }

    /// <summary>Both shipped starter decks are legal in the shipped format.</summary>
    /// <param name="file">The deck recipe.</param>
    [Theory]
    [InlineData("Deck/StarterDeck-Biollante.eotsdeck")]
    [InlineData("Deck/Rat.eotsdeck")]
    public void ShippedStarterDeckIsLegal(string file)
    {
        var format = FormatLoader.Load(FormatReference);

        var deck = StarterDeckLoader.Load(file, format);

        Assert.Equal(format.DeckSize, deck.Cards.Length);
        Assert.False(format.ExceedsCopyLimit(deck.Cards));
        Assert.All(deck.Cards, card => Assert.True(Duel.IsPlayableCard(card, format), card.Id));
        Assert.NotEmpty(deck.Pool);
    }

    /// <summary>A format file must use the .eotsr extension.</summary>
    [Fact]
    public void FormatFileNeedsTheRuleExtension() =>
        Assert.Throws<InvalidDataException>(() => FormatLoader.Load("Rule/BiollanteFormat.json"));

    /// <summary>A deck file must use the .eotsdeck extension.</summary>
    [Fact]
    public void DeckFileNeedsTheDeckExtension() =>
        Assert.Throws<InvalidDataException>(() =>
            StarterDeckLoader.Load("Deck/Rat.json", FormatLoader.Load(FormatReference)));

    /// <summary>Every shipped card has rules text and a face summary with all placeholders filled in.</summary>
    [Fact]
    public void EveryCardHasRulesText()
    {
        var text = new RulesText(FormatLoader.Load(FormatReference));
        text.LoadCatalogs();

        Assert.All(CardSet.Load("Biollante").Values, card =>
        {
            var rules = text.Describe(card).ToArray();
            var summary = text.Summarize(card);

            Assert.Equal(BitOperations.PopCount((uint)card.Keywords) + card.Abilities.Count, rules.Length);
            Assert.All(rules.Append(summary), line => Assert.DoesNotContain('{', line));
            Assert.True(rules.Length == 0 || !string.IsNullOrWhiteSpace(summary), card.Id);
        });
    }

    /// <summary>
    /// Biollante cards keep the format's copy limit, so the deckbuilder can add back a removed card, and only the Rat
    /// has its own limit.
    /// </summary>
    [Fact]
    public void ShippedCopyLimitsAreAsExpected()
    {
        var format = FormatLoader.Load(FormatReference);

        Assert.All(CardSet.Load("Biollante").Values, card => Assert.Equal(format.MaxCopiesPerName, format.CopyLimitFor(card)));
        Assert.Equal(format.DeckSize, format.CopyLimitFor(CardSet.Load("Rat")["rat"]));
    }
}
