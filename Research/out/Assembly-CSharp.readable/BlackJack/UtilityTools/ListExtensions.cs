using System;
using System.Collections.Generic;
using System.Text;

namespace BlackJack.UtilityTools;

public static class ListExtensions
{
	public class ComparisonComparer<T> : IComparer<T>
	{
		private readonly Comparison<T> comparison;

		private readonly bool reverse;

		public ComparisonComparer(Func<T, T, int> p1, bool p2 = false)
		{
			if (p1 == null)
			{
				throw new ArgumentNullException("comparison");
			}
			comparison = p1.Invoke;
			reverse = p2;
		}

		public int Compare(T p1, T p2)
		{
			if (!reverse)
			{
				return comparison(p1, p2);
			}
			return comparison(p2, p1);
		}
	}

	public static void Remove<T>(this List<T> p1, Predicate<T> p2)
	{
		for (int i = 0; i < p1.Count; i++)
		{
			if (p2(p1.get_Item(i)))
			{
				p1.RemoveAt(i);
				break;
			}
		}
	}

	public static int InsertInOrder<T>(this List<T> p1, T p2, bool p3 = true, bool p4 = false)
	{
		int num = p1.BinarySearch(p2, (T x, T y) => Comparer<T>.Default.Compare(x, y), p4);
		if (num < 0)
		{
			num = ~num;
			p1.Insert(num, p2);
		}
		else if (!p3)
		{
			p1.Insert(num, p2);
		}
		return num;
	}

	public static int InsertInOrder<T>(this List<T> p1, T p2, Func<T, T, int> p3, bool p4 = true)
	{
		int num = p1.BinarySearch(p2, p3);
		if (num < 0)
		{
			num = ~num;
			p1.Insert(num, p2);
		}
		else if (!p4)
		{
			p1.Insert(num, p2);
		}
		return num;
	}

	public static int BinarySearch<T>(this List<T> p1, T p2, Func<T, T, int> p3 = null, bool p4 = false)
	{
		if (p3 == null)
		{
			return p1.BinarySearch(p2, (T x, T y) => Comparer<T>.Default.Compare(x, y), p4);
		}
		return p1.BinarySearch(p2, new ComparisonComparer<T>(p3, p4));
	}

	public static void AddUnique<T>(this List<T> p1, T p2)
	{
		int num = p1.BinarySearch(p2);
		if (num < 0)
		{
			p1.Insert(~num, p2);
		}
	}

	public static void AddRangeUnique<T>(this List<T> p1, List<T> p2)
	{
		foreach (T item in p2)
		{
			p1.AddUnique(item);
		}
	}

	public static string ToVisualString(List<int> p1, char p2 = ',')
	{
		StringBuilder stringBuilder = new StringBuilder();
		foreach (int item in p1)
		{
			stringBuilder.Append(item);
			stringBuilder.Append(p2);
		}
		return stringBuilder.ToString();
	}

	public static bool Replace<T>(this List<T> p1, T p2, T p3)
	{
		int num = p1.IndexOf(p2);
		if (num < 0)
		{
			return false;
		}
		p1.set_Item(num, p3);
		return true;
	}

	public static void FitToSize<T>(this List<T> p1, int p2, T p3)
	{
		if (p1 != null)
		{
			while (p1.Count < p2)
			{
				p1.Add(p3);
			}
		}
	}

	public static List<T> ListExcept<T>(this List<T> p1, List<T> p2)
	{
		bool flag = false;
		foreach (T item in p1)
		{
			if (p2.Contains(item))
			{
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			return p1;
		}
		List<T> list = new List<T>();
		foreach (T item2 in p1)
		{
			if (!p2.Contains(item2))
			{
				list.Add(item2);
			}
		}
		return list;
	}
}
