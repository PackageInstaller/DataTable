using System.Collections.Generic;
using Azur.Core.MMap;

namespace Azur.Core.Collection;

public static class ConfigArrayExtensions
{
	public static List<T> AsList<T>(this ConfigArray<T> self) where T : unmanaged
	{
		return ConfigConvertPool.Instance.ToList(self);
	}

	public static T[] AsArray<T>(this ConfigArray<T> self) where T : unmanaged
	{
		return ConfigConvertPool.Instance.ToArray(self);
	}

	public static List<T> ConvertToList<T>(this ConfigArray<T> self) where T : unmanaged
	{
		return new List<T>(self);
	}

	public static T[] ConvertToArray<T>(this ConfigArray<T> self) where T : unmanaged
	{
		T[] array = new T[self.Length];
		for (int i = 0; i < self.Length; i++)
		{
			array[i] = self[i];
		}
		return array;
	}

	public static bool Contains<T>(this ConfigArray<T> self, T item) where T : unmanaged
	{
		return self.IndexOf(item) != -1;
	}

	public static int IndexOf<T>(this ConfigArray<T> self, T item) where T : unmanaged
	{
		EqualityComparer<T> equalityComparer = GlobalEqualityComparer<T>.Default;
		int num = 0;
		foreach (T item2 in self)
		{
			if (equalityComparer.Equals(item2, item))
			{
				return num;
			}
			num++;
		}
		return -1;
	}
}
