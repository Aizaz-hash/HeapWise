using HeapWise.Core;

namespace HeapWise.Core.Tests;

public class MemorySizeTests
{
    [Theory]
    [InlineData(0, 0)]
    [InlineData(1048576, 1)]
    [InlineData(536870912, 512)]
    [InlineData(1572864, 1.5)]
    public void ToMegabytes_ConvertsBytes(long bytes, double expected)
    {
        Assert.Equal(expected, MemorySize.ToMegabytes(bytes));
    }
}