using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Unicode;

namespace IranGeoExtractor;

public partial class Tools
{
    public async Task ExportAll(bool indented)
    {
        var rawProvinces = Rows.Where(x => x.CityId?.Trim().Length == 0)
            .OrderBy(x => x.ProvinceName)
            .Index()
            .ToList();

        List<ProvinceWithCities> list = [];
        rawProvinces.ForEach(
            (item) =>
            {
                list.Add(
                    new()
                    {
                        Id = item.Index + 1,
                        OrginalId = item.Item.ProvinceId!,
                        Name = item.Item.ProvinceName!,
                        Cities = _GetCities(item.Item.ProvinceId!)
                    }
                );
            }
        );

        var outputName = $"output/All{(indented ? "" : ".min")}.json";
        if (File.Exists(outputName))
            File.Delete(outputName);

        JsonSerializerOptions JsonSerializerOptions =
            new()
            {
                Encoder = JavaScriptEncoder.Create(
                    [
                        UnicodeRanges.BasicLatin,
                        UnicodeRanges.GeneralPunctuation,
                        UnicodeRanges.Arabic
                    ]
                ),
                WriteIndented = indented,
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            };

        await File.AppendAllTextAsync(
            outputName,
            JsonSerializer.Serialize(list, JsonSerializerOptions)
        );
    }

    private City[] _GetCities(string orginalId)
    {
        var rawCities = Rows.Where(x =>
                x.ProvinceId == orginalId && x.CityId?.Length > 1 && x.RegionId?.Trim().Length == 0
            )
            .OrderBy(x => x.CityName)
            .Index()
            .ToList();

        return
        [
            .. rawCities.Select(
                (item) =>
                    new City()
                    {
                        Id = item.Index + 1,
                        OrginalId = $"{item.Item.ProvinceId}-{item.Item.CityId}",
                        Name = item.Item.CityName!,
                    }
            )
        ];
    }
}
