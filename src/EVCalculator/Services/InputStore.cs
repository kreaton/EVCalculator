using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.JSInterop;
using EVCalculator.Models;

namespace EVCalculator.Services;

[JsonSerializable(typeof(TripInputs))]
internal partial class AppJson : JsonSerializerContext;

/// <summary>Keeps the keyed-in values in localStorage so they survive a reload or a new visit.</summary>
public sealed class InputStore(IJSRuntime js)
{
    private const string Key = "evcalc.inputs.v1";
    private bool _loaded;

    public TripInputs Current { get; private set; } = TripInputs.Defaults();

    public async Task EnsureLoadedAsync()
    {
        if (_loaded) return;
        _loaded = true;
        try
        {
            var json = await js.InvokeAsync<string?>("localStorage.getItem", Key);
            if (!string.IsNullOrWhiteSpace(json))
                Current = JsonSerializer.Deserialize(json, AppJson.Default.TripInputs) ?? TripInputs.Defaults();
        }
        catch (Exception ex) when (ex is JsonException or JSException)
        {
            Current = TripInputs.Defaults();
        }
        Current.Sanitize();
    }

    public async Task SaveAsync()
    {
        Current.Sanitize();
        try
        {
            await js.InvokeVoidAsync("localStorage.setItem", Key, JsonSerializer.Serialize(Current, AppJson.Default.TripInputs));
        }
        catch (JSException)
        {
            // Storage may be unavailable (private browsing); the values then last for this visit only.
        }
    }

    public Task ResetAsync()
    {
        Current = TripInputs.Defaults();
        return SaveAsync();
    }
}
