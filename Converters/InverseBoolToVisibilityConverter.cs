using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace WpfApp1.Converters;

/// Dùng cho "Chưa có ghi chú nào" – hiện khi HasHistory = false
public class InverseBoolToVisibilityConverter : IValueConverter
{
    public object Convert(object value, Type targetType,
                          object parameter, CultureInfo culture) =>
        value is bool b && b ? Visibility.Collapsed : Visibility.Visible;

    public object ConvertBack(object v, Type t, object p, CultureInfo c)
        => throw new NotImplementedException();
}