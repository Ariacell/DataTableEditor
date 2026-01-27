namespace DataTableEditor.Models;

public record AppConfig
{
    public string? Environment { get; init; }
    public string DataPath = "G:\\DataTableEditor\\data";
}
