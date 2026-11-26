using System;
using System.Collections.Generic;

namespace Lens.Gameplay.Modules.BigWorld;

public static class EventHandlerListPool<T>
{
	private const int DefaultCapacity = 4;

	private const int MaxBucketCount = 31;

	private static readonly Stack<List<T>>[] Buckets = new Stack<List<T>>[31];

	public static List<T> Get(int minCapacity)
	{
		int bucketIndex = GetBucketIndex(minCapacity);
		for (int i = bucketIndex; i < 31; i++)
		{
			Stack<List<T>> val = Buckets[i];
			if (val != null && ((Stack<List<List<T>>>)(object)val).Count > 0)
			{
				return (List<T>)(object)((Stack<List<List<T>>>)(object)val).Pop();
			}
		}
		return new List<T>(GetBucketCapacity(bucketIndex));
	}

	public static void Release(List<T> list)
	{
		if (list != null)
		{
			list.Clear();
			int bucketIndex = GetBucketIndex(list.Capacity);
			Stack<List<T>> val = Buckets[bucketIndex];
			if (val == null)
			{
				val = (Stack<List<T>>)(object)new Stack<List<List<T>>>();
				Buckets[bucketIndex] = val;
			}
			((Stack<List<List<T>>>)(object)val).Push((List<List<T>>)(object)list);
		}
	}

	private static int GetBucketIndex(int minCapacity)
	{
		int num = Math.Max(4, minCapacity);
		int num2 = 0;
		int num3 = 4;
		while (num3 < num && num2 < 30)
		{
			num3 <<= 1;
			num2++;
		}
		return num2;
	}

	private static int GetBucketCapacity(int bucketIndex)
	{
		int num = 4;
		for (int i = 0; i < bucketIndex; i++)
		{
			num <<= 1;
		}
		return num;
	}
}
