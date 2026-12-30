// Generate a seamless lunar rock texture for the terrain Sprite Shape.
const fs = require('fs');
const zlib = require('zlib');
const path = require('path');

const size = 1024;
const tau = Math.PI * 2;
let seed = 23819;
function random() {
    seed = (Math.imul(seed, 1664525) + 1013904223) >>> 0;
    return seed / 4294967296;
}

// Wrap the noise grids so opposite edges join cleanly.
function noiseGrid(n) {
    const values = Array.from({ length: n * n }, () => random() * 2 - 1);
    const smooth = t => t * t * (3 - 2 * t);
    const at = (x, y) => values[(y % n) * n + (x % n)];
    return (u, v) => {
        const x = u * n, y = v * n;
        const ix = Math.floor(x), iy = Math.floor(y);
        const fx = smooth(x - ix), fy = smooth(y - iy);
        const a = at(ix, iy) * (1 - fx) + at(ix + 1, iy) * fx;
        const b = at(ix, iy + 1) * (1 - fx) + at(ix + 1, iy + 1) * fx;
        return a * (1 - fy) + b * fy;
    };
}
const broad = noiseGrid(8), medium = noiseGrid(32), fine = noiseGrid(128);
const craters = Array.from({ length: 25 }, () => ({
    x: random(), y: random(), radius: 0.012 + random() ** 2 * 0.065,
    stretch: 0.65 + random() * 0.35
}));
const pixels = Buffer.alloc((size * 4 + 1) * size);
const clamp = x => Math.max(0, Math.min(255, Math.round(x)));

for (let y = 0; y < size; y++) {
    for (let x = 0; x < size; x++) {
        const u = x / size, v = y / size;
        const n = broad(u, v), m = medium(u, v), f = fine(u, v);
        // Wavy sediment bands and small grains.
        const band = Math.sin(tau * (v * 12 + 0.7 * Math.sin(tau * u) + n * 0.32));
        const seam = Math.max(0, 1 - Math.abs(band) * 7);
        let shade = n * 15 + m * 8 + f * 5 + (random() - 0.5) * 7;
        shade += band * 3 - seam * 8;
        for (const crater of craters) {
            let dx = u - crater.x, dy = v - crater.y;
            dx -= Math.round(dx);
            dy -= Math.round(dy);
            const distance = Math.sqrt(dx * dx + (dy / crater.stretch) ** 2) / crater.radius;
            if (distance > 1.4) continue;
            const rim = Math.max(0, 1 - Math.abs(distance - 1) * 7);
            shade += rim * (8 - 28 * dy / crater.radius);
            if (distance < 0.9) shade -= (1 - distance / 0.9) * 9;
        }
        const i = y * (size * 4 + 1) + 1 + x * 4;
        pixels[i] = clamp(43 + shade * 0.85 + seam * 3);
        pixels[i + 1] = clamp(58 + shade);
        pixels[i + 2] = clamp(82 + shade * 1.15);
        pixels[i + 3] = 255;
    }
}

// Write a standard PNG using Node's built-in compression.
function crc32(data) {
    let crc = 0xffffffff;
    for (const byte of data) {
        crc ^= byte;
        for (let i = 0; i < 8; i++) crc = (crc >>> 1) ^ (0xedb88320 & -(crc & 1));
    }
    return (crc ^ 0xffffffff) >>> 0;
}
function chunk(type, data) {
    const name = Buffer.from(type);
    const length = Buffer.alloc(4), crc = Buffer.alloc(4);
    length.writeUInt32BE(data.length);
    crc.writeUInt32BE(crc32(Buffer.concat([name, data])));
    return Buffer.concat([length, name, data, crc]);
}
const header = Buffer.alloc(13);
header.writeUInt32BE(size, 0);
header.writeUInt32BE(size, 4);
header[8] = 8;
header[9] = 6;
const png = Buffer.concat([
    Buffer.from([137, 80, 78, 71, 13, 10, 26, 10]),
    chunk('IHDR', header), chunk('IDAT', zlib.deflateSync(pixels)),
    chunk('IEND', Buffer.alloc(0))
]);
fs.writeFileSync(path.join(__dirname, '../Assets/Textures/LunarTerrain.png'), png);
