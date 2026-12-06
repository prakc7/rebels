# REBELS — Full Desktop-First Graphics, Gameplay and Unity Development Plan

**Version:** 4.1  
**Purpose:** single source of truth for desktop-first development prompts and implementation order.

> The images below are reference material, not final REBELS gameplay screenshots. Use them to understand the desired presentation, then create original REBELS assets and capture real screenshots from the running Unity build.

## 1. Visual target

Create a modern, realistic third-person tactical shooter with believable robot scale, physically correct weapon handling, a spacious industrial map, natural lighting and clean desktop presentation.

The target is **not** a glossy sci-fi showroom. Avoid:
- Mirror-like warehouse floors.
- Wet-looking dry concrete.
- Excessive bloom, lens flare or neon.
- Plastic-looking painted metal.
- Random clutter and excessive container stacks.
- Oversized robots or weapons.
- Fake HUD elements in environment concept images.
- Collage outputs when a single asset is requested.

### User reference: overall desktop and gameplay presentation

![Desktop menu reference](../01_Reference_Images/User_Uploads/09_Desktop_Main_Menu_Reference.webp)

![Warehouse gameplay reference](../01_Reference_Images/User_Uploads/05_Warehouse_Gameplay_Reference.webp)

![Outdoor cover reference](../01_Reference_Images/User_Uploads/04_Outdoor_Cover_Gameplay_Reference.webp)

## 2. Scope and release boundaries

### Current first release
- Offline single-player 1v1.
- One human player versus one intelligent AI robot.
- One main map: Nexus Industrial.
- Five playable robot identities.
- Desktop keyboard and mouse as primary input.

### Future mode
- Online 4v4 Team Deathmatch is **COMING SOON**.
- Do not create fake matchmaking, fake online players or pretend online play works.
- Future 4v4 rules remain 15-minute maximum, first to 40 confirmed eliminations, timeout higher score wins, tie is draw.

## 3. Locked character scale and identities

All robots use approximately **1.82 m** standing height, identical gameplay dimensions, common skeleton scale and equivalent damage region layout. Their identities differ through head geometry, sensor arrangement, armour panel design, outfit and restrained palette—not through hitbox size.

| Robot | Role | Outfit | Visual identity |
|---|---|---|---|
| PHANTOM | Assassin | GHOSTLINE INFILTRATOR | Narrow angular head, two slim recessed sensors, charcoal/black matte armour |
| BLAZE | Demolition | BREACHER TECH | Squared head, circular/hex sensors, industrial orange and graphite |
| TITAN | Defender | AEGIS DEFENDER | Layered face, steel-blue and dark steel armour |
| SENTINEL | Recon | SPECTRUM RECON | Asymmetric optical arrangement, navy/cyan details |
| MEDIC | Support | FIELD SUPPORT | Rounded-angular head, vertical sensors, white/green details |

### Character reference: anatomical damage concept

![Anatomical damage reference](../01_Reference_Images/User_Uploads/01_Anatomical_Damage_Reference.webp)

The image is only a conceptual reference. Actual hit regions must be fitted to the final robot rig and must follow its animated bones.

## 4. Map: Nexus Industrial

**Exact playable footprint: 150 m × 100 m = 15,000 m².**  
Main warehouse clear height: approximately 18–24 m.

Keep it open and readable. Do not create a cramped maze.

### Required locations
1. Central warehouse.
2. Open loading apron.
3. Compact control/office building.
4. Compact service/maintenance shed.
5. Limited mezzanine/catwalk.
6. Protected player spawn compound.
7. Protected AI spawn compound.
8. Perimeter fence/wall and gates.
9. Three connected route families: central, storage-side and office/loading-side.

The approved layout is not a request to fill every empty space. Start with greybox geometry, test traversal and sightlines, then add only useful art.

### Location references

![Control building reference](../01_Reference_Images/User_Uploads/10_Control_Building_Reference.webp)

![Side hangar reference](../01_Reference_Images/User_Uploads/11_Side_Hangar_Reference.webp)

![Wide warehouse reference](../01_Reference_Images/User_Uploads/08_Warehouse_Gameplay_Wide_Reference.webp)

## 5. Environment and material standards

### Concrete
- Dry warehouse concrete is matte, neutral grey, fine-grained and slightly varied.
- Starting roughness 0.75–0.90, metallic 0.0; calibrate in the selected render pipeline.
- Use small local damp patches only where plausible.
- No full-floor mirror reflection.

### Metal
- Painted steel has restrained satin reflection and subtle edge wear.
- Bare steel has realistic metallic response but is not chrome.
- Rubber is matte.
- Glass has controlled reflections and transparency.

### Lighting
- Natural daylight from skylights and loading doors.
- Practical industrial fixtures supplement, not replace, natural light.
- Neutral exposure and white balance.
- Soft directional shadows and restrained ambient occlusion.
- Avoid heavy cinematic fog, excessive bloom and orange/teal grading.
- Keep character silhouettes readable.

## 6. Character damage system — remove the generic cuboid

A single cuboid must not be the primary character damage collider.

Use two distinct systems:
1. **Movement collision:** CharacterController/capsule (or the existing equivalent).
2. **Damage hit regions:** bone-following colliders fitted to visible anatomy.

Required regions:
- Head/helmet.
- Chest.
- Abdomen.
- Left arm.
- Right arm.
- Left leg.
- Right leg.

Use spheres/capsules or carefully fitted compound shapes. Parent each hit region to the appropriate bone or update it from the rig. Avoid a large box around the entire robot. A hit must resolve once, then apply region multiplier, segment armour absorption and core HP damage.

The supplied anatomical reference shows a conceptual split-body visualisation; it is not a final collider layout.

## 7. Movement and animation

### Required desktop movement
- Idle and ready stance.
- Walk forward/back/strafe/diagonal.
- Run.
- Sprint.
- Crouch enter/hold/exit.
- Crouch walk.
- Jump, airborne, fall and land.
- Slide entry, slide loop, braking and recovery.
- Lean left/right.
- Peek around cover.
- Vault approved low obstacles.
- Climb ladder only where supported.
- Aim/ADS, fire, reload, weapon switch, grenade and knife handling.

### Movement quality
- Robot has weight and momentum, but input remains responsive.
- Feet contact ground naturally; minimise foot sliding.
- Knees and hips bend during crouch.
- Crouch lowers the capsule height while keeping its bottom at the floor.
- Never scale the entire robot down to crouch.
- Never move the root below ground.
- Lean moves upper body/camera subtly, not the whole collision capsule through walls.
- Slide requires movement and grounded state, has a short duration and recovery.
- Jump requires grounded state and uses gravity.

### Reference images

![Movement reference grid](../01_Reference_Images/User_Uploads/02_Movement_Gameplay_Reference_Grid.webp)

![Crouch gameplay reference](../01_Reference_Images/User_Uploads/07_Outdoor_Crouch_Gameplay_Reference.webp)

## 8. Weapon roster

### Primary weapons (12)
- VIPER AR
- HAVOC AR
- PHANTOM BURST
- SPECTRE SMG
- CYCLONE SMG
- THUNDER shotgun
- CRUSHER shotgun
- LONGSHOT sniper rifle
- FROSTBITE precision rifle
- TITAN LMG
- Rocket launcher
- MARAUDER DMR

### Secondary pistols (3)
- R-9 SERVICE PISTOL
- KESTREL BURST PISTOL
- BRAVO HEAVY PISTOL

### Melee
- Permanent knife.
- Optional shock baton and breaching tool only if approved.

Every firearm is a separate physical model held in the robot's hands. Include proper receiver, barrel, stock, magazine, grip, sight rail, attachment sockets, muzzle point, hand grip points, reload pose and aim alignment. No palm/eye/chest lasers and no body-mounted guns.

### Weapon visual reference

![Weapon and combat reference](../01_Reference_Images/User_Uploads/05_Warehouse_Gameplay_Reference.webp)

## 9. Tactical equipment and abilities

- Standard hand grenade: one carried at a time, 120-second recharge after release, 3-second fuse, maximum horizontal throw 12 m, initial blast radius 4.5 m with occlusion and falloff.
- BLAZE proximity mine: one active maximum, 180-second recharge after placement, 45-second lifetime, 1.5-second arming delay, approximately 2 m trigger radius, approximately 3 m initial blast radius.
- TITAN frontal shield: 6 seconds, 25-second cooldown, fixed durability, no hitbox enlargement.
- SENTINEL tracking pulse: 5 seconds, 180-second cooldown, initial 20 m scan radius, line-of-sight eligibility, private marker only.
- MEDIC healing field: 6 seconds, 35-second cooldown, no exceeding maximum health and no multiplicative stacking.
- PHANTOM camouflage: 5 seconds, 22-second cooldown, visible distortion, attacks cancel camouflage.
- Optional M-4 Compact Mortar only if approved: one shell per life, designated open loading apron, 15 m minimum, 15–30 m preferred, 35 m maximum, blocked by walls/roofs, visible projectile and counterplay.

## 10. Desktop camera, UI and settings

### Desktop interface
- 16:9 responsive layout.
- Main menu with REBELS branding and selected robot in an industrial hangar.
- Play 1v1, Robot Select, Loadout, Customise, Shop, Rankings, Settings, Profile/Stats.
- 4v4 Team Deathmatch labelled COMING SOON.
- Character preview can rotate with mouse.
- Desktop UI must not look like stretched mobile UI.

### Settings categories
**Graphics:** display mode, resolution, refresh rate if supported, quality preset, texture quality, shadows, anti-aliasing, ambient occlusion, reflections, view distance, effects, post-processing, render scale, VSync, FPS cap, motion blur.

**Audio:** master, music, SFX, footsteps, weapons, explosions, abilities, environment, UI/alerts, output device and spatial audio options if supported.

**Controls:** mouse sensitivity, ADS sensitivity, invert Y, key rebinding, hold/toggle crouch, hold/toggle sprint, reset defaults.

**Gameplay:** FOV, crosshair style/colour/size, hit markers, damage numbers toggle, subtitles, camera shake.

**Accessibility:** subtitle size, contrast, UI scale.

### UI reference

![REBELS UI feature reference](../01_Reference_Images/User_Uploads/03_REBELS_UI_Feature_Reference_Grid.webp)

![Desktop menu reference](../01_Reference_Images/User_Uploads/09_Desktop_Main_Menu_Reference.webp)

## 11. Audio and footsteps

- Footsteps are triggered from animation foot-contact events, not a timer.
- Surface types: concrete, metal stairs, catwalk/grating, wood pallets, ramp, gravel, office floor, ladder, vault landing and jump landing.
- Walk baseline 100%, 18 m starting detection radius.
- Run 115%, 22 m.
- Sprint 135%, 28 m.
- Crouched movement 25% amplitude of corresponding standing movement, 14 m.
- Stationary lean and stationary idle: no footstep event.
- Sound detection gives approximate direction and broad distance bands, not exact hidden coordinates.
- Walls, doors and machinery attenuate sound.
- Player and AI hearing rules are symmetrical.

## 12. AI fairness

The AI uses its own simulated camera, field of view, line of sight, occlusion and camera collision. It does not receive global player coordinates, wall vision or hidden inventory/health. Hearing provides approximate direction/distance and confidence decay. AI can remember last-seen positions and predict likely routes, but cannot know a hidden player's exact location. No extra health, damage, speed, fire rate or unfair vision at higher difficulty.

## 13. Graphics presets and desktop performance

Presets: Auto, Very Low, Low, Medium, High, Ultra. Individual controls for texture, shadows, view distance, materials, AA, AO, reflections, GI, particles, post-processing, resolution scale and FPS cap.

Competitive fairness locks: graphics settings must not change collision, cover, hitboxes, damage, AI sensing or enemy silhouette visibility.

Profile CPU/GPU frame time, average FPS, 1% lows, memory, texture memory, draw calls, shadow cost, loading and thermals. Do not claim a performance target until measured on the actual hardware.

## 14. Unity implementation rules

- Inspect Unity version, render pipeline, input system and existing scripts before editing.
- Use standard Unity C#; do not invent a "Unity Spark runtime API".
- Keep existing project architecture and working systems.
- Implement in phases and compile after each phase.
- Use prefabs and ScriptableObjects for reusable definitions where appropriate.
- Use object pooling for repeated projectiles/effects.
- Separate visual mesh, movement collision and damage hitboxes.
- Do not put all game logic in one giant script.

## 15. Required real in-game evidence

Capture actual screenshots from the running REBELS build:
1. Desktop main menu.
2. Each of five robots in selection screen.
3. Warehouse wide view.
4. Loading apron.
5. Control office.
6. Service shed.
7. Mezzanine.
8. Standing, crouch, lean, jump, slide and vault poses.
9. Weapon aim and reload.
10. Damage hitbox debug visualisation.
11. Desktop graphics settings.
12. Desktop audio settings.
13. Desktop controls settings.
14. Full 1v1 match.
15. Performance overlay and device/build metadata.

Never pass generated concept art as an actual REBELS gameplay screenshot.

## 16. Acceptance checklist

- [ ] Desktop is the primary quality target.
- [ ] Map footprint exactly 150 m × 100 m.
- [ ] Map remains open and uncluttered.
- [ ] Robots share 1.82 m target height and gameplay dimensions.
- [ ] Five unique head/sensor identities.
- [ ] No generic cuboid as primary damage hitbox.
- [ ] Anatomical hit regions follow the rig.
- [ ] Crouch does not sink into ground.
- [ ] Walk/run/sprint/jump/slide/lean/aim/reload blend correctly.
- [ ] Weapons are separate physical models and align to hands.
- [ ] Dry concrete is matte, not mirror-like.
- [ ] Desktop graphics/audio/controls settings work and persist.
- [ ] AI uses fair perception.
- [ ] Audio footsteps use animation contacts and surface types.
- [ ] Actual build tested and screenshots captured.
