<div align="center">

  <img src=".github/logo/EotS.png" alt="Repository Template">

  ![RELEASE](https://img.shields.io/badge/Release\/Version-YY.MM.0.0-teal)&nbsp;
  ![STAGE](https://img.shields.io/badge/ALPHA/BETA-red)&nbsp; <!-- Alpha = Red, Beta = Yellow, Stable = Green -->
  ![LICENSE](https://img.shields.io/badge/License-Apache-blue)&nbsp;
  ![Build](https://img.shields.io/badge/Build-Passing-brightgreen)
  ![Platform](https://img.shields.io/badge/Platform-Windows%20%7C%20MacOS%20%7C%20Linux-lightgrey)&nbsp;

</div>

# Echoes of the Shardveil

Echoes of the Shardveil is an early-alpha digital collectible card game set across multiple worlds. The current desktop build supports single-player card duels against a computer opponent and a deckbuilder for assembling, saving, and playtesting decks. Dungeon crawling and visual novel elements are planned.

![Main menu mural showing four duels across a haunted forest, a ruined castle, a moonlit keep, and a modern city](src/EchoesOfTheShardveil.Desktop/Content/MainUI-FourWorlds.png)

## Play a duel

Choose **Single player** from the main menu to start a duel. Play Units, Spells, and Relics, and feed a card from your hand into the Well to build up the energy you can spend each turn. The board tutorial walks through the opening turns.

Choose **Deckbuilder** to browse cards, build a deck, and playtest it against the computer. Save a completed deck to use it in Single player.

## Build and run from source

The project uses C# 15, .NET 11, and MonoGame DesktopGL. Install the .NET SDK specified in [src/global.json](src/global.json). The desktop targets are Apple Silicon macOS and x64 Windows 11.

From the repository root, run these commands in a shell or PowerShell:

```sh
cd src
dotnet build EchoesOfTheShardveil.slnx
dotnet test
dotnet run --project EchoesOfTheShardveil.Desktop
```

The build copies the game's `AppData` directory alongside the executable. Keep that directory with the game if you move the build output.

## Repository layout

| Path | Contents |
| --- | --- |
| [Core](src/EchoesOfTheShardveil.Core/) | Deterministic duel rules and card behavior |
| [Desktop](src/EchoesOfTheShardveil.Desktop/) | MonoGame app, screens, input, rendering, and data loading |
| [AppData](src/EchoesOfTheShardveil.Desktop/AppData/) | Card sets, decks, rules, tutorials, and character art |
| [Tests](src/EchoesOfTheShardveil.Tests/) | xUnit v3 tests run through Microsoft.Testing.Platform |

The [making of alpha.02](docs/making-of/alpha-02/README.md) documents the history, gameplay, architecture, interface, and artwork of that snapshot. [AGENTS.md](AGENTS.md) describes the repository's development conventions.

## License

[Apache License 2.0](LICENSE).
