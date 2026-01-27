using DataTableEditor.Models;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Data;
using WinUI.TableView;
using ColumnDefinition = DataTableEditor.Models.ColumnDefinition;

namespace DataTableEditor.Views;

public sealed partial class TablePage : Page
{
    public TableViewModel? ViewModel { get; private set; }

    public TablePage()
    {
        InitializeComponent();
        DataContextChanged += OnDataContextChanged;
    }

    private void OnDataContextChanged(FrameworkElement sender, DataContextChangedEventArgs args)
    {
        if (args.NewValue is TableViewModel vm)
        {
            ViewModel = vm;
            BuildColumns();
        }
    }

    private void BuildColumns()
    {
        Table.Columns.Clear();

        foreach (var column in ViewModel.Definition.Columns)
        {
            Table.Columns.Add(CreateColumn(column));
        }
    }

    private TableViewTemplateColumn CreateColumn(ColumnDefinition column)
    {
        return new TableViewTemplateColumn
        {
            Header = column.Name,
            CellTemplate = CreateCellTemplate(column)
        };
    }

    private DataTemplate CreateCellTemplate(ColumnDefinition column)
    {
        if (column.DataType == typeof(bool))
            return BoolTemplate(column);

        if (column.DataType == typeof(int) ||
            column.DataType == typeof(double) ||
            column.DataType == typeof(float))
            return NumberTemplate(column);

        if (column.DataType == typeof(IEnumerable<object>))
        {
            return TextTemplate(column);
        }
        return TextTemplate(column);
    }

    private DataTemplate TextTemplate(ColumnDefinition column)
    {
        return new DataTemplate(() =>
        {
            var box = new TextBox
            {
                VerticalAlignment = VerticalAlignment.Center
            };

            box.SetBinding(TextBox.TextProperty, new Binding
            {
                Path = new PropertyPath($"Values[{column.Name}]"),
                Mode = BindingMode.TwoWay,
                UpdateSourceTrigger = UpdateSourceTrigger.PropertyChanged
            });

            return box;
        });
    }

    private DataTemplate NumberTemplate(ColumnDefinition column)
    {
        return new DataTemplate(() =>
        {
            var box = new NumberBox
            {
                SpinButtonPlacementMode = NumberBoxSpinButtonPlacementMode.Hidden
            };

            box.SetBinding(NumberBox.ValueProperty, new Binding
            {
                Path = new PropertyPath($"Values[{column.Name}]"),
                Mode = BindingMode.TwoWay
            });

            return box;
        });
    }

    private DataTemplate BoolTemplate(ColumnDefinition column)
    {
        return new DataTemplate(() =>
        {
            var check = new CheckBox
            {
                HorizontalAlignment = HorizontalAlignment.Center
            };

            check.SetBinding(CheckBox.IsCheckedProperty, new Binding
            {
                Path = new PropertyPath($"Values[{column.Name}]"),
                Mode = BindingMode.TwoWay
            });

            return check;
        });
    }
}
