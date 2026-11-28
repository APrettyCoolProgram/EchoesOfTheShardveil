// 261128_code
// 261128_documentation

namespace EchoesOfTheShardveil.Core;

/// <summary>Loads match limits from a format file in AppData.</summary>
public static class FormatLoader
{
    /// <summary>Reads and validates a duel format.</summary>
    /// <param name="reference">The AppData-relative path of the format file, such as <c>Rule/AlphaFormat.json</c>.</param>
    /// <returns>The validated duel format.</returns>
    /// <exception cref="InvalidDataException">The reference or file content is invalid, or a limit is out of range.</exception>
    /// <exception cref="IOException">The file cannot be read.</exception>
    public static DuelFormat Load(string reference)
    {
        var path = AppDataJson.ResolveReference(reference);
        try
        {
            return AppDataJson.Load<DuelFormat>(path);
        }
        catch (ArgumentOutOfRangeException error)
        {
            throw new InvalidDataException($"Invalid match limit in '{path}': {error.Message}", error);
        }
    }
}
