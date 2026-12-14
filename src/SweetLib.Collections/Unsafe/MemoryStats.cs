namespace SweetLib.Collections.Unsafe;

public static class MemoryStats
{
    public static long Allocated;
    public static long Freed;

    public static void Allocate() =>
        Interlocked.Add(ref Allocated, 1);

    public static void Free() =>
        Interlocked.Add(ref Freed, 1);

    public static long CurrentlyAllocated =>
        Interlocked.Read(ref Allocated) -
        Interlocked.Read(ref Freed);
}
