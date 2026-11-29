# Junkyard art (PixelLab, 2026-11-29)

Source art for the Junkyard rebuild. Not yet in any lesson tag. Made with PixelLab
on a paid plan; originals are in the instructor's PixelLab account, tagged `junkyard`.

License: see `pixellab-license.txt`.

Import at **Pixels Per Unit 26** (a crate's width), Filter Mode Point, Compression None.

| File | Use |
|---|---|
| `crate.png`, `crate-heavy.png` | 26 × 26, fill their square edge to edge (lesson Crate and Heavy Crate) |
| `ball.png` | 22 × 22 wrecking ball (lesson) |
| `ground.png` | 64 × 48, repeats sideways; SpriteRenderer Draw Mode Tiled |
| `background.png` | Sunset scrapyard, hazed 50% so props stand out (lesson) |
| `background-unhazed.png` | The same before haze (title screen) |
| `stage-noon/rain/night/dusk.png` | Showcase stages, each hazed to its own light; night needs a dark Global Light 2D |
| `crate-piece-1..4.png`, `crate-heavy-piece-1..4.png` | Breakable crates: each piece on the full 26 × 26 canvas, so spawning all four at the crate's position reassembles it; PolygonCollider2D |
| `barrel-explosive.png` | Explosive barrel |
| `explosion-sheet-113x127x11.png` | 11 frames, 4 columns × 3 rows, 12 fps, plays once; `explosion-preview.gif` |
| `crane.png`, `chain-link.png`, `hook.png` | Wrecking crane; the pulley is the top-right pixel |
| `tv.png`, `tires.png`, `crate-broken.png`, `plank-shard.png`, `metal-shard.png`, `sign-wood.png`, `sign-metal.png` | Extra props and title-screen sign |

Title and score text use Kenney Pixel (CC0, already in `platformer/Assets/Fonts`).
