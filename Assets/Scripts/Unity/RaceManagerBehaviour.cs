// Unity wiring for the race. Not compiled by the dotnet test project.
// The core logic lives in Assets/Scripts/Core and is tested there.
// This file only connects it to Unity input and the two views.
// Placeholder car visuals are simple shapes until real car models are added.
using UnityEngine;
using F1Game.Core;

public sealed class RaceManagerBehaviour : MonoBehaviour
{
    private Race? race;
    private Track? track;

    void Start()
    {
        track = Track.Monza(laps: 5);
        var player = new Car("Player", Compound.Soft);
        race = new Race(track, player, new[]
        {
            new AiDriver("AI 1", 0.85),
            new AiDriver("AI 2", 0.80),
        });
    }

    void Update()
    {
        if (race == null || track == null) return;
        // Player 1 drives with W/S or Up/Down. Player 2 is the engineer
        // and uses the number keys to call strategy in the engineer view.
        bool throttle = Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow);
        bool brake = Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow);
        race.Step(Time.deltaTime, throttle, brake);
    }
}
