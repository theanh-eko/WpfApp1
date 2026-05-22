using CommunityToolkit.Mvvm.ComponentModel;

namespace WpfApp1.Models;

public partial class CommentEntryVm : ObservableObject
{
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsNormal))]
    private CellCommentEntry entry;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsNormal))]
    private bool isConfirming;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsNormal))]
    private bool isEditing;

    [ObservableProperty] private string editText = string.Empty;

    // Trạng thái bình thường: không confirm, không edit
    public bool IsNormal => !IsConfirming && !IsEditing;

    public CommentEntryVm(CellCommentEntry entry) => Entry = entry;

    public void BeginEdit()
    {
        IsConfirming = false;
        EditText = Entry.Text;
        IsEditing = true;
    }

    public void CancelEdit()
    {
        IsEditing = false;
        EditText = string.Empty;
    }
}