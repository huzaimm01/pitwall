# Art

All files here are placeholders I made as simple SVG shapes. They are
not CAD car models. Real car models are separate work.

## Files

Cars, top-down view, nose up: cars/top-down/player.svg (red),
ai1.svg (blue), ai2.svg (yellow), ai3.svg (green), ai4.svg (orange).
Cars, rear view, for the pseudo-3D driver view: cars/rear/ with the
same five colours and names.
Track: track/monza.svg, a simplified Monza background with grass,
track, a dashed centre line, start/finish, kerbs at the Rettifilo
and a pit lane marker. The outline is a simplified shape, not a survey.
UI: ui/tyre-soft.svg, ui/tyre-medium.svg, ui/tyre-hard.svg,
ui/fuel-gauge.svg, ui/pit-board.svg, ui/position-tower.svg,
ui/button-race.svg, ui/button-career.svg, ui/button-quit.svg.
Labels are plain text. No purple, no glass look, no emojis.

## How they map to Unity

SVGs are text, so they commit cleanly. To use one in Unity, import
the SVG with the Unity Vector Graphics package, or export it to PNG
at the size you need and import the PNG as a Sprite. Set the top-down
cars to 100 by 200 pixels, the rear cars to 200 by 120, the track to
1200 by 800, and the UI art to its file size. CarSpriteMap.cs in
Assets/Scripts/Unity maps a driver name to its two car sprites.

## Regenerating

Run python3 tools/generate-art.py from the project root. It rewrites
every SVG in this folder from the same shapes and colours.
