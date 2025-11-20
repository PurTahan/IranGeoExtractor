using System.Diagnostics;

namespace IranGeoExtractor;

public partial class Tools
{
    public async Task Export()
    {
        Stopwatch stopwatch = new();
        stopwatch.Start();

        bool[] bools = [true, false];
        foreach (var simpled in bools)
        {
            stopwatch.Start();
            await ExportAll(simpled);
            Console.WriteLine(
                $"{(simpled ? "simple" : "full")}:\t\tin {stopwatch.Elapsed:m\\:ss\\:fff}"
            );
            stopwatch.Reset();
        }
    }
}
