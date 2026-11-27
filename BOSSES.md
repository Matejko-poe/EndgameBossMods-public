# Endgame boss database (PoE 1, 3.30) – DRAFT v0
> **Newer data: see MEASURED.md (generated from the live walkthrough) and README.md. This file is the first wiki-based draft.**

Sources: poewiki.net (boss pages, `areas`/`monsters` Cargo tables), poedb.tw/us/Pinnacle_boss (Damage%/Life%).
Status: **wiki-derived, nothing measured in-game yet.** Every number below is a wiki number (taken at the wiki's reference area level) – the Recorder will replace them with live measurements.
Machine-readable versions: `Data/bosses.json` (skills, phases, callouts), `Data/monsters.json` (metadata paths + internal skill ids).

## 1. Detection (auto-activation)

| Encounter | Area.Id (normal) | Uber detection | Boss metadata (entity Path contains) |
|---|---|---|---|
| The Maven | `MavenBoss` (Absence of Mercy and Empathy) | AreaLevel 85 | `MavenBoss/TheMaven`, `MavenBrainBoss` (Nucleus), `TheMavenEnraged_` (final) |
| Searing Exarch | `MapWorldsPrimordialBoss3` | AreaLevel 85 | `CleansingMonsters/CleansingBoss` |
| Eater of Worlds | `MapWorldsPrimordialBoss4` | AreaLevel 85 | `ConsumeMonsters/ConsumeBoss` |
| Sirus | `AtlasExilesBoss5` (Eye of the Storm) | AreaLevel 85 | `AtlasExiles/AtlasExile5` (+ `...Apparition`, `...Throne`) |
| The Shaper | `MapWorldsShapersRealm` / `MapAtlasShapersRealm` | AreaLevel 85 | `AtlasBosses/TheShaperBoss` |
| The Elder | `MapWorldsElderArena` | AreaLevel 85 | `AtlasBosses/TheElder/TheElder` |
| Uber Elder | `MapWorldsElderArenaUber` (staging) → `MapWorldsElderArena` | boss path `TheElderUber` / `TheShaperBossUberElder` | see left |
| Cortex / Venarius | `Synthesis_MapBoss` | AreaLevel 85 (verify) | `LeagueSynthesis/SynthesisGolemBoss(2)`, `SynthesisSoulstealerBoss(2)`, `SynthesisVenariusBoss` |
| Incarnation of Neglect | `MapWorldsMemoryBoss2` | `MapWorldsMemoryBoss2_Uber` | `AtlasMemory/IgnoranceBoss/IgnoranceBoss(UBER)` |
| Incarnation of Fear | `MapWorldsMemoryBoss1` | `MapWorldsMemoryBoss1_Uber` | `AtlasMemory/AngerBoss(UBER)` |
| Incarnation of Dread | `MapWorldsMemoryBoss3` | `MapWorldsMemoryBoss3_Uber` | `AtlasMemory/BenevolenceBoss(UBER)` |
| Atziri / Uber Atziri | `MapAtziri1`, `MapWorldsVaultsOfAtziri…` | – | stub, not researched |
| Conquerors (Baran/Veritania/Al-Hezmin/Drox) | `AtlasExilesBoss1..4` (+`Uber`) | `…Uber` id | phase 2 |

Note: the area level of the encounter and the area mod "Monsters take 70% less damage" mark an uber arena when the area id is shared with the normal version.

## 2. Boss stat multipliers (poedb / wiki)

| Boss (variant) | Damage % | Life % | Notes |
|---|---|---|---|
| The Maven (3 health bars) | 150 | 1755 / 3240 / 1200 | final phase is the tankiest |
| Nucleus of the Maven | 150 | 3600 | |
| Searing Exarch | 260 | 1430 | 50% life as ES |
| Eater of Worlds | 300 | 1400 | |
| Sirus | 150 | 2400 (3200 final) | 70 dmg% for projection |
| The Shaper | 200 | 2560 / 1648 | |
| The Elder | 200 | 1860 / 940 / 1648 | Uber 1648 |
| Fractal Gargantuan / Titan | 134 | 666 | |
| Synthete Masterpiece / Nightmare | 201 | 810 / 2430 | |
| Incarnation of Neglect | 300 | 2000 / 1440 / 600 / 1300 | |
| Incarnation of Fear | 400 (380 uber) | 2000 / 1440 / 520 / 1300 | |
| Incarnation of Dread | 320 | 2000 / 1440 / 1600 | |
| Venarius | 200 | 400 | narrator, summoner |

## 3. Skill / damage list

Legend: ☠ = can one-shot most builds. Element split in parentheses. "?" = not on the wiki, must be measured.

### The Maven
| Skill | Voice line | Damage | Counter |
|---|---|---|---|
| Autoattack | – | single lightning projectile | – |
| Tri-Beam Claws | "Stand still!" | heavy elemental, two sets of 3 lasers | walk between/jump over; uber adds Punishment |
| Cascade of Pain | "A cascade of pain!" | 5 piercing cold balls (uber +2) | sidestep |
| Sun / Super Fire Projectile | – | fire (uber +4 projectiles) | sidestep |
| Collapse Volatiles | "Mine!" | lightning orbs chase you | keep moving |
| Memory Game | "Death will not be an escape." | Maven invulnerable; CD 60s | repeat the flash order (3 sectors L/R/Top) |
| Memory Game Blast ☠ | "Scurry, scurry!" | 3–6 huge phys→ele hits, always ignite/shock/freeze + "Maven's Game" (-50% MS) | be on the correct sector at the end |
| Circle Slam ☠ | "Do what I say!" | 3–6 huge phys→ele hits, bypasses block/dodge (p2, p3 only) | leave marker |
| Brain Blast ☠ (Nucleus) | "Pain will be returned tenfold." / "Time contorts." / "Reality bends." | 3 huge hits, bypasses block/dodge | go to side platform until "Space aligns." |
| Brain Beam | – | Maven's Punishment: -10% max ele res, no recovery 10s | avoid rotating beams |
| Brain Beam 2 (final) | "Arrogant toy!" | same debuff, 5 beams with moving gap | find gap; cannot leap-slam |
| Summon Bosses | "Behold, my collection…" | endless map bosses | – |

### The Searing Exarch (fire)
| Skill | Voice | Damage | Counter |
|---|---|---|---|
| Default attack | – | 75% phys→fire | – |
| Dash Slash | – | contact damage, 50% phys→fire | sidestep |
| Flame Wall | "Disintegration!" | fire wall DoT + secondary burn | stay out |
| Push Flame Wall | "Cleansing!" | wall moves away in a line | – |
| Mortar | "Annihilation!" | channelled Blazing Salvo, turns; uber +2 proj. | stay out of impacts |
| Lantern Explosion ☠ | "Incineration!" | huge fire AoE, ignores block/dodge/suppress; indicator slightly bigger than hit | leave AoE |
| Rolling Meteors ☠ | "The fires of a thousand suns!" | 4–16 lines (uber 16–18), always ignite, ignores block/dodge/suppress | find the gap / teleport through |
| Searing Rune | – | fire DoT + no recovery; Cauterised Flesh (-5% max fire res) | don't stand on runes |

### The Eater of Worlds (lightning)
| Skill | Voice | Damage | Counter |
|---|---|---|---|
| Basic tentacles | – | tentacles under player (uber: ring) | move |
| Sphere Slam ☠ | "Hunger!" | very high; ~2s channel then slam, repeats | leave sphere (uber bigger) |
| Tentacle Slam | "Writhing mass!" | medium; uber wall / 6-star | sidestep |
| Lightning Beam | "Perish!" | high, ~1s channel; uber tracks, x3 | sidestep |
| Doom Phase | "Inescapable doom!" | Doom Laser + "Inescapable Doom" dmg-taken debuff | **soak all purple spheres within ~20s** |
| Ultimate Slam ☠ | – | extreme lightning+cold | only if doom phase failed |
| Drowning Orbs | – | Drowning: death after 3s contact | face them to push back / move away |

### Sirus (all damage ranges at wiki reference level)
| Skill | Voice | Damage | Counter |
|---|---|---|---|
| Deatomization Storm ☠ | – | 2102–3154 (50% phys/25% fire/25% chaos) + 548 phys/s, 1368 fire/s, 1368 chaos/s | stay in safe ring |
| Default beam | – | 2628–3942 (40% phys/30% fire/30% lightning) | sidestep |
| Die Beam ☠ | "DIE!" | 3 beams: phys 1526–2289 (+corrupted blood); fire/cold/lightning 2278–3416 each (25% phys/75% ele) | move on voice line |
| Corridor Blast | – | projectiles 2628–3942 (25% each phys/fire/light/chaos) | run through Sirus to interrupt |
| Meteor Maze ☠ | – | 2 rings 16 344–24 517; 3+ rings 21 793–32 689 (4×25%) | escape layers via flare exits |
| Spinning Beams | – | Corruption of the Awakener stacks (action speed slow, dmg taken); leaves degen | jump beams, avoid core |
| Multi Clone + Die Beam | "Feel the thrill of THE VOID!" / "You will long for NONEXISTENCE." / "Meaning is… AN ILLUSION." | 3 lightning beams 2278–3416 | beam from his dash spot |
| Meteor Strike | "Rain of stars!" | 2102–3154 (4×25%) | ground flare |
| Beam Sweep | "Be utterly annihilated!" / "Creation itself!" | end of beam 280–420 + DoT; centre explosion if outside safe zone | stay in safe zone |
| Meteor Geysers | "Fury of the cosmos!" / "You are nothing!" / "Why resist!" | 525–788 (40% phys/30%/30%) + Desolation | leave ground |

### The Shaper (cold-focused, spells)
| Skill | Damage | Counter |
|---|---|---|
| Default attack | 100% dmg, melee only | – |
| Shaper Beam ☠ | 5384 fire/s + 4405 cold/s + 6057 lightning/s for 3s | dash out, does not rotate |
| Projectiles / Balls | 3× 5639–8458 cold, pen 25% cold res | sidestep; max cold res |
| Teleport Slam ☠ | 300% dmg | dodge when he reappears (purple circle) |
| Volatile Anomalies / Vortex | 25s cold vortex ground | kite balls to arena edge |
| Bullet Hell (phases 2–3) | many projectiles | stand in Zana's bubble |
| Monster Portal | adds | kill adds |
| Shadow Clone (phase 3) | repeats attacks | – |

### The Elder
| Skill | Damage | Counter |
|---|---|---|
| Ice Spears 1/2/3 | 5006–7509 (3: 6554–9832) cold each | sidestep |
| Siphon | 1433 phys/s, -60/-80% action speed | stay out of 180° cone |
| Super Siphon | freeze in place (Crystalised Fear) | Shaper slam frees |
| Tentacle Slam/Whip | 130% dmg per tentacle | move |
| Expanding Nova / Ring of Death ☠ | 5420–6625 phys outside inner ring | stay in inner ring |
| Rising Slam | cold projectile ring + slam | – |
| Multi Nova / Pulse Nova (p3) | phys | be in inner ring |
| Death shockwave ☠ | fatal | run into Zana's bubble (lower right) |

### Incarnation of Neglect (cold/lightning)
Skills (voice → effect): Cold Projectiles ("Providence./Invocate./Erase.") 3 orbs; Cold Beam ("Irrevocable thought./Intangible pain.") 3/5 beams; Rune Lasers ("Patience is a mercy.") Brittle/Sap, block with deactivated statues; Staff Slam ("Intolerance./Negligence."); Charged Slam ("I am not the End.") large AoE; Falling Comets ("You cannot hide from fate.") Brittle. Damage numbers: ? (measure). Uber: statues refract lasers.

### Incarnation of Fear (fire)
Fist Slam ("Acceptance!"), Stomp ("Vulnerable!", Crushed), Staff Slam ("Lingering pain!/Blinding agony!", burning ground+Scorch), Melee Combo ("Fear!/Wrath!/Scar!", 3 homing proj.), Orb Fire ("Overwhelming terror!/Consumed by fear!"), Spear Throw (destroys orbs), Rapture Beam ("Rupture of the mind!/Explosive rapture!", Anger's Intensity). Damage numbers: ? (measure). Boss dmg 400%.

### Incarnation of Dread (mixed)
Phase skills: Cascade Slam (Crushed), Volatile Orbs → Benevolent Ground (fire+chaos DoT), Double Front Slam (+cold beam), Teleport Slam, Centipede Barrage (shock/sap), Engulfing Fire Nova ☠ (phase 2+; ignores block/dodge/suppress, "The Atlas is everything we see…"), Eyebeam. Rose phases at 75/50/25% (uber 90/60/30%): lightning+cold → cold+fire → fire+chaos portals; fetch Red & Blue Rose to the boss alternately.

### Cortex (Venarius)
Fractal Gargantuan: whips, Golem Beam ("Light of Salvation!"), Leap Slam, V Turret Slam ("Wraeclast needs me!"), projectile+laser combos ("Darkness surrounds us!"). Synthete Masterpiece: Beam Barrage ("Be no more."), Wormhole Slam ☠ ("Feel the pull of the void!"), Cross Mortar, Charged Slam ("Sin surrounds you!"), Concentrated Beam Blast ("Burn away sin!"). Intermission ("In this, the realm of the past…"). Fractal Titan adds Unstable Energy ("Haha! Yes! Feed!" then rings "Obliterate sin!"). Synthete Nightmare = Masterpiece set.

## 4. Soak / floor-object mechanics to track (the "kupy")
| Encounter | Object | What to do |
|---|---|---|
| Eater – Doom Phase | purple spheres, ring around each | stand in each ring until it glows, all within ~20s |
| Neglect | statues + marked circle | stand in circle to activate (they melee for you; also block lasers when deactivated) |
| Dread | Red/Blue Rose pickups | pick one, deliver, then the other |
| Elder | Zana bubble (lower-right) | enter at 0% hp |
| Shaper | Zana bubble (red) | enter during Bullet Hell |
| Maven | side platforms / memory sectors | Brain Blast / Memory Game |
| Sirus | safe ring around Sirus | stay inside |
| Titan (Cortex) | Unstable Energy orbs | pop them far from you |
| Uber Elder | Volatile Anomaly (walk through at safe spot), Madness Propagators (kill) | |
| Elder p2 | Null Portals / Propagators | protect the Shaper |

## 5. Guide summary (from wiki strategy sections)
- Shaper: 4 nexus bosses → 3 phases; passages between phases 1→2 and 2→3 (kill Uncreated / Unshaped); Zana bubble once per phase; vortices become extreme in phase 3.
- Elder: p1 (propagators must be killed), p2 captured phase – protect Shaper for 4×35s restraints (W,E,S,N); p3 unstable phase; at 0% run to Zana bubble (don't portal out before it).
- Exarch/Eater: avoid "Buffered" invitation mod (ES recharges in immunity phases); meteor walls can be body-blocked by minions/totems/frost wall; teleports pass through walls.
- Sirus: ≥1M dps, 6k+ life+ES, movement skill; Ryslatha pantheon removes adds; throne phase ends when you come close.
- Uber versions: 4 fragments each, area level 85, area mod "Monsters take 70% less damage".

## 6. Not yet researched (phase 2)
Conquerors, Elder/Shaper guardians, Black Star, Infinite Hunger, Zorath, Saresh, Velka, Coven Queen, Atziri/Uber Atziri, Uber Lab, Trialmaster, Oriath Delirium, Breachlords.
