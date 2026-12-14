// Copyright © 2026 Zynres.

using SweetLib.Collections.Unsafe.Array;
using System.Runtime.InteropServices;

namespace SweetLib.Collections.Unsafe.List;

public unsafe struct UnsafeList<T> where T : unmanaged
{
    public T* Data;

    public uint Length;
    public uint Capacity;

    public UnsafeList(uint capacity)
    {
        Length = 0;
        Capacity = capacity;
        Data = (T*)TrackedMemory.Alloc((nuint)(sizeof(T) * capacity));
    }

    public void Add(T value)
    {
        if (Length >= Capacity)
            Resize(Math.Max(Capacity * 2, Length + 1));

        Data[Length] = value;
        Length++;
    }

    public void AddRange(UnsafeArray<T> values)
    {
        if (values.Length == 0)
            return;
        if (values.Data == Data)
            throw new InvalidOperationException("self add range not supported");

        if (Length + values.Length >= Capacity)
            Resize(Math.Max(Capacity * 2, Length + values.Length));

        Buffer.MemoryCopy(
            values.Data,
            Data + Length,
            (Capacity - Length) * sizeof(T),
            values.Length * sizeof(T));

        Length += values.Length;
    }

    public void Resize(uint newCapacity)
    {
        T* newData = (T*)TrackedMemory.Alloc((nuint)(sizeof(T) * newCapacity));

        if (Data != null)
        {
            Buffer.MemoryCopy(
                Data, newData,
                newCapacity * sizeof(T),
                Math.Min(newCapacity, Length) * sizeof(T));

            TrackedMemory.Free(Data);
        }

        Data = newData;
        Capacity = newCapacity;
    }

    public void Set(uint index, T value)
    {
        if (index >= Length)
            throw new IndexOutOfRangeException();

        Data[index] = value;
    }

    public readonly ref T Get(uint index)
    {
        if (index >= Length)
            throw new IndexOutOfRangeException();

        return ref Data[index];
    }

    public readonly ref T this[uint index] => ref Get(index);

    public readonly void CopyTo(UnsafeArray<T>* map)
    {
        if (Data == null || map->Data == null)
            return;

        if (map->Length < Length)
            throw new Exception("Overflow");

        Buffer.MemoryCopy(
            Data, map->Data,
            map->Length * sizeof(T),
            Length * sizeof(T));

        map->Length = Length;
    }

    public readonly void CopyTo(ref UnsafeArray<T> map)
    {
        if (Data == null || map.Data == null)
            return;

        if (map.Length < Length)
            throw new Exception("Overflow");

        Buffer.MemoryCopy(
            Data, map.Data,
            map.Length * sizeof(T),
            Length * sizeof(T));

        map.Length = Length;
    }

    public readonly Span<T> AsSpan()
    {
        return new Span<T>(Data, (int)Length);
    }

    public readonly Span<T> AsWritableSpan()
    {
        return new Span<T>(Data + Length, (int)(Capacity - Length));
    }

    public void Dispose()
    {
        if (Data != null)
        {
            TrackedMemory.Free(Data);
            Data = null;
        }

        Capacity = 0;
        Length = 0;
    }
}
