using System;
using System.Collections.Generic;

namespace UtilityTools.Utility;

public static class RandomExtentions
{
	public static int GetRandomNumberByWeight(this RandomFix64 p1, Dictionary<int, int> p2, int p3)
	{
		if (p2.Count == 0 || p3 <= 0)
		{
			return int.MinValue;
		}
		int num = 0;
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		foreach (KeyValuePair<int, int> item in p2)
		{
			if (item.Value > 0)
			{
				num += item.Value;
				dictionary.Add(item.Key, item.Value);
			}
		}
		if (dictionary.Count == 0 || num > p3)
		{
			return int.MinValue;
		}
		int num2 = p1.Next(p3);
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

	public static int GetRandomBumberByAccumulateWeight(this RandomFix64 p1, Dictionary<int, int> p2)
	{
		if (p2.Count == 0)
		{
			return int.MinValue;
		}
		int num = 0;
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		foreach (KeyValuePair<int, int> item in p2)
		{
			if (item.Value > 0)
			{
				num += item.Value;
				dictionary.Add(item.Key, item.Value);
			}
		}
		int num2 = p1.Next(num);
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

	public static bool CanGetSpecificRandomNumber(this RandomFix64 p1, int p2, int p3)
	{
		if (p1.Next(p3) >= p2)
		{
			return false;
		}
		return true;
	}

	public static List<int> GetRandomNums(this RandomFix64 p1, int p2, int p3, int p4)
	{
		int num = p3 - p2;
		if (num <= 0)
		{
			return new List<int>();
		}
		List<int> list = new List<int>(num);
		for (int i = p2; i < p3; i++)
		{
			list.Add(i);
		}
		return p1.GetRandomNums(list, p4);
	}

	public static List<int> GetRandomNumsLessMemory(this RandomFix64 p1, int p2, int p3, int p4)
	{
		int num = p3 - p2;
		if (num < 0)
		{
			return new List<int>();
		}
		List<int> list = new List<int>();
		while (list.Count < p4)
		{
			int item = p1.Next(0, num) + p2;
			if (!list.Contains(item))
			{
				list.Add(item);
			}
		}
		return list;
	}

	public static List<int> GetRandomNums(this RandomFix64 p1, List<int> p2, int p3)
	{
		if (p2 == null)
		{
			return new List<int>();
		}
		List<int> list = new List<int>(p2);
		if (p2.Count < p3)
		{
			return list;
		}
		List<int> list2 = new List<int>();
		int num = list.Count - 1;
		for (int i = 0; i < p3; i++)
		{
			int index = p1.Next(num + 1);
			int value = list.get_Item(index);
			list.set_Item(index, list.get_Item(num));
			list.set_Item(num, value);
			list2.Add(list.get_Item(num));
			num--;
		}
		return list2;
	}

	public static int GetRandomNumber(this RandomFix64 p1, List<int> p2)
	{
		if (p2.Count == 0)
		{
			return int.MinValue;
		}
		int index = p1.Next(p2.Count);
		return p2.get_Item(index);
	}

	public static void ShuffleWithWeight<T>(this RandomFix64 p1, List<T> p2, List<int> p3)
	{
		if (p2.Count != p3.Count)
		{
			throw new ArgumentException("items.Count != weights.Count");
		}
		int num = 0;
		foreach (int item in p3)
		{
			if (item < 0)
			{
				throw new ArgumentException("negative weight detected!");
			}
			num += item;
		}
		for (int i = 0; i < p2.Count; i++)
		{
			if (num == 0)
			{
				break;
			}
			int num2 = p1.Next(0, num + 1);
			for (int j = i; j < p3.Count; j++)
			{
				num2 -= p3.get_Item(j);
				if (num2 < 0)
				{
					num -= p3.get_Item(j);
					int value = p3.get_Item(j);
					p3.set_Item(j, p3.get_Item(i));
					p3.set_Item(i, value);
					T value2 = p2.get_Item(j);
					p2.set_Item(j, p2.get_Item(i));
					p2.set_Item(i, value2);
					break;
				}
			}
		}
	}
}
