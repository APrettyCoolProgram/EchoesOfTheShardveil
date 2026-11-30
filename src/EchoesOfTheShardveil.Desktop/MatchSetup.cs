// 261129_code
// 261129_documentation

using EchoesOfTheShardveil.Core;

namespace EchoesOfTheShardveil.Desktop;

/// <summary>References the content used for a single-player matchup.</summary>
/// <param name="Format">The AppData path of the format file.</param>
/// <param name="Player">The player side's content.</param>
/// <param name="Opponent">The opponent's <c>.eotso</c> file.</param>
/// <param name="Tutorial">The AppData path of the <c>.eotst</c> walkthrough, or null to skip it.</param>
internal sealed record MatchSetup(string Format, MatchSide Player, MatchOpponent Opponent,
    string? Tutorial = "Tutorial/HowToPlay.eotst")
{
    private static readonly Lazy<MatchSetup> SinglePlayer = new(Load);

    /// <summary>Gets the active single-player matchup.</summary>
    public static MatchSetup Current => SinglePlayer.Value;

    /// <summary>Starts a duel with the current matchup's format, decks and leaders.</summary>
    /// <param name="playerDeck">An edited player deck, or null to use the configured recipe.</param>
    /// <returns>The duel waiting for mulligans.</returns>
    public static Duel CreateDuel(IReadOnlyList<CardDefinition>? playerDeck = null) =>
        new(playerDeck ?? StarterDecks.Create(), StarterDecks.Create(opponentDeck: true), format: MatchFormats.Active,
            playerOneLeader: Current.Player.LoadLeader(), playerTwoLeader: MatchOpponent.LoadLeader());

    /// <summary>Reads the configured matchup and verifies its required references.</summary>
    /// <returns>The matchup configuration.</returns>
    private static MatchSetup Load()
    {
        var path = AppDataJson.PathFor("Battle", "Biollante", "Rats.eotsb");
        var setup = AppDataJson.Load<MatchSetup>(path);
        if (string.IsNullOrWhiteSpace(setup.Format) ||
            setup.Player is not { IsComplete: true } ||
            setup.Opponent is not { IsComplete: true })
        {
            throw new InvalidDataException($"'{path}' must specify a format, and a deck, character and portrait for the player and an opponent profile.");
        }
        if (setup.Tutorial is not null && !setup.Tutorial.EndsWith(".eotst", StringComparison.Ordinal))
        {
            throw new InvalidDataException($"'{path}' must use a .eotst path or null.");
        }
        return setup;
    }
}

/// <summary>References the deck, identity and portrait for one side of a matchup. The playmat comes from the character.</summary>
/// <param name="Deck">The AppData path of the deck recipe.</param>
/// <param name="Character">The AppData path of the character file.</param>
/// <param name="Portrait">An AppData image path or an embedded resource reference.</param>
internal sealed record MatchSide(string Deck, string Character, string Portrait)
{
    /// <summary>Gets whether all content references are present.</summary>
    public bool IsComplete =>
        !string.IsNullOrWhiteSpace(Deck) && !string.IsNullOrWhiteSpace(Character) &&
        !string.IsNullOrWhiteSpace(Portrait);

    /// <summary>Gets the playmat named by the character file.</summary>
    /// <exception cref="InvalidDataException">The character file is invalid or names no playmat.</exception>
    public string Playmat => LoadPlaymat(Character);

    /// <summary>Loads the character identity for use in the duel.</summary>
    /// <returns>The leader definition for this side.</returns>
    /// <exception cref="InvalidDataException">The character file is invalid or has no name.</exception>
    public CardDefinition LoadLeader() => LoadCharacter(Character);

    /// <summary>Loads a character file as a leader.</summary>
    /// <param name="reference">The AppData path of the character file.</param>
    /// <returns>The leader definition for the character.</returns>
    /// <exception cref="InvalidDataException">The character file is invalid or has no name.</exception>
    internal static CardDefinition LoadCharacter(string reference)
    {
        var path = AppDataJson.ResolveReference(reference);
        var character = AppDataJson.Load<CharacterData>(path);
        if (string.IsNullOrWhiteSpace(character.Name))
        {
            throw new InvalidDataException($"'{path}' must contain a character name.");
        }
        return new CardDefinition(Path.GetFileNameWithoutExtension(path), character.Name) { Type = CardType.Leader };
    }

    /// <summary>Reads the playmat a character plays on.</summary>
    /// <param name="reference">The AppData path of the character file.</param>
    /// <returns>An AppData image path or an embedded resource reference.</returns>
    /// <exception cref="InvalidDataException">The character file is invalid or names no playmat.</exception>
    internal static string LoadPlaymat(string reference)
    {
        var path = AppDataJson.ResolveReference(reference);
        var character = AppDataJson.Load<CharacterData>(path);
        return !string.IsNullOrWhiteSpace(character.Playmat)
            ? character.Playmat
            : throw new InvalidDataException($"'{path}' must name a playmat to play a match as this character.");
    }

    /// <summary>The character fields a match uses.</summary>
    /// <param name="Name">The display name.</param>
    /// <param name="Playmat">The playmat image path or embedded resource reference, if the character has one.</param>
    private sealed record CharacterData(string Name, string? Playmat = null);
}

/// <summary>
/// References the opponent of a matchup. The <c>.eotso</c> file holds the gameplay data and names the character
/// folder, which holds the character's identity and artwork.
/// </summary>
/// <param name="Profile">The AppData path of the <c>.eotso</c> file.</param>
internal sealed record MatchOpponent(string Profile)
{
    /// <summary>Gets whether all content references are present.</summary>
    public bool IsComplete => !string.IsNullOrWhiteSpace(Profile);

    /// <summary>Gets the playmat named by the active opponent's character file.</summary>
    /// <exception cref="InvalidDataException">The character file is invalid or names no playmat.</exception>
    public static string Playmat => MatchSide.LoadPlaymat(CharacterFile("eotsci"));

    /// <summary>Gets the AppData path of the deck recipe named by the active opponent profile.</summary>
    public static string Deck => OpponentProfile.Current.Deck;

    /// <summary>Gets the AppData path of the active opponent's portrait image.</summary>
    public static string Portrait => CharacterFile("eotscp");

    /// <summary>Loads the active opponent character's identity for use in the duel.</summary>
    /// <returns>The leader definition for the opponent.</returns>
    /// <exception cref="InvalidDataException">The character file is invalid or has no name.</exception>
    public static CardDefinition LoadLeader() => MatchSide.LoadCharacter(CharacterFile("eotsci"));

    /// <summary>Names a file in the character folder, which shares its name with the folder.</summary>
    /// <param name="extension">The file extension, without the dot.</param>
    /// <returns>The AppData-relative path of the file.</returns>
    private static string CharacterFile(string extension)
    {
        var folder = OpponentProfile.Current.Character;
        return $"{folder}/{folder[(folder.LastIndexOf('/') + 1)..]}.{extension}";
    }
}
