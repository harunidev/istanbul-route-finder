using System;
using System.Globalization;
using Avalonia.Data.Converters;
using Avalonia.Media;
using MetroRouteSim.Visual.Models;

namespace MetroRouteSim.Visual.Converters
{
    public class NodeTypeToBrushConverter : IValueConverter
    {
        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value is NodeType type)
            {
                return type switch
                {
                    NodeType.Start => Brush.Parse("#39FF14"), // Neon Green
                    NodeType.End => Brush.Parse("#FF00FF"),   // Neon Magenta
                    NodeType.Wall => Brushes.Transparent,
                    NodeType.Visited => Brush.Parse("#00F0FF"), // Neon Cyan
                    NodeType.Path => Brush.Parse("#FFE600"),    // Cyber Yellow
                    NodeType.Queued => Brush.Parse("#4000F0FF"), // Faint Neon Cyan (Transparent)
                    NodeType.Empty => Brushes.Transparent,
                    _ => Brushes.Transparent
                };
            }
            return Brushes.Transparent;
        }

        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
