# Pitwall

I am building a 2D F1 game in Unity with C#. Phase 1 is local 2-player, driver plus engineer, with AI opponents and a career mode. Multiplayer is not in Phase 1.

The driver view is pseudo-3D, OutRun style. The engineer view is a top-down map with telemetry for tyres, fuel and pit timing. The first track is Monza, 5.793 km with 11 turns, run clockwise. Phase 1 races are 5 laps, not the 53 lap Grand Prix. Corner names and order are real. Distances along the lap and corner target speeds are arcade approximations, not official sector data.

The core race logic is in Assets/Scripts/Core and has no Unity dependency, so I can test it without the Unity editor. It covers track, arcade car physics, tyre wear, fuel, AI drivers, race positions and timing, engineer calls, and a career skeleton with F1 points, 25 for a win down to 1 for 10th, and simple upgrades for top speed, tyre life and fuel efficiency. Career saves to JSON.

Car sprites and track art are placeholders I made as simple SVG shapes in Assets/Art. They are not CAD car models. My car models are separate work. The art covers a top-down and a rear view car in five team colours, a simplified Monza background with start/finish, kerbs and a pit lane marker, tyre icons, a fuel gauge, a pit board, a position tower and menu buttons.

I verified the core logic with dotnet 8.0.428: 43 tests pass, 0 fail, run with dotnet run in tests/F1Game.Tests. Unity 6000.0.64f1 is installed here with a Personal licence, and the project opens in the editor in batch mode with no compiler errors. Career saves to JSON with hand-rolled code, because System.Text.Json is not in Unity. I have not run a built game yet. The scene file is a minimal Main Camera plus RaceManager setup.

Limits I know about: the track outline is a simplified shape, corner distances are approximate, pit stops are a flat 20 seconds, AI is a skill level with a rubber band, and the career season is 5 rounds at Monza only.
