namespace DataTableEditor.Tables;

public static partial class TableDefinitions {
    public static readonly TableDefinition PassivesTable =
        new(
            "passives",
            new Models.ColumnDefinition("id", typeof(string), isRequired: true, isPrimaryKey: true),
            new Models.ColumnDefinition("display_name", typeof(string)),
            new Models.ColumnDefinition("stat_sets", typeof(string)),
            new Models.ColumnDefinition("granted_actions", typeof(string))
        );
}