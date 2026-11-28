// 261128_code
// 261128_documentation

using EchoesOfTheShardveil.Core;

namespace EchoesOfTheShardveil.Desktop;

/// <summary>Exposes the active desktop match format.</summary>
internal static class MatchFormats
{
    private static readonly Lazy<DuelFormat> CurrentFormat = new(() => FormatLoader.Load(MatchSetup.Current.Format));

    /// <summary>Gets the limits used by the current matchup and deckbuilder.</summary>
    public static DuelFormat Active => CurrentFormat.Value;
}
