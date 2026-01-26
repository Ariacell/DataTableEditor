
namespace DataTableEditor.Services;

public interface ICsvService
{
    Task<TableViewModel> LoadAsync(TableDefinition table, Stream stream);
    Task SaveAsync(TableViewModel table, Stream stream);
}

public class CsvService : ICsvService
{
    public async Task<TableViewModel> LoadAsync(TableDefinition table, Stream stream)
    {
        using var reader = new StreamReader(stream);
        var result = new TableViewModel(table);

        var header = (await reader.ReadLineAsync())!.Split(',');

        while (!reader.EndOfStream)
        {
            var line = (await reader.ReadLineAsync())!.Split(',');
            var row = new TableRow();

            for (int i = 0; i < header.Length; i++)
                row.Values[header[i]] = line[i];

            result.Rows.Add(row);
        }

        return result;
    }

    public async Task SaveAsync(TableViewModel table, Stream stream)
    {
        using var writer = new StreamWriter(stream);

        await writer.WriteLineAsync(
            string.Join(",", table.Definition.Columns.Select(c => c.Name)));

        foreach (var row in table.Rows)
        {
            var values = table.Definition.Columns
                .Select(c => row.Values.TryGetValue(c.Name, out var v) ? v : "");
            await writer.WriteLineAsync(string.Join(",", values));
        }
    }
}
