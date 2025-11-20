using System.Diagnostics;
using IranGeoExtractor;

Stopwatch stopwatch = new();
stopwatch.Start();

// downloaded from https://amar.org.ir/
using Tools tools = new("je_fehrest_taghsimat_keshvari_1403-14040511130033.xlsx");
Console.WriteLine($"init:\t\tin {stopwatch.Elapsed:m\\:ss\\:fff}");
stopwatch.Reset();

bool[] bools = [true, false];
foreach (var simpled in bools)
{
    foreach (var indented in bools)
    {
        stopwatch.Start();
        await tools.ExportAll(simpled, indented);
        Console.WriteLine($"{simpled}-{indented}:\tin {stopwatch.Elapsed:m\\:ss\\:fff}");
        stopwatch.Reset();
    }
}
