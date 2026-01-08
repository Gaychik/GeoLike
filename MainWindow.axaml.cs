using Avalonia.Controls;
using GeoLike.ViewModels;

namespace GeoLike;

public partial class MainWindow : Window
{
    public MainWindow()
    {
         InitializeComponent();
         
         DataContext = new Scene2DViewModel();
    }
}