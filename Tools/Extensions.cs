using System.Text;

namespace IranGeoExtractor;

public static class Extensions
{
    public static string? Clean(this string? self)
    {
        if (self is null)
            return null;

        var builder = new StringBuilder();

        foreach (char c in self)
        {
            builder.Append(
                c switch
                {
                    'ﮎ' or 'ﮏ' or 'ﮐ' or 'ﮑ' or 'ك' => 'ک',
                    'ھ' => 'ه',
                    'ي' => 'ی',
                    ' ' => ' ',
                    '\n' => ' ',
                    '\r' => ' ',
                    _ => c
                }
            );
        }

        var result = builder.ToString().Trim();

        if (result.Length == 0)
            return null;

        while (result.Contains("  "))
            result = result.Replace("  ", " ");

        if (result.EndsWith('ئ'))
            result = result[0..^1] + "ی";

        return result;
    }

    public static bool IsEmpty(this string? self)
    {
        if (self is null)
            return true;

        if (self.Clean() is null)
            return true;

        return false;
    }
}
