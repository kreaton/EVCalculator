namespace EVCalculator.Models;

/// <summary>
/// The trip and charging figures for a set of inputs. Pure arithmetic, no Blazor, so it can be tested on its own.
/// SOC is clamped to 0–100 %; charging energy is zero when the battery is already at or above the target.
/// </summary>
public sealed class TripCalculator(TripInputs inputs)
{
    public double Capacity { get; } = Math.Max(0, Finite(inputs.Capacity));
    public double StartSoc { get; } = Math.Clamp(Finite(inputs.StartSoc), 0, 100);
    public double EndSoc { get; } = Math.Clamp(Finite(inputs.EndSoc), 0, 100);
    public double ChargerKw { get; } = Finite(inputs.Charger);
    public double Distance { get; } = Finite(inputs.EndOdo) - Finite(inputs.StartOdo);

    public bool CapacityValid => Capacity > 0;
    public bool DistanceValid => Distance >= 0;
    public bool SocValid => StartSoc >= EndSoc;
    public bool ChargerValid => ChargerKw > 0;
    public bool TripValid => CapacityValid && DistanceValid && SocValid;

    /// <summary>Percentage points of battery used on the trip.</summary>
    public double SocUsed => StartSoc - EndSoc;
    public double EnergyUsed => Capacity * SocUsed / 100;
    /// <summary>km per kWh; zero when no energy was used.</summary>
    public double Efficiency => EnergyUsed > 0 ? Distance / EnergyUsed : 0;

    /// <summary>The first problem with the trip inputs, or null if there is none.</summary>
    public string? TripProblem =>
        !DistanceValid ? "End odometer must be at least the start reading."
        : !SocValid ? "Start battery level should be at least the end level to work out the energy used."
        : !CapacityValid ? "Battery capacity must be greater than zero."
        : null;

    /// <summary>kWh needed to go from the end-of-trip level to <paramref name="targetSoc"/> %.</summary>
    public double EnergyTo(double targetSoc) => Capacity * Math.Max(0, Math.Clamp(targetSoc, 0, 100) - EndSoc) / 100;

    /// <summary>Hours to charge to <paramref name="targetSoc"/> % at constant charger power; zero without a valid charger.</summary>
    public double HoursTo(double targetSoc) => ChargerValid ? EnergyTo(targetSoc) / ChargerKw : 0;

    /// <summary>"2 hr 5 min", "45 min", "3 hr"; "0 min" when there is nothing to charge.</summary>
    public static string FormatDuration(double hours)
    {
        if (!double.IsFinite(hours) || hours <= 0) return "0 min";
        var total = (int)Math.Round(hours * 60, MidpointRounding.AwayFromZero);
        var h = total / 60;
        var m = total % 60;
        if (h == 0) return $"{m} min";
        return m == 0 ? $"{h} hr" : $"{h} hr {m} min";
    }

    private static double Finite(double value) => double.IsFinite(value) ? value : 0;
}
