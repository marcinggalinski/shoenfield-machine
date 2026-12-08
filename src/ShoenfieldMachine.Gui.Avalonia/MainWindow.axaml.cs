using Avalonia.Controls;
using Avalonia.Interactivity;
using ShoenfieldMachine.Gui.Avalonia.ViewModels;

namespace ShoenfieldMachine.Gui.Avalonia;

public partial class MainWindow : Window
{
    public MainViewModel? ViewModel => DataContext as MainViewModel;
    
    public MainWindow()
    {
        InitializeComponent();
    }

    private void AddRegister(object? sender, RoutedEventArgs e)
    {
        ViewModel.ShoenfieldMachine.Registers[(uint)ViewModel.ShoenfieldMachine.Registers.Count] = 0;
    }
}