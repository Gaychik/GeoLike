using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows.Input;

namespace GeoLike.ViewModels
{
    public class Scene2DViewModel:ViewModelBase
    {
        public ObservableCollection<Point2DViewModel> Points { get; } = new();
        private Function2DViewModel? _selectedFunction;
        public Function2DViewModel? SelectedFunction
        {
            get => _selectedFunction;
            set
            {
                if (_selectedFunction == value) return;
                _selectedFunction = value;
                OnPropertyChanged();
            }
        }
        
        private string _newFunctionText = "";
        public string NewFunctionText
        {
            get => _newFunctionText;
            set { _newFunctionText = value; OnPropertyChanged(); }
        }

        
        public ICommand RemovePointCommand { get; }
        public ICommand AddFunctionCommand { get; }
         public ObservableCollection<Function2DViewModel> Functions { get; } = new();
         public ICommand SelectFunctionCommand { get; }
        public Scene2DViewModel()
        {
            
               RemovePointCommand = new RelayCommand<Point2DViewModel>(RemovePoint);
               AddFunctionCommand = new RelayCommand<string>(AddFunction);
                SelectFunctionCommand = new RelayCommand<Function2DViewModel>(SelectFunction);
      

             Functions.CollectionChanged += (_, __) =>
            {
                foreach (var f in Functions)
                    f.PropertyChanged += Function_PropertyChanged;
            };


        }

        private void Function_PropertyChanged(object? sender, PropertyChangedEventArgs e)
{
    if (sender is not Function2DViewModel f)
        return;

    if (e.PropertyName == nameof(Function2DViewModel.IsSelected) && f.IsSelected)
    {
        SelectedFunction = f;

        // снять выделение с остальных
        foreach (var other in Functions)
            if (other != f)
                other.IsSelected = false;
    }
}
private void SelectFunction(Function2DViewModel? func)
{
    if (func != null)
        SelectedFunction = func;
}


 private void AddFunction(string? expression)
{
    if (string.IsNullOrWhiteSpace(expression))
        return;

    var f = new Function2DViewModel
    {
        Expression = expression
    };

    Functions.Add(f);
    SelectedFunction = f;
}
    private void RemovePoint(Point2DViewModel? point)
    {
        if (point == null)
            return;

        Points.Remove(point);
    }
    }
}
