namespace SweetLib.Collections.Unsafe.Internal;

public struct MapSlot<TKey, TValue>
    where TKey : unmanaged
    where TValue : unmanaged
{
    public int Hash;
    public uint Next;

    public TKey Key;
    public TValue Value;
}
