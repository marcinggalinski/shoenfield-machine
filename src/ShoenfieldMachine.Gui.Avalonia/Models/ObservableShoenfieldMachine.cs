using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Threading.Tasks;
using ObservableCollections;

namespace ShoenfieldMachine.Gui.Avalonia.Models;

public class ObservableShoenfieldMachine : IShoenfieldMachine, INotifyPropertyChanged
{
    private readonly IShoenfieldMachine _shoenfieldMachine;
    private readonly ObservableDictionary<uint, uint> _registers;

    public event PropertyChangedEventHandler? PropertyChanged;

    public string Program
    {
        get => _shoenfieldMachine.Program;
        set
        {
            if (value != _shoenfieldMachine.Program)
            {
                _shoenfieldMachine.Program = value;
                OnPropertyChanged(nameof(Program));
            }
        }
    }

    public int ProgramCounter => _shoenfieldMachine.ProgramCounter;

    public IDictionary<uint, uint> Registers => _registers;
    public INotifyCollectionChangedSynchronizedViewList<KeyValuePair<uint, uint>> RegistersView { get; }

    public ObservableShoenfieldMachine() : this(new ShoenfieldMachine())
    { }

    public ObservableShoenfieldMachine(IShoenfieldMachine shoenfieldMachine)
    {
        _shoenfieldMachine = shoenfieldMachine;
        _registers = new ObservableDictionary<uint, uint>();

        _registers.CollectionChanged += OnRegistersChanged;
        
        RegistersView = _registers
            .CreateView(x => x)
            .ToNotifyCollectionChanged();
    }

    public Task RunAsync()
    {
        return _shoenfieldMachine.RunAsync();
    }

    public void Reset()
    {
        _shoenfieldMachine.Reset();
        OnPropertyChanged(nameof(Program));
        OnPropertyChanged(nameof(ProgramCounter));
    }
    
    private void OnPropertyChanged(string propertyName)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
    
    private void OnRegistersChanged(in NotifyCollectionChangedEventArgs<KeyValuePair<uint, uint>> e)
    {
        switch (e.Action)
        {
            case NotifyCollectionChangedAction.Add:
                _shoenfieldMachine.Registers.Add(e.NewItem.Key, e.NewItem.Value);
                break;
            case NotifyCollectionChangedAction.Replace:
                _shoenfieldMachine.Registers[e.NewItem.Key] = e.NewItem.Value;
                break;
            case NotifyCollectionChangedAction.Remove:
                _shoenfieldMachine.Registers.Remove(e.OldItem.Key);
                break;
            case NotifyCollectionChangedAction.Reset:
                _shoenfieldMachine.Registers.Clear();
                break;
        }
    }
}