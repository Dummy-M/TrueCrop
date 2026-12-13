using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Client.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    private readonly EditorViewModel _editor;
    private readonly SettingsViewModel _settings;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsSettingsOpen))]
    public partial ViewModelBase CurrentView { get; set; }

    public bool IsSettingsOpen => CurrentView == _settings;

    public MainViewModel(EditorViewModel editor, SettingsViewModel settings)
    {
        _editor = editor;
        _settings = settings;
        // Open on Settings when settings.json is broken, so the user sees the reset prompt right away.
        CurrentView = settings.IsBroken ? settings : editor;
    }

    [RelayCommand]
    private void OpenSettings() => CurrentView = _settings;

    [RelayCommand]
    private void Back() => CurrentView = _editor;
}
