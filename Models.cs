using System.Text.Json.Serialization;

namespace IranGeoExtractor;

public class Province
{
    [JsonPropertyOrder(0)]
    public int Id { get; set; }

    [JsonPropertyOrder(1)]
    public required string Name { get; set; }

    [JsonPropertyOrder(2)]
    public required string OrginalId { get; set; }
}

public class ProvinceWithCities : Province
{
    [JsonPropertyOrder(3)]
    public City[] Cities { get; set; } = [];
}

public class City
{
    [JsonPropertyOrder(0)]
    public int Id { get; set; }

    [JsonPropertyOrder(1)]
    public required string Name { get; set; }

    [JsonPropertyOrder(2)]
    public int ProvinceId { get; set; }

    [JsonPropertyOrder(3)]
    public required string OrginalId { get; set; }
}

public class SimpleProvince
{
    [JsonPropertyOrder(0)]
    public required string Province { get; set; }

    [JsonPropertyOrder(1)]
    public string[] Cities { get; set; } = [];
}
