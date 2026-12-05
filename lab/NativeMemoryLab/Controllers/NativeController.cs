using System.Runtime.InteropServices;
using Microsoft.AspNetCore.Mvc;

namespace NativeMemoryLab.Controllers;

[ApiController]
[Route("native")]
public class NativeController : ControllerBase
{
    [HttpGet("{megabytes:int}")]
    public object Allocate(int megabytes)
    {
        if (megabytes < 1 || megabytes > 500)
        {
            return BadRequest("Choose between 1 and 500.");
        }

        var bytes = megabytes * 1024 * 1024;
        var block = Marshal.AllocHGlobal(bytes);

        for (var offset = 0; offset < bytes; offset += 4096)
        {
            Marshal.WriteByte(block, offset, 1);
        }

        return new { AllocatedMB = megabytes };
    }
}