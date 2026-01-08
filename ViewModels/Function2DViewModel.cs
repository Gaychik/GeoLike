using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;

using System.Linq;
using System.Text.RegularExpressions;
using Avalonia.Media;

using NCalc;


namespace GeoLike.ViewModels
{
public class Function2DViewModel : ViewModelBase
{ 

    private bool _isSelected;
public bool IsSelected
{
    get => _isSelected;
    set
    {
        if (_isSelected == value) return;
        _isSelected = value;
        OnPropertyChanged();
    }
}
    public IBrush ColorPen { get; } =  new SolidColorBrush(Color.FromRgb(
        (byte)Random.Shared.Next(50, 230),
        (byte)Random.Shared.Next(50, 230),
        (byte)Random.Shared.Next(50, 230)));
    private string _expression = "x";
   public string Expression
        {
            get => _expression;
            set
            {
                if (_expression == value)
                    return;

                _expression = value;
                OnPropertyChanged();

                RebuildParameters();
            }
        }
  

    public ObservableCollection<ParameterViewModel> Parameters { get; } = new();

    // Функция теперь зависит от параметров


    public double XMin { get; set; } = -10;
    public double XMax { get; set; } = 10;
    public double Step { get; set; } = 0.05;

   
public double Evaluate(double x)
{
    try
    {
        var expr = new Expression(Expression);
        expr.Options = EvaluateOptions.IgnoreCase;
        // x
        expr.Parameters["x"] = x;

        // коэффициенты
        foreach (var p in Parameters)
            expr.Parameters[p.Name] = p.Value;

        var result = expr.Evaluate();

        return result is double d ? d : 0;
    }
    catch
    {
        return double.NaN;
    }
}
static readonly HashSet<string> BuiltInFunctions = new()
{
    "sin", "cos", "tan", "sqrt", "abs", "log", "ln", "exp", "pow"
};

private void RebuildParameters()
        { 
            var names = Regex.Matches(Expression, @"\b[a-zA-Z]+\b")
                             .Select(m => m.Value)
                             .Distinct()
                             .Where(n => n != "x" && !BuiltInFunctions.Contains(n));

            Parameters.Clear();
           

            foreach (var name in names)
                Parameters.Add(new ParameterViewModel(name, 1.0));

            OnPropertyChanged(nameof(Parameters));
        }
   public bool IsVisible
{
    get => _isVisible;
    set
    {
        if (_isVisible == value) return;
        _isVisible = value;
        OnPropertyChanged();
    }
}
    private bool _isVisible = true;
}
}