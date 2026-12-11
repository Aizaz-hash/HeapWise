namespace HeapWise.Core.Model;

public sealed record ContainerMetrics(string ContainerName, TimeSpan Lookback, MetricSeries WorkingSetBytes, MetricSeries CpuCores, int OomKillCount);