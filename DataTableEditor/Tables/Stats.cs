namespace DataTableEditor.Tables;

public static partial class TableDefinitions {
    public static readonly TableDefinition StatsTable =
        new(
            "stats",
            // id,display_name,type,value_type
            new Models.ColumnDefinition("id", typeof(string), isRequired: true, isPrimaryKey: true),
            new Models.ColumnDefinition("display_name", typeof(string)),
            new Models.ColumnDefinition("Type", typeof(string)),
            new Models.ColumnDefinition("value_type", typeof(string))
        );
}