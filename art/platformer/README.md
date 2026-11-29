# Platformer art (PixelLab, 2026-11-29)

Source art for the platformer rebuild: forest, cave, castle. Not yet in any lesson tag.
Originals are in the instructor's PixelLab account, tagged `platformer`; characters are
PixelLab characters (the hero is the course's style anchor).

Import at **Pixels Per Unit 16**, Filter Mode Point, Compression None, as Pixel
Adventure was. Characters are 32 × 32 frames (2 units), tiles 16 × 16 (1 unit).

| File | Use |
|---|---|
| `hero-idle-4f.png`, `hero-run-6f.png` | Lesson Idle and Run strips, 32 × 32 frames, facing right (flip for left) |
| `hero-jump.png`, `hero-fall.png` | Lesson Jump and Fall poses |
| `hero-hurt-4f.png` | Hurt recoil |
| `hero-doublejump-6f.png`, `hero-dash-6f.png` | Showcase double jump (a flip) and dash |
| `goblin-walk-6f.png` | Lesson enemy (forest), replaces Mask Dude |
| `bat-fly-6f.png`, `knight-walk-6f.png` | Showcase cave and castle enemies |
| `tiles-forest.png`, `tiles-cave.png`, `tiles-castle.png` | 384 × 128 tilesets in the 3 × 3 (Godot) layout; slice 16 × 16 |
| `background-forest/cave/castle.png` | 688 × 380 backgrounds, hazed so the level reads in front; `-unhazed` originals |
| `spikes.png`, `shot.png` | Lesson hazard and the player's shot, 16 × 16 |
| `checkpoint-empty.png`, `checkpoint-flag.png` | Lesson checkpoint before and after it is reached |
| `goal-trophy.png` | Lesson goal (the End) |
| `exit-portal.png`, `flag-checkered.png` | Showcase next-level exit, level end |
| `platform-wood.png`, `platform-stone.png` | Moving platforms (28 px wide) |
| `platform-jump-through.png` | Jump-through (one-way) platform |
| `spring.png` | Bounce pad |
| `coin-a.png`, `coin-b.png`, `gem-red/blue/green.png`, `heart.png`, `key.png`, `potion.png`, `star.png`, `chest-closed/open.png`, `mushroom.png` | Collectibles (16 × 16); the two coins are a two-frame spin |
| `bush.png`, `pine.png`, `rock.png`, `torch.png`, `banner.png`, `crystals.png`, `crate.png`, `spiked-ball.png`, `ladder.png`, `sign-arrow.png` | Scenery and extra hazards |

Title and score text keep Kenney Pixel, already in the project.
