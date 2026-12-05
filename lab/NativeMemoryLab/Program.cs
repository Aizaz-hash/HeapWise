var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/", () => "Hello World!");
app.MapGet("/memory", () =>
{
    var gcInfo = GC.GetGCMemoryInfo();
    return new
    {
        HeapMB = GC.GetTotalMemory(false) / 1024 / 1024,
        CommittedMB = gcInfo.TotalCommittedBytes / 1024 / 1024,
        WorkingSetMB = Environment.WorkingSet / 1024 / 1024
    };
});

app.Run();
