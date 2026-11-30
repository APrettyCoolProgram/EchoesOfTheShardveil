// 261129_code
// 261129_documentation

using EchoesOfTheShardveil.Core;

namespace EchoesOfTheShardveil.Desktop;

/// <summary>Where the player's own data lives: the folder chosen, and whether it is the fallback.</summary>
/// <param name="Path">The full path of the PlayerData folder.</param>
/// <param name="UsedFallback">Whether the folder beside the game could not be written, so the OS user folder is used.</param>
internal sealed record PlayerDataFolder(string Path, bool UsedFallback)
{
    /// <summary>Gets a short message for the player when the fallback folder is in use.</summary>
    public string? Notice => UsedFallback ? "Game folder is read only. Decks save in your user folder." : null;
}

/// <summary>
/// Finds the portable PlayerData folder (saved decks and other player files) and moves older saves into it.
/// The folder sits beside the game so the whole install can be copied between machines. Publishing never creates
/// or overwrites it, because only AppData is copied by the project file.
/// </summary>
internal static class PlayerDataLocation
{
    /// <summary>The name of the portable player data folder.</summary>
    public const string FolderName = "PlayerData";

    /// <summary>The name of the folder inside the OS user data folder, used by older versions and the fallback.</summary>
    private const string UserFolderName = "EchoesOfTheShardveil";

    /// <summary>The folder inside PlayerData that holds saved decks.</summary>
    private const string DecksFolderName = "Decks";

    /// <summary>The file name of the single-player saved deck.</summary>
    private const string DeckFileName = "BiollanteSinglePlayer" + StarterDeckLoader.Extension;

    /// <summary>The file name the saved deck had before the Biollante rename, with the current extension.</summary>
    private const string PreviousDeckFileName = "AlphaSinglePlayer" + StarterDeckLoader.Extension;

    /// <summary>The file name older builds gave the single-player saved deck. Its content is the same.</summary>
    private const string OlderDeckFileName = "AlphaSinglePlayer.json";

    /// <summary>Chooses the PlayerData folder for this run and migrates an older saved deck into it, whether it was in an older folder or had the old .json name.</summary>
    /// <returns>The folder to use.</returns>
    public static PlayerDataFolder Resolve()
    {
        var userData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData,
            Environment.SpecialFolderOption.DoNotVerify);
        var folder = Resolve(Environment.ProcessPath, AppContext.BaseDirectory, userData, GetLegacyRoots(userData));
        if (folder.UsedFallback)
        {
            Console.Error.WriteLine($"PlayerData beside the game is not writable. Using {folder.Path}.");
        }
        return folder;
    }

    /// <summary>Chooses the PlayerData folder from explicit locations, so it can be tested.</summary>
    /// <param name="processPath">The path of the running executable, if known.</param>
    /// <param name="baseDirectory">The managed application's base directory, used when running under dotnet.</param>
    /// <param name="userDataRoot">The OS user data folder, such as LocalApplicationData.</param>
    /// <param name="legacyRoots">The folders older builds may have saved into, searched in order.</param>
    /// <returns>
    /// The folder to use, with an older saved deck copied in under the <c>.eotsdeck</c> name if one was found.
    /// </returns>
    public static PlayerDataFolder Resolve(string? processPath, string baseDirectory, string userDataRoot,
        IReadOnlyList<string> legacyRoots)
    {
        var beside = Path.Combine(GetPortableRoot(processPath, baseDirectory), FolderName);
        var folder = IsWritable(beside)
            ? new PlayerDataFolder(beside, UsedFallback: false)
            : new PlayerDataFolder(Path.Combine(userDataRoot, UserFolderName, FolderName), UsedFallback: true);
        // A deck in PlayerData comes first (the pre-Biollante .eotsdeck name, then the old .json name), then the older user folders.
        var legacy = legacyRoots.Select(root => Path.Combine(root, UserFolderName, DecksFolderName, OlderDeckFileName))
            .Prepend(Path.Combine(folder.Path, DecksFolderName, OlderDeckFileName))
            .Prepend(Path.Combine(folder.Path, DecksFolderName, PreviousDeckFileName))
            .FirstOrDefault(File.Exists);
        if (legacy is not null)
        {
            Migrate(legacy, DeckPath(folder.Path));
        }
        return folder;
    }

    /// <summary>
    /// Lists the folders where an older build may have saved a deck. Where LocalApplicationData points on macOS
    /// has varied between .NET versions, so the XDG data folder and Application Support are both searched.
    /// </summary>
    /// <param name="userDataRoot">The current LocalApplicationData folder.</param>
    /// <returns>The distinct candidate folders, most likely first.</returns>
    private static string[] GetLegacyRoots(string userDataRoot)
    {
        var home = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
        var roots = new List<string> { userDataRoot };
        if (home.Length > 0)
        {
            roots.Add(Path.Combine(home, ".local", "share"));
            roots.Add(Path.Combine(home, "Library", "Application Support"));
        }
        roots.Add(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData,
            Environment.SpecialFolderOption.DoNotVerify));
        return [.. roots.Where(root => root.Length > 0).Distinct(StringComparer.Ordinal)];
    }

    /// <summary>Gets the save path of the single-player deck inside a PlayerData folder.</summary>
    /// <param name="playerData">The PlayerData folder.</param>
    /// <returns>The full path of the saved deck file.</returns>
    public static string DeckPath(string playerData) =>
        Path.Combine(playerData, DecksFolderName, DeckFileName);

    /// <summary>
    /// Gets the folder PlayerData belongs in: beside the executable, or beside the .app bundle on macOS, because
    /// the bundle itself must not be written to.
    /// </summary>
    /// <param name="processPath">The path of the running executable, if known.</param>
    /// <param name="baseDirectory">The managed application's base directory, used when running under dotnet.</param>
    /// <returns>The folder that should contain PlayerData.</returns>
    public static string GetPortableRoot(string? processPath, string baseDirectory)
    {
        // Under "dotnet MyApp.dll" the process is dotnet itself, so use the DLL's directory instead.
        var directory = processPath is not null &&
            !string.Equals(Path.GetFileNameWithoutExtension(processPath), "dotnet", StringComparison.OrdinalIgnoreCase)
            ? Path.GetDirectoryName(processPath) ?? baseDirectory
            : baseDirectory;
        directory = directory.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);

        // A bundle is Name.app/Contents/MacOS/executable. PlayerData goes beside Name.app.
        var contents = Path.GetDirectoryName(directory);
        var bundle = contents is null ? null : Path.GetDirectoryName(contents);
        if (string.Equals(Path.GetFileName(directory), "MacOS", StringComparison.Ordinal) &&
            string.Equals(Path.GetFileName(contents), "Contents", StringComparison.Ordinal) &&
            bundle is not null && Path.GetFileName(bundle).EndsWith(".app", StringComparison.OrdinalIgnoreCase))
        {
            return Path.GetDirectoryName(bundle) ?? directory;
        }
        return directory;
    }

    /// <summary>Creates a folder if needed and checks that a file can be written in it.</summary>
    /// <param name="folder">The folder to test.</param>
    /// <returns>Whether the folder exists or was created, and accepts new files.</returns>
    private static bool IsWritable(string folder)
    {
        try
        {
            Directory.CreateDirectory(folder);
            var probe = Path.Combine(folder, Path.GetRandomFileName());
            using (new FileStream(probe, FileMode.CreateNew, FileAccess.Write, FileShare.None, 1,
                FileOptions.DeleteOnClose))
            {
            }
            return true;
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException or NotSupportedException)
        {
            return false;
        }
    }

    /// <summary>Copies a saved deck from an older location or name when the new one has none. The original is kept.</summary>
    /// <param name="legacyPath">Where older versions saved the deck.</param>
    /// <param name="targetPath">Where the deck is saved now.</param>
    private static void Migrate(string legacyPath, string targetPath)
    {
        if (!File.Exists(legacyPath) || File.Exists(targetPath))
        {
            return;
        }
        try
        {
            var directory = Path.GetDirectoryName(targetPath)!;
            Directory.CreateDirectory(directory);
            // Copy to a temporary name first, so a failure never leaves a half-written save at the real name.
            var temporaryPath = Path.Combine(directory, Path.GetRandomFileName());
            try
            {
                File.Copy(legacyPath, temporaryPath);
                File.Move(temporaryPath, targetPath);
            }
            finally
            {
                File.Delete(temporaryPath);
            }
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException)
        {
            // The old deck stays where it was. The player starts from the starter deck.
            Console.Error.WriteLine(error);
        }
    }
}
