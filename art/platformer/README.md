# Platformer art (PixelLab, 2026-11-29)

Source art for the platformer rebuild: forest, cave, castle. Not yet in any lesson tag.
Originals are in the instructor's PixelLab account, tagged `platformer`; characters are
PixelLab characters.

Import at **Pixels Per Unit 32**, Filter Mode Point, Compression None. Tiles are
32 × 32 (1 unit) and character frames 64 × 64 (2 units), so every size in the level
and every tuned number match the Pixel Adventure build (16 px tiles at 16 PPU); the
art simply has twice the detail.

**Three heroes to choose from: the Little Knight, the Astronaut, and Eddie the Eagle**
(St. Edward's mascot as an original character, in green and gold). All three have the
same strips, frame size and frame counts, so every step is identical whichever one a
student picks:

| File (`hero-knight-*`, `hero-astronaut-*` or `hero-eddie-*`) | Use |
|---|---|
| `-idle-4f.png`, `-run-6f.png` | Lesson Idle and Run strips, 64 × 64 frames, facing right (flip for left) |
| `-jump.png`, `-fall.png` | Lesson Jump and Fall poses |
| `-hurt-4f.png` | Hurt recoil |
| `-doublejump-4f.png`, `-dash-6f.png` | Showcase double jump (a tucked hop) and dash |

| File | Use |
|---|---|
| `goblin-walk-6f.png` | Lesson enemy (forest), replaces Mask Dude |
| `bat-fly-6f.png`, `knight-walk-6f.png` | Showcase cave bat and castle skeleton knight |
| `tiles-forest.png`, `tiles-cave.png`, `tiles-castle.png` | 768 × 256 tilesets in the 3 × 3 (Godot) layout; slice 32 × 32 |
| `background-forest/cave/castle.png` | 448 × 448, seamless sideways (edges crossfaded), hazed; Draw Mode Tiled and scroll slower than the camera; `-unhazed` versions |
| `spikes.png`, `shot.png` | Lesson hazard and the player's shot (32 × 32); `shot-cyan.png` spare |
| `checkpoint-empty.png`, `checkpoint-flag.png` | Lesson checkpoint before and after it is reached (the same pole) |
| `goal-trophy.png` | Lesson goal (the End) |
| `exit-portal.png`, `flag-checkered.png` | Showcase next-level exit, level end |
| `platform-wood.png`, `platform-stone.png` | Moving platforms (about 2 units wide) |
| `platform-jump-through.png` | Jump-through (one-way) platform |
| `spring.png` | Bounce pad |
| `coin-1/2/3.png` | Coin spin: face, turned, edge (play 1-2-3-2) |
| `gem-red/blue/green.png`, `heart.png`, `key.png`, `potion.png`, `star.png`, `chest-closed/open.png`, `mushroom.png`, `barrel.png` | Collectibles (32 × 32) |
| `bush.png`, `bush-berries.png`, `pine.png`, `rock.png`, `torch.png`, `banner.png`, `crystals-blue/teal.png`, `crate.png`, `ladder.png`, `mushroom-giant.png`, `armor-statue.png`, `pillar.png`, `lantern.png`, `sign-arrow.png`, `spiked-ball.png` | Scenery and extra hazards |

Title and score text keep Kenney Pixel, already in the project.
