using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Media;
using WpfApp1.Models;

namespace WpfApp1;

/// <summary>
/// Interaction logic for CommentDialog.xaml
/// </summary>
public partial class CommentDialog : Window
{
    // Ghi nhớ tên người dùng trong suốt phiên làm việc
    private static string _lastAuthor = string.Empty;

    // Kết quả trả về cho MainWindow
    public CellCommentEntry? NewEntry { get; private set; }
    public bool ShouldClearAll { get; private set; }

    private readonly ObservableCollection<CellCommentEntry> _history;

    public CommentDialog(IEnumerable<CellCommentEntry> history, string columnLabel)
    {
        InitializeComponent();

        _history = new ObservableCollection<CellCommentEntry>(history);
        HistoryList.ItemsSource = _history;

        TitleLabel.Text = $"Ghi chú ô: {columnLabel}";
        AuthorBox.Text = _lastAuthor;

        RefreshEmptyState();

        Loaded += (_, _) =>
        {
            HistoryScroll.ScrollToBottom();
            // Focus vào ô tên nếu chưa có, ngược lại focus vào nội dung
            if (string.IsNullOrEmpty(_lastAuthor))
                AuthorBox.Focus();
            else
                CommentBox.Focus();
        };
    }

    // ── Thêm ghi chú ─────────────────────────────────────────────────────

    private void AddButton_Click(object sender, RoutedEventArgs e)
    {
        var author = AuthorBox.Text.Trim();
        var text = CommentBox.Text.Trim();

        // Validate
        if (string.IsNullOrWhiteSpace(author))
        {
            AuthorBox.BorderBrush = Brushes.Red;
            AuthorBox.Focus();
            return;
        }
        if (string.IsNullOrWhiteSpace(text))
        {
            CommentBox.BorderBrush = Brushes.Red;
            CommentBox.Focus();
            return;
        }

        _lastAuthor = author;
        NewEntry = new CellCommentEntry(author, DateTime.Now, text);
        DialogResult = true;
    }

    // ── Xoá tất cả ───────────────────────────────────────────────────────

    private void ClearButton_Click(object sender, RoutedEventArgs e)
    {
        if (_history.Count == 0) return;

        var confirm = MessageBox.Show(
            "Xoá toàn bộ lịch sử ghi chú của ô này?",
            "Xác nhận xoá",
            MessageBoxButton.YesNo,
            MessageBoxImage.Warning);

        if (confirm == MessageBoxResult.Yes)
        {
            ShouldClearAll = true;
            DialogResult = true;
        }
    }

    // ── Đóng (không thay đổi) ────────────────────────────────────────────

    private void CloseButton_Click(object sender, RoutedEventArgs e)
        => DialogResult = false;

    // ── Helper ───────────────────────────────────────────────────────────

    private void RefreshEmptyState()
    {
        var hasItems = _history.Count > 0;
        EmptyState.Visibility = hasItems ? Visibility.Collapsed : Visibility.Visible;
        HistoryScroll.Visibility = hasItems ? Visibility.Visible : Visibility.Collapsed;
        ClearBtn.IsEnabled = hasItems;
        CountLabel.Text = hasItems ? $"{_history.Count} ghi chú" : string.Empty;
    }
}
