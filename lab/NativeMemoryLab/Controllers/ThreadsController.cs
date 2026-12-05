using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace NativeMemoryLab.Controllers;

[ApiController]
[Route("threads")]
public class ThreadsController : ControllerBase
{
    [HttpGet("{count:int}")]
    public object Create(int count)
    {
        for (var i = 0; i < count; i++)
        {
            var thread = new Thread(() => Thread.Sleep(Timeout.Infinite));
            thread.IsBackground = true;
            thread.Start();
        }

        return new
        {
            Created = count,
            TotalThreads = Process.GetCurrentProcess().Threads.Count
        };
    }
}