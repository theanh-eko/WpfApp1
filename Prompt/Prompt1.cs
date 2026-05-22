//using CommunityToolkit.Mvvm.ComponentModel;
//using CommunityToolkit.Mvvm.Input;
//using System.Collections.ObjectModel;
//using System.Collections.Specialized;
//using System.ComponentModel;
//using System.Windows;
//using System.Windows.Controls;
//using System.Windows.Input;
//using System.Xml.Linq;
//using WpfApp1.Converters;
//using static System.Net.Mime.MediaTypeNames;

//namespace WpfApp1.Prompt;

//internal class Prompt1
//{
//    public partial class ExpenseRow : ObservableObject
//    {
//        // ── Frozen / identifier columns ──────────────────────────────────────
//        [ObservableProperty] private string category = string.Empty;
//        [ObservableProperty] private string detail = string.Empty;
//        [ObservableProperty] private string department = string.Empty;

//        // ── Month columns (T9 fiscal → T8) ──────────────────────────────────
//        [ObservableProperty][NotifyPropertyChangedFor(nameof(RowTotal))] private double t9;
//        [ObservableProperty][NotifyPropertyChangedFor(nameof(RowTotal))] private double t10;
//        [ObservableProperty][NotifyPropertyChangedFor(nameof(RowTotal))] private double t11;
//        [ObservableProperty][NotifyPropertyChangedFor(nameof(RowTotal))] private double t12;
//        [ObservableProperty][NotifyPropertyChangedFor(nameof(RowTotal))] private double t1;
//        [ObservableProperty][NotifyPropertyChangedFor(nameof(RowTotal))] private double t2;
//        [ObservableProperty][NotifyPropertyChangedFor(nameof(RowTotal))] private double t3;
//        [ObservableProperty][NotifyPropertyChangedFor(nameof(RowTotal))] private double t4;
//        [ObservableProperty][NotifyPropertyChangedFor(nameof(RowTotal))] private double t5;
//        [ObservableProperty][NotifyPropertyChangedFor(nameof(RowTotal))] private double t6;
//        [ObservableProperty][NotifyPropertyChangedFor(nameof(RowTotal))] private double t7;
//        [ObservableProperty][NotifyPropertyChangedFor(nameof(RowTotal))] private double t8;

//        // ── Computed row total ───────────────────────────────────────────────
//        public double RowTotal => T9 + T10 + T11 + T12 + T1 + T2 + T3 + T4 + T5 + T6 + T7 + T8;

//        // ── Summary totals (set by ViewModel, only first-row-of-group) ───────
//        [ObservableProperty] private double categoryTotal;
//        [ObservableProperty] private double grandTotal;

//        // ── Comment / triangle indicator ─────────────────────────────────────
//        [ObservableProperty]
//        [NotifyPropertyChangedFor(nameof(HasComment))]
//        private string? comment;

//        public bool HasComment => !string.IsNullOrWhiteSpace(Comment);
//    }

//    public partial class MainViewModel : ObservableObject
//    {
//        [ObservableProperty]
//        private ObservableCollection<ExpenseRow> rows = new();

//        // Event raised so the View can show the comment dialog (keeps VM UI-agnostic)
//        public event Action<ExpenseRow>? CommentEditRequested;

//        public MainViewModel()
//        {
//            LoadSampleData();
//            Rows.CollectionChanged += OnRowsCollectionChanged;
//            RecalculateTotals();
//        }

//        // ── Sample data ──────────────────────────────────────────────────────

//        private void LoadSampleData()
//        {
//            var seed = new List<ExpenseRow>
//        {
//            new() { Category="PHÍ ĐI LẠI",  Detail="Đi lại trong nước",   Department="971",
//                    T9=805, T10=697, T11=542, T12=672, T1=587, T2=824, T3=759, T4=791, T5=845, T6=632, T7=685, T8=778 },
//            new() { Category="PHÍ ĐI LẠI",  Detail="Đi lại quốc tế",     Department="971",
//                    T9=873, T10=519, T11=506, T12=664, T1=941, T2=910, T3=760, T4=501, T5=554, T6=695, T7=947, T8=830 },
//            new() { Category="PHÍ BẢO TRÌ", Detail="Bảo trì thiết bị A", Department="971",
//                    T9=952, T10=945, T11=807, T12=620, T1=711, T2=746, T3=519, T4=980, T5=810, T6=699, T7=542, T8=544 },
//            new() { Category="PHÍ BẢO TRÌ", Detail="Bảo trì phần mềm B", Department="972",
//                    T9=904, T10=695, T11=910, T12=943, T1=861, T2=851, T3=621, T4=712, T5=504, T6=739, T7=950, T8=640 },
//        };

//            foreach (var row in seed)
//            {
//                Subscribe(row);
//                Rows.Add(row);
//            }
//        }

//        // ── Subscription helpers ─────────────────────────────────────────────

//        private void Subscribe(ExpenseRow row) =>
//            row.PropertyChanged += OnRowPropertyChanged;

//        private void Unsubscribe(ExpenseRow row) =>
//            row.PropertyChanged -= OnRowPropertyChanged;

//        private void OnRowPropertyChanged(object? sender, PropertyChangedEventArgs e)
//        {
//            if (e.PropertyName == nameof(ExpenseRow.RowTotal))
//                RecalculateTotals();
//        }

//        private void OnRowsCollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
//        {
//            if (e.NewItems != null)
//                foreach (ExpenseRow r in e.NewItems) Subscribe(r);
//            if (e.OldItems != null)
//                foreach (ExpenseRow r in e.OldItems) Unsubscribe(r);
//            RecalculateTotals();
//        }

//        // ── Total recalculation ──────────────────────────────────────────────

//        private void RecalculateTotals()
//        {
//            // Reset all
//            foreach (var r in Rows) { r.CategoryTotal = 0; r.GrandTotal = 0; }

//            // Grand total appears only on the first row
//            if (Rows.Count > 0)
//                Rows[0].GrandTotal = Rows.Sum(r => r.RowTotal);

//            // Category total appears only on the first row of each category group
//            var seen = new HashSet<string>(StringComparer.Ordinal);
//            foreach (var row in Rows)
//            {
//                if (!seen.Contains(row.Category))
//                {
//                    seen.Add(row.Category);
//                    row.CategoryTotal = Rows
//                        .Where(r => r.Category == row.Category)
//                        .Sum(r => r.RowTotal);
//                }
//            }
//        }

//        // ── Commands ─────────────────────────────────────────────────────────

//        [RelayCommand]
//        private void AddRow(ExpenseRow? afterRow)
//        {
//            var newRow = new ExpenseRow
//            {
//                Category = afterRow?.Category ?? string.Empty,
//                Department = afterRow?.Department ?? string.Empty,
//            };

//            int index = afterRow is not null
//                ? Rows.IndexOf(afterRow) + 1
//                : Rows.Count;

//            Rows.Insert(index, newRow);
//        }

//        [RelayCommand]
//        private void DeleteRow(ExpenseRow? row)
//        {
//            if (row is not null)
//                Rows.Remove(row);
//        }

//        [RelayCommand]
//        private void AddComment(ExpenseRow? row)
//        {
//            if (row is not null)
//                CommentEditRequested?.Invoke(row);
//        }
//    }

//    <Window
//    x:Class="WpfApp1.CommentDialog"
//    xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
//    xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
//    xmlns:d="http://schemas.microsoft.com/expression/blend/2008"
//    xmlns:local="clr-namespace:WpfApp1"
//    xmlns:mc="http://schemas.openxmlformats.org/markup-compatibility/2006"
//    Title="Ghi chú hàng"
//    Width="400"
//    Height="200"
//    Background="#F5F7FA"
//    ResizeMode="NoResize"
//    WindowStartupLocation="CenterOwner"
//    mc:Ignorable="d">

//    <Grid Margin = "16" >
//        < Grid.RowDefinitions >
//            < RowDefinition Height="Auto" />
//            <RowDefinition Height = "*" />
//            < RowDefinition Height="Auto" />
//        </Grid.RowDefinitions>

//        <TextBlock
//            Grid.Row="0"
//            Margin= "0,0,0,8"
//            FontWeight= "SemiBold"
//            Foreground= "#374151"
//            Text= "Nhập ghi chú cho hàng này:" />

//        < TextBox
//            x:Name= "CommentTextBox"
//            Grid.Row= "1"
//            Padding= "8"
//            VerticalAlignment= "Stretch"
//            AcceptsReturn= "True"
//            Background= "White"
//            BorderBrush= "#D1D5DB"
//            BorderThickness= "1"
//            FontSize= "13"
//            TextWrapping= "Wrap"
//            VerticalScrollBarVisibility= "Auto" />

//        < StackPanel
//            Grid.Row= "2"
//            Margin= "0,12,0,0"
//            HorizontalAlignment= "Right"
//            Orientation= "Horizontal" >
//            < Button
//                Margin= "0,0,8,0"
//                Padding= "12,6"
//                Background= "#FEE2E2"
//                BorderBrush= "#FECACA"
//                Click= "ClearButton_Click"
//                Content= "Xoá ghi chú"
//                Cursor= "Hand"
//                Foreground= "#DC2626" />
//            < Button
//                Margin= "0,0,8,0"
//                Padding= "12,6"
//                Click= "CancelButton_Click"
//                Content= "Huỷ"
//                Cursor= "Hand" />
//            < Button
//                Padding= "16,6"
//                Background= "#2563EB"
//                BorderThickness= "0"
//                Click= "OkButton_Click"
//                Content= "Lưu"
//                Cursor= "Hand"
//                Foreground= "White"
//                IsDefault= "True" />
//        </ StackPanel >
//    </ Grid >
//</ Window >

//                   public partial class CommentDialog : Window
//    {
//        public string CommentText { get; private set; } = string.Empty;

//        public CommentDialog(string? existingComment)
//        {
//            InitializeComponent();
//            CommentTextBox.Text = existingComment ?? string.Empty;
//            Loaded += (_, _) =>
//            {
//                CommentTextBox.Focus();
//                CommentTextBox.SelectAll();
//            };
//        }

//        private void OkButton_Click(object sender, RoutedEventArgs e)
//        {
//            CommentText = CommentTextBox.Text.Trim();
//            DialogResult = true;
//        }

//        private void CancelButton_Click(object sender, RoutedEventArgs e)
//            => DialogResult = false;

//        private void ClearButton_Click(object sender, RoutedEventArgs e)
//        {
//            CommentText = string.Empty;
//            DialogResult = true;
//        }
//    }

//    <Window
//    x:Class="WpfApp1.MainWindow"
//    xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
//    xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
//    xmlns:conv="clr-namespace:WpfApp1.Converters"
//    xmlns:d="http://schemas.microsoft.com/expression/blend/2008"
//    xmlns:local="clr-namespace:WpfApp1"
//    xmlns:mc="http://schemas.openxmlformats.org/markup-compatibility/2006"
//    Title="Quản lý Chi phí"
//    Width="1450"
//    Height="480"
//    Background="#F0F2F5"
//    WindowStartupLocation="CenterScreen"
//    mc:Ignorable="d">

//    <Window.Resources>
//        <!--  Converters  -->
//        <conv:BoolToVisibilityConverter x:Key="BoolToVis" />
//        <conv:ZeroToEmptyConverter x:Key="ZeroToEmpty" />
//        <conv:NumberFormatConverter x:Key="NumFmt" />

//        <!--
//            ════════════════════════════════════════════════════════════
//            Row-level context menu.
//            PlacementTarget = DataGridRow whose Tag = MainViewModel
//            PlacementTarget.DataContext = ExpenseRow
//            ════════════════════════════════════════════════════════════
//        -->
//        <ContextMenu x:Key= "RowContextMenu" >
//            < MenuItem
//                Command= "{Binding PlacementTarget.Tag.AddRowCommand, RelativeSource={RelativeSource AncestorType=ContextMenu}}"
//                CommandParameter= "{Binding PlacementTarget.DataContext, RelativeSource={RelativeSource AncestorType=ContextMenu}}"
//                Header= "➕  Thêm hàng" />
//            < MenuItem
//                Command= "{Binding PlacementTarget.Tag.DeleteRowCommand, RelativeSource={RelativeSource AncestorType=ContextMenu}}"
//                CommandParameter= "{Binding PlacementTarget.DataContext, RelativeSource={RelativeSource AncestorType=ContextMenu}}"
//                Header= "🗑️  Xoá hàng" />
//            < Separator />
//            < MenuItem
//                Command= "{Binding PlacementTarget.Tag.AddCommentCommand, RelativeSource={RelativeSource AncestorType=ContextMenu}}"
//                CommandParameter= "{Binding PlacementTarget.DataContext, RelativeSource={RelativeSource AncestorType=ContextMenu}}"
//                Header= "💬  Thêm / sửa ghi chú" />
//        </ ContextMenu >

//        < !--
//            ════════════════════════════════════════════════════════════
//            DataGrid global style
//            ════════════════════════════════════════════════════════════
//        -->
//        <Style x:Key="MainGridStyle" TargetType="DataGrid">
//            <Setter Property="Background" Value="White" />
//            <Setter Property="BorderBrush" Value="#D1D5DB" />
//            <Setter Property="BorderThickness" Value="1" />
//            <Setter Property="GridLinesVisibility" Value="All" />
//            <Setter Property="HorizontalGridLinesBrush" Value="#E5E7EB" />
//            <Setter Property="VerticalGridLinesBrush" Value="#E5E7EB" />
//            <Setter Property="RowHeight" Value="34" />
//            <Setter Property="FontSize" Value="13" />
//            <Setter Property="SelectionMode" Value="Single" />
//            <Setter Property="SelectionUnit" Value="Cell" />
//            <Setter Property="CanUserResizeRows" Value="False" />
//            <Setter Property="CanUserAddRows" Value="False" />
//            <Setter Property="CanUserDeleteRows" Value="False" />
//            <Setter Property="AutoGenerateColumns" Value="False" />
//            <Setter Property="IsReadOnly" Value="False" />
//            <Setter Property="EnableRowVirtualization" Value="True" />
//            <Setter Property="AlternatingRowBackground" Value="#F9FAFB" />
//        </Style>

//        <!--  Column header style  -->
//        <Style TargetType="DataGridColumnHeader">
//            <Setter Property="Background" Value="#374151" />
//            <Setter Property="Foreground" Value="White" />
//            <Setter Property="FontWeight" Value="SemiBold" />
//            <Setter Property="FontSize" Value="12" />
//            <Setter Property="Padding" Value="6,6" />
//            <Setter Property="BorderBrush" Value="#4B5563" />
//            <Setter Property="BorderThickness" Value="0,0,1,1" />
//            <Setter Property="HorizontalContentAlignment" Value="Center" />
//        </Style>

//        <!--  Row style: attach context menu + pass VM via Tag  -->
//        <Style TargetType="DataGridRow">
//            <Setter Property="Tag" Value="{Binding DataContext, RelativeSource={RelativeSource AncestorType=DataGrid}}" />
//            <Setter Property="ContextMenu" Value="{StaticResource RowContextMenu}" />
//            <Style.Triggers>
//                <Trigger Property="IsSelected" Value="True">
//                    <Setter Property="Background" Value="#DBEAFE" />
//                </Trigger>
//            </Style.Triggers>
//        </Style>

//        <!--  Cell style  -->
//        <Style TargetType="DataGridCell">
//            <Setter Property="BorderThickness" Value="0" />
//            <Setter Property="FocusVisualStyle" Value="{x:Null}" />
//            <Style.Triggers>
//                <Trigger Property="IsSelected" Value="True">
//                    <Setter Property="Background" Value="#BFDBFE" />
//                    <Setter Property="BorderBrush" Value="#3B82F6" />
//                    <Setter Property="BorderThickness" Value="1" />
//                    <Setter Property="Foreground" Value="#1E3A8A" />
//                </Trigger>
//            </Style.Triggers>
//        </Style>

//        <!--  Reusable: right-aligned text block for numbers  -->
//        <Style x:Key="NumericCellStyle" TargetType="TextBlock">
//            <Setter Property="HorizontalAlignment" Value="Right" />
//            <Setter Property="VerticalAlignment" Value="Center" />
//            <Setter Property="Padding" Value="6,0" />
//        </Style>

//        <!--  Total cell text style (blue)  -->
//        <Style
//            x:Key="TotalTextStyle"
//            BasedOn="{StaticResource NumericCellStyle}"
//            TargetType="TextBlock">
//            <Setter Property="Foreground" Value="#2563EB" />
//            <Setter Property="FontWeight" Value="SemiBold" />
//        </Style>

//        <!--  Grand total text style  -->
//        <Style
//            x:Key="GrandTotalTextStyle"
//            BasedOn="{StaticResource TotalTextStyle}"
//            TargetType="TextBlock">
//            <Setter Property="FontWeight" Value="Bold" />
//            <Setter Property="FontSize" Value="14" />
//        </Style>

//        <!--  Editing TextBox style  -->
//        <Style x:Key="EditBoxStyle" TargetType="TextBox">
//            <Setter Property="VerticalContentAlignment" Value="Center" />
//            <Setter Property="TextAlignment" Value="Right" />
//            <Setter Property="BorderThickness" Value="1" />
//            <Setter Property="BorderBrush" Value="#3B82F6" />
//            <Setter Property="Background" Value="#EFF6FF" />
//            <Setter Property="Padding" Value="4,0" />
//        </Style>

//        <!--  Frozen header accent  -->
//        <Style x:Key="FrozenHeaderStyle" TargetType="DataGridColumnHeader">
//            <Setter Property="Background" Value="#1F2937" />
//            <Setter Property="Foreground" Value="White" />
//            <Setter Property="FontWeight" Value="Bold" />
//            <Setter Property="Padding" Value="8,6" />
//            <Setter Property="BorderBrush" Value="#374151" />
//            <Setter Property="BorderThickness" Value="0,0,1,1" />
//            <Setter Property="HorizontalContentAlignment" Value="Left" />
//        </Style>
//    </Window.Resources>

//    <!--
//        ═══════════════════════════════════════════════════════════════════
//        Root layout
//        ═══════════════════════════════════════════════════════════════════
//    -->
//    <Grid>
//        <Grid.RowDefinitions>
//            <RowDefinition Height="Auto" />
//            <RowDefinition Height="*" />
//            <RowDefinition Height="Auto" />
//        </Grid.RowDefinitions>

//        <!--  Header bar  -->
//        <Border
//            Grid.Row="0"
//            Padding="16,10"
//            Background="#1E40AF">
//            <TextBlock
//                VerticalAlignment="Center"
//                FontSize="16"
//                FontWeight="Bold"
//                Foreground="White"
//                Text="📊  Bảng theo dõi Chi phí" />
//        </Border>

//        <!--  DataGrid  -->
//        <DataGrid
//            x:Name="ExpenseGrid"
//            Grid.Row="1"
//            Margin="0"
//            FrozenColumnCount="3"
//            ItemsSource="{Binding Rows}"
//            Style="{StaticResource MainGridStyle}">
//            <DataGrid.Columns>

//                <!--
//                    ══════════════════════════════════════════════════════
//                    FROZEN COLUMN 1 – Mục chi phí (with triangle indicator)
//                    ══════════════════════════════════════════════════════
//                -->
//                <DataGridTemplateColumn
//                    Width="130"
//                    MinWidth="90"
//                    Header="Mục chi phí"
//                    HeaderStyle="{StaticResource FrozenHeaderStyle}">
//                    <DataGridTemplateColumn.CellTemplate>
//                        <DataTemplate>
//                            <!--  Outer Grid: text + triangle overlay + tooltip  -->
//                            <Grid ToolTip="{Binding Comment}">
//                                <TextBlock
//                                    Margin="6,0,14,0"
//                                    VerticalAlignment="Center"
//                                    FontWeight="Bold"
//                                    Text="{Binding Category}"
//                                    TextTrimming="CharacterEllipsis" />
//                                <!--  Triangle comment indicator (top-right corner)  -->
//                                <Canvas
//                                    Width="12"
//                                    Height="12"
//                                    HorizontalAlignment="Right"
//                                    VerticalAlignment="Top"
//                                    Visibility="{Binding HasComment, Converter={StaticResource BoolToVis}}">
//                                    <Polygon
//                                        Fill="#EF4444"
//                                        Points="0,0 12,0 12,12"
//                                        ToolTip="{Binding Comment}" />
//                                </Canvas>
//                            </Grid>
//                        </DataTemplate>
//                    </DataGridTemplateColumn.CellTemplate>
//                    <DataGridTemplateColumn.CellEditingTemplate>
//                        <DataTemplate>
//                            <TextBox
//                                Style="{StaticResource EditBoxStyle}"
//                                Text="{Binding Category, UpdateSourceTrigger=PropertyChanged}"
//                                TextAlignment="Left" />
//                        </DataTemplate>
//                    </DataGridTemplateColumn.CellEditingTemplate>
//                </DataGridTemplateColumn>

//                <!--
//                    ══════════════════════════════════════════════════════
//                    FROZEN COLUMN 2 – Chi tiết chi phí
//                    ══════════════════════════════════════════════════════
//                -->
//                <DataGridTextColumn
//                    Width="160"
//                    MinWidth="100"
//                    Binding="{Binding Detail}"
//                    Header="Chi tiết chi phí"
//                    HeaderStyle="{StaticResource FrozenHeaderStyle}">
//                    <DataGridTextColumn.ElementStyle>
//                        <Style TargetType="TextBlock">
//                            <Setter Property="VerticalAlignment" Value="Center" />
//                            <Setter Property="Margin" Value="6,0" />
//                            <Setter Property="TextTrimming" Value="CharacterEllipsis" />
//                        </Style>
//                    </DataGridTextColumn.ElementStyle>
//                    <DataGridTextColumn.EditingElementStyle>
//                        <Style TargetType="TextBox">
//                            <Setter Property="VerticalContentAlignment" Value="Center" />
//                            <Setter Property="Padding" Value="4,0" />
//                            <Setter Property="BorderBrush" Value="#3B82F6" />
//                            <Setter Property="Background" Value="#EFF6FF" />
//                        </Style>
//                    </DataGridTextColumn.EditingElementStyle>
//                </DataGridTextColumn>

//                <!--
//                    ══════════════════════════════════════════════════════
//                    FROZEN COLUMN 3 – Phòng ban
//                    ══════════════════════════════════════════════════════
//                -->
//                <DataGridTextColumn
//                    Width="90"
//                    MinWidth="70"
//                    Binding="{Binding Department}"
//                    Header="Phòng ban"
//                    HeaderStyle="{StaticResource FrozenHeaderStyle}">
//                    <DataGridTextColumn.ElementStyle>
//                        <Style TargetType="TextBlock">
//                            <Setter Property="HorizontalAlignment" Value="Center" />
//                            <Setter Property="VerticalAlignment" Value="Center" />
//                        </Style>
//                    </DataGridTextColumn.ElementStyle>
//                    <DataGridTextColumn.EditingElementStyle>
//                        <Style TargetType="TextBox">
//                            <Setter Property="VerticalContentAlignment" Value="Center" />
//                            <Setter Property="TextAlignment" Value="Center" />
//                            <Setter Property="BorderBrush" Value="#3B82F6" />
//                            <Setter Property="Background" Value="#EFF6FF" />
//                        </Style>
//                    </DataGridTextColumn.EditingElementStyle>
//                </DataGridTextColumn>

//                <!--
//                    ══════════════════════════════════════════════════════
//                    MONTH COLUMNS  T9 → T8  (scrollable)
//                    Macro-style: CellTemplate for N0 display, editing TextBox
//                    ══════════════════════════════════════════════════════
//                -->

//                <!--  T9  -->
//                <DataGridTemplateColumn Width="70" Header="T9">
//                    <DataGridTemplateColumn.CellTemplate>
//                        <DataTemplate>
//                            <TextBlock Style="{StaticResource NumericCellStyle}" Text="{Binding T9, Converter={StaticResource NumFmt}}" />
//                        </DataTemplate>
//                    </DataGridTemplateColumn.CellTemplate>
//                    <DataGridTemplateColumn.CellEditingTemplate>
//                        <DataTemplate>
//                            <TextBox Style="{StaticResource EditBoxStyle}" Text="{Binding T9, UpdateSourceTrigger=PropertyChanged}" />
//                        </DataTemplate>
//                    </DataGridTemplateColumn.CellEditingTemplate>
//                </DataGridTemplateColumn>

//                <!--  T10  -->
//                <DataGridTemplateColumn Width="70" Header="T10">
//                    <DataGridTemplateColumn.CellTemplate>
//                        <DataTemplate>
//                            <TextBlock Style="{StaticResource NumericCellStyle}" Text="{Binding T10, Converter={StaticResource NumFmt}}" />
//                        </DataTemplate>
//                    </DataGridTemplateColumn.CellTemplate>
//                    <DataGridTemplateColumn.CellEditingTemplate>
//                        <DataTemplate>
//                            <TextBox Style="{StaticResource EditBoxStyle}" Text="{Binding T10, UpdateSourceTrigger=PropertyChanged}" />
//                        </DataTemplate>
//                    </DataGridTemplateColumn.CellEditingTemplate>
//                </DataGridTemplateColumn>

//                <!--  T11  -->
//                <DataGridTemplateColumn Width="70" Header="T11">
//                    <DataGridTemplateColumn.CellTemplate>
//                        <DataTemplate>
//                            <TextBlock Style="{StaticResource NumericCellStyle}" Text="{Binding T11, Converter={StaticResource NumFmt}}" />
//                        </DataTemplate>
//                    </DataGridTemplateColumn.CellTemplate>
//                    <DataGridTemplateColumn.CellEditingTemplate>
//                        <DataTemplate>
//                            <TextBox Style="{StaticResource EditBoxStyle}" Text="{Binding T11, UpdateSourceTrigger=PropertyChanged}" />
//                        </DataTemplate>
//                    </DataGridTemplateColumn.CellEditingTemplate>
//                </DataGridTemplateColumn>

//                <!--  T12  -->
//                <DataGridTemplateColumn Width="70" Header="T12">
//                    <DataGridTemplateColumn.CellTemplate>
//                        <DataTemplate>
//                            <TextBlock Style="{StaticResource NumericCellStyle}" Text="{Binding T12, Converter={StaticResource NumFmt}}" />
//                        </DataTemplate>
//                    </DataGridTemplateColumn.CellTemplate>
//                    <DataGridTemplateColumn.CellEditingTemplate>
//                        <DataTemplate>
//                            <TextBox Style="{StaticResource EditBoxStyle}" Text="{Binding T12, UpdateSourceTrigger=PropertyChanged}" />
//                        </DataTemplate>
//                    </DataGridTemplateColumn.CellEditingTemplate>
//                </DataGridTemplateColumn>

//                <!--  T1  -->
//                <DataGridTemplateColumn Width="70" Header="T1">
//                    <DataGridTemplateColumn.CellTemplate>
//                        <DataTemplate>
//                            <TextBlock Style="{StaticResource NumericCellStyle}" Text="{Binding T1, Converter={StaticResource NumFmt}}" />
//                        </DataTemplate>
//                    </DataGridTemplateColumn.CellTemplate>
//                    <DataGridTemplateColumn.CellEditingTemplate>
//                        <DataTemplate>
//                            <TextBox Style="{StaticResource EditBoxStyle}" Text="{Binding T1, UpdateSourceTrigger=PropertyChanged}" />
//                        </DataTemplate>
//                    </DataGridTemplateColumn.CellEditingTemplate>
//                </DataGridTemplateColumn>

//                <!--  T2  -->
//                <DataGridTemplateColumn Width="70" Header="T2">
//                    <DataGridTemplateColumn.CellTemplate>
//                        <DataTemplate>
//                            <TextBlock Style="{StaticResource NumericCellStyle}" Text="{Binding T2, Converter={StaticResource NumFmt}}" />
//                        </DataTemplate>
//                    </DataGridTemplateColumn.CellTemplate>
//                    <DataGridTemplateColumn.CellEditingTemplate>
//                        <DataTemplate>
//                            <TextBox Style="{StaticResource EditBoxStyle}" Text="{Binding T2, UpdateSourceTrigger=PropertyChanged}" />
//                        </DataTemplate>
//                    </DataGridTemplateColumn.CellEditingTemplate>
//                </DataGridTemplateColumn>

//                <!--  T3  -->
//                <DataGridTemplateColumn Width="70" Header="T3">
//                    <DataGridTemplateColumn.CellTemplate>
//                        <DataTemplate>
//                            <TextBlock Style="{StaticResource NumericCellStyle}" Text="{Binding T3, Converter={StaticResource NumFmt}}" />
//                        </DataTemplate>
//                    </DataGridTemplateColumn.CellTemplate>
//                    <DataGridTemplateColumn.CellEditingTemplate>
//                        <DataTemplate>
//                            <TextBox Style="{StaticResource EditBoxStyle}" Text="{Binding T3, UpdateSourceTrigger=PropertyChanged}" />
//                        </DataTemplate>
//                    </DataGridTemplateColumn.CellEditingTemplate>
//                </DataGridTemplateColumn>

//                <!--  T4  -->
//                <DataGridTemplateColumn Width="70" Header="T4">
//                    <DataGridTemplateColumn.CellTemplate>
//                        <DataTemplate>
//                            <TextBlock Style="{StaticResource NumericCellStyle}" Text="{Binding T4, Converter={StaticResource NumFmt}}" />
//                        </DataTemplate>
//                    </DataGridTemplateColumn.CellTemplate>
//                    <DataGridTemplateColumn.CellEditingTemplate>
//                        <DataTemplate>
//                            <TextBox Style="{StaticResource EditBoxStyle}" Text="{Binding T4, UpdateSourceTrigger=PropertyChanged}" />
//                        </DataTemplate>
//                    </DataGridTemplateColumn.CellEditingTemplate>
//                </DataGridTemplateColumn>

//                <!--  T5  -->
//                <DataGridTemplateColumn Width="70" Header="T5">
//                    <DataGridTemplateColumn.CellTemplate>
//                        <DataTemplate>
//                            <TextBlock Style="{StaticResource NumericCellStyle}" Text="{Binding T5, Converter={StaticResource NumFmt}}" />
//                        </DataTemplate>
//                    </DataGridTemplateColumn.CellTemplate>
//                    <DataGridTemplateColumn.CellEditingTemplate>
//                        <DataTemplate>
//                            <TextBox Style="{StaticResource EditBoxStyle}" Text="{Binding T5, UpdateSourceTrigger=PropertyChanged}" />
//                        </DataTemplate>
//                    </DataGridTemplateColumn.CellEditingTemplate>
//                </DataGridTemplateColumn>

//                <!--  T6  -->
//                <DataGridTemplateColumn Width="70" Header="T6">
//                    <DataGridTemplateColumn.CellTemplate>
//                        <DataTemplate>
//                            <TextBlock Style="{StaticResource NumericCellStyle}" Text="{Binding T6, Converter={StaticResource NumFmt}}" />
//                        </DataTemplate>
//                    </DataGridTemplateColumn.CellTemplate>
//                    <DataGridTemplateColumn.CellEditingTemplate>
//                        <DataTemplate>
//                            <TextBox Style="{StaticResource EditBoxStyle}" Text="{Binding T6, UpdateSourceTrigger=PropertyChanged}" />
//                        </DataTemplate>
//                    </DataGridTemplateColumn.CellEditingTemplate>
//                </DataGridTemplateColumn>

//                <!--  T7  -->
//                <DataGridTemplateColumn Width="70" Header="T7">
//                    <DataGridTemplateColumn.CellTemplate>
//                        <DataTemplate>
//                            <TextBlock Style="{StaticResource NumericCellStyle}" Text="{Binding T7, Converter={StaticResource NumFmt}}" />
//                        </DataTemplate>
//                    </DataGridTemplateColumn.CellTemplate>
//                    <DataGridTemplateColumn.CellEditingTemplate>
//                        <DataTemplate>
//                            <TextBox Style="{StaticResource EditBoxStyle}" Text="{Binding T7, UpdateSourceTrigger=PropertyChanged}" />
//                        </DataTemplate>
//                    </DataGridTemplateColumn.CellEditingTemplate>
//                </DataGridTemplateColumn>

//                <!--  T8  -->
//                <DataGridTemplateColumn Width="70" Header="T8">
//                    <DataGridTemplateColumn.CellTemplate>
//                        <DataTemplate>
//                            <TextBlock Style="{StaticResource NumericCellStyle}" Text="{Binding T8, Converter={StaticResource NumFmt}}" />
//                        </DataTemplate>
//                    </DataGridTemplateColumn.CellTemplate>
//                    <DataGridTemplateColumn.CellEditingTemplate>
//                        <DataTemplate>
//                            <TextBox Style="{StaticResource EditBoxStyle}" Text="{Binding T8, UpdateSourceTrigger=PropertyChanged}" />
//                        </DataTemplate>
//                    </DataGridTemplateColumn.CellEditingTemplate>
//                </DataGridTemplateColumn>

//                <!--
//                    ══════════════════════════════════════════════════════
//                    SUMMARY COLUMNS – read-only, blue
//                    ══════════════════════════════════════════════════════
//                -->

//                <!--  Tổng hàng (row total)  -->
//                <DataGridTemplateColumn
//                    Width="90"
//                    Header="Tổng hàng"
//                    IsReadOnly="True">
//                    <DataGridTemplateColumn.CellTemplate>
//                        <DataTemplate>
//                            <TextBlock Style="{StaticResource TotalTextStyle}" Text="{Binding RowTotal, Converter={StaticResource NumFmt}}" />
//                        </DataTemplate>
//                    </DataGridTemplateColumn.CellTemplate>
//                </DataGridTemplateColumn>

//                <!--  Tổng hạng mục (category total – first row of group only)  -->
//                <DataGridTemplateColumn
//                    Width="110"
//                    Header="Tổng hạng mục"
//                    IsReadOnly="True">
//                    <DataGridTemplateColumn.CellTemplate>
//                        <DataTemplate>
//                            <TextBlock Style="{StaticResource TotalTextStyle}" Text="{Binding CategoryTotal, Converter={StaticResource ZeroToEmpty}}" />
//                        </DataTemplate>
//                    </DataGridTemplateColumn.CellTemplate>
//                </DataGridTemplateColumn>

//                <!--  Tổng cộng (grand total – first row only)  -->
//                <DataGridTemplateColumn
//                    Width="100"
//                    Header="Tổng cộng"
//                    IsReadOnly="True">
//                    <DataGridTemplateColumn.CellTemplate>
//                        <DataTemplate>
//                            <TextBlock Style="{StaticResource GrandTotalTextStyle}" Text="{Binding GrandTotal, Converter={StaticResource ZeroToEmpty}}" />
//                        </DataTemplate>
//                    </DataGridTemplateColumn.CellTemplate>
//                </DataGridTemplateColumn>

//            </DataGrid.Columns>
//        </DataGrid>

//        <!--  Status bar  -->
//        <Border
//            Grid.Row="2"
//            Padding="12,5"
//            Background="#1E40AF">
//            <TextBlock
//                FontSize="11"
//                Foreground="#BFDBFE"
//                Text="💡  Double-click để sửa ô  •  Chuột phải vào hàng để thêm/xoá/ghi chú  •  Kéo cột để thay đổi độ rộng" />
//        </Border>
//    </Grid>
//</Window>

//                public partial class MainWindow : Window
//{
//    private readonly MainViewModel _vm;

//    public MainWindow()
//    {
//        InitializeComponent();

//        _vm = new MainViewModel();
//        DataContext = _vm;

//        // Subscribe to comment dialog request from ViewModel
//        _vm.CommentEditRequested += OnCommentEditRequested;

//        // Optional: single-click begins edit (comment out to revert to double-click)
//        ExpenseGrid.PreviewMouseLeftButtonDown += OnGridPreviewMouseDown;
//    }

//    // ── Comment dialog ───────────────────────────────────────────────────

//    private void OnCommentEditRequested(ExpenseRow row)
//    {
//        var dialog = new CommentDialog(row.Comment) { Owner = this };
//        if (dialog.ShowDialog() == true)
//            row.Comment = dialog.CommentText;
//    }

//    // ── Single-click-to-edit helper ──────────────────────────────────────

//    private void OnGridPreviewMouseDown(object sender, System.Windows.Input.MouseButtonEventArgs e)
//    {
//        // Walk up the visual tree to find DataGridCell
//        var cell = FindAncestor<DataGridCell>(e.OriginalSource as DependencyObject);
//        if (cell == null || cell.IsEditing || cell.IsReadOnly) return;

//        // Put focus on the cell and begin edit on the next mouse event cycle
//        if (!cell.IsFocused) cell.Focus();
//        ExpenseGrid.BeginEdit();
//    }

//    private static T? FindAncestor<T>(DependencyObject? obj) where T : DependencyObject
//    {
//        while (obj != null)
//        {
//            if (obj is T t) return t;
//            obj = System.Windows.Media.VisualTreeHelper.GetParent(obj);
//        }
//        return null;
//    }
//}
//}
