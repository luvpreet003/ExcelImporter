namespace ExcelImporter.Application.Common;

public class ImportSettings
{
    public int BatchSize { get; set; }

    public bool EnableLogging { get; set; }

    public bool GenerateErrorFile { get; set; }
}