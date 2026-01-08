using System.ComponentModel;

namespace GeoLike.ViewModels
{
    public class Point2DViewModel :ViewModelBase
    {
        private double _x;
        public double X
        {
            get => _x;
            set { _x = value; OnPropertyChanged(); }
        }

        private double _y;
        public double Y
        {
            get => _y;
            set { _y = value; OnPropertyChanged(); }
        }

       
    }
}
