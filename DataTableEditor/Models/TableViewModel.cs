using System.Collections.ObjectModel;

namespace DataTableEditor.Models;

public class TableViewModel(TableDefinition definition)
{
    public TableDefinition Definition { get; } = definition;
    public ObservableCollection<TableRow> Rows { get; } = [];
}
