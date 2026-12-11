using HeapWise.Core.Model;

namespace HeapWise.Core.Tests.Model;

public class MetricSeriesTests
{
    private static MetricSeries CreateSeries(params double[] values)
    {
        var start = new DateTimeOffset(2026, 12, 1, 0, 0, 0, TimeSpan.Zero);
        var samples = values.Select((value, i) => new MetricSample(start.AddMinutes(i), value)).ToList();

        return new MetricSeries("test", samples);
    }

    [Theory]
    [InlineData(50, 5)]
    [InlineData(90, 9)]
    [InlineData(95, 10)]
    [InlineData(100, 10)]
    public void Percentile_UsesNearestRank(double percent, double expected)
    {
        var series = CreateSeries(7, 3, 10, 1, 5, 9, 2, 8, 4, 6);

        Assert.Equal(expected, series.Percentile(percent));
    }

    [Fact]
    public void Max_ReturnsLargestValue()
    {
        Assert.Equal(10, CreateSeries(7, 3, 10, 1).Max());
    }

    [Fact]
    public void EmptySeries_ReturnsNull()
    {
        var series = CreateSeries();

        Assert.Null(series.Max());
        Assert.Null(series.Percentile(95));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(101)]
    public void Percentile_RejectsInvalidPercent(double percent)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => CreateSeries(1).Percentile(percent));
    }
}