using Client.Models;

namespace Client.Interfaces;

public interface ISettingsService
{
    AppSettings Current { get; }
    bool IsBroken { get; }
    void Load();
    bool Save();
    bool Reset();
}
