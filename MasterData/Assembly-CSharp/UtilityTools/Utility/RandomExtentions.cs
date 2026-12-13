using System;
using System.Collections.Generic;

namespace UtilityTools.Utility;

public static class RandomExtentions
{
	public static int GetRandomNumberByWeight(this RandomFix64 _1, Dictionary<int, int> _1, int _1)
	{
		if (_1.Count == 0 || _1 <= 0)
		{
			return int.MinValue;
		}
		int num = 0;
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		foreach (KeyValuePair<int, int> item in _1)
		{
			if (item.Value > 0)
			{
				num += item.Value;
				dictionary.Add(item.Key, item.Value);
			}
		}
		if (dictionary.Count == 0 || num > _1)
		{
			return int.MinValue;
		}
		int num2 = _1.Next(_1);
		foreach (KeyValuePair<int, int> item2 in dictionary)
		{
			int num3 = num2 - item2.Value;
			if (num3 < 0)
			{
				return item2.Key;
			}
			num2 = num3;
		}
		return int.MinValue;
	}

	public static int GetRandomBumberByAccumulateWeight(this RandomFix64 _1, Dictionary<int, int> _1)
	{
		if (_1.Count == 0)
		{
			return int.MinValue;
		}
		int num = 0;
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		foreach (KeyValuePair<int, int> item in _1)
		{
			if (item.Value > 0)
			{
				num += item.Value;
				dictionary.Add(item.Key, item.Value);
			}
		}
		int num2 = _1.Next(num);
		foreach (KeyValuePair<int, int> item2 in dictionary)
		{
			int num3 = num2 - item2.Value;
			if (num3 < 0)
			{
				return item2.Key;
			}
			num2 = num3;
		}
		return int.MinValue;
	}

	public static bool CanGetSpecificRandomNumber(this RandomFix64 _1, int _1, int _1)
	{
		if (_1.Next(_1) >= _1)
		{
			return false;
		}
		return true;
	}

	public static List<int> GetRandomNums(this RandomFix64 _1, int _1, int _1, int _1)
	{
		int num = _1 - _1;
		if (num <= 0)
		{
			return new List<int>();
		}
		List<int> list = new List<int>(num);
		for (int i = _1; i < _1; i++)
		{
			list.Add(i);
		}
		return _1.GetRandomNums(list, _1);
	}

	public static List<int> GetRandomNumsLessMemory(this RandomFix64 _1, int _1, int _1, int _1)
	{
		int num = _1 - _1;
		if (num < 0)
		{
			return new List<int>();
		}
		List<int> list = new List<int>();
		while (list.Count < _1)
		{
			int item = _1.Next(0, num) + _1;
			if (!list.Contains(item))
			{
				list.Add(item);
			}
		}
		return list;
	}

	public static List<int> GetRandomNums(this RandomFix64 _1, List<int> _1, int _1)
	{
		if (_1 == null)
		{
			return new List<int>();
		}
		List<int> list = new List<int>(_1);
		if (_1.Count < _1)
		{
			return list;
		}
		List<int> list2 = new List<int>();
		int num = list.Count - 1;
		for (int i = 0; i < _1; i++)
		{
			int index = _1.Next(num + 1);
			int value = list.get_Item(index);
			list.set_Item(index, list.get_Item(num));
			list.set_Item(num, value);
			list2.Add(list.get_Item(num));
			num--;
		}
		return list2;
	}

	public static int GetRandomNumber(this RandomFix64 _1, List<int> _1)
	{
		if (_1.Count == 0)
		{
			return int.MinValue;
		}
		int index = _1.Next(_1.Count);
		return _1.get_Item(index);
	}

	public static void ShuffleWithWeight<T>(this RandomFix64 _1, List<T> _1, List<int> _1)
	{
		if (_1.Count != _1.Count)
		{
			throw new ArgumentException("items.Count != weights.Count");
		}
		int num = 0;
		foreach (int item in _1)
		{
			if (item < 0)
			{
				throw new ArgumentException("negative weight detected!");
			}
			num += item;
		}
		for (int i = 0; i < _1.Count; i++)
		{
			if (num == 0)
			{
				break;
			}
			int num2 = _1.Next(0, num + 1);
			for (int j = i; j < _1.Count; j++)
			{
				num2 -= _1.get_Item(j);
				if (num2 < 0)
				{
					num -= _1.get_Item(j);
					int value = _1.get_Item(j);
					_1.set_Item(j, _1.get_Item(i));
					_1.set_Item(i, value);
					T value2 = _1.get_Item(j);
					_1.set_Item(j, _1.get_Item(i));
					_1.set_Item(i, value2);
					break;
				}
			}
		}
	}
}
