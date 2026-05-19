using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Media;
using Figure.Models;

namespace Figures.ViewModel
{
    public class ColorItem
    {
        public string Name { get; set; } = "";
        public Brush Brush { get; set; } = Brushes.Black;
    }

    public class MainViewModel : INotifyPropertyChanged
    {
        public ObservableCollection<FigureModel> Figures { get; } = new()
        {
            new CircleFigure(),
            new EllipseFigure(),
            new TriangleFigure(),
            new SquareFigure(),
            new RectangleFigure()
        };

        public ObservableCollection<ColorItem> Colors { get; } = new()
        {
            new ColorItem { Name = "Синий",      Brush = new SolidColorBrush(Color.FromRgb(41, 98, 255))   },
            new ColorItem { Name = "Красный",    Brush = new SolidColorBrush(Color.FromRgb(229, 57, 53))   },
            new ColorItem { Name = "Зелёный",    Brush = new SolidColorBrush(Color.FromRgb(56, 142, 60))   },
            new ColorItem { Name = "Оранжевый",  Brush = new SolidColorBrush(Color.FromRgb(251, 140, 0))   },
            new ColorItem { Name = "Фиолетовый", Brush = new SolidColorBrush(Color.FromRgb(142, 36, 170))  },
            new ColorItem { Name = "Серый",      Brush = new SolidColorBrush(Color.FromRgb(97, 97, 97))    },
        };

        private FigureModel _selectedFigure;
        private ColorItem _selectedColor;
        private double _size = 150;
        private Geometry? _currentGeometry;
        private Brush _currentBrush;

        public FigureModel SelectedFigure
        {
            get => _selectedFigure;
            set { _selectedFigure = value; OnPropertyChanged(); UpdateGeometry(); }
        }

        public ColorItem SelectedColor
        {
            get => _selectedColor;
            set { _selectedColor = value; OnPropertyChanged(); UpdateBrush(); }
        }

        public double Size
        {
            get => _size;
            set { _size = value; OnPropertyChanged(); UpdateGeometry(); }
        }

        public Geometry? CurrentGeometry
        {
            get => _currentGeometry;
            private set { _currentGeometry = value; OnPropertyChanged(); }
        }

        public Brush CurrentBrush
        {
            get => _currentBrush;
            private set { _currentBrush = value; OnPropertyChanged(); }
        }

        // Canvas — 400x400 (примерно), центрируем фигуру
        private const double CanvasSize = 360;

        public double FigureOffsetX => (CanvasSize - Size) / 2;
        public double FigureOffsetY => (CanvasSize - Size) / 2;

        public MainViewModel()
        {
            _selectedFigure = Figures[0];
            _selectedColor = Colors[0];
            _currentBrush = _selectedColor.Brush;
            UpdateGeometry();
        }

        private void UpdateGeometry()
        {
            CurrentGeometry = SelectedFigure?.CreateGeometry(Size);
            OnPropertyChanged(nameof(FigureOffsetX));
            OnPropertyChanged(nameof(FigureOffsetY));
        }

        private void UpdateBrush()
        {
            CurrentBrush = SelectedColor?.Brush ?? Brushes.Gray;
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
