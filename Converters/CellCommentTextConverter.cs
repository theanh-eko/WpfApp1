using System.Globalization;
using System.Windows.Data;

namespace WpfApp1.Converters;

public class CellCommentTextConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is Dictionary<string, string> dict &&
            parameter is string col &&
            dict.TryGetValue(col, out var c))
            return c ?? string.Empty;

        return string.Empty;
    }
    public object ConvertBack(object v, Type t, object p, CultureInfo c)
        => throw new NotImplementedException();
}
