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
        CurrentView = editor;
    }

    [RelayCommand]
    private void OpenSettings() => CurrentView = _settings;

    [RelayCommand]
    private void Back() => CurrentView = _editor;
}
