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

		public ComparisonComparer(Func<T, T, int> _1, bool _1 = false)
		{
			if (_1 == null)
			{
				throw new ArgumentNullException("comparison");
			}
			comparison = _1.Invoke;
			reverse = _1;
		}

		public int Compare(T _1, T _1)
		{
			if (!reverse)
			{
				return comparison(_1, _1);
			}
			return comparison(_1, _1);
		}
	}

	public static void Remove<T>(this List<T> _1, Predicate<T> _1)
	{
		for (int i = 0; i < _1.Count; i++)
		{
			if (_1(_1.get_Item(i)))
			{
				_1.RemoveAt(i);
				break;
			}
		}
	}

	public static int InsertInOrder<T>(this List<T> _1, T _1, bool _1 = true, bool _1 = false)
	{
		int num = _1.BinarySearch(_1, (T x, T y) => Comparer<T>.Default.Compare(x, y), _1);
		if (num < 0)
		{
			num = ~num;
			_1.Insert(num, _1);
		}
		else if (!_1)
		{
			_1.Insert(num, _1);
		}
		return num;
	}

	public static int InsertInOrder<T>(this List<T> _1, T _1, Func<T, T, int> _1, bool _1 = true)
	{
		int num = _1.BinarySearch(_1, _1);
		if (num < 0)
		{
			num = ~num;
			_1.Insert(num, _1);
		}
		else if (!_1)
		{
			_1.Insert(num, _1);
		}
		return num;
	}

	public static int BinarySearch<T>(this List<T> _1, T _1, Func<T, T, int> _1 = null, bool _1 = false)
	{
		if (_1 == null)
		{
			return _1.BinarySearch(_1, (T x, T y) => Comparer<T>.Default.Compare(x, y), _1);
		}
		return _1.BinarySearch(_1, new ComparisonComparer<T>(_1, _1));
	}

	public static void AddUnique<T>(this List<T> _1, T _1)
	{
		int num = _1.BinarySearch(_1);
		if (num < 0)
		{
			_1.Insert(~num, _1);
		}
	}

	public static void AddRangeUnique<T>(this List<T> _1, List<T> _1)
	{
		foreach (T item in _1)
		{
			_1.AddUnique(item);
		}
	}

	public static string ToVisualString(List<int> _1, char _1 = ',')
	{
		StringBuilder stringBuilder = new StringBuilder();
		foreach (int item in _1)
		{
			stringBuilder.Append(item);
			stringBuilder.Append(_1);
		}
		return stringBuilder.ToString();
	}

	public static bool Replace<T>(this List<T> _1, T _1, T _1)
	{
		int num = _1.IndexOf(_1);
		if (num < 0)
		{
			return false;
		}
		_1.set_Item(num, _1);
		return true;
	}

	public static void FitToSize<T>(this List<T> _1, int _1, T _1)
	{
		if (_1 != null)
		{
			while (_1.Count < _1)
			{
				_1.Add(_1);
			}
		}
	}

	public static List<T> ListExcept<T>(this List<T> _1, List<T> _1)
	{
		bool flag = false;
		foreach (T item in _1)
		{
			if (_1.Contains(item))
			{
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			return _1;
		}
		List<T> list = new List<T>();
		foreach (T item2 in _1)
		{
			if (!_1.Contains(item2))
			{
				list.Add(item2);
			}
		}
		return list;
	}
}
