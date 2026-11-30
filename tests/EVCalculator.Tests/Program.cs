using EVCalculator.Models;

// Checks the calculation logic without a browser. The exit code is the number of failed checks.
var failures = 0;
var checks = 0;
void Check(bool cond, string what)
{
    checks++;
    if (!cond) { failures++; Console.WriteLine("FAIL: " + what); }
}
static bool Near(double a, double b) => Math.Abs(a - b) < 1e-9;

// ---------- The example values ----------
var c = new TripCalculator(TripInputs.Defaults());
Check(Near(c.Distance, 280), "distance 12780 - 12500 = 280 km");
Check(Near(c.EnergyUsed, 41.25), "energy used 75 kWh x 55 % = 41.25 kWh");
Check(Near(c.Efficiency, 280 / 41.25), "efficiency km/kWh");
Check(Near(c.EnergyTo(80), 33.75), "energy to 80 % from 35 %");
Check(Near(c.EnergyTo(100), 48.75), "energy to 100 % from 35 %");
Check(Near(c.HoursTo(80), 33.75 / 11), "time to 80 % at 11 kW");
Check(c.TripValid && c.ChargerValid && c.TripProblem is null, "example values are valid");

// ---------- Validation ----------
Check(new TripCalculator(new TripInputs { StartOdo = 100, EndOdo = 50 }).TripProblem!.StartsWith("End odometer"), "odometer going backwards");
Check(!new TripCalculator(new TripInputs { StartSoc = 20, EndSoc = 40 }).SocValid, "SOC rising is not a valid trip");
Check(!new TripCalculator(new TripInputs { Capacity = 0 }).CapacityValid, "zero capacity");
Check(!new TripCalculator(new TripInputs { Capacity = -5 }).CapacityValid, "negative capacity");
Check(!new TripCalculator(new TripInputs { Charger = 0 }).ChargerValid, "zero charger power");
Check(new TripCalculator(new TripInputs { Charger = 0 }).HoursTo(80) == 0, "no time without a charger");

// ---------- Clamping ----------
var clamped = new TripCalculator(new TripInputs { StartSoc = 140, EndSoc = -10 });
Check(clamped.StartSoc == 100 && clamped.EndSoc == 0, "SOC clamped to 0-100");
Check(new TripCalculator(new TripInputs { EndSoc = 90 }).EnergyTo(80) == 0, "nothing to charge above the target");
Check(Near(new TripCalculator(new TripInputs { Capacity = double.NaN }).Capacity, 0), "NaN capacity counts as zero");
Check(new TripCalculator(new TripInputs { StartSoc = 50, EndSoc = 50 }).Efficiency == 0, "no efficiency without energy used");

// ---------- Sanitize ----------
var bad = new TripInputs { Capacity = double.PositiveInfinity, Charger = double.NaN };
bad.Sanitize();
Check(bad.Capacity == 75 && bad.Charger == 11, "Sanitize puts defaults back for non-finite values");

// ---------- Durations ----------
Check(TripCalculator.FormatDuration(0) == "0 min", "0 h");
Check(TripCalculator.FormatDuration(double.NaN) == "0 min", "NaN h");
Check(TripCalculator.FormatDuration(0.75) == "45 min", "0.75 h");
Check(TripCalculator.FormatDuration(2) == "2 hr", "2 h");
Check(TripCalculator.FormatDuration(2.5) == "2 hr 30 min", "2.5 h");
Check(TripCalculator.FormatDuration(59.6 / 60) == "1 hr", "59.6 min rounds to 1 hr");

Console.WriteLine(failures == 0 ? $"All {checks} checks passed." : $"{failures} of {checks} checks failed.");
return failures;
