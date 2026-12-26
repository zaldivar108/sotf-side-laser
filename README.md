# Side Laser

A mod for Sons of the Forest. Moves the pistol's laser sight from the top of the gun to its side, so it no longer covers the sights. The red dot still lands where the bullet goes.

## Requirements

- **Game:** Sons of the Forest on Steam. Made for in-game version 53951 (Steam build 20228174, December 2026). Other versions are not tested.
- **Mod loader:** [RedLoader](https://github.com/ToniMacaroni/RedLoader/releases/latest) 0.8.6. Its page lists [what it needs](https://github.com/ToniMacaroni/RedLoader#requirements): the .NET 6 Desktop Runtime and the Visual C++ Redistributable.
- **Other mods:** none.

## Install on Windows

1. Close the game. In Steam, right-click the game and choose Manage > Browse local files. This opens the game folder.
2. Extract `Redloader.zip` into the game folder, so that `_Redloader` is next to `SonsOfTheForest.exe`.
3. Start the game once, then close it. The first start can take several minutes.
4. Download `SideLaser-1.0.0.zip` from [Releases](https://github.com/zaldivar108/sotf-side-laser/releases/latest) and extract it into the game folder. You should then have `Mods\SideLaser.dll` and `Mods\SideLaser\manifest.json`.
5. Start the game. The mod is listed in the Mods menu.

## Install on Linux and Steam Deck (Proton)

**Not tested by us.** The launch option comes from [RedLoader's own Wine instructions](https://github.com/ToniMacaroni/RedLoader#dedicated-server-installation) for servers and a [GameServerKings guide](https://www.gameserverkings.com/knowledge-base/sons-of-the-forest/sons-of-the-forest-mods/) for Proton.

1. In Steam, open the game's Properties > General and set the launch options to:

   ```
   WINEDLLOVERRIDES="version=n,b" %command%
   ```

2. Follow the Windows steps above. File and folder names must keep their exact upper and lower case, so extract into the existing `Mods` folder.

## Uninstall

Close the game, then delete `Mods\SideLaser.dll` and the `Mods\SideLaser` folder.

## Client-side or co-op

- **Type:** client-side by design. It only moves the laser on the pistol you hold.
- **Co-op:** not tested. The mod sends nothing to other players.
- On someone else's server, ask the owner before you use mods.

## Compatibility

- Loads together with [Less Useless Flashlight (unofficial rebuild)](https://github.com/zaldivar108/sotf-less-useless-flashlight), which changes the pistol's flashlight.
- Do not combine it with another mod that moves weapon attachments.
- Loads in the same game as the other mods by [zaldivar108](https://github.com/zaldivar108?tab=repositories&q=sotf-).
- RedLoader mods only. BepInEx versions of this mod do not exist.

## Known bugs and limits

- None known.
- Not a bug: the pistol's attachment rail is about 4 mm higher than the sights, with or without this mod.
- A game update can break the mod until it is rebuilt.
- To report a problem, open an issue and describe what happened. The log is `_Redloader\Latest.log` in the game folder. Remove your Windows user name and save IDs before you share it.

## Settings

Open the mod's page in the in-game Mods menu, or edit `UserData\SideLaser.cfg` with the game closed.

- `enabled`: off puts the laser back on top.
- `side`: `Left` (default) or `Right`.
- `height_cm`, `distance_cm`, `forward_cm`: fine-tuning.

## Good to know

- The shotgun's laser is left as it is.
- Changes are in memory only. Saves are not touched.

## Test status

Version 1.0.0, tested on Windows 11. Tested in single player, and shots looked accurate.

## Build from source

You need the .NET SDK, and the game with RedLoader started at least once.

```
dotnet build SideLaser.csproj -c Release -p:GameDir="C:\path\to\Sons Of The Forest"
```

Tests: run `dotnet run` in the `tests` folder. They need .NET 10 but not the game.
