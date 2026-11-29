# Shooter art (PixelLab, 2026-11-29)

Source art for the shooter rebuild: retro neon space. Not yet in any lesson tag.
Originals are in the instructor's PixelLab account, tagged `shooter`.

Import at **Pixels Per Unit 32**, Filter Mode Point, Compression None. A ship is
then 1 unit wide, as the Kenney ships were, so every tuned number stays.

| File | Use |
|---|---|
| `player.png` | Player ship, nose up, 32 × 32 (lesson); `player-alt.png` spare. Also the lives icon |
| `enemy.png`, `enemy-fast.png` | Lesson Enemy and Fast Enemy, nose down; `-alt` spares |
| `enemy-crab/squid/beetle.png` | Formation enemies (showcase) |
| `laser.png` | Player laser, 8 × 25 |
| `enemy-shot.png` | Enemy and boss shot |
| `powerup-spread/rapid/shield/life.png` | Power-ups (showcase) |
| `shield-ring.png` | 48 × 48 shield drawn around the 32 px ship |
| `boss-1.png`, `boss-2.png` | Level 1 and level 2 bosses, about 3 × 3 units |
| `space-level1.png`, `space-level2.png` | 576 × 640 nebula backdrops; seamless both ways, so Draw Mode Tiled and scroll |
| `stars-far.png`, `stars-near.png` | Transparent star layers, same size, seamless; scroll slower and faster than the nebula for depth |
| `planet-background.png` | Dimmed planet that drifts past in level 2; `planet.png` is the bright original |
| `asteroid.png`, `space-mine.png` | Extra hazards |
| `explosion-sheet-70x68x12.png` | 12 frames, 4 columns × 3 rows, 14 fps, plays once; `explosion-preview.gif` |

`make-space.cjs` regenerates the nebulas and star layers (Node, `sharp`):
`node make-space.cjs <outdir> 576 640`.

Title and score text keep Kenney Future, already in the project.
