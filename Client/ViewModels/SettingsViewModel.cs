using Client.Interfaces;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Client.ViewModels;

public partial class SettingsViewModel : ViewModelBase
{
    private readonly ISettingsService _settings;

    [ObservableProperty]
    public partial string DownloadFolderText { get; set; } = "";

    [ObservableProperty]
    public partial bool DownloadSeparately { get; set; }

    [ObservableProperty]
    public partial bool KeepMetadata { get; set; }

    [ObservableProperty]
    public partial bool MakeZip { get; set; }

    [ObservableProperty]
    public partial bool IsBroken { get; set; }

    [ObservableProperty]
    public partial bool SaveFailed { get; set; }

    public SettingsViewModel(ISettingsService settings)
    {
        _settings = settings;
        ShowCurrentSettings();
    }

    [RelayCommand]
    private void Reset()
    {
        SaveFailed = !_settings.Reset();
        ShowCurrentSettings();
    }

    private void ShowCurrentSettings()
    {
        var current = _settings.Current;
        DownloadFolderText = current.DownloadFolder ?? "Not chosen yet. You pick it the first time you download.";
        DownloadSeparately = current.DownloadSeparately;
        KeepMetadata = current.KeepMetadata;
        MakeZip = current.MakeZip;
        IsBroken = _settings.IsBroken;
    }

    private void Save() => SaveFailed = !_settings.Save();

    partial void OnDownloadSeparatelyChanged(bool value)
    {
        _settings.Current.DownloadSeparately = value;
        Save();
    }

    partial void OnKeepMetadataChanged(bool value)
    {
        _settings.Current.KeepMetadata = value;
        Save();
    }

    partial void OnMakeZipChanged(bool value)
    {
        // A zip holds every download, so "download separately" can't be on at the same time.
        if (value) DownloadSeparately = false;

        _settings.Current.MakeZip = value;
        Save();
    }
}
