using System.ComponentModel;
using System.IO;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using Microsoft.Win32;

namespace ProgressBarExpo;

public class MainWindowViewModel : INotifyPropertyChanged
{
    #region Properties
    
    private string? _inputSourcePath;
    public string? InputSourcePath
    {
        get => _inputSourcePath;
        set => SetField(ref _inputSourcePath, value);
    }
    
    private string? _inputDestinationPath;
    public string? InputDestinationPath
    {
        get => _inputDestinationPath;
        set => SetField(ref _inputDestinationPath, value);
    }
    
    private int? _minimum;
    public int? Minimum
    {
        get => _minimum;
        set => SetField(ref _minimum, value);
    }
    
    private int? _maximum;
    public int? Maximum
    {
        get => _maximum;
        set => SetField(ref _maximum, value);
    }
    
    private int? _value;
    public int? Value
    {
        get => _value;
        set => SetField(ref _value, value);
    }
    
    #endregion
    
    #region Commands
    
    public ICommand CommandSourcePath { get; }
    public ICommand CommandDestinationPath { get; }
    
    public ICommand CommandStart { get; }
    
    #endregion

    public MainWindowViewModel()
    {
        Minimum = 0;
        
        CommandSourcePath = new LambdaCommand(_ => InputSourcePath = Path());
        CommandDestinationPath = new LambdaCommand(_ => InputDestinationPath = Path());
        
        var progress = new Progress<int>(i => Value = i);
        
        CommandStart = new LambdaCommand(
            execute: async void (_) => await Start(progress),
            canExecute:_ => CanStart());
    }
    
    #region Methods

    private string? Path()
    {
        var folderDialog = new OpenFolderDialog();

        var path = folderDialog.ShowDialog() == true 
            ? folderDialog.FolderName 
            : null;

        if (InputSourcePath is not null)
        {
            Maximum = Directory.GetFiles(path!).Length;
        }
        
        return path;
    }
    
    private async Task Start(IProgress<int> progress)
    {
        //TODO
        for (int i = Minimum!.Value; i <= Maximum!.Value; i++)
        {
            progress.Report(i);
            await Task.Delay(500);
        }
    }

    private bool CanStart()
    {
        return InputSourcePath is not null 
               && InputDestinationPath is not null;
    }
    
    #endregion
    
    #region INotifyPropertyChanged
    
    public event PropertyChangedEventHandler? PropertyChanged;

    protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }

    protected bool SetField<T>(ref T field, T value, [CallerMemberName] string? propertyName = null)
    {
        if (EqualityComparer<T>.Default.Equals(field, value)) return false;
        field = value;
        OnPropertyChanged(propertyName);
        return true;
    }
    
    #endregion
}