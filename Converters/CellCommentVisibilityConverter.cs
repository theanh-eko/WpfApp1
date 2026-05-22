using System.Globalization;
using System.Windows;
using System.Windows.Data;
using WpfApp1.Models;

namespace WpfApp1.Converters;

public class CellCommentVisibilityConverter : IValueConverter
{
    public object Convert(object value, Type targetType,
                          object parameter, CultureInfo culture)
    {
        if (value is Dictionary<string, List<CellCommentEntry>> dict &&
            parameter is string col &&
            dict.TryGetValue(col, out var list) && list.Count > 0)
            return Visibility.Visible;

        return Visibility.Collapsed;
    }
    public object ConvertBack(object v, Type t, object p, CultureInfo c)
        => throw new NotImplementedException();
}
