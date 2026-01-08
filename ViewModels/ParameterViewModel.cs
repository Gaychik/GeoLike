using System.ComponentModel;
using GeoLike.ViewModels;

public class ParameterViewModel : ViewModelBase
{

    public string Name { get; set; } = "";
    private double _value;
    public double Value
    {
        get => _value;
        set
        {
            if (_value != value)
            {
                _value = value;
                OnPropertyChanged();
            }
        }
    }

     public ParameterViewModel(string name, double value)
    {
        Name = name;
        _value = value;
    }

    
}
