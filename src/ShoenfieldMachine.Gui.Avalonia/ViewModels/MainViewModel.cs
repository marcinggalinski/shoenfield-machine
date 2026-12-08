using System.ComponentModel;
using ShoenfieldMachine.Gui.Avalonia.Models;

namespace ShoenfieldMachine.Gui.Avalonia.ViewModels;

public class MainViewModel : INotifyPropertyChanged
{
    public ObservableShoenfieldMachine ShoenfieldMachine { get; }

    private int _delayMs = 0;
    public int DelayMs
    {
        get => _delayMs;
        set
        {
            _delayMs = value;
            OnPropertyChanged(nameof(DelayMs));
        }
    }
    
    public event PropertyChangedEventHandler? PropertyChanged;

    public MainViewModel()
    {
        ShoenfieldMachine = new ObservableShoenfieldMachine
        // ShoenfieldMachine = new ShoenfieldMachine
        {
            Program = "INCREASE 1",
        };
        ShoenfieldMachine.Registers[0] = 5;
        ShoenfieldMachine.Registers[1] = 10;
        
        ShoenfieldMachine.PropertyChanged += (s, e) => OnPropertyChanged(nameof(ShoenfieldMachine));
    }
    
    private void OnPropertyChanged(string propertyName)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}