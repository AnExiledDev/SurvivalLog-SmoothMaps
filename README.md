# Smooth Maps

Keeps the explore map and the contact map smooth.

Survival Log stops time when you open a map, and shows a still picture of the world behind it. A mod that keeps time running on the map brings the whole world back, drawn at full rate behind a map that covers it. [Time Control](https://www.nexusmods.com/survivallog/mods/47) does this when its `PauseInOtherMenus` setting is off. On a laptop or a busy graphics card that leaves too little for the map itself, and the map stutters. Smooth Maps keeps the still picture there while time runs, as the game does behind the bag, the stove and most other screens.

If time stops when you open a map, the game already does this and you don't need this mod.

## Features

- **Smooth maps**: while the explore map or the contact map is open, the world behind it stays a still picture, even when time is running.
- **Back to normal when it closes**: the world moves again as soon as the map closes.
- **Map timings in the log**: each time a map closes, the log gets one line with how smooth it was.

Smooth Maps adds nothing to your save and does not edit game files. You can remove it at any time.

On Mod Manager's Mods screen, the settings show in English, Chinese, Korean, Japanese, Russian, French and Spanish. Korean, Japanese, Russian, French and Spanish are machine translations and need Exiled's Toolkit 0.47.0 or later (0.53.1 for Spanish). The game has no French pack, so to get French, pick it in the Toolkit's `Language` setting.

## Requirements

- Survival Log 1.2.24806. Built for this version. A game update can break it until the mod is updated.
- The [BepInEx Pack for Survival Log](https://www.nexusmods.com/survivallog/mods/12), the BepInEx 6 (IL2CPP) build for the game.
- [Exiled's Toolkit](https://github.com/AnExiledDev/SurvivalLog-ExiledToolkit) 0.19.0 or newer. Smooth Maps does not load without it. The Toolkit is what makes a setting you change on the Mod Manager's Mods screen apply right away, without a restart.
- Optional: [Mod Manager](https://www.nexusmods.com/survivallog/mods/73). With it, you can change every setting in game on its Mods screen and see what each one does, without opening the config file.

## Install

1. Install the [BepInEx Pack for Survival Log](https://www.nexusmods.com/survivallog/mods/12) (if no other mods were installed before, start the game once so BepInEx finishes setup, then quit).
2. Install Exiled's Toolkit. Download `ExiledToolkit-x.y.z.zip` from [its latest release](https://github.com/AnExiledDev/SurvivalLog-ExiledToolkit/releases/latest) or from [Nexus Mods](https://www.nexusmods.com/survivallog/mods/61), and extract it into the game folder (the folder with `SurvivalLog.exe`).
3. Download `SmoothMaps-x.y.z.zip` from the [latest release](https://github.com/AnExiledDev/SurvivalLog-SmoothMaps/releases/latest).
4. Extract the zip into the game folder (the folder with `SurvivalLog.exe`). It holds a `BepInEx` folder, so the DLL lands in the right place. When asked, merge the folders. The result should be:
   `C:\Program Files (x86)\Steam\steamapps\common\Survival Log\BepInEx\plugins\SmoothMaps.dll`

## Uninstall

Delete `SmoothMaps.dll` from the `BepInEx\plugins` folder. For a clean slate, also delete `BepInEx\config\com.dev.survivallog.smoothmaps.cfg`.

## Configuration

Settings live in `BepInEx\config\com.dev.survivallog.smoothmaps.cfg`, created the first time the game starts with the mod. See [CONFIG.md](CONFIG.md) for every setting. A change takes effect at once.

## Troubleshooting

Built against BepInEx `6.0.0-be.788`.

Check `BepInEx\LogOutput.log` for `Smooth Maps 0.1.5 started`. Each time you open a map, a `map opened` line follows, and when you close it, a `map closed` line shows the average frames per second, the slowest frame, and how much of the time the world behind the map was a still picture (`world frozen`).

## Feedback and bug reports

Found a bug, have an idea, or something feels off? Come say hi in the [unofficial modding Discord for Survival Log](https://discord.gg/pDrQtqbZgb). When reporting a bug, attach `BepInEx\LogOutput.log`.

To reach me directly, message `exiled.dev` on Discord. You can find me in the [unofficial modding Discord](https://discord.gg/pDrQtqbZgb) and the [official Survival Log Discord](https://discord.gg/MZGg4gQAUe). I'm also on X as [@AnExiledDev](https://x.com/AnExiledDev).

## Build

This is a BepInEx 6 IL2CPP plugin. It compiles against BepInEx, the game's IL2CPP interop assemblies and Exiled's Toolkit, so a game install with BepInEx set up and started once is required. Those assemblies are not part of this repo. The .NET 8 SDK is required.

```
dotnet build src/SmoothMaps -c Release -p:GameDir="C:\path\to\Survival Log" -p:ToolkitDll="C:\path\to\ExiledToolkit.dll"
```

`GameDir` is the game folder and `ToolkitDll` is a built `ExiledToolkit.dll`. The output DLL is at `src\SmoothMaps\bin\Release\SmoothMaps.dll`.

The unit tests need nothing from the game:

```
dotnet test tests/SmoothMaps.Tests
```

## License

MIT. Copyright (c) 2026 AnExiledDev. See [LICENSE](LICENSE).
