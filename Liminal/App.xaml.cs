using System.Net.Http;
using System.Windows;
using Microsoft.Extensions.DependencyInjection;
using Liminal.Services;
using Liminal.ViewModels;

namespace Liminal;

public partial class App : Application
{
    public static IServiceProvider Services { get; private set; } = null!;

    protected override async void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        var services = new ServiceCollection();

        // Services
        services.AddSingleton<HttpClient>();
        services.AddSingleton<OllamaService>();
        services.AddSingleton<StorageService>();

        // ViewModels
        services.AddSingleton<MainViewModel>();
        services.AddTransient<HomeViewModel>();
        services.AddTransient<JournalViewModel>();
        services.AddTransient<InsightsViewModel>();
        services.AddTransient<TimelineViewModel>();

        Services = services.BuildServiceProvider();

        // Load entries on startup
        var storage = Services.GetRequiredService<StorageService>();
        await storage.LoadAsync();
    }
}
