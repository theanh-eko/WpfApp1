using System.Globalization;
using System.Windows.Data;

namespace WpfApp1.Converters;

/// <summary>Formats non-zero double as N0; used for RowTotal display.</summary>
[ValueConversion(typeof(double), typeof(string))]
public class NumberFormatConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        => value is double d ? d.ToString("N0", culture) : string.Empty;

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is string s && double.TryParse(s, NumberStyles.Any, culture, out double d))
            return d;
        return 0.0;
    }
}