using Client.Models;

namespace Client.Interfaces;

public interface ISettingsService
{
    AppSettings Current { get; }
    bool IsBroken { get; }
    void Load();
    void Save();
    void Reset();
}
