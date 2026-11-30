namespace EVCalculator.Models;

/// <summary>What the user keys in. Saved in the browser so it is still there next time.</summary>
public sealed class TripInputs
{
    /// <summary>Usable battery capacity in kWh.</summary>
    public double Capacity { get; set; } = 75;
    /// <summary>Odometer at the start of the trip, in km.</summary>
    public double StartOdo { get; set; } = 12500;
    /// <summary>Odometer at the end of the trip, in km.</summary>
    public double EndOdo { get; set; } = 12780;
    /// <summary>Battery level (state of charge) at the start of the trip, in %.</summary>
    public double StartSoc { get; set; } = 90;
    /// <summary>Battery level at the end of the trip, in %.</summary>
    public double EndSoc { get; set; } = 35;
    /// <summary>Charger power in kW.</summary>
    public double Charger { get; set; } = 11;

    public static TripInputs Defaults() => new();

    /// <summary>Replaces values that cannot be shown or used (NaN, infinity) with the defaults.</summary>
    public void Sanitize()
    {
        var d = Defaults();
        Capacity = Finite(Capacity, d.Capacity);
        StartOdo = Finite(StartOdo, d.StartOdo);
        EndOdo = Finite(EndOdo, d.EndOdo);
        StartSoc = Finite(StartSoc, d.StartSoc);
        EndSoc = Finite(EndSoc, d.EndSoc);
        Charger = Finite(Charger, d.Charger);
    }

    private static double Finite(double value, double fallback) => double.IsFinite(value) ? value : fallback;
}
