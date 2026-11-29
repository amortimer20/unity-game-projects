// Seamless (both axes) pixel-art nebula and star layers for a vertical scroller.
// usage: node space.cjs <outdir> <W> <H>
const sharp = require(process.cwd() + '/node_modules/sharp');
const [out, Ws, Hs] = process.argv.slice(2);
const W = +Ws, H = +Hs;

function rng(seed) { return () => { seed = (seed * 1664525 + 1013904223) >>> 0; return seed / 4294967296; }; }

// periodic value noise on a grid of (gx, gy) cells, wrapping
function makeNoise(gx, gy, seed) {
  const r = rng(seed), g = [];
  for (let i = 0; i < gx * gy; i++) g.push(r());
  const sm = t => t * t * (3 - 2 * t);
  return (x, y) => {
    const fx = x / W * gx, fy = y / H * gy;
    const x0 = Math.floor(fx), y0 = Math.floor(fy), tx = sm(fx - x0), ty = sm(fy - y0);
    const v = (i, j) => g[((j % gy + gy) % gy) * gx + ((i % gx + gx) % gx)];
    const a = v(x0, y0) * (1 - tx) + v(x0 + 1, y0) * tx;
    const b = v(x0, y0 + 1) * (1 - tx) + v(x0 + 1, y0 + 1) * tx;
    return a * (1 - ty) + b * ty;
  };
}
function fbm(seed) {
  const o = [makeNoise(3, 4, seed), makeNoise(6, 8, seed + 1), makeNoise(12, 16, seed + 2), makeNoise(24, 32, seed + 3)];
  return (x, y) => (o[0](x, y) * 0.5 + o[1](x, y) * 0.25 + o[2](x, y) * 0.15 + o[3](x, y) * 0.1);
}
const bayer = [[0, 8, 2, 10], [12, 4, 14, 6], [3, 11, 1, 9], [15, 7, 13, 5]];
const hex = h => [1, 3, 5].map(i => parseInt(h.slice(i, i + 2), 16));

async function nebula(name, ramp, accentRamp, seed) {
  const f = fbm(seed), g = fbm(seed + 50);
  const R = ramp.map(hex), A = accentRamp.map(hex);
  const buf = Buffer.alloc(W * H * 3);
  for (let y = 0; y < H; y++) for (let x = 0; x < W; x++) {
    let v = f(x, y); v = Math.max(0, (v - 0.36) / 0.6); // clouds
    let a = g(x, y); a = Math.max(0, (a - 0.6) / 0.35);  // accent wisps
    const d = (bayer[y % 4][x % 4] + 0.5) / 16;
    const useA = false;
    const ramp_ = useA ? A : R, t = Math.min(0.999, useA ? a : v);
    const idx = Math.min(ramp_.length - 1, Math.floor(t * (ramp_.length - 1) + d));
    const c = ramp_[idx], o = (y * W + x) * 3;
    buf[o] = c[0]; buf[o + 1] = c[1]; buf[o + 2] = c[2];
  }
  await sharp(buf, { raw: { width: W, height: H, channels: 3 } }).png().toFile(`${out}/${name}.png`);
}

async function stars(name, n, seed, bright) {
  const r = rng(seed), buf = Buffer.alloc(W * H * 4);
  const put = (x, y, c, a) => { x = (x + W) % W; y = (y + H) % H; const o = (y * W + x) * 4; buf[o] = c[0]; buf[o + 1] = c[1]; buf[o + 2] = c[2]; buf[o + 3] = a; };
  const cols = bright ? ['#ffffff', '#bff4ff', '#ffd6f5'] : ['#6b6f9e', '#8a7fb8', '#5d7fa8'];
  for (let i = 0; i < n; i++) {
    const x = Math.floor(r() * W), y = Math.floor(r() * H), c = hex(cols[Math.floor(r() * cols.length)]);
    put(x, y, c, 255);
    if (bright && r() < 0.25) { const dim = c.map(v => Math.round(v * 0.55)); put(x + 1, y, dim, 255); put(x - 1, y, dim, 255); put(x, y + 1, dim, 255); put(x, y - 1, dim, 255); }
  }
  await sharp(buf, { raw: { width: W, height: H, channels: 4 } }).png().toFile(`${out}/${name}.png`);
}

(async () => {
  await nebula('space-level1', ['#07081a', '#0b0d22', '#121433', '#1c1b4a', '#2a2366', '#3b2a80'], ['#0b0d22', '#0f2a45', '#15415f', '#1d5a78'], 7);
  await nebula('space-level2', ['#0d0610', '#170a14', '#260e1a', '#3c1320', '#581b25', '#7a2a28'], ['#170a14', '#2e1530', '#441c45', '#5a2558'], 11);
  await stars('stars-far', 260, 3, false);
  await stars('stars-near', 70, 9, true);
})();
