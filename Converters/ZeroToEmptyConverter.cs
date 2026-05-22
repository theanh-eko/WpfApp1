using System.Globalization;
using System.Windows.Data;

namespace WpfApp1.Converters;

/// <summary>0.0 → empty string, otherwise N0 formatted number (for summary columns)</summary>
[ValueConversion(typeof(double), typeof(string))]
public class ZeroToEmptyConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is double d && d != 0)
            return d.ToString("N0", culture);
        return string.Empty;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is string s && double.TryParse(s, NumberStyles.Any, culture, out double d))
            return d;
        return 0.0;
    }
}