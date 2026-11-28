// 261127_code
// 261127_documentation

using EchoesOfTheShardveil.Core;

namespace EchoesOfTheShardveil.Desktop;

/// <summary>
/// Describes one opponent's gameplay: its deck and how the computer chooses among legal actions. The character's
/// identity and artwork live in the character folder it names.
/// </summary>
/// <param name="Character">The AppData path of the character folder, such as <c>Character/Enemy/Rat</c>.</param>
/// <param name="Deck">The AppData path of the deck recipe.</param>
/// <param name="CardsToKeepWhenFeeding">The number of hand cards to keep after adding a shard.</param>
/// <param name="SpendSpark">Whether the computer may spend Spark to pay for a card.</param>
/// <param name="TargetPriority">How to choose among legal targets on the preferred side.</param>
internal sealed record OpponentProfile(string Character, string Deck, int CardsToKeepWhenFeeding = 1,
    bool SpendSpark = true, OpponentTargetPriority TargetPriority = OpponentTargetPriority.FirstSlot)
{
    private static readonly Lazy<OpponentProfile> Loaded = new(Load);

    /// <summary>Gets the profile of the active matchup's opponent.</summary>
    public static OpponentProfile Current => Loaded.Value;

    /// <summary>Reads the opponent's <c>.opponent</c> file named by the matchup.</summary>
    /// <returns>The validated profile.</returns>
    /// <exception cref="InvalidDataException">The file is invalid.</exception>
    private static OpponentProfile Load()
    {
        var path = AppDataJson.ResolveReference(MatchSetup.Current.Opponent.Profile);
        var profile = AppDataJson.Load<OpponentProfile>(path);
        if (string.IsNullOrWhiteSpace(profile.Character) || profile.Character.EndsWith('/') ||
            string.IsNullOrWhiteSpace(profile.Deck))
        {
            throw new InvalidDataException($"'{path}' must name a character folder and a deck.");
        }
        if (profile.CardsToKeepWhenFeeding < 0)
        {
            throw new InvalidDataException($"'{path}' must set a nonnegative number of cards to keep when feeding.");
        }
        return profile;
    }
}

/// <summary>Preferences for choosing a Unit when playing a targeted card.</summary>
internal enum OpponentTargetPriority
{
    /// <summary>Choose the earliest legal slot.</summary>
    FirstSlot,
    /// <summary>Choose the legal Unit with the least remaining Health.</summary>
    LowestHealth,
    /// <summary>Choose the legal Unit with the most Power.</summary>
    HighestPower,
}
