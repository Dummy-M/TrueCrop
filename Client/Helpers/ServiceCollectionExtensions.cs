using Client.Interfaces;
using Client.Services;
using Client.ViewModels;
using Microsoft.Extensions.DependencyInjection;

namespace Client.Helpers;

public static class ServiceCollectionExtensions
{
    public static void AddServices(this IServiceCollection services)
    {
        services.AddSingleton<ISettingsService, SettingsService>();
        services.AddSingleton<MainViewModel>();
        // Singletons so the editor keeps its images while Settings is open
        services.AddSingleton<EditorViewModel>();
        services.AddSingleton<SettingsViewModel>();
    }
}
