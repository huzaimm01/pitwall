// Driver view, pseudo-3D. Not compiled by the dotnet test project.
// The projection math is in Core/Views.cs and is tested there.
// This file draws roadside sprites scaled by Pseudo3dView in Unity.
using UnityEngine;
using F1Game.Core;

public sealed class DriverViewBehaviour : MonoBehaviour
{
    // Car sprites are placeholders until real car models are added.
    public Sprite? carSprite;

    public Vector2 Project(float lateralM, float distanceAheadM)
    {
        float x = (float)Pseudo3dView.ScreenX(lateralM, distanceAheadM, Screen.width);
        float y = (float)Pseudo3dView.ScreenY(distanceAheadM, Screen.height);
        return new Vector2(x, y);
    }
}
