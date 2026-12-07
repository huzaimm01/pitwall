#!/usr/bin/env python3
"""Generate Phase 1 placeholder art as SVG files.

All art is simple vector shapes, no CAD car models, no photos.
Run: python3 tools/generate-art.py
Output: Assets/Art/
"""
import os

ROOT = os.path.join(os.path.dirname(__file__), "..", "Assets", "Art")
os.makedirs(os.path.join(ROOT, "cars", "top-down"), exist_ok=True)
os.makedirs(os.path.join(ROOT, "cars", "rear"), exist_ok=True)
os.makedirs(os.path.join(ROOT, "track"), exist_ok=True)
os.makedirs(os.path.join(ROOT, "ui"), exist_ok=True)

TEAMS = {
    "player": "#C8102E",
    "ai1": "#0057A8",
    "ai2": "#FFD200",
    "ai3": "#007A33",
    "ai4": "#FF6B00",
}


def write(path, text):
    with open(path, "w", encoding="utf-8") as f:
        f.write(text)
    print("wrote", path)


def car_top_down(color, label):
    return """<svg xmlns="http://www.w3.org/2000/svg" width="100" height="200" viewBox="0 0 100 200">
  <!-- Placeholder top-down F1 car. Nose points up. Not a CAD model. -->
  <rect x="8" y="30" width="18" height="34" rx="4" fill="#111111"/>
  <rect x="74" y="30" width="18" height="34" rx="4" fill="#111111"/>
  <rect x="8" y="140" width="18" height="34" rx="4" fill="#111111"/>
  <rect x="74" y="140" width="18" height="34" rx="4" fill="#111111"/>
  <rect x="18" y="8" width="64" height="14" rx="3" fill="{c}"/>
  <polygon points="42,22 58,22 54,70 46,70" fill="{c}"/>
  <rect x="38" y="70" width="24" height="52" rx="8" fill="{c}"/>
  <ellipse cx="50" cy="96" rx="9" ry="12" fill="#111111"/>
  <polygon points="38,122 62,122 58,168 42,168" fill="{c}"/>
  <rect x="14" y="168" width="72" height="14" rx="3" fill="{c}"/>
  <text x="50" y="196" font-family="sans-serif" font-size="10" fill="#222222" text-anchor="middle">{label}</text>
</svg>
""".format(c=color, label=label)


def car_rear(color, label):
    return """<svg xmlns="http://www.w3.org/2000/svg" width="200" height="120" viewBox="0 0 200 120">
  <!-- Placeholder rear view F1 car for the pseudo-3D driver view. Not a CAD model. -->
  <rect x="10" y="18" width="180" height="12" rx="3" fill="{c}"/>
  <rect x="55" y="30" width="90" height="34" rx="8" fill="{c}"/>
  <rect x="88" y="38" width="24" height="18" rx="4" fill="#111111"/>
  <rect x="18" y="64" width="26" height="38" rx="6" fill="#111111"/>
  <rect x="156" y="64" width="26" height="38" rx="6" fill="#111111"/>
  <rect x="40" y="64" width="120" height="26" rx="6" fill="#222222"/>
  <rect x="70" y="90" width="60" height="12" rx="3" fill="{c}"/>
  <text x="100" y="114" font-family="sans-serif" font-size="10" fill="#222222" text-anchor="middle">{label}</text>
</svg>
""".format(c=color, label=label)


for name, color in TEAMS.items():
    write(os.path.join(ROOT, "cars", "top-down", name + ".svg"),
          car_top_down(color, name.upper()))
    write(os.path.join(ROOT, "cars", "rear", name + ".svg"),
          car_rear(color, name.upper()))

# Monza track background, simplified outline from Core/Views.cs.
# Outline points in km, mapped to a 1200 by 800 canvas.
OUTLINE = [(0.0, 0.0), (1.1, 0.0), (1.3, 0.3), (1.6, 0.2), (2.1, 0.5),
           (2.6, 0.4), (2.9, 0.7), (3.4, 0.6), (3.9, 1.0), (4.4, 0.9),
           (4.8, 0.4), (5.0, 0.0), (4.2, -0.4), (2.5, -0.5), (1.0, -0.4)]


def px(p):
    x = 100 + p[0] * 200
    y = 420 - p[1] * 260
    return x, y


pts = " ".join("%.0f,%.0f" % px(p) for p in OUTLINE)
track_svg = """<svg xmlns="http://www.w3.org/2000/svg" width="1200" height="800" viewBox="0 0 1200 800">
  <!-- Placeholder Monza track background. Simplified outline, not a survey. -->
  <rect width="1200" height="800" fill="#3A7D44"/>
  <rect x="40" y="40" width="1120" height="720" fill="#2F6B38"/>
  <polyline points="{pts}" fill="none" stroke="#E8E8E8" stroke-width="34" stroke-linejoin="round" stroke-linecap="round"/>
  <polyline points="{pts}" fill="none" stroke="#3C3C3C" stroke-width="26" stroke-linejoin="round" stroke-linecap="round"/>
  <polyline points="{pts}" fill="none" stroke="#FFFFFF" stroke-width="2" stroke-dasharray="18 14" opacity="0.7"/>
  <!-- Start/finish, checkered, at the first outline point. -->
  <g transform="translate(100,420) rotate(-90)">
    <rect x="-30" y="-8" width="60" height="16" fill="#FFFFFF"/>
    <rect x="-30" y="-8" width="10" height="8" fill="#111111"/>
    <rect x="-10" y="-8" width="10" height="8" fill="#111111"/>
    <rect x="10" y="-8" width="10" height="8" fill="#111111"/>
    <rect x="-20" y="0" width="10" height="8" fill="#111111"/>
    <rect x="0" y="0" width="10" height="8" fill="#111111"/>
    <rect x="20" y="0" width="10" height="8" fill="#111111"/>
  </g>
  <!-- Kerbs at the Rettifilo, red and white. -->
  <rect x="300" y="380" width="60" height="10" fill="#C8102E"/>
  <rect x="360" y="380" width="60" height="10" fill="#FFFFFF"/>
  <rect x="420" y="380" width="60" height="10" fill="#C8102E"/>
  <!-- Pit lane marker, dashed line inside the start straight. -->
  <line x1="120" y1="470" x2="340" y2="470" stroke="#FFD200" stroke-width="4" stroke-dasharray="16 12"/>
  <text x="140" y="500" font-family="sans-serif" font-size="18" fill="#FFD200">PIT LANE</text>
  <text x="100" y="760" font-family="sans-serif" font-size="18" fill="#FFFFFF">MONZA - PLACEHOLDER TRACK ART</text>
</svg>
""".format(pts=pts)
write(os.path.join(ROOT, "track", "monza.svg"), track_svg)

# UI art. Plain functional labels, no purple, no emojis.
tyre_defs = [("soft", "#C8102E", "S", "SOFT"), ("medium", "#FFD200", "M", "MEDIUM"),
             ("hard", "#E8E8E8", "H", "HARD")]
for slug, color, letter, name in tyre_defs:
    write(os.path.join(ROOT, "ui", "tyre-" + slug + ".svg"),
          """<svg xmlns="http://www.w3.org/2000/svg" width="80" height="80" viewBox="0 0 80 80">
  <circle cx="40" cy="40" r="34" fill="#111111"/>
  <circle cx="40" cy="40" r="26" fill="{c}"/>
  <circle cx="40" cy="40" r="10" fill="#111111"/>
  <text x="40" y="46" font-family="sans-serif" font-size="16" font-weight="bold" fill="#111111" text-anchor="middle">{letter}</text>
  <text x="40" y="76" font-family="sans-serif" font-size="10" fill="#222222" text-anchor="middle">{name}</text>
</svg>
""".format(c=color, letter=letter, name=name))

write(os.path.join(ROOT, "ui", "fuel-gauge.svg"),
      """<svg xmlns="http://www.w3.org/2000/svg" width="240" height="60" viewBox="0 0 240 60">
  <rect x="10" y="10" width="220" height="24" rx="4" fill="#111111"/>
  <rect x="14" y="14" width="150" height="16" rx="2" fill="#007A33"/>
  <text x="10" y="52" font-family="sans-serif" font-size="14" fill="#222222">FUEL</text>
  <text x="210" y="52" font-family="sans-serif" font-size="14" fill="#222222">E</text>
  <text x="30" y="52" font-family="sans-serif" font-size="14" fill="#222222">F</text>
</svg>
""")

write(os.path.join(ROOT, "ui", "pit-board.svg"),
      """<svg xmlns="http://www.w3.org/2000/svg" width="240" height="120" viewBox="0 0 240 120">
  <rect x="5" y="5" width="230" height="110" rx="6" fill="#111111"/>
  <text x="120" y="40" font-family="sans-serif" font-size="28" font-weight="bold" fill="#FFD200" text-anchor="middle">PIT</text>
  <text x="120" y="70" font-family="sans-serif" font-size="16" fill="#FFFFFF" text-anchor="middle">LAP 3 / 5</text>
  <text x="120" y="96" font-family="sans-serif" font-size="16" fill="#FFFFFF" text-anchor="middle">GAP +2.4S</text>
</svg>
""")

write(os.path.join(ROOT, "ui", "position-tower.svg"),
      """<svg xmlns="http://www.w3.org/2000/svg" width="160" height="180" viewBox="0 0 160 180">
  <rect x="5" y="5" width="150" height="170" rx="6" fill="#111111"/>
  <text x="80" y="30" font-family="sans-serif" font-size="16" font-weight="bold" fill="#FFFFFF" text-anchor="middle">POSITIONS</text>
  <text x="20" y="60" font-family="sans-serif" font-size="16" fill="#C8102E">P1 PLAYER</text>
  <text x="20" y="88" font-family="sans-serif" font-size="16" fill="#0057A8">P2 AI 1</text>
  <text x="20" y="116" font-family="sans-serif" font-size="16" fill="#FFD200">P3 AI 2</text>
  <text x="20" y="144" font-family="sans-serif" font-size="16" fill="#007A33">P4 AI 3</text>
</svg>
""")

for slug, label in [("race", "RACE"), ("career", "CAREER"), ("quit", "QUIT")]:
    write(os.path.join(ROOT, "ui", "button-" + slug + ".svg"),
          """<svg xmlns="http://www.w3.org/2000/svg" width="220" height="60" viewBox="0 0 220 60">
  <rect x="5" y="5" width="210" height="50" rx="6" fill="#222222"/>
  <rect x="5" y="5" width="210" height="50" rx="6" fill="none" stroke="#FFFFFF" stroke-width="2"/>
  <text x="110" y="38" font-family="sans-serif" font-size="20" fill="#FFFFFF" text-anchor="middle">{label}</text>
</svg>
""".format(label=label))

print("done")
