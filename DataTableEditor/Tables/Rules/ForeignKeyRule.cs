namespace DataTableEditor.Tables.Rules;

public class ForeignKeyRule : IValidationRule
{
    private readonly string _sourceTable;
    private readonly string _sourceColumn;
    private readonly string _targetTable;
    private readonly string _targetColumn;

    public ForeignKeyRule(
        string sourceTable,
        string sourceColumn,
        string targetTable,
        string targetColumn)
    {
        _sourceTable = sourceTable;
        _sourceColumn = sourceColumn;
        _targetTable = targetTable;
        _targetColumn = targetColumn;
    }

    public IEnumerable<string> Validate(
        IReadOnlyDictionary<string, TableViewModel> tables)
    {
        var source = tables[_sourceTable];
        var target = tables[_targetTable];

        var validIds = target.Rows
            .Select(r => r.Values[_targetColumn]?.ToString())
            .ToHashSet();

        foreach (var row in source.Rows)
        {
            var value = row.Values[_sourceColumn]?.ToString();
            if (value != null && !validIds.Contains(value))
            {
                yield return
                    $"Invalid {_sourceTable}.{_sourceColumn}: '{value}' not found in {_targetTable}";
            }
        }
    }
}
