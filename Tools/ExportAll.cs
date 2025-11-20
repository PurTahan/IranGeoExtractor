using System.Text.Json;

namespace IranGeoExtractor;

public partial class Tools
{
    public async Task ExportAll(bool simpled, bool indented)
    {
        var rawProvinces = Rows.Where(x => x.CityId?.Trim().Length == 0)
            .OrderBy(x => x.ProvinceName)
            .Index()
            .ToList();

        var outputName =
            $"output/Iran-{(simpled ? "Simple" : "Full")}{(indented ? "" : ".min")}.json";
        if (File.Exists(outputName))
            File.Delete(outputName);

        await File.AppendAllTextAsync(
            outputName,
            simpled
                ? JsonSerializer.Serialize(
                    _GetSimpleProvinces(rawProvinces),
                    indented ? JsonSerializerOptionsIndeted : JsonSerializerOptions
                )
                : JsonSerializer.Serialize(
                    _GetProvinces(rawProvinces),
                    indented ? JsonSerializerOptionsIndeted : JsonSerializerOptions
                )
        );
    }

    private List<ProvinceWithCities> _GetProvinces(List<(int Index, ExcelRawRow Item)> rawProvinces)
    {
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
        return list;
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

    private List<SimpleProvince> _GetSimpleProvinces(
        List<(int Index, ExcelRawRow Item)> rawProvinces
    )
    {
        List<SimpleProvince> list = [];
        rawProvinces.ForEach(
            (item) =>
            {
                list.Add(
                    new()
                    {
                        Province = item.Item.ProvinceName!,
                        Cities = _GetCitiesNams(item.Item.ProvinceId!)
                    }
                );
            }
        );
        return list;
    }

    private string[] _GetCitiesNams(string orginalId)
    {
        var rawCities = Rows.Where(x =>
                x.ProvinceId == orginalId && x.CityId?.Length > 1 && x.RegionId?.Trim().Length == 0
            )
            .OrderBy(x => x.CityName)
            .Index()
            .ToList();

        return [.. rawCities.Select((item) => item.Item.CityName!)];
    }
}
