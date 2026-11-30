// 261129_code
// 261129_documentation

using EchoesOfTheShardveil.Desktop;

namespace EchoesOfTheShardveil.Tests.Desktop;

/// <summary>Covers where PlayerData is placed, the fallback when it cannot be written, and migration.</summary>
public sealed class PlayerDataLocationTests
{
    /// <summary>Next to a plain executable, PlayerData is created beside it.</summary>
    [Fact]
    public void PlayerDataSitsBesideTheExecutable()
    {
        using var folder = new TemporaryFolder();
        var game = Path.Combine(folder.Root, "game");
        var user = Path.Combine(folder.Root, "user");

        var result = PlayerDataLocation.Resolve(Path.Combine(game, "Echoes"), game, user, [user]);

        Assert.Equal(Path.Combine(game, "PlayerData"), result.Path);
        Assert.False(result.UsedFallback);
        Assert.Null(result.Notice);
        Assert.True(Directory.Exists(result.Path));
        // The probe file used to test writing is gone.
        Assert.Empty(Directory.GetFileSystemEntries(result.Path));
    }

    /// <summary>Inside a macOS bundle, PlayerData goes beside the .app and the bundle is left untouched.</summary>
    [Fact]
    public void PlayerDataSitsBesideTheMacBundle()
    {
        using var folder = new TemporaryFolder();
        var bundle = Path.Combine(folder.Root, "Echoes.app");
        var macOs = Path.Combine(bundle, "Contents", "MacOS");
        Directory.CreateDirectory(macOs);

        var result = PlayerDataLocation.Resolve(Path.Combine(macOs, "Echoes"), macOs,
            Path.Combine(folder.Root, "user"), []);

        Assert.Equal(Path.Combine(folder.Root, "PlayerData"), result.Path);
        Assert.False(result.UsedFallback);
        Assert.Empty(Directory.GetFileSystemEntries(macOs));
        Assert.Single(Directory.GetFileSystemEntries(Path.Combine(bundle, "Contents")));
    }

    /// <summary>Under the dotnet host the base directory is used, not the folder holding dotnet.</summary>
    [Fact]
    public void DotnetHostUsesTheBaseDirectory()
    {
        var root = PlayerDataLocation.GetPortableRoot(Path.Combine("sdk", "dotnet"), Path.Combine("app", "bin"));

        Assert.Equal(Path.Combine("app", "bin"), root);
    }

    /// <summary>A folder beside the game that cannot be written falls back to the user folder with a notice.</summary>
    [Fact]
    public void UnwritableFolderFallsBackToTheUserFolder()
    {
        using var folder = new TemporaryFolder();
        // A file stands where the game folder should be, so nothing can be created inside it.
        var blocker = folder.Write("game", "not a folder");
        var user = Path.Combine(folder.Root, "user");

        var result = PlayerDataLocation.Resolve(Path.Combine(blocker, "Echoes"), blocker, user, [user]);

        Assert.True(result.UsedFallback);
        Assert.Equal(Path.Combine(user, "EchoesOfTheShardveil", "PlayerData"), result.Path);
        Assert.NotNull(result.Notice);
    }

    /// <summary>An older saved deck is copied once and the original is kept.</summary>
    [Fact]
    public void OlderSavedDeckIsCopiedAndKept()
    {
        using var folder = new TemporaryFolder();
        var game = Path.Combine(folder.Root, "game");
        var user = Path.Combine(folder.Root, "user");
        var legacy = WriteLegacy(user, "old deck");

        var result = PlayerDataLocation.Resolve(Path.Combine(game, "Echoes"), game, user, [user]);

        Assert.Equal("old deck", File.ReadAllText(PlayerDataLocation.DeckPath(result.Path)));
        Assert.Equal("old deck", File.ReadAllText(legacy));
    }

    /// <summary>A deck in PlayerData with the old .json name is copied to the .eotsdeck name and the original is kept.</summary>
    [Fact]
    public void OldJsonNameInPlayerDataIsCopiedToTheNewName()
    {
        using var folder = new TemporaryFolder();
        var game = Path.Combine(folder.Root, "game");
        var user = Path.Combine(folder.Root, "user");
        var older = Path.Combine(game, "PlayerData", "Decks", "AlphaSinglePlayer.json");
        Directory.CreateDirectory(Path.GetDirectoryName(older)!);
        File.WriteAllText(older, "json name deck");

        var result = PlayerDataLocation.Resolve(Path.Combine(game, "Echoes"), game, user, [user]);

        var current = PlayerDataLocation.DeckPath(result.Path);
        Assert.EndsWith(".eotsdeck", current, StringComparison.Ordinal);
        Assert.Equal("json name deck", File.ReadAllText(current));
        Assert.Equal("json name deck", File.ReadAllText(older));
    }

    /// <summary>A deck saved under the pre-Biollante .eotsdeck name is copied to the current name and the original is kept.</summary>
    [Fact]
    public void PreviousEotsdeckNameInPlayerDataIsCopiedToTheNewName()
    {
        using var folder = new TemporaryFolder();
        var game = Path.Combine(folder.Root, "game");
        var user = Path.Combine(folder.Root, "user");
        var previous = Path.Combine(game, "PlayerData", "Decks", "AlphaSinglePlayer.eotsdeck");
        Directory.CreateDirectory(Path.GetDirectoryName(previous)!);
        File.WriteAllText(previous, "alpha name deck");

        var result = PlayerDataLocation.Resolve(Path.Combine(game, "Echoes"), game, user, [user]);

        var current = PlayerDataLocation.DeckPath(result.Path);
        Assert.EndsWith("BiollanteSinglePlayer.eotsdeck", current, StringComparison.Ordinal);
        Assert.Equal("alpha name deck", File.ReadAllText(current));
        Assert.Equal("alpha name deck", File.ReadAllText(previous));
    }

    /// <summary>A deck already in PlayerData is never replaced by an older one.</summary>
    [Fact]
    public void ExistingSaveIsNotOverwrittenByMigration()
    {
        using var folder = new TemporaryFolder();
        var game = Path.Combine(folder.Root, "game");
        var user = Path.Combine(folder.Root, "user");
        WriteLegacy(user, "old deck");
        var current = PlayerDataLocation.DeckPath(Path.Combine(game, "PlayerData"));
        Directory.CreateDirectory(Path.GetDirectoryName(current)!);
        File.WriteAllText(current, "new deck");

        PlayerDataLocation.Resolve(Path.Combine(game, "Echoes"), game, user, [user]);

        Assert.Equal("new deck", File.ReadAllText(current));
    }

    /// <summary>A deck saved in a later candidate folder is found when the first has none.</summary>
    [Fact]
    public void OlderDeckIsFoundInAnyCandidateFolder()
    {
        using var folder = new TemporaryFolder();
        var game = Path.Combine(folder.Root, "game");
        var user = Path.Combine(folder.Root, "user");
        WriteLegacy(Path.Combine(folder.Root, "other"), "old deck");

        var result = PlayerDataLocation.Resolve(Path.Combine(game, "Echoes"), game, user,
            [user, Path.Combine(folder.Root, "other")]);

        Assert.Equal("old deck", File.ReadAllText(PlayerDataLocation.DeckPath(result.Path)));
    }

    /// <summary>Writes a saved deck where older versions kept it.</summary>
    /// <param name="userDataRoot">The OS user data folder.</param>
    /// <param name="content">The file content.</param>
    /// <returns>The full path of the older save.</returns>
    private static string WriteLegacy(string userDataRoot, string content)
    {
        var path = Path.Combine(userDataRoot, "EchoesOfTheShardveil", "Decks", "AlphaSinglePlayer.json");
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        File.WriteAllText(path, content);
        return path;
    }
}
