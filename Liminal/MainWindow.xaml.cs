using System.Windows;
using System.Windows.Input;
using Microsoft.Extensions.DependencyInjection;
using Liminal.ViewModels;

namespace Liminal;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();

        var vm = App.Services.GetRequiredService<MainViewModel>();
        DataContext = vm;
        vm.Initialize();
    }

    private void TitleBar_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        if (e.ClickCount == 1)
        {
            DragMove();
        }
    }

    private void CloseButton_Click(object sender, RoutedEventArgs e)
    {
        Close();
    }
}
