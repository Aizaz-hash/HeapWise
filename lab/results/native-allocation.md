# Experiment 1: native allocation until OOMKilled

Setup: .NET 10 container, `--memory=512m --memory-swap=512m`, Docker Desktop.

| Measure | Baseline | After 2 x 200 MB |
| --- | --- | --- |
| heapMB | 1 | 2 |
| committedMB | 0 (no GC yet) | 0 (no GC yet) |
| workingSetMB | 75 | 483 |
| Rss (kB) | 80480 | 495436 |
| Anonymous (kB) | 11256 | 425220 |
| Pss_File (kB) | 50708 | 51028 |

In an earlier run, a third 200 MB request ended with `OOMKilled=true`, exit code 137.

Conclusion: the container was killed by native memory while the managed heap stayed at a few MB.
