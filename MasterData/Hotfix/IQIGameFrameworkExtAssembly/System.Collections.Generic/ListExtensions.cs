using System.Text;

namespace System.Collections.Generic;

public static class ListExtensions
{
	public static string ToString<T>(this List<T> list)
	{
		if (list == null)
		{
			return "null";
		}
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("[");
		for (int i = 0; i < list.Count; i++)
		{
			if (i > 0)
			{
				stringBuilder.Append(", ");
			}
			stringBuilder.Append(list.get_Item(i).ToString());
		}
		stringBuilder.Append("]");
		return stringBuilder.ToString();
	}

	public static List<T> Clone<T>(this List<T> list)
	{
		return new List<T>(list);
	}

	public static int IndexOf<T>(this IReadOnlyList<T> list, T value)
	{
		if (value == null)
		{
			int i = 0;
			for (int count = list.Count; i < count; i++)
			{
				if (list.get_Item(i) == null)
				{
					return i;
				}
			}
			return -1;
		}
		EqualityComparer<T> equalityComparer = EqualityComparer<T>.Default;
		int j = 0;
		for (int count2 = list.Count; j < count2; j++)
		{
			if (equalityComparer.Equals(value, list.get_Item(j)))
			{
				return j;
			}
		}
		return -1;
	}

	public static int LastIndexOf<T>(this IReadOnlyList<T> list, T value)
	{
		if (value == null)
		{
			for (int num = list.Count - 1; num >= 0; num--)
			{
				if (list.get_Item(num) == null)
				{
					return num;
				}
			}
			return -1;
		}
		EqualityComparer<T> equalityComparer = EqualityComparer<T>.Default;
		for (int num2 = list.Count - 1; num2 >= 0; num2--)
		{
			if (equalityComparer.Equals(value, list.get_Item(num2)))
			{
				return num2;
			}
		}
		return -1;
	}
}
