using System.ComponentModel;

namespace CopyWithValidation.ViewModels;

public class MainViewModel : INotifyPropertyChanged
{
    private string _statusText = "Ready";

    public string StatusText
    {
        get => _statusText;
        set
        {
            if (_statusText == value) return;
            _statusText = value;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(StatusText)));
        }
    }

    public event PropertyChangedEventHandler? PropertyChanged;
}
