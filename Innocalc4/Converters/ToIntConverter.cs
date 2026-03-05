using System;
using Microsoft.UI.Xaml.Data;

namespace Innocalc4.Converters
{
    public sealed class ToIntConverter : IValueConverter
    {
        // VM (int) -> control (double)
        public object Convert(object value, Type targetType, object parameter, string language)
        {
            if (value is int i) return (double)i;
            if (value is double d) return d;
            if (value is string s && double.TryParse(s, out var p)) return p;
            return 0.0;
        }

        // control (double) -> VM (int)
        public object ConvertBack(object value, Type targetType, object parameter, string language)
        {
            if (value is double d) return (int)Math.Round(d);
            if (value is string s && double.TryParse(s, out var p)) return (int)Math.Round(p);
            return 0;
        }
    }
}
