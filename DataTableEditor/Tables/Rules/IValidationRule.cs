namespace DataTableEditor.Tables.Rules;

public interface IValidationRule
{
    IEnumerable<string> Validate(
        IReadOnlyDictionary<string, TableViewModel> tables);
}
