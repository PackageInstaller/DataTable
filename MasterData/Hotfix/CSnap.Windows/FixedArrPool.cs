using System;
using System.Collections.Generic;

public static class FixedArrPool<T>
{
	private static readonly object @lock = new object();

	private static readonly Dictionary<int, Stack<T[]>> free = new Dictionary<int, Stack<T[]>>();

	private static readonly HashSet<T[]> busy = new HashSet<T[]>();

	public static T[] New(int length)
	{
		lock (@lock)
		{
			if (!free.ContainsKey(length))
			{
				free.Add(length, (Stack<T[]>)(object)new Stack<T[][]>());
			}
			if (((Stack<T[][]>)(object)free.get_Item(length)).Count == 0)
			{
				((Stack<T[][]>)(object)free.get_Item(length)).Push((T[][])(object)new T[length]);
			}
			T[] array = (T[])(object)((Stack<T[][]>)(object)free.get_Item(length)).Pop();
			busy.Add(array);
			return array;
		}
	}

	public static void Free(T[] array)
	{
		lock (@lock)
		{
			if (!busy.Contains(array))
			{
				throw new ArgumentException("The array to free is not in use by the pool.", "array");
			}
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = default;
			}
			busy.Remove(array);
			((Stack<T[][]>)(object)free.get_Item(array.Length)).Push((T[][])(object)array);
		}
	}
}
