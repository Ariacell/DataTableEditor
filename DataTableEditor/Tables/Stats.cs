namespace DataTableEditor.Tables;

public static partial class TableDefinitions {
    public static readonly TableDefinition StatsTable =
        new(
            "Stats",
            new Models.ColumnDefinition("Id", typeof(string), isRequired: true, isPrimaryKey: true),
            new Models.ColumnDefinition("Name", typeof(string), isRequired: true)
        );
}