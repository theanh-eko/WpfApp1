using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;

namespace WpfApp1.Models;

public partial class MainViewModel : ObservableObject
{
    [ObservableProperty]
    private ObservableCollection<ExpenseRow> rows = new();

    // Column key được set từ code-behind khi chuột phải
    [ObservableProperty]
    private string currentColumnKey = string.Empty;

    // Signature mới: truyền thêm columnKey
    public event Action<ExpenseRow, string>? CommentEditRequested;

    // Các cột tổng – không cho phép comment
    private static readonly HashSet<string> ReadOnlyColumns =
        new(StringComparer.Ordinal) { "RowTotal", "CategoryTotal", "GrandTotal" };

    // Thêm vào MainViewModel (không đổi gì khác):
    public event Action? CommentPopupRequested;

    public MainViewModel()
    {
        LoadSampleData();
        Rows.CollectionChanged += OnRowsCollectionChanged;
        RecalculateTotals();
    }

    // ── Sample data ──────────────────────────────────────────────────────

    private void LoadSampleData()
    {
        var seed = new List<ExpenseRow>
        {
            new() { Category="PHÍ ĐI LẠI",  Detail="Đi lại trong nước",   Department="971",
                    T9=805, T10=697, T11=542, T12=672, T1=587, T2=824, T3=759, T4=791, T5=845, T6=632, T7=685, T8=778 },
            new() { Category="PHÍ ĐI LẠI",  Detail="Đi lại quốc tế",     Department="971",
                    T9=873, T10=519, T11=506, T12=664, T1=941, T2=910, T3=760, T4=501, T5=554, T6=695, T7=947, T8=830 },
            new() { Category="PHÍ BẢO TRÌ", Detail="Bảo trì thiết bị A", Department="971",
                    T9=952, T10=945, T11=807, T12=620, T1=711, T2=746, T3=519, T4=980, T5=810, T6=699, T7=542, T8=544 },
            new() { Category="PHÍ BẢO TRÌ", Detail="Bảo trì phần mềm B", Department="972",
                    T9=904, T10=695, T11=910, T12=943, T1=861, T2=851, T3=621, T4=712, T5=504, T6=739, T7=950, T8=640 },
        };

        foreach (var row in seed)
        {
            Subscribe(row);
            Rows.Add(row);
        }
    }

    // ── Subscription helpers ─────────────────────────────────────────────

    private void Subscribe(ExpenseRow row) =>
        row.PropertyChanged += OnRowPropertyChanged;

    private void Unsubscribe(ExpenseRow row) =>
        row.PropertyChanged -= OnRowPropertyChanged;

    private void OnRowPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(ExpenseRow.RowTotal))
            RecalculateTotals();
    }

    private void OnRowsCollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
    {
        if (e.NewItems != null)
            foreach (ExpenseRow r in e.NewItems) Subscribe(r);
        if (e.OldItems != null)
            foreach (ExpenseRow r in e.OldItems) Unsubscribe(r);
        RecalculateTotals();
    }

    // ── Total recalculation ──────────────────────────────────────────────

    private void RecalculateTotals()
    {
        // Reset all
        foreach (var r in Rows) { r.CategoryTotal = 0; r.GrandTotal = 0; }

        // Grand total appears only on the first row
        if (Rows.Count > 0)
            Rows[0].GrandTotal = Rows.Sum(r => r.RowTotal);

        // Category total appears only on the first row of each category group
        var seen = new HashSet<string>(StringComparer.Ordinal);
        foreach (var row in Rows)
        {
            if (!seen.Contains(row.Category))
            {
                seen.Add(row.Category);
                row.CategoryTotal = Rows
                    .Where(r => r.Category == row.Category)
                    .Sum(r => r.RowTotal);
            }
        }
    }

    // ── Commands ─────────────────────────────────────────────────────────

    [RelayCommand]
    private void AddRow(ExpenseRow? afterRow)
    {
        var newRow = new ExpenseRow
        {
            Category = afterRow?.Category ?? string.Empty,
            Department = afterRow?.Department ?? string.Empty,
        };

        int index = afterRow is not null
            ? Rows.IndexOf(afterRow) + 1
            : Rows.Count;

        Rows.Insert(index, newRow);
    }

    [RelayCommand]
    private void DeleteRow(ExpenseRow? row)
    {
        if (row is not null)
            Rows.Remove(row);
    }

    [RelayCommand]
    private void AddCellComment(ExpenseRow? row)
    {
        if (row is null) return;
        CommentPopupRequested?.Invoke();   // MainWindow sẽ mở popup
    }
}