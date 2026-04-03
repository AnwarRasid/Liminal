using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Liminal.ViewModels;

public partial class MainViewModel : ObservableObject
{
    [ObservableProperty]
    private object? _currentView;

    [ObservableProperty]
    private string _currentSection = "Home";

    [RelayCommand]
    private void NavigateTo(string section)
    {
        CurrentSection = section;

        CurrentView = section switch
        {
            "Home" => App.Services.GetService(typeof(HomeViewModel)),
            "Journal" => App.Services.GetService(typeof(JournalViewModel)),
            "Insights" => App.Services.GetService(typeof(InsightsViewModel)),
            "Timeline" => App.Services.GetService(typeof(TimelineViewModel)),
            _ => CurrentView
        };
    }

    public void Initialize()
    {
        NavigateTo("Home");
    }
}
