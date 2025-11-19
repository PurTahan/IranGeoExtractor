namespace IranGeoExtractor;

[AttributeUsage(AttributeTargets.All)]
public class Column(int column) : Attribute
{
    public int ColumnIndex { get; set; } = column;
}

public class ExcelRawRow
{
    [Column(1)]
    public string? ProvinceId { get; set; }

    [Column(2)]
    public string? ProvinceName { get; set; }

    [Column(3)]
    public string? CityId { get; set; }

    [Column(4)]
    public string? CityName { get; set; }

    [Column(5)]
    public string? RegionId { get; set; }
}
