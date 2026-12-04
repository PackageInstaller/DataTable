using System;
using System.Collections.Generic;

public class BinaryHeap<T> where T : IComparable<T>
{
	private const int DEFAULT_CAPACITY = 6;

	private int mCount;

	public T[] mItems;

	public Comparer<T> mComparer;

	public readonly EBinaryHeapSortType SortType;

	public int Count => mCount;

	public int FindIndex(T t)
	{
		int num = 0;
		T[] array = mItems;
		foreach (T x in array)
		{
			if (mComparer.Compare(x, t) == 0)
			{
				return num;
			}
			num++;
		}
		return -1;
	}

	public BinaryHeap(Comparer<T> mComparer, EBinaryHeapSortType sortType)
		: this(6, mComparer, sortType)
	{
	}

	public void Resort(int index)
	{
		T value = mItems[index];
		mItems[index] = mItems[mCount - 1];
		mCount--;
		BubbleDown(index);
		Enqueue(value);
	}

	public T GetHeapTop()
	{
		if (mCount > 0)
		{
			return mItems[0];
		}
		throw new InvalidOperationException();
	}

	public BinaryHeap(EBinaryHeapSortType sortType)
		: this(6, (Comparer<T>)null, sortType)
	{
	}

	public BinaryHeap(int capacity, Comparer<T> comparer, EBinaryHeapSortType sortType)
	{
		if (capacity < 0)
		{
			throw new IndexOutOfRangeException();
		}
		mItems = new T[capacity];
		mComparer = comparer;
		SortType = sortType;
	}

	public bool Enqueue(T value)
	{
		if (mCount == mItems.Length)
		{
			ResizeItemStore(mItems.Length * 2);
		}
		mItems[mCount++] = value;
		return BubbleUp(mCount - 1) == 0;
	}

	public T Dequeue()
	{
		return Dequeue(shrink: true);
	}

	public void Remove(T value)
	{
		for (int i = 0; i < mCount; i++)
		{
			ref T reference = ref value;
			T val = default;
			if (val == null)
			{
				val = reference;
				reference = ref val;
			}
			object obj = mItems[i];
			if (reference.Equals(obj))
			{
				mCount--;
				mItems[i] = mItems[mCount];
				val = (mItems[mCount] = default);
				BubbleDown();
			}
		}
	}

	private T Dequeue(bool shrink)
	{
		if (mCount == 0)
		{
			throw new InvalidOperationException();
		}
		T result = mItems[0];
		if (mCount == 1)
		{
			mCount = 0;
			mItems[0] = default;
		}
		else
		{
			mCount--;
			mItems[0] = mItems[mCount];
			mItems[mCount] = default;
			BubbleDown();
		}
		if (shrink)
		{
			ShrinkStore();
		}
		return result;
	}

	private void ShrinkStore()
	{
		if (mItems.Length > 6 && mCount < mItems.Length >> 1)
		{
			int newSize = Math.Max(6, (mCount / 6 + 1) * 6);
			ResizeItemStore(newSize);
		}
	}

	private void ResizeItemStore(int newSize)
	{
		if (mCount <= newSize)
		{
			T[] destinationArray = new T[newSize];
			Array.Copy(mItems, 0, destinationArray, 0, mCount);
			mItems = destinationArray;
		}
	}

	public void Clear()
	{
		mCount = 0;
		mItems = new T[6];
	}

	public void BubbleDown(int index = 0)
	{
		int num = index;
		int num2 = num * 2 + 1;
		while (num2 < mCount)
		{
			int num3 = num2 + 1;
			int num4 = ((num3 < mCount && ShouldSwap(mItems[num3], mItems[num2])) ? num3 : num2);
			if (ShouldSwap(mItems[num4], mItems[num]))
			{
				T val = mItems[num];
				mItems[num] = mItems[num4];
				mItems[num4] = val;
				num = num4;
				num2 = num * 2 + 1;
				continue;
			}
			break;
		}
	}

	public int BubbleUp(int startIndex)
	{
		while (startIndex > 0)
		{
			int num = (startIndex - 1) / 2;
			if (!ShouldSwap(mItems[startIndex], mItems[num]))
			{
				break;
			}
			T val = mItems[startIndex];
			mItems[startIndex] = mItems[num];
			mItems[num] = val;
			startIndex = num;
		}
		return startIndex;
	}

	public bool ShouldSwap(T item1, T item2)
	{
		return SortType switch
		{
			EBinaryHeapSortType.Minimum => item1.CompareTo(item2) < 0, 
			EBinaryHeapSortType.Maximum => item1.CompareTo(item2) > 0, 
			_ => false, 
		};
	}
}
