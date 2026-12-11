using HeapWise.Core.Model;
using Xunit;

namespace HeapWise.Core.Tests.Model;

public class ContainerResourcesTests
{
    [Fact]
    public void MemoryLimitMegabytes_ConvertsTheLimit()
    {
        var resources = new ContainerResources(268435456, 536870912, 0.5, 1);

        Assert.Equal(512, resources.MemoryLimitMegabytes);
    }

    [Fact]
    public void MemoryLimitMegabytes_IsNullWhenNoLimit()
    {
        var resources = new ContainerResources(null, null, null, null);

        Assert.Null(resources.MemoryLimitMegabytes);
    }

    [Fact]
    public void RecordsWithSameValues_AreEqual()
    {
        var first = new ContainerResources(null, 536870912, null, null);
        var second = new ContainerResources(null, 536870912, null, null);

        Assert.Equal(first, second);
    }
}