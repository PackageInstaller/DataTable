using System;
using TaggedAlloc;
using Unity.Collections;

namespace Lens.Gameplay.Managers.WorldScene.Container;

public struct WSList<T> where T : unmanaged, IEquatable<T>
{
	public NativeHashSet<T> Set;

	public NativeList<T> List;

	public int Capacity
	{
		get
		{
			return Set.Capacity;
		}
		set
		{
			SetCapacity(value);
		}
	}

	public int Length => List.Length;

	public void Init(int capacity, Allocator allocator, string tag)
	{
		Set = NativeTagFactory.CreateHashSet<T>(capacity, allocator, tag);
		List = NativeTagFactory.CreateList<T>(capacity, allocator, tag);
	}

	public void Add(T value)
	{
		if (Set.Add(value))
		{
			List.Add(in value);
		}
	}

	public void Remove(T value)
	{
		if (Set.Remove(value))
		{
			List.RemoveAt(List.IndexOf(value));
		}
	}

	public void RemoveAt(int index)
	{
		T item = List.get_Item(index);
		List.RemoveAt(index);
		Set.Remove(item);
	}

	public void Clear()
	{
		if (List.IsCreated)
		{
			List.Clear();
		}
		if (Set.IsCreated)
		{
			Set.Clear();
		}
	}

	public void SetCapacity(int capacity)
	{
		if (Set.Capacity < capacity)
		{
			Set.Capacity = capacity;
			List.Capacity = capacity;
		}
	}

	public void Dispose()
	{
		if (Set.IsCreated)
		{
			NativeTaggedDisposeExtensions.DisposeWithStat(ref Set);
			Set = default;
		}
		if (List.IsCreated)
		{
			NativeTaggedDisposeExtensions.DisposeWithStat(ref List);
			List = default;
		}
	}
}
