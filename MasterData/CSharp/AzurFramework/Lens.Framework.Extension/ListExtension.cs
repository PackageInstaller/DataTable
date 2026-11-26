using System;
using System.Collections.Generic;

namespace Lens.Framework.Extension;

public static class ListExtension
{
	public static int FindIndex<T, C>(this IList<T> list, C ctx, Func<T, C, bool> match)
	{
		int i = 0;
		for (int count = list.Count; i < count; i++)
		{
			if (match(list.get_Item(i), ctx))
			{
				return i;
			}
		}
		return -1;
	}

	public static int RemoveAllEx<T, C>(this List<T> list, C ctx, Func<T, C, bool> match)
	{
		int count = list.Count;
		int num = 0;
		for (int i = 0; i < count; i++)
		{
			if (!match(list.get_Item(i), ctx))
			{
				continue;
			}
			int num2 = i++;
			for (; i < count; i++)
			{
				if (!match(list.get_Item(i), ctx))
				{
					list.set_Item(num2++, list.get_Item(i));
				}
			}
			num = count - num2;
			list.RemoveRange(num2, num);
			break;
		}
		return num;
	}

	public static int RemoveAll<T, C>(this List<T> list, C ctx, Func<T, C, bool> match)
	{
		return list.RemoveAllEx(ctx, match);
	}

	public static void StableSort<T>(this IList<T> list, Comparison<T> comparison = null) where T : IComparable<T>
	{
		int count = list.Count;
		for (int i = 1; i < count; i++)
		{
			T val = list.get_Item(i);
			int num = i - 1;
			while (num >= 0 && ((comparison != null && comparison(list.get_Item(num), val) > 0) || list.get_Item(num).CompareTo(val) > 0))
			{
				list.set_Item(num + 1, list.get_Item(num));
				num--;
			}
			list.set_Item(num + 1, val);
		}
	}

	public static void StableSort<T>(this T[] list, Comparison<T> comparison = null) where T : IComparable<T>
	{
		int num = list.Length;
		for (int i = 1; i < num; i++)
		{
			T val = list[i];
			int num2 = i - 1;
			while (num2 >= 0 && ((comparison != null && comparison(list[num2], val) > 0) || list[num2].CompareTo(val) > 0))
			{
				list[num2 + 1] = list[num2];
				num2--;
			}
			list[num2 + 1] = val;
		}
	}

	public static void Resize<T>(this List<T> list, int newSize) where T : new()
	{
		if (list == null)
		{
			return;
		}
		int count = list.Count;
		if (newSize > count)
		{
			int num = newSize - count;
			for (int i = 0; i < num; i++)
			{
				list.Add(new T());
			}
		}
		else if (newSize < count)
		{
			list.RemoveRange(newSize, count - newSize);
		}
	}

	public static T SafeRemoveAt<T>(this List<T> list, int index)
	{
		for (int i = 0; i < list.Count; i++)
		{
			if (i == index)
			{
				T result = list.get_Item(i);
				list.RemoveAt(i);
				return result;
			}
		}
		return default;
	}

	public static int SafeRemove<T>(this List<T> list, T ele)
	{
		for (int i = 0; i < list.Count; i++)
		{
			if (ele.Equals(list.get_Item(i)))
			{
				list.RemoveAt(i);
				return i;
			}
		}
		return 0;
	}

	public static void ToListNoAlloc<T>(this T[] source, List<T> target)
	{
		target.Clear();
		if (source != null)
		{
			target.AddRange(source);
		}
	}

	public static int Size<T>(this List<T> list)
	{
		return list.Count;
	}

	public static bool Empty<T>(this List<T> list)
	{
		return list.Count == 0;
	}
}
