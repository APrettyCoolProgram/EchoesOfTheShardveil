<div align="center">

  <img src=".github/logo/EotS.png" alt="Echoes of the Shardveil">

  <br>
  <br>

  ![RELEASE](https://img.shields.io/badge/Version-0.0--biollante.03-teal)&nbsp;
  ![LICENSE](https://img.shields.io/badge/License-Apache-blue)&nbsp;
  ![Platform](https://img.shields.io/badge/Platform-Windows%20%7C%20MacOS-lightgrey)&nbsp;

</div>

---

Echoes of the Shardveil is an early-development digital collectible card game set across multiple worlds. The current desktop build supports single-player card duels against a computer opponent and a deckbuilder for assembling, saving, and playtesting decks. Dungeon crawling and visual novel elements are planned.

![Main menu mural showing four duels across a haunted forest, a ruined castle, a moonlit keep, and a modern city](src/EchoesOfTheShardveil.Desktop/Content/MainUI-FourWorlds.png)

## The world of Echoes of the Shardveil

Over the course of a generation, the Fracture connected once-separate worlds. The Shardveil now allows travel between them, and a process called the Sameining blends their ecosystems and even their laws of nature. The Menders seek to restore the worlds, while the Shatterers see opportunity in widening the rifts. [Read about the Shardveil](docs/lore/biollante/world/Shardveil.md).

- **Necroforest.** The wizard Mordenhalden defends the forest and still believes his former apprentice Shegobeth can be redeemed. [Explore Necroforest](docs/lore/biollante/world/Necroforest.md).
- **Kingdom of Cravenwest.** Sir Rodrick the Fearless defends King Earle’s realm against Abbazagorath, an ancient dragon from a volcanic lair. [Explore Cravenwest](docs/lore/biollante/world/KingdomOfCravenwest.md).
- **Gracklecote.** Count Vorhees and his golden retriever, Jeffery, defend settlements that keep their lights burning while the werewolf Dronningen rallies the clans to spread the Darkness. [Explore Gracklecote](docs/lore/biollante/world/Gracklecote.md).
- **Beacon City.** Lady Light leads the Hammers of Justice against Machete, whose members include Plaguebringer. [Explore Beacon City](docs/lore/biollante/world/BeaconCity.md).

The [game bible](docs/lore/biollante/game_bible.md) has more on the setting, its characters, and the connections between worlds.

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

The build copies the game's `AppData` directory (rules data from Core plus the app's own data) alongside the executable. Keep that directory with the game if you move the build output.

## Repository layout

| Path | Contents |
| --- | --- |
| [Core](src/EchoesOfTheShardveil.Core/) | Deterministic duel rules and card behavior |
| [Desktop](src/EchoesOfTheShardveil.Desktop/) | MonoGame app, screens, input, rendering, and data loading |
| [Rules data](src/EchoesOfTheShardveil.Core/AppData/) | Card sets, starter decks, format rules, keywords, and abilities |
| [AppData](src/EchoesOfTheShardveil.Desktop/AppData/) | Match setup, tutorials, board help, and character art |
| [Tests](src/EchoesOfTheShardveil.Tests/) | xUnit v3 tests run through Microsoft.Testing.Platform |

The [making of alpha.02](docs/making-of/alpha-02/README.md) documents the history, gameplay, architecture, interface, and artwork of that snapshot. [AGENTS.md](AGENTS.md) describes the repository's development conventions.

## License

[Apache License 2.0](LICENSE).
