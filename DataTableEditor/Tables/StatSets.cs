namespace DataTableEditor.Tables;

public static partial class TableDefinitions {
    public static readonly TableDefinition StatStetsTable =
        new(
            "stat_sets",
            // id,display_name,type,value_type
            new Models.ColumnDefinition("id", typeof(string), isRequired: true, isPrimaryKey: true),
            new Models.ColumnDefinition("type", typeof(string)),
            new Models.ColumnDefinition("stats", typeof(string)),
            new Models.ColumnDefinition("base_values", typeof(string))
        );
}