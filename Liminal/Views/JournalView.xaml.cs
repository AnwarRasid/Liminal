using System.Windows.Controls;
using System.Windows.Input;
using Liminal.Models;
using Liminal.ViewModels;

namespace Liminal.Views;

public partial class JournalView : UserControl
{
    public JournalView()
    {
        InitializeComponent();
    }

    private void EntryCard_Click(object sender, MouseButtonEventArgs e)
    {
        if (sender is Border border && border.DataContext is JournalEntry entry
            && DataContext is JournalViewModel vm)
        {
            vm.ToggleExpandCommand.Execute(entry);
        }
    }
}
