using HeapWise.Core.Model;

namespace HeapWise.Core.Tests.Model;

public class GcSettingsTests
{
    [Fact]
    public void FromEnvironment_NothingSet_ReturnsNulls()
    {
        var settings = GcSettings.FromEnvironment(new Dictionary<string, string>());

        Assert.Null(settings.Mode);
        Assert.Null(settings.HeapHardLimitBytes);
    }

    [Theory]
    [InlineData("1", GcMode.Server)]
    [InlineData("0", GcMode.Workstation)]
    [InlineData("yes", null)]
    public void FromEnvironment_ReadsGcMode(string value, GcMode? expected)
    {
        var environment = new Dictionary<string, string> { ["DOTNET_gcServer"] = value };

        Assert.Equal(expected, GcSettings.FromEnvironment(environment).Mode);
    }

    [Theory]
    [InlineData("0xC800000", 209715200L)]
    [InlineData("C800000", 209715200L)]
    [InlineData("not-hex", null)]
    public void FromEnvironment_ReadsHardLimitAsHex(string value, long? expected)
    {
        var environment = new Dictionary<string, string> { ["DOTNET_GCHeapHardLimit"] = value };

        Assert.Equal(expected, GcSettings.FromEnvironment(environment).HeapHardLimitBytes);
    }
}