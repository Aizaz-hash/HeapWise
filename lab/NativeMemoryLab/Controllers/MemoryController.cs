using Microsoft.AspNetCore.Mvc;

namespace NativeMemoryLab.Controllers;

[ApiController]
[Route("memory")]
public class MemoryController : ControllerBase
{
    [HttpGet]
    public object Get()
    {
        var gcInfo = GC.GetGCMemoryInfo();
        return new
        {
            HeapMB = GC.GetTotalMemory(false) / 1024 / 1024,
            CommittedMB = gcInfo.TotalCommittedBytes / 1024 / 1024,
            WorkingSetMB = Environment.WorkingSet / 1024 / 1024
        };
    }
}