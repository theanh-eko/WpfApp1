using CommunityToolkit.Mvvm.ComponentModel;

namespace WpfApp1.Models;

public partial class ExpenseRow : ObservableObject
{
    // ── Frozen / identifier columns ──────────────────────────────────────
    [ObservableProperty] private string category = string.Empty;
    [ObservableProperty] private string detail = string.Empty;
    [ObservableProperty] private string department = string.Empty;

    // ── Month columns ────────────────────────────────────────────────────
    [ObservableProperty][NotifyPropertyChangedFor(nameof(RowTotal))] private double t9;
    [ObservableProperty][NotifyPropertyChangedFor(nameof(RowTotal))] private double t10;
    [ObservableProperty][NotifyPropertyChangedFor(nameof(RowTotal))] private double t11;
    [ObservableProperty][NotifyPropertyChangedFor(nameof(RowTotal))] private double t12;
    [ObservableProperty][NotifyPropertyChangedFor(nameof(RowTotal))] private double t1;
    [ObservableProperty][NotifyPropertyChangedFor(nameof(RowTotal))] private double t2;
    [ObservableProperty][NotifyPropertyChangedFor(nameof(RowTotal))] private double t3;
    [ObservableProperty][NotifyPropertyChangedFor(nameof(RowTotal))] private double t4;
    [ObservableProperty][NotifyPropertyChangedFor(nameof(RowTotal))] private double t5;
    [ObservableProperty][NotifyPropertyChangedFor(nameof(RowTotal))] private double t6;
    [ObservableProperty][NotifyPropertyChangedFor(nameof(RowTotal))] private double t7;
    [ObservableProperty][NotifyPropertyChangedFor(nameof(RowTotal))] private double t8;

    public double RowTotal =>
        T9 + T10 + T11 + T12 + T1 + T2 + T3 + T4 + T5 + T6 + T7 + T8;

    // ── Summary totals ───────────────────────────────────────────────────
    [ObservableProperty] private double categoryTotal;
    [ObservableProperty] private double grandTotal;

    /// <summary>Key = column key (e.g. "T9", "Category").</summary>
    public Dictionary<string, List<CellCommentEntry>> CellComments { get; }
        = new(StringComparer.Ordinal);

    public IReadOnlyList<CellCommentEntry> GetCellComments(string columnKey) =>
        CellComments.TryGetValue(columnKey, out var list)
            ? list
            : Array.Empty<CellCommentEntry>();

    public void AddCellComment(string columnKey, CellCommentEntry entry)
    {
        if (!CellComments.TryGetValue(columnKey, out var list))
            CellComments[columnKey] = list = [];

        list.Add(entry);
        OnPropertyChanged(nameof(CellComments));
    }

    public void ClearCellComments(string columnKey)
    {
        CellComments.Remove(columnKey);
        OnPropertyChanged(nameof(CellComments));
    }

    public void RemoveCellComment(string columnKey, CellCommentEntry entry)
    {
        if (!CellComments.TryGetValue(columnKey, out var list)) return;
        list.Remove(entry);
        if (list.Count == 0) CellComments.Remove(columnKey);
        OnPropertyChanged(nameof(CellComments));
    }

    public void UpdateCellComment(string columnKey, CellCommentEntry oldEntry, string newText)
    {
        if (!CellComments.TryGetValue(columnKey, out var list)) return;
        var idx = list.IndexOf(oldEntry);
        if (idx < 0) return;
        list[idx] = oldEntry with { Text = newText };
        OnPropertyChanged(nameof(CellComments));
    }
}