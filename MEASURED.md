# Measured encounter data (generated from Data/bosses.json)

Generated 2026-11-25 after the live walkthrough (normal versions + Uber Elder). `measured: yes` = seen in a recording; others are wiki values or guesses.

## Status

| Encounter | Walkthrough done | Skills measured | Skills in DB |
|---|---|---|---|
| The Maven | yes | 6 | 14 |
| The Searing Exarch | yes | 5 | 7 |
| The Eater of Worlds | yes | 4 | 8 |
| Sirus, Awakener of Worlds | yes | 5 | 12 |
| The Shaper | yes | 7 | 9 |
| The Elder | yes | 2 | 9 |
| Uber Elder (Shaper + Elder) | yes | 13 | 16 |
| Venarius - Cortex (and Replica Cortex) | yes | 6 | 15 |
| Incarnation of Neglect | yes | 6 | 8 |
| Incarnation of Fear | yes | 4 | 8 |
| Incarnation of Dread | yes | 6 | 8 |
| Atziri / Uber Atziri | no | 0 | 0 |
| Kurgal, the Blackblooded (Delve: Lich's Tomb) | yes | 7 | 10 |

## The Maven

- Arena: Absence of Mercy and Empathy | area ids: MavenBoss
- HP triggers: @67% MAVEN P2; @34% MAVEN P3; @1% FINAL PHASE

**Measured run**

- `date`: "2026-11-25"
- `areaLevel`: 84
- `uber`: false
- `recordings`: ["maven_20261125_161004 (124s: Maven p1, nucleus 1, Maven p2, nucleus 2, Maven p3 start)", "maven_20261125_161210 (74s: Maven p3, nucleus 3, Enraged final until player death)", "maven_20261125_161326 (26s: final phase, boss dead)"]
- `note_instance`: "Player died twice; the instance kept the boss state each time (hp resumed)."
- `sequence`: "Maven p1 -> Nucleus (100->67) -> Maven p2 -> Nucleus (67->34) -> Maven p3 -> Nucleus (33->1) -> Maven Enraged (final, entity TheMavenEnraged_)"
- `windows_sec`: {"maven_p1": [15.3, 22.5], "nucleus_1": [36.6, 41.7], "maven_p2": [60.8, 72.8], "nucleus_2": [86.8, 94.8], "maven_p3_start": 119.7, "maven_p3_to_nucleus_3_run2": [0.0, 10.7], "nucleus_3": [24.7, 29.7], "enraged_final": [32.2, "dead 11.7s in run 3"]}
- `reliableCues`: ["TeleportMavenToCentre fires when the Nucleus window ends; MavenMemoryGame* follows exactly +2.5s later (41.7->44.2, 94.8->97.3) - memory game cue.", "Final phase: TeleportMavenToCentre 29.7 -> MavenRotatingBeams at +2.5s (32.2), MavenMemoryGame3 at 39.7.", "Nucleus becomes attackable ~3.0s after MavenBrainChargeBeam (33.5->36.6, 83.8->86.8).", "MavenBrainProjectileBlast fires at the very start of every Maven phase (20.3, 60.9, 119.8)."]
- `nucleusRotationPhase1`: ["ProjectileBlast", "IonCannon (+7.2s)", "ChargeBeam (+6.0s)", "window +3.0s"]
- `nucleusRotationPhase2`: ["ProjectileBlast", "SmallProjectileBarrage +3.0s", "BeamBlast +4.1s", "LargeProjectileBarrage +4.0s", "IonCannon +5.8s", "ChargeBeam +6.0s", "window +3.0s"]
- `notes`: ["Boss killed very fast: Maven phases lasted 7.2s, 12.0s, 10.7s - few Maven-only skills were seen.", "Memory game tile logic is already handled by the SimonSaysWhat plugin (reveal_platform)."]

| Skill | Game skill id | CD s | Cast s | Measured | Note |
|---|---|---|---|---|---|
| Tri-Beam Claws | MavenEASLaserBarrage |  |  | yes | 2 sets of 3 lasers sweep in opposite directions. Dodge between/over. |
| Cascade of Pain / Frost Projectiles | MavenEASCannon |  |  | no | 5 sequential piercing ice balls. Sidestep. |
| Collapse Volatiles | MavenCollapseVolatiles |  |  | no | All Volatile Orbs turn purple and chase you, then explode. Keep moving. |
| Memory Game | MavenMemoryGame* | 60 |  | yes | Maven goes invulnerable in the centre; flashes Left/Right/Top. Then repeat the order by stepping on the sectors. Pattern never goes bottom-r |
| Memory Game Blast |  |  |  | no | Expanding circle fills the arena; wrong tile accelerates it. Finishing = explosion unless you are on the correct sector. |
| Circle Slam | MavenEASCircleSlam |  |  | no | Small AoE, 3-6 huge ele hits, ignores block/dodge. Leave the marker. |
| Brain Blast (Nucleus) | MavenBrainBeamBlast |  |  | no | Arena-wide explosion; run to one of the two small side platforms before 'Space aligns.' |
| Brain Beam (Nucleus) | MavenBrainChargeBeam |  |  | no | Two beams rotate from the side platforms. Touch = -10% max ele res + no recovery 10s. |
| Summon Bosses (Nucleus) |  |  |  | no | Endless map bosses summoned. Focus the Nucleus. |
| Brain Beam 2 (final) | MavenRotatingBeams |  |  | yes | 5 rotating beams, each with a gap that moves up/down. Cannot be leap-slammed. |
| Gravity Wells |  |  |  | no | Ground hazards; removed between phases (uber: persist whole fight). |
| Maven teleports to centre (memory game in 2.5s) | TeleportMavenToCentre |  | 2.5 | yes | TeleportMavenToCentre; MavenMemoryGame* fires exactly 2.5s later. |
| Sun / Super Fire Projectile | MavenSuperFireProjectile |  |  | yes | MavenSuperFireProjectile (uber: +4 projectiles). |
| Nucleus: Charge Beam (window in 3s) | MavenBrainChargeBeam |  | 3.0 | yes | MavenBrainChargeBeam; the Nucleus becomes attackable ~3.0s later. |

## The Searing Exarch

- Arena: Absence of Patience and Wisdom | area ids: MapWorldsPrimordialBoss3
- Avoid objects (dangerPaths): CleansingFireWallMarker
- HP triggers: @33% METEOR WALLS; @17% METEOR WALLS

**Measured run**

- `date`: "2026-11-25"
- `areaLevel`: 84
- `uber`: false
- `recordings`: ["exarch_20261125_155218 (100 -> 33%, meteors #1)", "exarch_20261125_155315 (33 -> 16%, long: ~46s of normal skills, meteors #2)", "exarch_20261125_155434 (16 -> 0, dead)"]
- `arenaCentreGrid`: [253, 253]
- `fireWallMarkers`: "Metadata/MiscellaneousObjects/PrimordialBosses/CleansingFireWallMarker - 6 fixed markers on a ring around the centre ((115,253) (395,253) (375,129) (253,115) (129,129) (253,395))"
- `rollingMeteorsPhase`: {"startHpPct": [33.2, 17.0], "durationSec": [25.3, 25.3], "startSkill": "CleansingFireWall3 (fires ~0.9s before the boss becomes untargetable)", "walls": "Effects/SleepableServerBeamEffect entities (appear only in this phase, ~67 snapshot hits/s)"}
- `rotationSec`: {"cycle": 24.2, "pattern": "Lantern at t, Wall at t+6.5, Push at t+8.5 (Wall->Push always 1.9-2.0s); Bug Barrage every ~12.9s (11.2-14.1); Dash Slash irregular (3-3.5s..14s)"}
- `notes`: ["The boss instance persisted across three re-entries: hp 33.2 -> 16.4 -> 0 (each entry resumed with the previous hp). Plugin simply started a new recording each time.", "Meteor phase triggered at hp 33.2 and ~17-22 - the 66% threshold was not seen because the first 100->33% drop was a single burst.", "Searing Runes were NOT identified (no distinct entity path found).", "Uber (5 skill difference) not measured."]

| Skill | Game skill id | CD s | Cast s | Measured | Note |
|---|---|---|---|---|---|
| Dash Slash | DTTCleansingBossDashSlash |  |  | no | Dashes through you. |
| Flame Wall | SummonMovingFlameWall | 24.1 |  | yes | Long wall of fire placed. |
| Push Flame Wall | PushMovingFlameWall |  | 1.9 | yes | Existing wall moves in a straight line away. |
| Mortar | EASCleansingBossBugBarrage | 12.9 |  | yes | Channelled fire salvo that can turn while casting. |
| Lantern Explosion | EASCleansingBossMurderLantern | 24.2 |  | yes | Very large fire AoE, bypasses block/dodge/suppress. Indicator slightly larger than the hit. |
| Fires of a Thousand Suns / Rolling Meteors | CleansingFireWall3 |  | 25.3 | yes | Boss invulnerable. 4-16 lines of meteors; each line has a gap. Teleports pass through. Always ignites. |
| Searing Rune |  |  |  | no | Moving rune tiles: fire DoT + no recovery; Cauterised Flesh -5% max fire res, travel CD slower. |

## The Eater of Worlds

- Arena: Absence of Symmetry and Harmony | area ids: MapWorldsPrimordialBoss4
- Avoid objects (dangerPaths): ConsumeBossStalkerOrb
- HP triggers: @66% DOOM PHASE

**Measured run**

- `date`: "2026-11-25"
- `areaLevel`: 84
- `uber`: false
- `arenaCentreGrid`: [322, 278]
- `timeline_sec_from_area_enter`: {"boss_attackable": 15.6, "orb_wave_1_3orbs": 32.2, "doom_phase_boss_untargetable": 61.5, "orb_wave_2_4orbs": 62.2, "doom_channel_skill_DoLiterallyNothing": "64.3-75.7 (x5)", "bonked_at_end_of_doom": 79.1, "boss_attackable_again": 79.9, "orb_wave_3_6orbs": 92.2, "dead": 92.4}
- `doomPhase`: {"startHpPct": 67.7, "durationSec": 18.4, "bossHpFrozen": true, "bossPositionGrid": [322, 278]}
- `stalkerOrbs`: {"entity": "Metadata/Monsters/ConsumeBossStalkerOrb@84 (monster entity, CurHP 3843 -> 0)", "spawn": "ring around the arena centre, radius ~100 grid, static (anim Idle), spawned every 30s: 3 orbs @32.2s, 4 @62.2s, 6 @92.2s", "state": "CurHP becomes 0 when handled by the player (wave 1 at ~56.7-57.8s, wave 2 at 85.4-87.6s)", "interpretation": "CORRECTED by the player: these are the Drowning Orbs (avoid, do not stand in them). Supporting data: they drift slowly (0.06-0.3 grid/s) and spawn every 30s. They go to CurHP 0 when killed/expire."}
- `otherObjects`: {"Monsters/Daemon/Augury/LightningOrbsObjectPinnacle": "3 spawns near the arena centre, life 9.7 / 5.8 / 4.2 s (candidate: Doom Laser marker or Drowning Orb source)"}
- `notes`: ["F8 marks written at 65.2s (player at grid 278/264, boss at 322/278).", "Boss was killed in the second sphere wave window; second doom phase (expected ~33% hp) was not seen."]
- `doomSpheresNote`: "The real Doom spheres were NOT identified: recording radius was 120 grid from the player (objects first logged only within 150) while the sphere ring is ~100 around the arena centre, so they were probably out of range. Defaults raised to 250; rerun to capture them."

| Skill | Game skill id | CD s | Cast s | Measured | Note |
|---|---|---|---|---|---|
| Basic attack (tentacles) |  |  |  | no | Tentacles spawn under player. |
| Sphere Slam | DTTConsumeBossDashSlam |  |  | no | Glides to you, channels big sphere ~2s then slams. Often repeats once. Very high dmg. |
| Tentacles Slam | EASConsumeBossOmegaTentacles | 22.9 |  | no | Delayed tentacle slam in a direction. |
| Lightning Beam | GSConsumeBossDisintegrateBeam | 15 |  | yes | ~1s channel then shocking beam; sidestep. |
| Doom Phase | DoLiterallyNothing |  | 18.4 | yes | Boss in centre channels Doom Laser (stacks 'Inescapable Doom' dmg-taken debuff). Stand inside the ring of each purple sphere until it glows. |
| Ultimate Slam | EASConsumeBossBonked |  |  | no | Fail doom phase = extreme lightning+cold to everything. NOTE: EASConsumeBossBonked fired ~0.8s before the boss became attackable in both run |
| Drowning Orbs |  |  |  | yes | Contact = Drowning: action slow, death after 3s. Orbs approach when you face away, retreat when you face them. Walk away. MEASURED: entity C |
| Dash | DTTConsumeBossDash | 15.8 |  | yes | DTTConsumeBossDash, ~every 16s (9-27s). |

## Sirus, Awakener of Worlds

- Arena: Eye of the Storm | area ids: AtlasExilesBoss5
- Avoid objects (dangerPaths): InvisibleFire/InvisibleFireOrionDeathZoneStationary
- HP triggers: @75% STORM @75%; @50% STORM @50%; @25% STORM @25%

**Measured run**

- `date`: "2026-11-25"
- `areaLevel`: 84
- `uber`: false
- `timeline_sec_from_area_enter`: {"projection_first_cast": 43.3, "teleport_to_centre_then_attackable": 55.0, "reached_75pct_untargetable": 56.7, "attackable_again_75": 83.0, "reached_50pct": 84.4, "attackable_again_50": 164.8, "reached_25pct": 166.3, "meteor_arena_daemon": 190.9, "final_phase_attackable": 194.7, "beam_bomb_at_15pct": 198.8, "dead": 201.4}
- `attackableWindowsSec`: [[55.0, 56.7], [83.0, 84.4], [164.8, 166.3], [194.7, 201.4]]
- `thresholdsConfirmed`: "Sirus becomes untargetable exactly at 75 / 50 / 25 % (storm + throne phase). Final phase bar shows 75->0."
- `projectionRotationSec`: {"GeyserCascade": 22.25, "BeamSweep": 22.25, "MeteorRectangle": 22.26, "Carpet": 20.8}
- `notes`: ["Boss entity set: AtlasExile5 (real Sirus), AtlasExile5Apparition (chair projection), AtlasExile5ApparitionDetached (small projection, appears at each phase change), AtlasExile5Throne, ApparitionDaemon (final phase meteor arena).", "Boss buff 'no_players_in_range_immunity' seen: Sirus is immune when no player is near (throne phase ends when you come close).", "Danger zone objects: Monsters/InvisibleFire/InvisibleFireOrionDeathZoneStationary (13 spawned, avg life 12s, max 83s) - likely Deatomization storm zones.", "Killed too fast: Die Beam variants, Corridor Blast, Circle Maze, Clone Beam and the 4-Sirus phase were NOT seen -> repeat with a longer fight."]

| Skill | Game skill id | CD s | Cast s | Measured | Note |
|---|---|---|---|---|---|
| Deatomization Storm |  |  |  | yes | Huge storms outside the ring around Sirus; touching = massive dmg+DoT. Spawned at 75/50/25% and if you stay outside the safe zone too long. |
| Default Attack beam |  |  |  | no | Delayed beam forward; sidestep. |
| Die Beam | AtlasExileOrionSpammableBeamBlast* |  |  | no | (probable match) BeamBlast fired right after TeleportToCentre at each phase change; per-element beams Physical/Cold/Fire/Lightning 1-3 not y |
| Corridor Blast |  |  |  | no | Walls form a corridor, slow projectiles come one by one. Interrupt by moving through Sirus; dodge projectiles back-and-forth. |
| Meteor Maze |  |  |  | no | Ring maze traps you; escape each layer via the exit marked by flares before the meteor collapses it (up to 3 layers). |
| Spinning Beams | AtlasExileOrionBeamBomb |  |  | no | 4 illusions blast area to spawn core; real Sirus flashes blue. Core fires rotating beams (Corruption of the Awakener stacks); leaves a perma |
| Multi Clone + Multi Clone Die Beam |  |  |  | no | Sirus dashes, summons 12 clones, fires 3 lightning beams from the dash location mid-voice-line. |
| Meteor Strike | AtlasExilesOrionMeteorRectangle | 22.26 |  | no | Meteors with ground flare delay (internal id MeteorRectangle - probable match, verify). |
| Beam Sweep | AtlasOrionBeamSweep | 22.25 |  | yes | Two beams converge at centre with big explosion if you are not in the safe zone. |
| Meteor Geysers / Projection Meteors | AtlasExilesOrionGeyserCascade | 22.25 |  | yes | Geysers leave Desolation of the Awakener ground (no recovery, -10% max fire/light/chaos res). |
| Carpet (projection) | GeometryTriggerAtlasExileOrionCarpet | 20.8 |  | yes | Projection casts a carpet wave of volatile projectiles (internal GeometryTriggerAtlasExileOrionCarpet), every ~21s. |
| Teleport to centre (phase start) | AtlasOrionTeleportToCentre |  |  | yes | Sirus teleports to the centre (AtlasOrionTeleportToCentre) and becomes attackable; seen at 55s / ~110s / 165s. Small projection is created a |

## The Shaper

- Arena: The Shaper's Realm | area ids: MapWorldsShapersRealm, MapAtlasShapersRealm
- HP triggers: @50% PASSAGE SOON; @30% PASSAGE SOON

**Measured run**

- `date`: "2026-11-25"
- `areaLevel`: 84
- `uber`: false
- `recordings`: ["shaper_20261125_153257 (phase 1 -> phase 2)", "shaper_20261125_153617 (phase 2 end -> phase 3 -> death)"]
- `runA_sec`: {"shaper_attackable": 81.0, "retreat_at_50pct": 86.5, "teleport_player_to_passage": 89.9, "untargetable_passage": 90.5, "attackable_phase2_hp68": 139.1, "bullet_hell_phase2_start": 139.1, "portal_warp": 153.8, "flicker_slam": 174.6}
- `runB_sec`: {"start_hp": 83.7, "retreat_at_hp28": 9.4, "teleport_player": 12.7, "untargetable_passage": 13.3, "attackable_phase3_hp53": 72.2, "summon_fragment_clone": 76.2, "fragment_beam": 76.9, "fragment_clone_gone": 81.9, "accelerating_projectiles": 80.5, "bullet_hell": 81.9, "portal_warp": 92.6, "dead": 114.2}
- `passageWindowSec`: [48.6, 58.9]
- `notes`: ["Passage between phases is the SAME area instance (no 'Area changed'); Shaper is untargetable meanwhile. Window measured 48.6s / 58.9s (depends on how fast the player clears the passage).", "Retreat -> TeleportPlayer is ~3.4s both times (reliable warning that the passage starts).", "Phase transitions measured at hp 50% (phase1->2) and ~28-34% (phase2->3), not 25%.", "Phase 2 starts with Bullet Hell immediately (hp 68 after healing); phase 3 starts with Shadow fragment clone (ShaperSummonFragment) then clone fires a beam (~5s lifetime).", "Skill order (observed): AcceleratingProjectiles -> {CelestialBeam | FlickerSlam | BulletHell}; CelestialBeam -> {Retreat | PortalWarp | AcceleratingProjectiles}; Retreat -> TeleportPlayer; BulletHell -> {CelestialBeam | PortalWarp}. Gaps between repeats are NOT fixed (beam 17-67s) - skill choice looks random, not on a timer.", "Candidate floor objects: MiscellaneousObjects/TeleportMarkerClientInstance (40 spawns avg 4.2s life in run A) = probably the Teleport Slam marker; Monsters/incaminion/FragmentPoisonCloud (~0.5s) = clone/fragment effect. Vortex objects not identified yet."]

| Skill | Game skill id | CD s | Cast s | Measured | Note |
|---|---|---|---|---|---|
| Shaper Beam | AtlasBossCelestialBeam |  |  | yes | Charge up, then a fixed (non-tracking) 3s beam. Dash/run out of the area. |
| Projectiles / Balls | AtlasBossAcceleratingProjectiles |  |  | yes | 3 accelerating golden cold orbs, penetrate 25% cold res. |
| Teleport Slam | AtlasBossFlickerSlam |  |  | yes | Vanishes, reappears on you with purple circle then slams (300% dmg). |
| Volatile Anomalies / Vortex |  |  |  | no | Grey balls seek you; on touch create a 25s cold vortex. Pull them to the arena edges. |
| Monster Portal | AtlasBossPortalWarp |  |  | no | Shaper channels a monster portal (details to be measured). |
| Bullet Hell | AtlasBulletHell* |  |  | yes | Starts right at the beginning of phase 2 (measured). Stand in Zana's red bubble. |
| Retreat (banish to passage) | AtlasBossRetreat |  | 3.4 | yes | Shaper retreats; ~3.4s later the player is teleported to the passage (AtlasBossTeleportPlayer). |
| Teleport player to passage | AtlasBossTeleportPlayer |  | 54 | yes | Phase ends. Passage lasted 49-59s in the measured runs. |
| Shadow clone fragment (phase 3) | ShaperSummonFragment |  | 5 | yes | ShaperSummonFragment spawns TheShaperBossBeamOnly which fires AtlasBossCelestialBeamFragment (a beam) and disappears after ~5s. |

## The Elder

- Arena: Absence of Value and Meaning | area ids: MapWorldsElderArena
- Soak objects (soakPaths): AtlasBosses/ZanaElder
- HP triggers: @25% PROTECT SHAPER

**Measured run**

- `date`: "2026-11-25"
- `areaLevel`: 83
- `uber`: false
- `arenaCenterGrid`: [253, 253]
- `timeline_sec_from_area_enter`: {"elder_spawn": 3.5, "elder_attackable": 5.3, "elder_first_skill_ProjectileSpellcast2": 5.4, "elder_siphon_at_67pct": 7.4, "elder_25pct_becomes_untargetable(captured phase)": 13.4, "friendly_shaper_appears": 17.4, "null_portal_stage_1_glyph1": 20.1, "stage_2_glyph2": 39.0, "stage_3_glyph3": 59.3, "stage_4_glyph4": 79.8, "unstable_elder_spawn_attackable": 97.6, "unstable_elder_hp0": 99.0, "zana_bubble_entity_spawn": 99.1, "unstable_elder_gone": 103.1}
- `restraintStageSec`: [18.9, 20.3, 20.5, 17.8]
- `nullPortalWaveEverySec`: 5.5
- `zanaBubble`: {"entity": "Metadata/Monsters/AtlasBosses/ZanaElder", "posGrid": [253, 203], "buffs": ["zana_immune_buff", "zana_dont_hurt_me"]}
- `note`: "Wiki says 35s per restraint; measured ~18-20s at lvl 83 normal. Phase 1 lasted only ~10s (burst), so Elder skills other than ProjectileSpellcast2/Siphon were not seen."

| Skill | Game skill id | CD s | Cast s | Measured | Note |
|---|---|---|---|---|---|
| Ice Spears 1/2/3 | ElderProjectileSpellcast2 |  |  | no | Pairs / 4 at once / charged 5+ cold projectiles. |
| Siphon / Super Siphon | ElderSiphon |  |  | no | Dives and re-emerges with 180deg cone: 60% less action speed + drain. Stay out. Super Siphon: frozen in place until Shaper slams Elder. |
| Tentacle Slam |  |  |  | no | Tentacles around player slam the ground. |
| Expanding Nova / Ring of Death |  |  |  | no | Ring grows; explodes massively outside the inner ring. Only true one-shot. |
| Rising Slam |  |  |  | no | Spin with ring of cold projectiles, teleport away, then slam at your position. |
| Multi Expanding Nova |  |  |  | no | Multiple novas; be inside any inner ring. |
| Pulse Nova |  |  |  | no | Powerful pulse. |
| Zana's Bubble (death shockwave) |  |  |  | yes | After kill, final shockwave: run into Zana's bubble at lower-right of the arena or die. MEASURED: bubble entity (ZanaElder) appears at grid  |
| Null Portals (captured phase) | *TentaclePortalSummonElderMinion* | 5.5 | 19 | yes | Portals Glyph1..4 (one per restraint stage) spawn minions in waves every ~5.5s; minion summon skill 'TentaclePortalSummonElderMinionLarge' r |

## Uber Elder (Shaper + Elder)

- Arena: Shaper's Realm (staging) -> Absence of Value and Meaning | area ids: MapWorldsElderArenaUber, MapWorldsElderArena
- Uber area ids: MapWorldsElderArenaUber
- Avoid objects (dangerPaths): Monsters/Anomaly/AnomalyUberElder, Monsters/Anomaly/AnomalyStandalone
- Soak objects (soakPaths): AtlasBosses/ZanaUberElder
- HP triggers: @75% NULL PORTALS; @50% HIT NOW (50%); @25% FINAL GATE

**Measured run**

- `date`: "2026-11-25"
- `areaId`: "MapWorldsElderArenaUber"
- `areaLevel`: 84
- `uber`: true
- `recordings`: ["uber_elder_20261125_161656 (97s)", "..._161835 (51s)", "..._162135 (47s)", "..._162224 (101s)", "..._162435 (132s, full fight)"]
- `bugFixed`: "Plugin line/arrow went only to the Shaper: the real immunity buffs were unknown. Now InvulnBuffs contain uber_elder_immune_buff, uber_shaper_immune_buff, shaper_immune (+ hidden_monster) and lines are drawn to ALL attackable bosses."
- `immunityBuffs`: {"Elder": ["uber_elder_immune_buff", "hidden_monster (portal intermission)"], "Shaper": ["uber_shaper_immune_buff", "shaper_immune (extra, 47.9-74.9s in the long run)"]}
- `sharedHp`: "Elder and Shaper each have an hp bar; bars drop together 100->75, then Shaper 75->50 followed by Elder 75->50, both 50->25, then Shaper 25->0 and finally Elder 25->0 (Elder never really dies: cutscene at 0)."
- `vulnerabilityGates_sec_longRun`: {"gate1": "19.1-20.5: Elder vulnerable ~0.8s (100->75)", "elder_hidden_null_portals_75pct": "23.8-45.5 (21.7s) - Shaper still shown targetable but immune until 44.5", "gate2": "44.5-45.1 Shaper vulnerable (75->50), 45.1-46.7 Elder vulnerable (75->50)", "gate3": "75.6-76.3 Shaper vulnerable, 76.3-76.6 Elder vulnerable (50->25); Elder hidden 86.6-108.3 (portals at 25%)", "gate4": "107.4 immunity ends: Shaper 25->0 at ~108.1, Elder 25->0 at ~111.2"}
- `gateIntervalsSec`: [26.0, 31.2, 31.1]
- `windowsAreShort`: "Each vulnerability window lasts only ~0.3-1.6s at the measured damage; the line to the currently vulnerable boss will blink on/off quickly."
- `skillCadenceSec`: {"ElderProjectileSpellcast1": 6.7, "ElderProjectileSpellcast2": 10.3, "ElderProjectileSpellcast3456": 8.9, "ElderProjectileSpellcast7": "3.0 (bursts)", "ElderExpandingNova": 45.0, "ElderDoomProjectile1": 24.3, "ElderSiphonUber": 35.1, "AtlasBossAcceleratingProjectiles": 11.5, "AtlasBossCelestialBeam": 14.3, "TeleportShaperUber": 25.1}
- `entities`: {"nullPortals": "Monsters/TentaclePortal/TentaclePortalUberElder", "volatileAnomalies": "Monsters/Anomaly/AnomalyUberElder (+ AnomalyStandalone) - avoid / pop at a safe edge", "zana": "Monsters/AtlasBosses/ZanaUberElder (3 spawns)", "shaperMinions": "Monsters/Spiders/SpiderThorn*ShaperMinion (adds from the Shaper portal)", "tentacleGround": "Monsters/ElderTentacle/ElderTentacleMinionLargeGroundEffectUber"}

| Skill | Game skill id | CD s | Cast s | Measured | Note |
|---|---|---|---|---|---|
| Volatile Anomalies <-> Madness Propagators |  | 20 |  | no | Alternates every 20s. Anomalies cannot be hit - walk through them at a safe edge. Propagators must be killed before they make permanent eldr |
| Elder skills (see Elder) |  |  |  | no | Ring of Death etc. - no Super Siphon in uber. |
| Shaper skills (see Shaper) |  |  |  | no | Beam + balls; no Shadow Clone / Bullet Hell in uber. |
| Elder: Ice Spears (1) | ElderProjectileSpellcast1 | 6.7 |  | yes |  |
| Elder: Ice Spears (2) | ElderProjectileSpellcast2 | 10.3 |  | yes |  |
| Elder: Ice Spears (charged) | ElderProjectileSpellcast3456 | 8.9 |  | yes |  |
| Elder: Spellcast 7 burst | ElderProjectileSpellcast7 | 3.0 |  | yes |  |
| Elder: Expanding Nova / Ring of Death | ElderExpandingNova | 45.0 |  | yes | ~45s between novas (2 pairs seen); stay inside the inner ring. |
| Elder: Doom Projectile | ElderDoomProjectile1 | 24.3 |  | yes |  |
| Elder: Siphon (uber) | ElderSiphonUber | 35.1 |  | yes |  |
| Elder: Slamming Tentacles | ElderSlammingTentacles |  |  | yes |  |
| Shaper: Accelerating Projectiles | AtlasBossAcceleratingProjectiles | 11.5 |  | yes |  |
| Shaper: Celestial Beam | AtlasBossCelestialBeam | 14.3 |  | yes |  |
| Shaper: Teleport (uber) | TeleportShaperUber | 25.1 |  | yes |  |
| Shaper: Flicker Slam | AtlasBossFlickerSlam |  |  | yes |  |
| Shaper: Portal Warp | AtlasBossPortalWarp |  |  | yes |  |

## Venarius - Cortex (and Replica Cortex)

- Arena: Cortex | area ids: Synthesis_MapBoss

**Measured run**

- `date`: "2026-11-25"
- `areaLevel`: 83
- `uber`: false
- `arenaCenterGrid`: [482, 2162]
- `intermissionPortalsGrid`: [[501, 2131], [463, 2193], [500, 2194], [463, 2131]]
- `timeline_sec_from_area_enter`: {"venarius_spawn": 25.4, "gargantuan_spawn": 38.8, "gargantuan_attackable": 41.8, "gargantuan_dead": 42.8, "masterpiece_spawn": 49.5, "masterpiece_attackable": 52.2, "masterpiece_dead": 53.4, "intermission_adds": "63.8-93", "titan_spawn": 97.5, "titan_attackable": 100.5, "titan_dead": 102.1, "nightmare_spawn": 108.4, "nightmare_attackable": 111.1, "nightmare_dead": 112.4, "venarius_dead": 129.4}
- `note`: "Bosses are invulnerable (buff hidden_monster) ~3s after spawning. Fight was very short (high dps): most boss skills seen only once - repeat without one-shotting to measure cooldowns."

| Skill | Game skill id | CD s | Cast s | Measured | Note |
|---|---|---|---|---|---|
| Golem Beam |  |  |  | no | Long laser. |
| V Turret Slam |  |  |  | no | Creates two lines of body-blocking turrets. |
| Projectile Spin Combo |  |  |  | no | Decelerating projectiles then spinning lasers detonate them. |
| Unstable Energy Phase |  |  |  | no | Titan absorbs orbs of Unstable Energy; walk through them to detonate safely. Afterwards rings expand ('Obliterate sin!'). |
| Beam Barrage |  |  |  | no | Several lasers in one direction. |
| Wormhole Slam |  |  |  | no | Black orbs chase you; touch = teleported in front of boss, then cone slam. Dash away just before the slam. |
| Charged Slam |  |  |  | no | Slowing area then bubble explosion. |
| Concentrated Beam Blast |  |  |  | no | 4 lasers cross; AoE at the crossing point. |
| Intermission portals |  |  |  | no | Weaker synthesised monsters from 4 portals. |
| Venarius: Eradicate (map device) | EmptyActionVenariusMapDeviceEradicate | 59.2 |  | yes | Starts each ~60s Venarius cycle (Eradicate -> Summon1 -> Summon2 -> MapDeviceSummon). |
| Venarius: Summon 1 | EmptyActionVenariusBossSummon1 | 58.7 |  | yes | ~6s after Eradicate; first Fractal Golem arrives ~3s later. |
| Venarius: Summon 2 | EmptyActionVenariusBossSummon2 | 58.9 |  | yes | ~11s after Summon 1; Synthete boss arrives ~2s later. |
| Venarius: Map device summon (adds) | EmptyActionVenariusMapDeviceSummon | 60.0 |  | yes | ~9s after Summon 2; intermission adds spawn at the 4 portals. |
| Venarius: Quicksand | SynthesisVenariusQuicksand* |  |  | yes | Quicksand2 after first golem spawn, Quicksand4 before Titan. Ground hazard. |
| Venarius: Guardian Pylon | SynthesisGolemSpawnGuardianPylon* |  |  | yes | Pylon3 before Masterpiece, Pylon5 before Nightmare. |

## Incarnation of Neglect

- Arena: Moment of Loneliness | area ids: MapWorldsMemoryBoss2
- Uber area ids: MapWorldsMemoryBoss2_Uber

**Measured run**

- `date`: "2026-11-25"
- `areaLevel`: 84
- `uber`: false
- `recordings`: ["neglect_20261125_160654 (35s: hp 100 -> 34)", "neglect_20261125_160734 (27s: hp 34 -> 0, resumed instance)"]
- `timeline_sec_run1`: {"fight_start_skill_CTS1BossFightStart": 3.0, "attackable": 11.4, "accelerating_projectiles": [11.4, 19.0, 25.6], "cold_beam_MDIgnoranceBeam": 14.9, "sky_fall_comets": 23.6, "big_blast_charged_slam": 27.6, "spawn_lasers": 32.6}
- `hpAtCast`: {"sky_fall": 69.5, "big_blast": 52.6, "spawn_lasers": 34.3}
- `notes`: ["Boss kept its hp across the two entries (34.2 resumed). Both fights were very short.", "Statues: Monsters/AtlasMemory/IgnoranceBoss/IgnoranceStatue_@84 (4 found) - activation mechanic not measured (no F8 marks).", "InvisibleFireMoveDaemonIgnoranceBeam@84: invisible mover entity of the beam skills (life ~2s), not a danger marker.", "Rune lasers were seen once at the very end of run 1 (32.6s) - patterns not captured."]

| Skill | Game skill id | CD s | Cast s | Measured | Note |
|---|---|---|---|---|---|
| Cold Projectiles | IgnoranceBossAcceleratingProjectiles | 6.6 |  | yes | Three cold orbs forward. |
| Cold Beam | MDIgnoranceBeam* |  |  | yes | 3 or 5 sweeping cold beams. |
| Summon Rune Lasers | EASIgnoranceSpawnLasers |  |  | yes | Rune lasers (Brittle/Sap). Deactivated statues block them. Patterns: half sweep, full sweep, cascade. |
| Staff Slam | GSIgnoranceIceNovaSlam |  |  | no | Cold AoE slam. |
| Charged Slam | EDSIgnoranceBossBigBlast |  |  | yes | Large channelled slam AoE. |
| Falling Comets | GTIgnoranceSkyFall |  |  | yes | Comets on marked areas, Brittle. |
| Statues |  |  |  | no | Stand in the marked circle to activate; they follow you and melee (Maim). Boss can deactivate them. |
| Dodge roll | IgnoranceDodge* |  |  | yes | IgnoranceDodgeFwd/Bwd/Left/Right - the boss repositions itself between attacks. |

## Incarnation of Fear

- Arena: Moment of Trauma | area ids: MapWorldsMemoryBoss1
- Uber area ids: MapWorldsMemoryBoss1_Uber
- Avoid objects (dangerPaths): AngerBossOrbDaemon

**Measured run**

- `date`: "2026-11-25"
- `areaLevel`: 84
- `uber`: false
- `recording`: "fear_20261125_160537"
- `timeline_sec`: {"attackable": 10.6, "orb_fire_first_skill": 10.6, "orb_daemons_spawn": "12.1-12.4", "leap": 13.3, "spear_throw_orb": 15.1, "rapture_beam": 21.5, "dead": 27.5, "orbs_despawn": 28.6}
- `orbFire`: {"entity": "Metadata/Monsters/.../AngerBossOrbDaemon@84", "count": 3, "positionsGrid": [[261, 240], [198, 200], [183, 270]], "behaviour": "static, not targetable, CurHP 195180; persist until the boss dies (the spear throw did not destroy them in this run)", "playerDebuffOnTouch": "zangerboss_orb_degen (fire DoT, -max res, no recovery)"}
- `notes`: ["Only a 17s fight (boss killed at 27.5s) - most of the skill list not seen. Boss died at hp 46 -> 0 in ~6s.", "Orb Fire is the FIRST skill used, immediately when the boss becomes attackable.", "Skill DoLiterallyNothing flickered ~200 times (empty action) - recorder now rate-limits repeats to 1/s.", "Boss buffs seen: anger_boss_beam, onslaught, champion_planted_banner_regen_aura, no_players_in_range_immunity, hidden_monster."]

| Skill | Game skill id | CD s | Cast s | Measured | Note |
|---|---|---|---|---|---|
| Fist Slam |  |  |  | no | Fist slam. |
| Stomp |  |  |  | no | Inflicts Crushed. |
| Staff Slam |  |  |  | no | Burning ground + Scorch. |
| Melee Combo |  |  |  | no | Rapid ground strikes then 3 homing projectiles. |
| Create Orb Fire | GTZAngerSolarOrbNovaManyOrb |  |  | yes | Up to 3 orb fires: fire DoT, -max res, no recovery. Destroy them by baiting the spear throw into them. |
| Spear Throw | MPWZAngerBossSpearThrowOrb* |  |  | yes | Tracking line then spear. If aimed through an Orb Fire and you dodge, the orb is destroyed. |
| Rapture Beam | EASAngerBossGigaBeam |  |  | yes | Charge, tracking fire beam + salvos in front. Anger's Intensity DoT. |
| Leap | DTTAngerLeap |  |  | yes | DTTAngerLeap (+ GAAngerLeapAttack), seen at 13.3s. |

## Incarnation of Dread

- Arena: Moment of Reverence | area ids: MapWorldsMemoryBoss3
- Uber area ids: MapWorldsMemoryBoss3_Uber
- HP triggers: @80%/uber 90% ROSE PHASE; @50%/uber 60% ROSE PHASE; @25%/uber 30% ROSE PHASE

**Measured run**

- `date`: "2026-11-25"
- `areaLevel`: 84
- `uber`: false
- `recordings`: ["dread_20261125_155850 (short)", "dread_20261125_155918 (47s)", "dread_20261125_160009 (142s, full fight, 14 F8 marks)"]
- `rosePhases_sec`: {"1": {"untargetable": 16.2, "hp": 80.0, "attackableAgain": 46.4, "durationSec": 30.2}, "2": {"untargetable": 61.2, "hp": 49.9, "attackableAgain": 91.3, "durationSec": 30.1}, "3": {"untargetable": 94.9, "hp": 24.9, "attackableAgain": 121.2, "durationSec": 26.3}, "dead": 124.1}
- `thresholdsMeasured`: "Rose phases start at hp 80 / 50 / 25 % (wiki says 75/50/25). Each phase lasted 26-30s because the player fetched the roses."
- `skillsPerPhase`: {"before_phase1": ["MPSBenevolenceBossEyebeamBlast 2.6s", "EAABenevolenceTeleSlam 8.3s", "GABenevolenceBossDoubleFrontSlam 12.8s"], "phase1": ["EAABenevolenceTeleSlam 23.4s (reposition to centre)", "EASBenevolenceBossBulletHellStartA 27.9s"], "phase2": ["MPSBenevolenceBossCentipedeBarage 55.3s", "EASBenevolenceBossHarnessMemory 61.1s (starts the rose phase)", "EAABenevolenceTeleSlam 67.8s", "EASBenevolenceBossBulletHellStartB 72.5s"], "phase3": ["EAABenevolenceTeleSlam 96.4s", "EASBenevolenceBossBulletHellStartC 102.7s"]}
- `entities`: {"BenevolenceBossChaosBall": "adds near arena at fight start (suicide explosion skill BenevolenceBossChaosBallSpawnSuicideExplosion), seen 1-5s", "BenevolenceBossEmberTendrilDaemon": "present 75-96s (phase 2 -> 3), probably the fire tendril/beam source", "Terrain/EndGame/MapAtlasMemoryBoss3/Objects/PostGenerationBlocker": "static terrain blocker (ignore)"}
- `notes`: ["Roses and the rose-phase portals were NOT identified: no distinct entity path appears only inside the rose windows. They may use generic paths (MiscellaneousObjects/Doodad, Effects/Effect) - need component/animation level analysis or the F8 marks (14 marks written at 19-121s).", "Object cap (150) was hit in 185 of 1330 snapshots - raise MaxSnapshotObjects (up to 600) for the uber runs."]
- `roses`: {"playerBuffs": {"benevolenceboss_collectable1_debuff": "rose #1 in hand (first pick-up of a rose phase)", "benevolenceboss_collectable2_debuff": "rose #2 in hand"}, "pickups_sec_and_playerGrid": {"phase2": [[81.8, "rose1", [284, 284]], [90.2, "rose2", [238, 240]]], "phase3": [[111.8, "rose1", [296, 291]], [120.4, "rose2", null]]}, "note": "Rose entities themselves were not found (no object vanished at the player position when the debuff appeared); the player buff names are the reliable signal. Phase 1 (16-46s) shows no rose buffs."}

| Skill | Game skill id | CD s | Cast s | Measured | Note |
|---|---|---|---|---|---|
| Cascade Slam |  |  |  | no | Front legs stomp, Crushed 4s. |
| Volatile Orbs |  |  |  | no | 4 purple orbs accelerate at you, leave Benevolent Ground (fire+chaos DoT). Removed in rose phases. |
| Double Front Slam | GABenevolenceBossDoubleFrontSlam |  |  | yes | Two ice slams, cold beam on 2nd (Freeze/Brittle). |
| Teleport Slam | EAABenevolenceTeleSlam |  |  | yes | Vanishes, big circle at your position, crashes (more dmg at centre). Also used to reposition to centre before each rose phase. |
| Centipede Barrage | MPSBenevolenceBossCentipedeBarage |  |  | yes | Cone of lightning tendrils then two sprays. Shock + Sap. |
| Rose Phase (Lightning & Cold portals) | EASBenevolenceBossHarnessMemory |  | 30 | yes | Boss immune in centre. 3 lightning portals (nova) + 2 cold portals (rotate 45deg cw). Pick up Red Rose (less dmg taken, +30% MS) or Blue Ros |
| Bullet Hell (rose phase portals) | EASBenevolenceBossBulletHellStart* |  |  | yes | EASBenevolenceBossBulletHellStartA/B/C, ~5-11s into each rose phase. |
| Eyebeam | MPSBenevolenceBossEyebeamBlast |  |  | yes | MPSBenevolenceBossEyebeamBlast, first seen at 2.6s. |

## Atziri / Uber Atziri

- Arena: The Apex of Sacrifice / Vaults of Atziri | area ids: MapAtziri1, MapWorldsVaalPyramidUnique, MapAtlasVaalPyramidUnique_

## Kurgal, the Blackblooded (Delve: Lich's Tomb)

- Arena: Abyssal Sanctum (Azurite Mine node 'The Lich's Tomb', depth 90+); area id Delve_Main covers every Delve node - manual scan only | area ids: 
- Avoid objects (dangerPaths): InvisibleFire/DelveAbyssLichTargetMarker, ReligiousTemplar/AbyssLichBoss/AbyssLichObelisk
- HP triggers: @50% DARKNESS PHASE; @3% REVIVE SOON

**Measured run**

- `date`: "2026-11-25"
- `area`: "Delve_Main"
- `areaLevel`: 83
- `recording`: "manual_Delve_Main_20261125_170123 (82s, manual scan with F9)"
- `boss`: "Metadata/Monsters/ReligiousTemplar/AbyssLichBoss3@83"
- `timeline_sec`: {"attackable": 3.8, "spawn_object": 3.7, "reflection": 5.0, "summon_obelisk": 7.9, "obelisk_spawn": 8.2, "ground_laser": 9.2, "untargetable_at_hp50": 17.1, "attackable_again": 62.1, "reflection3": 63.2, "second_obelisk": 66.1, "hp_reset_to_100": 67.4, "attackable_final": 73.4, "projectile_purple": 73.4, "laser_arm_sweep": 74.5, "dead": 75.6}
- `obeliskPhase`: {"bossUntargetableSec": 45.0, "note": "Boss untargetable 17.1-62.1s at 50%; obelisks appeared at 8, 16, 36, 40, 42, 66, 67s; player activity in this phase was not annotated (no F8 marks)."}
- `entities`: {"obelisk": "Monsters/ReligiousTemplar/AbyssLichBoss/AbyssLichObelisk@83 (never targetable; hp 100 -> 0 at 69.5s)", "targetMarkers": "Monsters/InvisibleFire/DelveAbyssLichTargetMarker@83 (34 spawns, 3.1s avg life)", "arenaLight": "Terrain/Leagues/Delve/Objects/DelveLightAbyssBoss", "adds": "MineBatAbyssDelve, SkeletonMeleeBlackAbyssDelve, FlameBearerAbyssDelve, ParasiticSquidAbyssDelve (all @83)"}
- `bossBuffs`: ["hidden_monster (intro)", "delve_monster_light_weakness_buff", "onslaught"]
- `notes`: ["Player: no F8 marks were needed - snapshots every 100 ms give the same information.", "Obelisks: wiki says pillars + circles that explode; player says the boss beam goes to them for damage. Both agree: stay out of the circles, otherwise ignorable.", "Darkness phase = the 45s untargetable window: nothing to do but kill the spawned abyssal monsters (flask charges)."]
- `wikiMatch`: "Recording matches Kurgal: 50% darkness phase (45s untargetable), 'death' at hp ~3% then hp bar back to 100% = purple revive, DelveAbyssLichProjectilePurple / ArmSweep only after the revive."

| Skill | Game skill id | CD s | Cast s | Measured | Note |
|---|---|---|---|---|---|
| Intro object spawn (unknown) | DelveAbyssSpawnObject |  |  | yes | First skill, ~2.4s after the boss becomes attackable. |
| Reflecting Beam | DelveAbyssReflection |  |  | yes | Wiki: fires a laser at a crystal totem and zig-zags between the inner/outer rings (physical hit + DoT). Seen as DelveAbyssReflection (phase  |
| Reflecting Beam (variant 3) | DelveAbyssReflection3 |  |  | yes |  |
| Summon Obelisk | DelveLichSummonObelisk | 58.2 |  | yes | Wiki: creates a stone pillar N/E/S/W surrounded by three glowing circles; Detonate Obelisk later fires a beam into the pillar and all pillar |
| Ground Laser | DelveLichGroundLaser |  |  | yes | Wiki: ground-targeted beam that slowly follows the player for up to 7s. Markers: InvisibleFire/DelveAbyssLichTargetMarker (~3s). |
| Default attack (empowered): 2 volleys of 3 projectiles | DelveAbyssLichProjectilePurple |  |  | yes |  |
| Arm Laser (empowered) | EmptyActionDelveAbyssLaserArmSweep |  |  | yes | Wiki: two lasers sweep from both arms, ~20 degree gap in front (physical -> lightning/chaos), immediately followed by Arm Front Pulse (heavy |
| Detonate Obelisk |  |  |  | no | Pillars glow green, then detonate simultaneously. Skill id not seen separately in the recording (wiki only). |
| Arm Front Pulse (empowered) |  |  |  | no | Follows the Arm Laser immediately (wiki). Not seen as a separate skill id. |
| Totem Ground Laser (empowered) |  |  |  | no | Crystal totems fire short-range ground beams in random directions (still active for a moment after Kurgal dies). |
