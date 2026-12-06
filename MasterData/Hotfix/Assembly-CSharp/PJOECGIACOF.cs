using System.Collections.Generic;
using LogEngine;

public static class PJOECGIACOF
{
	public static Dictionary<uint, uint> EMMANJGGEMM(this string KLBMEOMAFIA, bool PKHGFPHMLDO = false)
	{
		string[] array = KLBMEOMAFIA.Split(';')[0].Split(',');
		Dictionary<uint, uint> dictionary = new Dictionary<uint, uint>(array.Length);
		for (int i = 0; i < array.Length; i++)
		{
			string[] array2 = array[i].Split(':');
			if (array2.Length >= 2)
			{
				if (dictionary.ContainsKey(uint.Parse(array2[0])))
				{
					dictionary.get_Item(uint.Parse(array2[0])) += uint.Parse(array2[1]);
				}
				else
				{
					dictionary.set_Item(uint.Parse(array2[0]), uint.Parse(array2[1]));
				}
			}
			else if (!PKHGFPHMLDO)
			{
				LoggerHelper.Error($"第{i}个不符合Key:Value格式，请检查！" + KLBMEOMAFIA);
			}
		}
		return dictionary;
	}

	public static Dictionary<uint, uint[]> CHOJEAHLGBF(this string KLBMEOMAFIA)
	{
		string[] array = KLBMEOMAFIA.Split(';');
		Dictionary<uint, uint[]> dictionary = new Dictionary<uint, uint[]>(array.Length);
		for (int i = 0; i < array.Length; i++)
		{
			string[] array2 = array[i].Split(':');
			if (array2.Length < 2)
			{
				LoggerHelper.Error($"第{i}个不符合Key:Value格式，请检查！");
				continue;
			}
			if (!uint.TryParse(array2[0], out var result))
			{
				LoggerHelper.Error($"第{i}个不符合Key不是类型{typeof(uint).Name}，请检查！");
				continue;
			}
			string[] array3 = array2[1].Split(',');
			uint[] array4 = new uint[array3.Length];
			for (int j = 0; j < array3.Length; j++)
			{
				if (uint.TryParse(array3[j], out var result2))
				{
					array4[j] = result2;
				}
				else
				{
					array4[j] = 0u;
				}
			}
			dictionary.Add(result, array4);
		}
		return dictionary;
	}

	public static List<T> EFBKMCNFOGB<T>(this string KLBMEOMAFIA)
	{
		string[] array = KLBMEOMAFIA.Split(',');
		if (typeof(T) == typeof(int))
		{
			List<int> list = new List<int>();
			for (int i = 0; i < array.Length; i++)
			{
				if (int.TryParse(array[i], out var result))
				{
					list.Add(result);
				}
				else
				{
					LoggerHelper.Error($"第{i}个元素({array[i]})不是{typeof(T).Name}类型");
				}
			}
			return list as List<T>;
		}
		if (typeof(T) == typeof(uint))
		{
			List<uint> list2 = new List<uint>();
			for (int j = 0; j < array.Length; j++)
			{
				if (uint.TryParse(array[j], out var result2))
				{
					list2.Add(result2);
				}
				else
				{
					LoggerHelper.Error($"第{j}个元素({array[j]})不是{typeof(T).Name}类型");
				}
			}
			return list2 as List<T>;
		}
		LoggerHelper.Error("暂不支持类型" + typeof(T).Name + "，请扩展方法！");
		return null;
	}

	public static Dictionary<TKey, TValue> CHOJEAHLGBF<TKey, TValue>(this string KLBMEOMAFIA)
	{
		string[] array = KLBMEOMAFIA.Split(';');
		if (typeof(TKey) == typeof(int))
		{
			Dictionary<int, TValue> dictionary = new Dictionary<int, TValue>(array.Length);
			for (int i = 0; i < array.Length; i++)
			{
				string[] array2 = array[i].Split(':');
				int result;
				if (array2.Length < 2)
				{
					LoggerHelper.Error($"第{i}个不符合Key:Value格式，请检查！");
				}
				else if (!int.TryParse(array2[0], out result))
				{
					LoggerHelper.Error($"第{i}个不符合Key不是类型{typeof(TKey).Name}，请检查！");
				}
			}
			return dictionary as Dictionary<TKey, TValue>;
		}
		if (typeof(TKey) == typeof(uint))
		{
			Dictionary<uint, TValue> dictionary2 = new Dictionary<uint, TValue>(array.Length);
			for (int j = 0; j < array.Length; j++)
			{
				string[] array3 = array[j].Split(':');
				uint result2;
				if (array3.Length < 2)
				{
					LoggerHelper.Error($"第{j}个不符合Key:Value格式，请检查！");
				}
				else if (!uint.TryParse(array3[0], out result2))
				{
					LoggerHelper.Error($"第{j}个不符合Key不是类型{typeof(TKey).Name}，请检查！");
				}
			}
			return dictionary2 as Dictionary<TKey, TValue>;
		}
		LoggerHelper.Error("暂不支持类型" + typeof(TKey).Name + "作为Key，请扩展方法！");
		return null;
	}

	public static T[] KKCFPCJKOFF<T>(this string KLBMEOMAFIA)
	{
		string[] array = KLBMEOMAFIA.Split(',');
		if (typeof(T) == typeof(int))
		{
			int[] array2 = new int[array.Length];
			for (int i = 0; i < array.Length; i++)
			{
				if (int.TryParse(array[i], out var result))
				{
					array2[i] = result;
					continue;
				}
				array2[i] = 0;
				LoggerHelper.Error($"第{i}个元素({array[i]})不是{typeof(T).Name}类型");
			}
			return array2 as T[];
		}
		if (typeof(T) == typeof(uint))
		{
			uint[] array3 = new uint[array.Length];
			for (int j = 0; j < array.Length; j++)
			{
				if (uint.TryParse(array[j], out var result2))
				{
					array3[j] = result2;
					continue;
				}
				array3[j] = 0u;
				LoggerHelper.Error($"第{j}个元素({array[j]})不是{typeof(T).Name}类型");
			}
			return array3 as T[];
		}
		LoggerHelper.Error("暂不支持类型" + typeof(T).Name + "，请扩展方法！");
		return null;
	}
}
