namespace HeapWise.Core.Model;

public sealed record ContainerSpec(string Name, string Image, ContainerResources Resources, IReadOnlyDictionary<string, string> Environment)
{
    public GcSettings Gc => GcSettings.FromEnvironment(Environment);
}