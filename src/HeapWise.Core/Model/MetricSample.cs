namespace HeapWise.Core.Model;

public readonly record struct MetricSample(DateTimeOffset Timestamp, double Value);