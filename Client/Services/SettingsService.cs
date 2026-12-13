using System;
using System.IO;
using System.Text.Json;
using Client.Interfaces;
using Client.Models;

namespace Client.Services;

public class SettingsService : ISettingsService
{
    private static readonly string FilePath = Path.Combine(AppContext.BaseDirectory, "settings.json");

    private static readonly JsonSerializerOptions Options = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        WriteIndented = true
    };

    public AppSettings Current { get; private set; } = new();
    public bool IsBroken { get; private set; }

    public void Load()
    {
        if (!File.Exists(FilePath))
        {
            Save();
            return;
        }

        try
        {
            Current = JsonSerializer.Deserialize<AppSettings>(File.ReadAllText(FilePath), Options) ?? new();
        }
        catch (Exception e) when (e is JsonException or IOException or UnauthorizedAccessException)
        {
            Current = new();
            IsBroken = true;
        }
    }

    public bool Save()
    {
        // Never overwrite a broken settings.json; the user has to choose Reset first.
        // Not a failure: the broken-file message already tells the user nothing is written.
        if (IsBroken) return true;

        try
        {
            File.WriteAllText(FilePath, JsonSerializer.Serialize(Current, Options));
            return true;
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            return false;
        }
    }

    public bool Reset()
    {
        Current = new();
        IsBroken = false;
        return Save();
    }
}
