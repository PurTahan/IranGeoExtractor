using OfficeOpenXml;

namespace IranGeoExtractor;

public partial class Tools : IDisposable
{
    public ExcelPackage Excel { get; set; }
    public ExcelWorksheet Sheet { get; set; }
    public int FirstRowIndex { get; set; }
    public int LastRowIndex { get; set; }
    public IEnumerable<ExcelRawRow> Rows { get; set; }

    public Tools(string datasetFileName)
    {
        // Excel = new ExcelPackage(datasetFileName);
        // Sheet = Excel.Workbook.Worksheets.First();

        FirstRowIndex = 2;
        LastRowIndex = 105408;

        using FileStream fileStream = new(datasetFileName, FileMode.Open);
        Excel = new ExcelPackage(fileStream);
        Sheet = Excel.Workbook.Worksheets.First();

        Rows = Sheet.ConvertSheetToObjects<ExcelRawRow>();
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
