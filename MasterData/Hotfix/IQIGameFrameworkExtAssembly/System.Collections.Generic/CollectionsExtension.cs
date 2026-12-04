using UnityEngine;

namespace System.Collections.Generic;

public static class CollectionsExtension
{
	public static T ListLast<T>(this IReadOnlyList<T> list)
	{
		return list.get_Item(list.Count - 1);
	}

	public static void AddRange<K, V>(this Dictionary<K, V> origin, Dictionary<K, V> other)
	{
		foreach (KeyValuePair<K, V> item in other)
		{
			origin.Add(item.Key, item.Value);
		}
	}

	public static void AddRange<T>(this ICollection<T> origin, T[] other)
	{
		for (int i = 0; i < other.Length; i++)
		{
			origin.Add(other[i]);
		}
	}

	public static void AddRange<T>(this ICollection<T> origin, IReadOnlyList<T> other)
	{
		for (int i = 0; i < other.Count; i++)
		{
			origin.Add(other.get_Item(i));
		}
	}

	public static void AddRange<T>(this ICollection<T> origin, HashSet<T> other)
	{
		foreach (T item in other)
		{
			origin.Add(item);
		}
	}

	public static void AddRangeKey<T, V>(this ICollection<T> origin, Dictionary<T, V> other)
	{
		foreach (KeyValuePair<T, V> item in other)
		{
			origin.Add(item.Key);
		}
	}

	public static void AddRangValue<T, K>(this ICollection<T> origin, Dictionary<K, T> other)
	{
		foreach (KeyValuePair<K, T> item in other)
		{
			origin.Add(item.Value);
		}
	}

	public static void Swap<T>(ref T value1, ref T value2)
	{
		T val = value1;
		value1 = value2;
		value2 = val;
	}

	public static Vector3 ToVector3(this IReadOnlyList<int> origin, float scale)
	{
		if (origin.Count != 3)
		{
			return Vector3.zero;
		}
		return new Vector3(origin.get_Item(0), origin.get_Item(1), origin.get_Item(2)) / scale;
	}

	public static Vector2 ToVector2(this IReadOnlyList<int> origin, float scale)
	{
		if (origin.Count != 2)
		{
			return Vector2.zero;
		}
		return new Vector2(origin.get_Item(0), origin.get_Item(1)) / scale;
	}

	public static Vector3 ToVector3(this IReadOnlyList<float> origin)
	{
		if (origin.Count != 3)
		{
			return Vector3.zero;
		}
		return new Vector3(origin.get_Item(0), origin.get_Item(1), origin.get_Item(2));
	}

	public static Vector2 ToVector2(this IReadOnlyList<float> origin)
	{
		if (origin.Count != 2)
		{
			return Vector2.zero;
		}
		return new Vector2(origin.get_Item(0), origin.get_Item(1));
	}
}
