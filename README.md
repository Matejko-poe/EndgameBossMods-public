# Endgame Boss Mods

A DBM-style boss helper for **Path of Exile 1 (3.30)**, built as an [ExileApi](https://github.com/exApiTools/ExileApi) plugin.
It activates by itself when you enter an endgame boss arena and shows what is happening and what is coming next:

- **Stage line** (`STAGE x/n` + `NEXT`), **fight-start countdown** and **timer bars** (cast timers, reliable cooldowns, immunity windows, hp-threshold bars)
- **Centre alerts** (the big flashing banner) for the mechanic that was just cast or is about to happen
- **Guide lines** to every boss you can attack *right now* (real Sirus among clones, Elder vs Shaper, ...) and to soak objects (Dread roses, Eater spheres) - in the world and on the map
- **Danger markers** for floor hazards (circles for hazards that are about to hurt, small dots for objects that are already active) and **projectile prediction**: where bombs/meteors will land and which lane fireballs fly along (read from the projectile's travel target)
- A built-in **fight recorder** (100 ms snapshots) that is used to measure everything in the database

Every number in `Data/bosses.json` comes from recorded fights (or, where marked, from the wiki). If a timing is random, the plugin does not pretend otherwise: uncertain "next cast" timers are hidden by default.

## Supported encounters

| Area | Encounters |
|---|---|
| Pinnacle bosses | Maven, The Eater of Worlds, The Searing Exarch, Sirus, The Shaper, The Elder, Venarius/Cortex, Incarnations of Dread / Fear / Neglect |
| Uber versions | Uber Elder, uber Sirus, Maven, Cortex, Dread, Neglect (area level 85 or their own area ids) |
| Nightmare maps | Ziggurat (Catarina - measured), Abomination, Citadel, Fortress, Sanctuary (wiki based, not measured yet) |
| League / Delve | Faridun boss (Saresh), Delve bosses Kurgal and Aul (attach automatically), any other boss via the manual scan key |

Maven's *memory game tile helper* is a different plugin (**SimonSaysWhat**) and is not replaced by this one - use both.

## Install

This is a source plugin - there is no ready-made package.
1. Download the repository (**Code -> Download ZIP** on GitHub, or `git clone`).
2. Copy the `EndgameBossMods` source folder into `Plugins/Source/` of your ExileApi (the folder with `EndgameBossMods.csproj` and `Data/`).
3. Start / reload ExileApi - it compiles the plugin. Open the plugin settings once; everything works with the defaults.

Manual build: `dotnet build -c Release -p:exapiPackage="<folder containing ExileCore.dll>"` (target `net10.0-windows`).

## Settings window

The settings are grouped into coloured, collapsible sections:

| Section | What it contains |
|---|---|
| 1. DISPLAY | what is shown, *Hide uncertain timers* (on by default) |
| 2. LAYOUT + TEST | position/size of bars, title and the centre alert; **preview / test of any boss** with its real timers (hotkey `F10`) |
| 3. LINES + MAP | guide lines, danger circles/dots, colours |
| 4. RECORDING | recorder settings, *Open recordings folder*, **ZIP: summaries only / everything** |
| 5. MANUAL SCAN | `F9` scan for bosses that are not in the database |
| 6. DEBUG | optional on-screen debug lines |
| 7. ENCOUNTERS | per-boss data (abilities, phases, measured values) and per-boss / per-ability display toggles |

## Reliable vs. random timers

"Next: <skill>" bars count down from the last cast of a skill to its measured gap. A skill is only trusted (`timing: fixed`) when at least 70 % of its measured gaps are within +-15 % of the median. Everything else is `variable` or `unknown` and is hidden unless you switch *Hide uncertain timers* off. Alerts and cast timers triggered by a real cast are always shown.

## Help wanted: more fights, more data

This project is only as good as the measured data behind it. **I need as many test runs as possible**, especially:
Dread / Neglect / Fear (uber), Eater, Exarch, Shaper, Sirus clone phase, the Nightmare maps (Abomination, Citadel, Fortress, Sanctuary), the Faridun boss and Delve bosses.

If you feel like it: run the plugin during your boss fights (recording is on by default), open the plugin settings -> **4. RECORDING**, press **"ZIP: summaries only (small)"** and send me the ZIP (Discord). Summaries contain only casts, timings, hp thresholds and spawns - no character or account names. Totally optional :)

## Documentation

- [`ASSUMPTIONS.md`](ASSUMPTIONS.md) - how detection, stages and timers work and **how to measure and compute new data**
- `Data/bosses.json` - the database (skills, phases, stages, immunity windows, hazards, `measuredRun` notes)
- `Data/monsters.json` - metadata paths and internal skill ids from the wiki
- `MEASURED.md`, `BOSSES.md` - older generated / draft reports (kept for reference, the JSON is authoritative)

## Status

Measured so far (2026-11): Maven (normal + uber), Sirus (normal + uber), Uber Elder, Cortex (uber), Dread (uber), Neglect (uber, short), Catarina/Ziggurat, Saresh, Kurgal, Aul, Shaper, Elder, Exarch, Eater, Fear (partial).
Open items: Dread rose confirmation in game (red/blue unique monsters), Eater's real Doom spheres, Sirus clone phase, Exarch runes, Cortex skull/void-sand hazards, Nightmare maps other than Ziggurat.

## Credits

Boss logs and hazard/entity findings (Dread roses, Eater doom spheres, Delve boss visuals) were shared by **syrairc** (https://github.com/syrairc/BossMods) - thank you! Only facts (entity paths, constants) were taken; the code is independent.
