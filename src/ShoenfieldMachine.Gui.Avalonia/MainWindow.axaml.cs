using Avalonia.Controls;

namespace ShoenfieldMachine.Gui.Avalonia;

public partial class MainWindow : Window
{
    public IShoenfieldMachine ShoenfieldMachine { get; }
    
    public MainWindow()
    {
        ShoenfieldMachine = new ShoenfieldMachine
        {
            Program = "INCREASE 1",
        };
        ShoenfieldMachine.Registers[0] = 5;
        ShoenfieldMachine.Registers[1] = 10;
        
        InitializeComponent();
        DataContext = this;
    }
}