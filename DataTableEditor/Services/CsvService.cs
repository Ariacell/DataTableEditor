
using System.Globalization;
using System.Text;

namespace DataTableEditor.Services;

public interface ITableIoService
{
    public List<TableViewModel> Tables { get; }

    Task LoadAllTablesAsync(string dataDirectory, IEnumerable<TableDefinition> tableDefinitions);
    Task<TableViewModel> LoadAsync(TableDefinition table, string path);
    Task SaveAsync(TableViewModel table, string path);
}

public class TableCsvIoService : ITableIoService
{
    public List<TableViewModel> Tables { get; } = [];

    public async Task<TableViewModel> LoadAsync(TableDefinition tableDefinition, string path)
    {
        var result = new TableViewModel(tableDefinition);
        var lines = await File.ReadAllLinesAsync(path);

        if (lines.Length == 0)
            return result;

        var headers = lines[0].Split(',');

        for (int i = 1; i < lines.Length; i++)
        {
            var values = lines[i].Split(',');
            var row = new TableRow();

            for (int c = 0; c < headers.Length; c++)
            {
                var column = result.Definition.Columns
                    .FirstOrDefault(x => x.Name == headers[c]);

                if (column == null)
                    continue;

                row.Values[column.Name] =
                    ParseValue(values[c], column.DataType);
            }

            result.Rows.Add(row);
        }
        return result;
    }


    private object? ParseValue(string text, Type type)
    {
        if (string.IsNullOrWhiteSpace(text))
            return null;

        try
        {
            if (type == typeof(int))
                return int.Parse(text, CultureInfo.InvariantCulture);

            if (type == typeof(double))
                return double.Parse(text, CultureInfo.InvariantCulture);

            if (type == typeof(bool))
                return bool.Parse(text);

            return text;
        }
        catch
        {
            return null; // validation will catch this
        }
    }


    public async Task SaveAsync(TableViewModel table, string path)
    {
        using MemoryStream memoryStream = new();
        // 3. Populate the stream using a StreamWriter for convenience.
        using (StreamWriter writer = new(memoryStream, Encoding.UTF8, leaveOpen: true))
        {
            await writer.WriteLineAsync(
                string.Join(",", table.Definition.Columns.Select(c => c.Name)));
            foreach (var row in table.Rows)
                {
                    var values = table.Definition.Columns
                        .Select(c => row.Values.TryGetValue(c.Name, out var v) ? v : "");
                    await writer.WriteLineAsync(string.Join(",", values));
                }
            writer.Flush(); // Ensure all data is written from the writer's buffer to the MemoryStream.
        }

        // Optional: Reset the stream's position to the beginning so it can be read from.
        memoryStream.Position = 0;

        // 4. Save the MemoryStream's contents to a physical file using a FileStream.
        try
        {
            using (FileStream fileStream = new(path, FileMode.Create, FileAccess.Write))
            {
                // Copy the entire contents of the MemoryStream to the FileStream.
                memoryStream.CopyTo(fileStream);
            }

            Console.WriteLine($"Successfully saved stream data to: {Path.GetFullPath(path)}");
        }
        catch (IOException ex)
        {
            Console.WriteLine($"An error occurred while saving the file: {ex.Message}");
        }
    }

    public async Task LoadAllTablesAsync(string dataDirectory, IEnumerable<TableDefinition> tableDefinitions)
    {

        foreach (var def in tableDefinitions)
        {
            var path = Path.Combine(dataDirectory, $"{def.Name}.csv");

            if (!File.Exists(path))
                continue;

            var vm = await LoadAsync(def, path);
            // ValidateTable(vm);

            Tables.Add(vm);
        }
    }
}
