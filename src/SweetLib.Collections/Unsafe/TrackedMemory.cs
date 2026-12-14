using System.Runtime.InteropServices;

namespace SweetLib.Collections.Unsafe;

public static unsafe class TrackedMemory
{
    private sealed record AllocRecord(nuint Size, string AllocStack);
    private sealed record FreeRecord(IntPtr Ptr, string FreeStack, AllocRecord Alloc);

    public static void* Alloc(nuint byteCount)
    {
        void* ptr = NativeMemory.Alloc(byteCount);
        MemoryStats.Allocate();

        return ptr;
    }

    public static void Free(void* ptr)
    {
        MemoryStats.Free();
        NativeMemory.Free(ptr);
    }
}
