using System.Collections.Specialized;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Shapes;
using Avalonia.Media;
using MetroRouteSim.Visual.ViewModels;

namespace MetroRouteSim.Visual.Views
{
    public partial class MainView : UserControl
    {
        private Polyline? _pathLine;

        public MainView()
        {
            InitializeComponent();
            
            // Subscribe to DataContext changes to hook up PathPoints
            DataContextChanged += OnDataContextChanged;
        }

        private void OnDataContextChanged(object? sender, System.EventArgs e)
        {
            if (DataContext is MainViewModel vm)
            {
                vm.PathPoints.CollectionChanged += OnPathPointsChanged;
            }
        }

        private void OnPathPointsChanged(object? sender, NotifyCollectionChangedEventArgs e)
        {
            if (DataContext is MainViewModel vm && PathCanvas != null)
            {
                PathCanvas.Children.Clear();
                
                if (vm.PathPoints.Count < 2) return;

                // Create scaled points based on canvas size
                var canvasWidth = PathCanvas.Bounds.Width;
                var canvasHeight = PathCanvas.Bounds.Height;

                if (canvasWidth <= 0 || canvasHeight <= 0) return;

                var points = new Points();
                foreach (var pt in vm.PathPoints)
                {
                    points.Add(new Point(pt.X * canvasWidth, pt.Y * canvasHeight));
                }

                _pathLine = new Polyline
                {
                    Points = points,
                    Stroke = Brush.Parse("#FFE600"), // Cyber Yellow
                    StrokeThickness = 4,
                    StrokeLineCap = PenLineCap.Round,
                    Opacity = 0.9
                };

                PathCanvas.Children.Add(_pathLine);
            }
        }
        private void OnMapPointerPressed(object sender, Avalonia.Input.PointerPressedEventArgs e)
        {
            if (DataContext is MainViewModel vm && sender is Control control)
            {
                 var point = e.GetPosition(control);
                 
                 // Normalize to 0-1
                 double relX = point.X / control.Bounds.Width;
                 double relY = point.Y / control.Bounds.Height;
                 
                 var props = e.GetCurrentPoint(control).Properties;
                 bool isRightClick = props.IsRightButtonPressed;

                 vm.HandleMapClick(relX, relY, isRightClick);
            }
        }
    }
}
