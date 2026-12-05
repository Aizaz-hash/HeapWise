# Experiment 2: many idle threads

Setup: .NET 10 container, `--memory=512m --memory-swap=512m`, Docker Desktop, cgroup v2. Each thread only sleeps. Default stack size (`ulimit -s`): 8192 KB.

## Run A: memory charged to the container, by type

All values in MiB, from `/sys/fs/cgroup/memory.current` and `memory.stat`.

| Measure | Baseline (about 30 threads) | After 5,000 threads | Per thread |
| --- | --- | --- | --- |
| `memory.current` (what the limit is checked against) | 106.4 | 337.9 | 47 KB |
| `anon` (process memory, including stacks and heap) | 12.0 | 104.6 | 19 KB |
| `kernel_stack` | 0.5 | 78.6 | 16 KB |
| `slab` (kernel objects) | 1.1 | 37.0 | 7 KB |
| `pagetables` | 1.0 | 21.0 | 4 KB |
| `file` (page cache) | 91.6 | 96.1 | about 0 |
| `workingSetMB` from inside the app | 75 (separate start) | 169 | — |
| `heapMB` | 1 | 3 | — |

The baseline column comes from a separate start of the same image; baselines were the same across starts.

## Run B: until killed

Threads added 500 at a time. At about 10,500 threads the process showed `Rss` 240 MiB and `workingSetMB` 237, yet the container was killed: `OOMKilled=true`, exit code 137.

Before the kill, `Pss_File` fell from 50 to 15 MiB: the kernel was dropping file-backed pages to make room, a sign the container was near its limit.

## Conclusions

1. **Reserved stack size is not the problem.** 10,500 threads × 8 MB is about 82 GB reserved, but a sleeping thread touches only about 19 KB of process memory.
2. **Kernel memory is the hidden cost.** Each thread also costs about 28 KB in kernel stack, slab and page tables. This is charged to the container's limit but never appears in the process's working set or `Rss`.
3. **In-process numbers undercount.** At 5,000 threads the app reported 169 MiB while the container was charged 338 MiB, twice as much.

## What this means for HeapWise

- The memory breakdown needs a "kernel" part, read from the cgroup's `memory.stat` (`kernel_stack`, `slab`, `pagetables`), not only from `/proc/self/smaps_rollup`.
- A rule for high thread counts should estimate about 47 KB charged per idle thread on this setup, not the stack size. Real threads that do work will touch more stack.
- The plan's terminology entry on thread stacks needs correcting.
