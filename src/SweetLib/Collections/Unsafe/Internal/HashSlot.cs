namespace SweetLib.Collections.Unsafe.Internal;

public struct HashSlot<T>
{
    public int Hash;
    public uint Next;

    public T Value;
}
