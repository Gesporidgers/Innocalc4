using System;
using Microsoft.UI.Xaml.Data;

namespace Innocalc4.Converters
{
    public sealed class ToFloatConverter : IValueConverter
    {
        // VM (float/double) -> control (double)
        public object Convert(object value, Type targetType, object parameter, string language)
        {
            if (value is float f) return (double)f;
            if (value is double d) return d;
            if (value is string s && double.TryParse(s, out var p)) return p;
            return 0.0;
        }

        // control (double) -> VM (float)
        public object ConvertBack(object value, Type targetType, object parameter, string language)
        {
            if (value is double d) return (float)d;
            if (value is string s && float.TryParse(s, out var p)) return p;
            return 0f;
        }
    }
}
