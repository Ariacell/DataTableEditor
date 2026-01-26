
namespace DataTableEditor.Models;

public class TableDefinition(string name, params ColumnDefinition[] columns)
{
    public string Name { get; } = name;
    public IReadOnlyList<ColumnDefinition> Columns { get; } = columns;
}

public class ColumnDefinition(
    string name,
    Type dataType,
    bool isRequired = false,
    bool isPrimaryKey = false)
{
    public string Name { get; } = name;
    public Type DataType { get; } = dataType;
    public bool IsRequired { get; } = isRequired;
    public bool IsPrimaryKey { get; } = isPrimaryKey;
}
