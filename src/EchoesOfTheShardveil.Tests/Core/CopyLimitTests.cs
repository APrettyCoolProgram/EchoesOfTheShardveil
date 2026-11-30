// 261128_code
// 261128_documentation

using EchoesOfTheShardveil.Core;

namespace EchoesOfTheShardveil.Tests.Core;

/// <summary>Checks the format's copy limit and the per-card exception to it.</summary>
public sealed class CopyLimitTests
{
    private static readonly DuelFormat Format = new(startingHealth: 20, deckSize: 40, maxCopiesPerName: 3);

    /// <summary>A card without exceptions uses the format's limit.</summary>
    [Fact]
    public void PlainCardUsesFormatLimit()
    {
        var card = new CardDefinition("a", "A");

        Assert.Equal(3, Format.CopyLimitFor(card));
        Assert.False(Format.ExceedsCopyLimit(Enumerable.Repeat(card, 3)));
        Assert.True(Format.ExceedsCopyLimit(Enumerable.Repeat(card, 4)));
    }

    /// <summary>A card with its own limit replaces the format's limit, up and down.</summary>
    [Fact]
    public void CardLimitReplacesFormatLimit()
    {
        var many = new CardDefinition("m", "M") { Exceptions = new CardRuleExceptions(MaxCopiesPerDeck: 40) };
        var one = new CardDefinition("o", "O") { Exceptions = new CardRuleExceptions(MaxCopiesPerDeck: 1) };

        Assert.False(Format.ExceedsCopyLimit(Enumerable.Repeat(many, 40)));
        Assert.True(Format.ExceedsCopyLimit(Enumerable.Repeat(one, 2)));
    }

    /// <summary>An exceptions object that sets nothing changes nothing.</summary>
    [Fact]
    public void EmptyExceptionsFollowTheFormat() =>
        Assert.Equal(3, Format.CopyLimitFor(new CardDefinition("a", "A") { Exceptions = new CardRuleExceptions() }));
}
