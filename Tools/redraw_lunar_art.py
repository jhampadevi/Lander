"""Redraw the existing scene artwork locally with Pillow. Keeps Unity .meta files."""
from PIL import Image, ImageDraw
from pathlib import Path
import math
import random

ROOT = Path(__file__).resolve().parents[1] / "Assets" / "Textures"
S = 4
INK = "#18283b"
SHADE = "#30465c"
MID = "#527586"
LIGHT = "#a8c6c5"
IVORY = "#e5e3ce"
GOLD = "#e7ae66"
TEAL = "#66c9c3"


def canvas(w, h):
    im = Image.new("RGBA", (w*S, h*S))
    draw = ImageDraw.Draw(im)
    def poly(points, color):
        draw.polygon([(round(x*S), round(y*S)) for x, y in points], fill=color)
    def line(points, color, width=1):
        draw.line([(round(x*S), round(y*S)) for x, y in points],
                  fill=color, width=max(1, round(width*S)), joint="curve")
    def ellipse(box, color):
        draw.ellipse(tuple(round(v*S) for v in box), fill=color)
    return im, poly, line, ellipse


def save_sprite(im, name, size):
    im.resize(size, Image.Resampling.LANCZOS).save(ROOT / name)


def lander():
    im, p, l, e = canvas(245, 375)
    # Landing legs and compact engine bells.
    for side in (0, 1):
        def mirror(points):
            return [(244-x if side else x, y) for x, y in points]
        p(mirror([(57,234),(22,280),(13,346),(31,346),(39,292),(72,262)]), INK)
        p(mirror([(53,245),(27,282),(21,334),(31,334),(39,287),(65,258)]), MID)
        l(mirror([(28,291),(23,326)]), LIGHT, 3)
        p(mirror([(12,340),(35,340),(41,355),(7,355)]), SHADE)
        l(mirror([(10,354),(38,354)]), GOLD, 3)
    p([(91,286),(154,286),(165,326),(80,326)], INK)
    p([(100,315),(145,315),(154,348),(91,348)], SHADE)
    p([(95,341),(150,341),(157,357),(88,357)], MID)
    l([(91,357),(154,357)], GOLD, 4)
    # Faceted ceramic body, broad shoulders and tapered nose.
    p([(122,8),(148,20),(178,68),(191,205),(180,277),
       (155,307),(89,307),(64,277),(53,205),(66,68),(96,20)], INK)
    p([(122,13),(148,25),(173,72),(181,203),(163,275),
       (144,296),(99,296),(77,273),(62,203),(72,72),(97,25)], IVORY)
    p([(122,13),(148,25),(173,72),(181,203),(163,275),
       (144,296),(134,271),(147,194),(146,73)], LIGHT)
    p([(72,72),(89,58),(87,195),(77,253),(64,201)], "#b7c3b5")
    p([(88,66),(105,43),(137,43),(155,66),(159,132),
       (145,151),(100,151),(86,132)], INK)
    p([(94,70),(109,51),(133,51),(149,70),(152,124),
       (139,139),(105,139),(93,124)], "#285668")
    p([(99,72),(111,57),(131,57),(139,67),(102,96)], "#477d86")
    l([(101,75),(112,61),(129,61)], TEAL, 3)
    p([(96,166),(149,166),(150,246),(139,271),(106,271),(94,246)], SHADE)
    p([(102,173),(142,173),(142,239),(133,259),(111,259),(102,239)], INK)
    for y in (183,195,207):
        l([(110,y),(134,y)], TEAL, 3)
    l([(74,218),(85,258),(99,282)], GOLD, 3)
    l([(169,218),(159,258),(146,282)], GOLD, 3)
    l([(106,282),(138,282)], MID, 3)
    with Image.open(ROOT / "Lander.png") as old:
        save_sprite(im, "Lander.png", old.size)


def pad():
    im, p, l, e = canvas(876, 219)
    for x in (38, 667):
        p([(x,91),(x+160,91),(x+142,205),(x+10,205)], INK)
        p([(x+13,108),(x+140,108),(x+127,193),(x+23,193)], SHADE)
        l([(x+30,123),(x+31,178)], MID, 6)
        l([(x+103,123),(x+99,178)], MID, 6)
        p([(x,192),(x+146,192),(x+156,213),(x+2,213)], INK)
    p([(0,71),(92,5),(784,5),(876,71),(857,109),(19,109)], INK)
    p([(7,70),(98,12),(778,12),(869,70)], MID)
    p([(28,64),(105,21),(770,21),(847,64)], SHADE)
    p([(113,57),(167,27),(709,27),(763,57)], GOLD)
    p([(137,53),(173,33),(703,33),(739,53)], INK)
    l([(10,76),(866,76)], LIGHT, 3)
    p([(20,81),(856,81),(849,101),(27,101)], SHADE)
    for x in range(52, 825, 76):
        l([(x,91),(x+30,91)], TEAL, 3)
    with Image.open(ROOT / "LandingPad.png") as old:
        save_sprite(im, "LandingPad.png", old.size)


def sky():
    with Image.open(ROOT / "Background.png") as old:
        w, h = old.size
    im = Image.new("RGB", (w, h))
    px = im.load()
    for y in range(h):
        for x in range(w):
            u, v = 2*math.pi*x/w, 2*math.pi*y/h
            glow = (math.sin(u+0.6*math.sin(v)) + math.cos(v-u)) * 0.5
            px[x,y] = (round(12+3*glow), round(20+5*glow), round(36+8*glow))
    d = ImageDraw.Draw(im)
    rng = random.Random(19)
    for _ in range(w*h//2600):
        x, y = rng.randrange(w), rng.randrange(h)
        r = rng.choice((1,1,1,2))
        color = rng.choice(("#516779","#78949f","#a8b6b5","#c6bb9d"))
        d.ellipse((x-r,y-r,x+r,y+r), fill=color)
    im.save(ROOT / "Background.png")


def terrain():
    with Image.open(ROOT / "LunarTerrain.png") as old:
        w, h = old.size
    im = Image.new("RGB", (w,h))
    px = im.load()
    for y in range(h):
        for x in range(w):
            u, v = 2*math.pi*x/w, 2*math.pi*y/h
            # Periodic fields keep the fill tile seamless.
            broad = math.sin(3*u+math.sin(2*v))*math.cos(2*v-u)
            # The terrain object is rotated 90 degrees in the scene.
            layer = math.sin(12*u+2*math.sin(2*v)+0.7*math.cos(3*v+u))
            ridge = max(0, 1-abs(layer)*5)
            grain = (math.sin(113*u+79*v)*math.cos(83*v-47*u))*2
            z = 7*broad + 2*layer - 3*ridge + grain
            px[x,y] = (round(53+z), round(65+z), round(82+z))
    d = ImageDraw.Draw(im, "RGBA")
    rng = random.Random(12)
    for _ in range(24):
        x,y = rng.randrange(w),rng.randrange(h)
        r = rng.randrange(8,35)
        # Repeat across borders to retain seamless wrapping.
        for ox in (-w,0,w):
            for oy in (-h,0,h):
                a,b=x+ox,y+oy
                box=(a-r*.6,b-r,a+r*.6,b+r)
                d.arc(box, 185, 340, fill=(130,154,167,65), width=2)
                d.arc(box, 5, 160, fill=(20,31,48,90), width=3)
    im.save(ROOT / "LunarTerrain.png")


if __name__ == "__main__":
    lander()
    pad()
    sky()
    terrain()
