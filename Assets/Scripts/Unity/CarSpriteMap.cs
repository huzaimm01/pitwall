// Maps a driver name to its placeholder car sprites.
// Not compiled by the dotnet test project.
// Sprites are set in the Unity inspector from Assets/Art/cars.
using UnityEngine;

public sealed class CarSpriteMap : MonoBehaviour
{
    public Sprite? playerTopDown;
    public Sprite? playerRear;
    public Sprite? ai1TopDown;
    public Sprite? ai1Rear;
    public Sprite? ai2TopDown;
    public Sprite? ai2Rear;
    public Sprite? ai3TopDown;
    public Sprite? ai3Rear;
    public Sprite? ai4TopDown;
    public Sprite? ai4Rear;

    public Sprite? TopDownFor(string driver)
    {
        return driver switch
        {
            "Player" => playerTopDown,
            "AI 1" => ai1TopDown,
            "AI 2" => ai2TopDown,
            "AI 3" => ai3TopDown,
            "AI 4" => ai4TopDown,
            _ => playerTopDown,
        };
    }

    public Sprite? RearFor(string driver)
    {
        return driver switch
        {
            "Player" => playerRear,
            "AI 1" => ai1Rear,
            "AI 2" => ai2Rear,
            "AI 3" => ai3Rear,
            "AI 4" => ai4Rear,
            _ => playerRear,
        };
    }
}
