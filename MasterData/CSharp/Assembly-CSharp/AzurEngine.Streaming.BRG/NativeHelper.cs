using System.Collections.Generic;
using Unity.Collections;

namespace AzurEngine.Streaming.BRG;

public static class NativeHelper
{
	public static NativeArray<int> GetElementsInBNotInA(NativeArray<int> a, NativeArray<int> b)
	{
		HashSet<int> hashSet = new HashSet<int>();
		foreach (int item in a)
		{
			hashSet.Add(item);
		}
		List<int> list = new List<int>();
		foreach (int item2 in b)
		{
			if (!hashSet.Contains(item2))
			{
				list.Add(item2);
			}
		}
		return new NativeArray<int>(list.ToArray(), Allocator.Temp);
	}

	public static NativeArray<int> GetElementsInANotInB(NativeArray<int> a, NativeArray<int> b)
	{
		HashSet<int> hashSet = new HashSet<int>();
		foreach (int item in b)
		{
			hashSet.Add(item);
		}
		List<int> list = new List<int>();
		foreach (int item2 in a)
		{
			if (!hashSet.Contains(item2))
			{
				list.Add(item2);
			}
		}
		return new NativeArray<int>(list.ToArray(), Allocator.Temp);
	}

	public static NativeArray<int> GetIntersection(NativeArray<int> a, NativeArray<int> b)
	{
		HashSet<int> hashSet = new HashSet<int>();
		foreach (int item in a)
		{
			hashSet.Add(item);
		}
		List<int> list = new List<int>();
		foreach (int item2 in b)
		{
			if (hashSet.Contains(item2))
			{
				list.Add(item2);
			}
		}
		return new NativeArray<int>(list.ToArray(), Allocator.Temp);
	}
}
