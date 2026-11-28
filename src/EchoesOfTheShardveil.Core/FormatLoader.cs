// 261128_code
// 261128_documentation

namespace EchoesOfTheShardveil.Core;

/// <summary>Loads match limits from a format file in AppData.</summary>
public static class FormatLoader
{
    /// <summary>The file extension of every rule file. The content is JSON.</summary>
    public const string Extension = ".eotsrule";

    /// <summary>Reads and validates a duel format.</summary>
    /// <param name="reference">The AppData-relative path of the format file, such as <c>Rule/AlphaFormat.eotsrule</c>.</param>
    /// <returns>The validated duel format.</returns>
    /// <exception cref="InvalidDataException">
    /// The reference does not end in <c>.eotsrule</c>, or the reference or file content is invalid, or a limit is out of range.
    /// </exception>
    /// <exception cref="IOException">The file cannot be read.</exception>
    public static DuelFormat Load(string reference)
    {
        if (!reference.EndsWith(Extension, StringComparison.Ordinal))
        {
            throw new InvalidDataException($"Format file '{reference}' must end in {Extension}.");
        }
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
