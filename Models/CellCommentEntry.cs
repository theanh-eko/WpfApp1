using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WpfApp1.Models;

/// <summary>Một mục ghi chú gắn với ô cụ thể.</summary>
public sealed record CellCommentEntry(
    string Author,
    DateTime Timestamp,
    string Text)
{
    /// Hiển thị trên header của mỗi card trong dialog
    public string HeaderDisplay =>
        $"{Author}  ·  {Timestamp:dd/MM/yyyy HH:mm}";
}
