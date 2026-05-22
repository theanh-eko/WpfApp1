using CommunityToolkit.Mvvm.ComponentModel;
using System.Collections.ObjectModel;

namespace WpfApp1.Models;

public partial class CommentPopupState : ObservableObject
{
    [ObservableProperty] private string columnLabel = string.Empty;
    [ObservableProperty] private string author = string.Empty;
    [ObservableProperty] private string commentText = string.Empty;
    [ObservableProperty] private bool hasHistory;

    // Đổi kiểu collection
    public ObservableCollection<CommentEntryVm> History { get; } = [];

    public void LoadFrom(
        ExpenseRow row,
        string columnKey,
        string columnLabel,
        string lastAuthor)
    {
        ColumnLabel = columnLabel;
        Author = lastAuthor;   // ghi nhớ tên từ lần trước
        CommentText = string.Empty;

        History.Clear();
        foreach (var e in row.GetCellComments(columnKey))
            History.Add(new CommentEntryVm(e));

        HasHistory = History.Count > 0;
    }
}