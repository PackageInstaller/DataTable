using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using TaggedAlloc;
using Unity.Collections;
using Unity.Jobs;

namespace NativeTrees;

public struct NativeMinHeap<T, TComp> : INativeDisposable, IDisposable where T : unmanaged where TComp : struct, IComparer<T>
{
	private NativeList<T> values;

	private TComp comparer;

	public int Count => values.Length - 1;

	public T Min => values.get_Item(1);

	public NativeMinHeap(TComp comparer, Allocator allocator)
	{
		this.comparer = comparer;
		values = NativeTagFactory.CreateList<T>(allocator, "NativeMinHeap");
		values.Add(default(T));
	}

	public void Clear()
	{
		values.Clear();
		values.Add(default(T));
	}

	public bool TryPop(out T value)
	{
		if (Count > 0)
		{
			value = Pop();
			return true;
		}
		value = default;
		return false;
	}

	public T Pop()
	{
		int count = Count;
		if (count == 0)
		{
			throw new InvalidOperationException("Heap is empty.");
		}
		T min = Min;
		values.set_Item(1, values.get_Item(count));
		values.RemoveAt(count);
		if (values.Length > 1)
		{
			BubbleDown(1);
		}
		return min;
	}

	public void Push(T item)
	{
		values.Add(in item);
		BubbleUp(Count);
	}

	private void BubbleUp(int index)
	{
		int num = index / 2;
		while (index > 1 && CompareResult(num, index) > 0)
		{
			Exchange(index, num);
			index = num;
			num /= 2;
		}
	}

	private void BubbleDown(int index)
	{
		while (true)
		{
			int num = index * 2;
			int num2 = num + 1;
			int num3 = ((num >= values.Length || CompareResult(num, index) >= 0) ? index : num);
			if (num2 < values.Length && CompareResult(num2, num3) < 0)
			{
				num3 = num2;
			}
			if (num3 != index)
			{
				Exchange(index, num3);
				index = num3;
				continue;
			}
			break;
		}
	}

	[MethodImpl((MethodImplOptions)256)]
	private int CompareResult(int index1, int index2)
	{
		return comparer.Compare(values.get_Item(index1), values.get_Item(index2));
	}

	[MethodImpl((MethodImplOptions)256)]
	private void Exchange(int index, int max)
	{
		T value = values.get_Item(index);
		values.set_Item(index, values.get_Item(max));
		values.set_Item(max, value);
	}

	public void Dispose()
	{
		NativeTaggedDisposeExtensions.DisposeWithStat(ref values);
	}

	public JobHandle Dispose(JobHandle inputDeps)
	{
		return values.Dispose(inputDeps);
	}
}
