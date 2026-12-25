using System;
using System.Collections.Generic;

namespace BlackJack.UtilityTools;

public static class RandomExtentions
{
	public class UtilityFunction
	{
		public static void Swap<T>(ref T p1, ref T p2) where T : struct
		{
			T val = p1;
			p1 = p2;
			p2 = val;
		}
	}

	public static int GetRandomNumberByWeight(this Random p1, Dictionary<int, int> p2, int p3)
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

	public static int GetRandomBumberByAccumulateWeight(this Random p1, Dictionary<int, int> p2)
	{
		return GetRandomBumberByAccumulateWeight(p2, p1.Next);
	}

	public static int GetRandomBumberByAccumulateWeight(Dictionary<int, int> p1, Func<int, int> p2)
	{
		if (p1.Count == 0)
		{
			return int.MinValue;
		}
		int num = 0;
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		foreach (KeyValuePair<int, int> item in p1)
		{
			if (item.Value > 0)
			{
				num += item.Value;
				dictionary.Add(item.Key, item.Value);
			}
		}
		int num2 = p2(num);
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

	public static List<int> GetRandomNumbersByAccumulateWeight(this Random p1, Dictionary<int, int> p2, int p3)
	{
		return GetRandomNumbersByAccumulateWeight(p2, p3, p1.Next);
	}

	public static List<int> GetRandomNumbersByAccumulateWeight(Dictionary<int, int> p1, int p2, Func<int, int> p3)
	{
		if (p1.Count == 0 || p2 > p1.Count)
		{
			return new List<int>(p1.Keys);
		}
		if (p1.Count == p2)
		{
			return new List<int>(p1.Keys);
		}
		Dictionary<int, int> dictionary = new Dictionary<int, int>(p1);
		List<int> list = new List<int>();
		for (int i = 0; i < p2; i++)
		{
			int randomBumberByAccumulateWeight = GetRandomBumberByAccumulateWeight(dictionary, p3);
			dictionary.Remove(randomBumberByAccumulateWeight);
			list.Add(randomBumberByAccumulateWeight);
		}
		return list;
	}

	public static bool CanGetSpecificRandomNumber(this Random p1, int p2, int p3)
	{
		if (p1.Next(p3) >= p2)
		{
			return false;
		}
		return true;
	}

	public static List<int> GetRandomNums(this Random p1, int p2, int p3, int p4)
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

	public static List<int> GetRandomNumsLessMemory(this Random p1, int p2, int p3, int p4)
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

	public static List<T> GetRandomNums<T>(this Random p1, List<T> p2, int p3)
	{
		if (p2 == null || p2.Count < p3)
		{
			return new List<T>();
		}
		List<T> list = new List<T>(p2);
		List<T> list2 = new List<T>();
		int num = list.Count - 1;
		for (int i = 0; i < p3; i++)
		{
			int index = p1.Next(num + 1);
			T value = list.get_Item(index);
			list.set_Item(index, list.get_Item(num));
			list.set_Item(num, value);
			list2.Add(list.get_Item(num));
			num--;
		}
		return list2;
	}

	public static int GetRandomNumber(this Random p1, List<int> p2)
	{
		if (p2.Count == 0)
		{
			return int.MinValue;
		}
		int index = p1.Next(p2.Count);
		return p2.get_Item(index);
	}

	public static void ShuffleWithWeight<T>(this Random p1, List<T> p2, List<int> p3)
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
			int num2 = p1.Next(0, num);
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

	public static ulong NextUInt64(this Random p1, ulong p2 = 0uL, ulong p3 = ulong.MaxValue)
	{
		if (p3 <= p2)
		{
			throw new ArgumentOutOfRangeException("exclusive_max", "exclusive_max must be strictly greater than inclusive_min!");
		}
		ulong num = p3 - p2;
		ulong num2 = 0uL;
		do
		{
			byte[] array = new byte[8];
			p1.NextBytes(array);
			num2 = BitConverter.ToUInt64(array, 0);
		}
		while (num2 > (ulong)(-1L - (long)((ulong.MaxValue % num + 1) % num)));
		return num2 % num + p2;
	}

	public static void FisherYatesShuffle<T>(this IList<T> p1, Random p2)
	{
		int num = p1.Count;
		while (num > 1)
		{
			num--;
			int index = p2.Next(num + 1);
			T value = p1.get_Item(index);
			p1.set_Item(index, p1.get_Item(num));
			p1.set_Item(num, value);
		}
	}

	public static void FisherYatesShuffle<T>(this IList<T> p1, Func<int, int> p2)
	{
		int num = p1.Count;
		while (num > 1)
		{
			num--;
			int index = p2(num + 1);
			T value = p1.get_Item(index);
			p1.set_Item(index, p1.get_Item(num));
			p1.set_Item(num, value);
		}
	}
}
