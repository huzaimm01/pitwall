// Engineer view, top-down map plus telemetry. Not compiled by the
// dotnet test project. The map math is in Core/Views.cs and the
// strategy calls are in Core/Engineer.cs, both tested there.
using UnityEngine;
using F1Game.Core;

public sealed class EngineerViewBehaviour : MonoBehaviour
{
    public string TelemetryLine(Car car, int lapsLeft)
    {
        return "Speed " + car.SpeedKmh.ToString("F0") + " kmh, wear "
            + car.WearPercent.ToString("F0") + "%, fuel "
            + car.Fuel.ToString("F0") + ", " + Engineer.TyreCall(car);
    }
}
