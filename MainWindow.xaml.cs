using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;
using WpfApp1.Models;

namespace WpfApp1;

public partial class MainWindow : Window
{
    private readonly MainViewModel _vm;
    private readonly CommentPopupState _popupState = new();

    // ── Hover state ──────────────────────────────────────────────────────
    private DataGridCell? _targetCell;
    private ExpenseRow? _popupRow;
    private string _popupColumnKey = string.Empty;
    private static string _lastAuthor = string.Empty;

    // ── Right-click state (giữ lại sau khi context menu đóng) ───────────
    private DataGridCell? _rightClickCell;
    private ExpenseRow? _rightClickRow;
    private string _rightClickColumnKey = string.Empty;

    // ── Timers ───────────────────────────────────────────────────────────
    private readonly DispatcherTimer _openTimer = new() { Interval = TimeSpan.FromMilliseconds(180) };
    private readonly DispatcherTimer _closeTimer = new() { Interval = TimeSpan.FromMilliseconds(280) };

    private static readonly HashSet<string> ReadOnlyColumns =
        new(StringComparer.Ordinal) { "RowTotal", "CategoryTotal", "GrandTotal" };

    // Thêm field này
    private bool _suppressNextEdit;

    public MainWindow()
    {
        InitializeComponent();

        _vm = new MainViewModel();
        DataContext = _vm;
        CommentPopup.DataContext = _popupState;

        _openTimer.Tick += (_, _) => { _openTimer.Stop(); OpenPopup(); };
        _closeTimer.Tick += (_, _) => { _closeTimer.Stop(); ClosePopup(); };

        // Chuột phải → "Add comment" → mở popup
        _vm.CommentPopupRequested += OnCommentPopupRequestedFromMenu;

        // Đóng popup khi scroll / bắt đầu edit / mất focus
        ExpenseGrid.PreviewMouseWheel += (_, _) => ForceClose();
        ExpenseGrid.BeginningEdit += (_, _) => ForceClose();
        Deactivated += (_, _) => ForceClose();

        // Capture cell khi chuột phải (trước khi context menu mở)
        ExpenseGrid.PreviewMouseRightButtonDown += OnGridPreviewMouseRightDown;

        // Single-click-to-edit
        ExpenseGrid.PreviewMouseLeftButtonDown += OnGridPreviewMouseDown;

        // LƯU Ý: KHÔNG dùng AddHandler cho MouseEnter/MouseLeave nữa.
        // Hai handler OnCellMouseEnter / OnCellMouseLeave được wire qua
        // EventSetter trong DataGridCell style ở XAML.
    }

    // ════════════════════════════════════════════════════════════════════
    // Cell mouse – được gọi bởi EventSetter; sender = DataGridCell trực tiếp
    // ════════════════════════════════════════════════════════════════════

    private void OnCellMouseEnter(object sender, MouseEventArgs e)
    {
        if (sender is not DataGridCell cell) return;
        if (cell.IsEditing) return;
        if (cell.DataContext is not ExpenseRow row) return;

        var colKey = HeaderToColumnKey(cell.Column?.Header?.ToString());
        if (string.IsNullOrEmpty(colKey) || ReadOnlyColumns.Contains(colKey)) return;

        // ── Chỉ mở khi ô đã có comment ──────────────────────────────────────
        if (row.GetCellComments(colKey).Count == 0) return;

        _closeTimer.Stop();

        // Cùng cell, popup đang mở → không làm gì
        if (_targetCell == cell && CommentPopup.IsOpen) return;

        _targetCell = cell;
        _popupRow = row;
        _popupColumnKey = colKey;

        _openTimer.Stop();

        if (CommentPopup.IsOpen)
            OpenPopup();        // Đang mở → cập nhật nội dung ngay (không nháy)
        else
            _openTimer.Start(); // Chưa mở → delay 180ms rồi mở
    }

    private void OnCellMouseLeave(object sender, MouseEventArgs e)
    {
        _openTimer.Stop();
        _closeTimer.Start();
    }

    // ════════════════════════════════════════════════════════════════════
    // Popup mouse
    // ════════════════════════════════════════════════════════════════════

    private void Popup_MouseEnter(object sender, MouseEventArgs e) => _closeTimer.Stop();
    private void Popup_MouseLeave(object sender, MouseEventArgs e) => _closeTimer.Start();
    private void PopupCloseBtn_Click(object sender, RoutedEventArgs e) => ForceClose();

    // ════════════════════════════════════════════════════════════════════
    // Open / Close
    // ════════════════════════════════════════════════════════════════════

    private void OpenPopup()
    {
        if (_targetCell is null || _popupRow is null) return;

        var label = _targetCell.Column?.Header?.ToString() ?? _popupColumnKey;
        _popupState.LoadFrom(_popupRow, _popupColumnKey, label, _lastAuthor);

        CommentPopup.PlacementTarget = _targetCell;
        CommentPopup.IsOpen = true;

        Dispatcher.BeginInvoke(DispatcherPriority.Loaded,
            () => PopupHistoryScroll.ScrollToBottom());
    }

    private void ClosePopup()
    {
        CommentPopup.IsOpen = false;
        _targetCell = null;
    }

    private void ForceClose()
    {
        _openTimer.Stop();
        _closeTimer.Stop();
        ClosePopup();
    }

    // ════════════════════════════════════════════════════════════════════
    // Right-click → "Add comment"
    // ════════════════════════════════════════════════════════════════════

    private void OnGridPreviewMouseRightDown(object sender, MouseButtonEventArgs e)
    {
        _suppressNextEdit = true;   // huỷ BeginEdit đang pending (nếu có)

        var cell = FindAncestor<DataGridCell>(e.OriginalSource as DependencyObject);
        if (cell is null) return;

        _rightClickCell = cell;
        _rightClickRow = cell.DataContext as ExpenseRow;
        _rightClickColumnKey = HeaderToColumnKey(cell.Column?.Header?.ToString());
    }

    private void OnCommentPopupRequestedFromMenu()
    {
        if (_rightClickCell is null || _rightClickRow is null) return;
        if (ReadOnlyColumns.Contains(_rightClickColumnKey)) return;

        _targetCell = _rightClickCell;
        _popupRow = _rightClickRow;
        _popupColumnKey = _rightClickColumnKey;

        // BeginInvoke(Background) → đợi context menu đóng hẳn trước khi mở popup
        Dispatcher.BeginInvoke(DispatcherPriority.Background, OpenPopup);
    }

    // ════════════════════════════════════════════════════════════════════
    // Popup: Thêm / Xoá comment
    // ════════════════════════════════════════════════════════════════════

    private void PopupAddBtn_Click(object sender, RoutedEventArgs e)
    {
        var author = _popupState.Author.Trim();
        var comment = _popupState.CommentText.Trim();

        if (string.IsNullOrWhiteSpace(author))
        {
            MarkInvalid(PopupAuthorBox);
            PopupAuthorBox.Focus();
            return;
        }
        if (string.IsNullOrWhiteSpace(comment))
        {
            MarkInvalid(PopupCommentBox);
            PopupCommentBox.Focus();
            return;
        }

        PopupAuthorBox.ClearValue(BorderBrushProperty);
        PopupCommentBox.ClearValue(BorderBrushProperty);

        _lastAuthor = author;

        var entry = new CellCommentEntry(author, DateTime.Now, comment);
        _popupRow!.AddCellComment(_popupColumnKey, entry);

        _popupState.History.Add(new CommentEntryVm(entry));
        _popupState.HasHistory = true;
        _popupState.CommentText = string.Empty;

        Dispatcher.BeginInvoke(DispatcherPriority.Loaded,
            () => PopupHistoryScroll.ScrollToBottom());
    }

    private void PopupClearBtn_Click(object sender, RoutedEventArgs e)
    {
        if (_popupRow is null || _popupState.History.Count == 0) return;

        if (MessageBox.Show(
                "Xoá toàn bộ lịch sử ghi chú của ô này?",
                "Xác nhận xoá",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning) == MessageBoxResult.Yes)
        {
            _popupRow.ClearCellComments(_popupColumnKey);
            _popupState.History.Clear();
            _popupState.HasHistory = false;
        }
    }

    private static void MarkInvalid(TextBox box) =>
        box.BorderBrush = new SolidColorBrush(Colors.Red);

    // ════════════════════════════════════════════════════════════════════
    // Single-click-to-edit
    // ════════════════════════════════════════════════════════════════════

    private void OnGridPreviewMouseDown(object sender, MouseButtonEventArgs e)
    {
        if (e.ChangedButton != MouseButton.Left) return;   // guard tường minh

        var cell = FindAncestor<DataGridCell>(e.OriginalSource as DependencyObject);
        if (cell is null || cell.IsEditing || cell.IsReadOnly) return;

        // KHÔNG gọi cell.Focus() thủ công – DataGrid tự quản lý selection/focus
        // Dùng BeginInvoke(Input) để BeginEdit chạy SAU khi DataGrid xử lý xong click
        _suppressNextEdit = false;
        Dispatcher.BeginInvoke(DispatcherPriority.Input, () =>
        {
            if (_suppressNextEdit) return;   // right-click xen vào → bỏ qua
            if (!cell.IsEditing)
                ExpenseGrid.BeginEdit();
        });
    }

    // ════════════════════════════════════════════════════════════════════
    // Helpers
    // ════════════════════════════════════════════════════════════════════

    private static string HeaderToColumnKey(string? header) => header switch
    {
        "Mục chi phí" => "Category",
        "Chi tiết chi phí" => "Detail",
        "Phòng ban" => "Department",
        "Tổng hàng" => "RowTotal",
        "Tổng hạng mục" => "CategoryTotal",
        "Tổng cộng" => "GrandTotal",
        _ => header ?? string.Empty
    };

    private static T? FindAncestor<T>(DependencyObject? obj) where T : DependencyObject
    {
        while (obj is not null)
        {
            if (obj is T t) return t;
            obj = VisualTreeHelper.GetParent(obj);
        }
        return null;
    }

    private void PopupHistoryScroll_PreviewMouseWheel(object sender, MouseWheelEventArgs e)
    {
        var sv = (ScrollViewer)sender;
        sv.ScrollToVerticalOffset(sv.VerticalOffset - e.Delta / 3.0);
        e.Handled = true;   // chặn event không cho trigger ForceClose() ở DataGrid
    }

    // Hiện overlay confirm
    private void DeleteSingleComment_Click(object sender, RoutedEventArgs e)
    {
        if (sender is Button { Tag: CommentEntryVm vm })
            vm.IsConfirming = true;
    }

    // Ẩn overlay (Huỷ)
    private void CancelDeleteComment_Click(object sender, RoutedEventArgs e)
    {
        if (sender is Button { Tag: CommentEntryVm vm })
            vm.IsConfirming = false;
    }

    // Xoá thật (Xoá) – popup vẫn mở
    private void ConfirmDeleteComment_Click(object sender, RoutedEventArgs e)
    {
        if (sender is not Button { Tag: CommentEntryVm vm }) return;
        if (_popupRow is null) return;

        _popupRow.RemoveCellComment(_popupColumnKey, vm.Entry);
        _popupState.History.Remove(vm);
        _popupState.HasHistory = _popupState.History.Count > 0;
    }

    // Bắt đầu edit
    private void EditComment_Click(object sender, RoutedEventArgs e)
    {
        if (sender is Button { Tag: CommentEntryVm vm })
            vm.BeginEdit();
    }

    // Huỷ edit
    private void CancelEditComment_Click(object sender, RoutedEventArgs e)
    {
        if (sender is Button { Tag: CommentEntryVm vm })
            vm.CancelEdit();
    }

    // Lưu edit
    private void SaveEditComment_Click(object sender, RoutedEventArgs e)
    {
        if (sender is not Button { Tag: CommentEntryVm vm }) return;
        if (_popupRow is null) return;

        var newText = vm.EditText.Trim();
        if (string.IsNullOrWhiteSpace(newText)) return;

        var oldEntry = vm.Entry;
        _popupRow.UpdateCellComment(_popupColumnKey, oldEntry, newText);

        vm.Entry = oldEntry with { Text = newText };
        vm.IsEditing = false;
    }
}