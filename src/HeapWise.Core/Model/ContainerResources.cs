namespace HeapWise.Core.Model;

public sealed record ContainerResources(long? MemoryRequestBytes, long? MemoryLimitBytes, double? CpuRequestCores,double? CpuLimitCores)
{
    public double? MemoryLimitMegabytes => MemoryLimitBytes is long bytes ? MemorySize.ToMegabytes(bytes) : null;
}