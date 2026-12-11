# IV Brawl

![IV Brawl](images/header.jpg)

GTA IV-style fist fights and slow-motion moments for **GTA V Enhanced** on PC. Punches make people stumble and fall, they stand and fight back, and knocking someone out gives a split-second of slow motion. There is also a Max Payne 3-style kill cam: when your gun first hits someone, the view can cut to a slow-motion camera that you control.

It is one script and one settings file, and it doesn't change any of the game's own files.

![Features](images/features.jpg)

## Requirements

- GTA V Enhanced (PC), **Story Mode only**
- [Script Hook V](http://www.dev-c.com/gtav/scripthookv/) (Enhanced build)
- [Script Hook V .NET Enhanced](https://github.com/Chiheb-Bacha/ScriptHookVDotNetEnhanced)

Turn off BattlEye in the Rockstar Launcher's game settings before playing modded, and never use mods in GTA Online. Doing that can get your account banned.

Tested on the Steam version of GTA V Enhanced with an Xbox controller.

## Installing

1. Install Script Hook V and Script Hook V .NET Enhanced if you haven't already.
2. Download **[IVBrawl_v11.zip](https://github.com/HerbalZebra/IVBrawl/raw/main/download/IVBrawl_v11.zip)**.
3. Extract the `scripts` folder into the game folder, next to `GTA5_Enhanced.exe`. You should end up with `scripts\IVBrawl.3.cs` and `scripts\IVBrawl.ini`.
4. Start the game in Story Mode.

To uninstall, delete `IVBrawl.3.cs` and `IVBrawl.ini` from `scripts`.

## What it does

### Fist fights

- Each punch has a chance to make the other person stumble or knock them down. The chance of a knockdown rises as they get hurt.
- You can be staggered and knocked down too.
- People stand and fight you properly instead of running off. Badly hurt people may give up and run.
- When your punch knocks someone out, the game drops into slow motion for a second with a camera jolt.
- Story mission characters keep their normal behaviour (they can still stagger).

### Kill cam

| Controller | Action |
|---|---|
| RT | Keep shooting the body |
| Right stick up / down (hold) | Faster / slower; let go to return to normal slow motion |
| Left stick | Swing the camera around the body, raise or lower it |
| B | Exit the cam |

- It starts on your first gun hit on someone, with a 1 in 4 chance.
- The camera is fixed to one side of the target, a little above.
- It stays on until you press B.

## Settings

Everything is in `scripts\IVBrawl.ini`, with a comment above each line. Press **Insert** in game to reload the script after changing anything. The main ones:

| Section | Setting | Default | What it does |
|---|---|---|---|
| `[Damage]` | `PlayerPunchDamage` | 1.0 | Lower for longer fights, higher for harder punches |
| `[NPCReactions]` | `StaggerChance` / `KnockdownChance` | 0.35 / 0.12 | How often your punches stagger or floor people |
| `[PlayerReactions]` | `StaggerChance` / `KnockdownChance` | 0.20 / 0.06 | How often you get staggered or floored |
| `[Behaviour]` | `HurtNPCGiveUpChance` | 0.35 | Chance a badly hurt person runs off |
| `[KnockoutMoment]` | `Enabled` / `Chance` | true / 0.6 | The slow-motion knockout moment |
| `[LastKillCam]` | `Enabled` / `Chance` | true / 0.25 | The kill cam and how often it starts |
| `[MaxPayneKillCam]` | `Enabled` | true | Makes the kill cam interactive (RT, sticks, B) |

## How it works

`IVBrawl.3.cs` is a C# script that Script Hook V .NET compiles when the game starts, so you can read every line of it. It only uses the game's own script functions: no new animations, no replaced game files, no memory patching and no network code.

## Repository layout

- `download/` - ready-to-use zip for players
- `scripts/` - the script and its settings, in the same layout as the game folder
- `images/` - artwork for this page

## Credits

Grand Theft Auto V is by Rockstar Games. This is an unofficial fan mod, not connected with Rockstar Games or Take-Two Interactive, and it contains no game files. Made with AI assistance (Claude).

## Changelog

- **v11** - First public release.
