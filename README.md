# HeapWise
Find out why your .NET pod was OOMKilled, and what memory settings to use instead.
> **Status:** early development. There is nothing to install yet.

## The problem

A .NET pod uses two kinds of memory:

- **Managed heap:** your C# objects, cleaned up by the garbage collector.
- **Native memory:** thread stacks, the runtime, libraries and allocator caches.

Kubernetes limits the total. A pod can be killed at 512 MB while the heap shows far less, so teams often guess: they raise the limit or try random GC settings.

## What HeapWise will do

The first release is planned as a read-only `kubectl` plugin that will:

- break down a pod's memory usage
- explain likely causes of OOMKills
- recommend memory requests, limits and GC settings, with a reason and confidence level for each
- produce a patch for you to review and apply

- ## Roadmap

1. Reproduce .NET memory problems in a lab
2. Build the command-line tool (`kubectl heapwise`)
3. Add an in-cluster Kubernetes controller

## License

[Apache 2.0](LICENSE)
