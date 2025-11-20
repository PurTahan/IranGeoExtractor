using System.Diagnostics;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Unicode;
using OfficeOpenXml;

namespace IranGeoExtractor;

public partial class Tools : IDisposable
{
    public ExcelPackage Excel { get; set; }
    public ExcelWorksheet Sheet { get; set; }
    public IEnumerable<ExcelRawRow> Rows { get; set; }

    private static readonly JsonSerializerOptions JsonSerializerOptions =
        new()
        {
            Encoder = JavaScriptEncoder.Create(
                [UnicodeRanges.BasicLatin, UnicodeRanges.GeneralPunctuation, UnicodeRanges.Arabic]
            ),
            WriteIndented = false,
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        };

    private static readonly JsonSerializerOptions JsonSerializerOptionsIndeted =
        new(JsonSerializerOptions) { WriteIndented = true };

    public Tools(string datasetFileName)
    {
        Stopwatch stopwatch = new();
        stopwatch.Start();

        Directory.CreateDirectory("output");

        using FileStream fileStream = new(datasetFileName, FileMode.Open);
        Excel = new ExcelPackage(fileStream);
        Sheet = Excel.Workbook.Worksheets.First();

        Rows = Sheet.ConvertSheetToObjects<ExcelRawRow>();

        Console.WriteLine($"init:\t\tin {stopwatch.Elapsed:m\\:ss\\:fff}");
    }

    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    protected virtual void Dispose(bool disposing)
    {
        if (disposing)
        {
            Sheet.Dispose();
            Excel.Dispose();
        }
    }
}
