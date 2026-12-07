// Career wiring. Not compiled by the dotnet test project.
// The season, points and save/load logic is in Core/Career.cs.
using UnityEngine;
using F1Game.Core;

public sealed class CareerManagerBehaviour : MonoBehaviour
{
    private Career career = new();

    public void SaveCareer()
    {
        career.SaveTo(Application.persistentDataPath + "/career.json");
    }

    public void LoadCareer()
    {
        string path = Application.persistentDataPath + "/career.json";
        if (System.IO.File.Exists(path)) career.LoadFrom(path);
    }
}
