# Endgame Boss Mods (DBM-style, PoE 1)

One plugin for every endgame encounter. Auto-activates from `Area.Id`, confirms bosses by entity path, shows timers/callouts,
draws guide lines (player -> every attackable boss, player -> soak objects), danger circles (drowning orbs, orb fires, anomalies)
and records the whole fight for measuring.

## Files
| File | What |
|---|---|
| `MEASURED.md` | Generated report: every encounter, measured run data, skill ids, cooldowns (start here) |
| `BOSSES.md` | First wiki-based draft (damage multipliers, voice lines, guide summary) |
| `Data/bosses.json` | The database used by the plugin (skills, phases, hpTriggers, soakPaths, dangerPaths, measuredRun) |
| `Data/monsters.json` | Metadata paths + internal skill ids from the wiki |
| `Recordings/` (in `Plugins/Temp/EndgameBossMods/`) | `*.jsonl` raw fights, `*.summary.json` auto analysis |

## Status (2026-11-25)
Walkthrough done for the normal versions of Cortex, Elder, Sirus (partial), Shaper, Eater (partial), Exarch, Dread (partial), Fear (partial), Neglect (partial), Maven and for Uber Elder.
Not done yet: other ubers, Atziri, Conquerors, league bosses. See "Open items" below.

## Settings worth knowing
- `SnapshotIntervalMs` (100): fast sample rate once a boss is engaged; `PreFightIntervalMs` (1000) while walking to the boss.
- `SnapshotRadius` / `GroundObjectMaxDistance`: the larger of the two is used (255 recommended); `MaxSnapshotObjects` 400 for ubers.
- `UberMode`: auto / normal / uber. Uber Elder is detected by its area id (level 84), other ubers by area level >= 85 or their own area ids.
- `MarkKey` (F8): writes a marker with your position, boss skills and recent spawns.

## HUD (DBM style)
- **Title** (encounter, [UBER], recording state), green **ATTACK / NEXT** line, big flashing **centre alert** for the last called mechanic.
- **Timer bars** (shrinking, yellow < 5 s, red < 2 s): *cast timers* (skills with `castSec`, e.g. "memory game in 2.5s", doom phase 18 s, meteors 25 s),
  *cooldown timers* (skills with a measured `cooldownSec`, or learned from >= 2 casts, marked `~`) and *hp-threshold bars* that fill while the boss approaches a trigger (with a dps based ETA).
- Settings: `ShowBars`, `BarWidth`, `MaxBars`, `CalloutScale`, `HudX/HudY`.

## Manual boss / event scan (Delve architects, unknown bosses)
- **Hotkey `ScanKey` (F9)** or the *START boss scan* button in the plugin window: starts recording in ANY area (hideouts included), immediately at the fast sample rate. Press again to stop and write `*.summary.json`.
- In manual scan the bosses are: hostile Unique monsters, anything whose path contains *Architect* or *Boss*, and Rare monsters within `ManualScanRareRadius` (80) of you.
- Output: `manual_<AreaId>_<time>.jsonl` + `.summary.json` in the Recordings folder. Known encounters (in `bosses.json`) record automatically; the hotkey does nothing there.
- There is **no automatic scanning of unknown zones** any more: outside the arenas listed in `bosses.json` the plugin does nothing until you press the scan key.

## Per-boss display options & bar placement
- Plugin window -> pick the boss -> **Display for '<boss>'**: switch bars, immune countdown, hp bars, centre alerts, boss lines, soak lines and danger circles on/off for that boss only; each danger object and each ability (tab *Abilities*, column *Show*) can be hidden separately. Stored in `EncounterOptions` (JSON). Defaults come from `defaultOff` in `bosses.json` (Delve Kurgal: obelisk + target-marker circles and the Summon Obelisk bar are off by default).
- Bars: `BarsX` / `BarsY` (position as a fraction of the game window), `BarWidth`, `BarHeight`. While the plugin window is open sample bars are drawn so you can place them.
- **IMMUNE countdown**: when a boss that was attackable becomes immune the bar shows how long it stays so (measured `immuneWindows` in `bosses.json`; otherwise learned from earlier windows in the same fight; otherwise it counts up).

- **Test indicators** (like `/dbm test`): button in the plugin window or hotkey `TestKey` (F10) - a looping fake fight (title, ATTACK line, centre alert, timer bars, immune/hp bars) that works anywhere, so you can place/size everything; the real HUD is hidden while it runs.

## Stages, fight start, fight end
- **STAGE x/n + NEXT** line above the bars (from `stages` in `bosses.json`; a stage starts on a boss becoming attackable/immune for the n-th time, an entity spawning, or hp below a value). Timers of a finished stage disappear (a cooldown bar only shows after that skill was cast in the current stage).
- **FIGHT STARTS** bar (`introSec`): from the first boss being seen (it starts talking) until it can be attacked.
- **ENCOUNTER ENDED**: when every boss that was ever attackable is dead (and the last stage was reached) all bars/lines disappear, a green banner shows for 8 s. Resuming a fight after dying restarts the stage counter.

## Measured mechanics the code relies on
- Immunity buffs (an immune boss is NOT drawn as "ATTACK"): `hidden_monster`, `uber_elder_immune_buff`, `uber_shaper_immune_buff`, `shaper_immune`, `no_players_in_range_immunity`.
- Boss entities are matched with *contains* on the metadata path (the `@84` suffix is the monster level).
- Skills seen once only are probable matches - see `measured` flags.

## Open items
- Eater: real Doom spheres not identified yet (drowning orbs `ConsumeBossStalkerOrb` are).
- Sirus: 4-Sirus / 12-clone phase never seen (bosses died too fast): real-vs-clone attribute unknown.
- Dread: roses and rose-phase portals not identified (generic paths?).
- Exarch: Searing Runes not identified; Neglect: statue activation not measured; Fear/Neglect: long fights needed.
- Rolling meteor walls are `Effects/SleepableServerBeamEffect` (no line rendering yet).

## Help wanted: more fights, more data

This plugin is only as good as the measured data behind it, and every number in `Data/bosses.json` comes from recorded fights. I need **as many test runs as possible** - especially:
Dread / Neglect / Fear (uber), Eater, Exarch, Shaper, Sirus clone phase, the Nightmare maps (Abomination, Citadel, Fortress, Sanctuary), the Faridun boss and Delve bosses.

If you feel like it, run the plugin during your boss fights (recording is on by default) and, in the plugin settings -> **4. RECORDING**, press **"ZIP: summaries only (small)"** and send me the ZIP (Discord). Summaries contain only casts, timings, hp thresholds and spawns - no character or account names. Totally optional :)
