using System.Globalization;

namespace HeapWise.Core.Model;

public sealed record GCSettings(GcMode? Mode, long? HeapHardLimitBytes)
{
    public static GCSettings FromEnvironment(IReadOnlyDictionary<string, string> environment)
    {
        GcMode? mode = null;
        if (environment.TryGetValue("DOTNET_gcServer", out var server))
        {
            mode = server switch
            {
                "1" => GcMode.Server,
                "0" => GcMode.Workstation,
                _ => null
            };
        }

        long? hardLimit = null;
        if (environment.TryGetValue("DOTNET_GCHeapHardLimit", out var limit))
            hardLimit = ParseHex(limit);

        return new GCSettings(mode, hardLimit);
    }

    private static long? ParseHex(string value)
    {
        var digits = value.StartsWith("0x", StringComparison.OrdinalIgnoreCase)? value[2..]: value;

        return long.TryParse(digits, NumberStyles.AllowHexSpecifier, CultureInfo.InvariantCulture, out var number) ? number : null;
    }
}