using System;
using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Log;
using Lens.Framework.UI.Utility;
using Lens.Gameplay.Modules.BigWorld.Config;
using UnityEngine;

namespace Azur.Gameplay.Core.Table;

public static class TableHelperExtend
{
	private static char[] DEF_SPLIT = new char[2] { '|', '#' };

	private static ParamReader m_BaseParamReader = new ParamReader();

	private static ParamReader m_BaseParamReader2 = new ParamReader();

	public static bool ToEnum<T>(this VString value, out T result) where T : struct
	{
		return value.value.ToEnum<T>(out result);
	}

	public static bool ToEnum<T>(this string value, out T result) where T : struct
	{
		result = default;
		try
		{
			result = (T)Enum.Parse(typeof(T), value);
			return true;
		}
		catch (Exception ex)
		{
			MJLog.LogError(ex.ToString());
			return false;
		}
	}

	public static int ToInt(this VString value)
	{
		return value.value.ToInt();
	}

	public static int ToInt(this string value)
	{
		int result = 0;
		int.TryParse(value, out result);
		return result;
	}

	public static uint ToUInt(this VString value)
	{
		return value.value.ToUInt();
	}

	public static uint ToUInt(this string value)
	{
		uint result = 0u;
		uint.TryParse(value, out result);
		return result;
	}

	public static bool ToBool(this VString value)
	{
		return value.value.ToBool();
	}

	public static bool ToBool(this string value)
	{
		bool result = false;
		if (value.ToInt() > 0)
		{
			return true;
		}
		bool.TryParse(value, out result);
		return result;
	}

	public static long ToInt64(this VString value)
	{
		return value.value.ToInt64();
	}

	public static long ToInt64(this string value)
	{
		long result = 0L;
		long.TryParse(value, out result);
		return result;
	}

	public static float ToFloat(this VString value)
	{
		return value.value.ToFloat();
	}

	public static float ToFloat(this string value)
	{
		float result = 0f;
		float.TryParse(value, out result);
		return result;
	}

	public static void ToListList(this VString value, ref List<List<int>> retList)
	{
		value.value.ToListList(ref retList);
	}

	public static void ToListList(this string value, ref List<List<int>> retList)
	{
		if (retList == null)
		{
			retList = new List<List<int>>();
		}
		else
		{
			retList.Clear();
		}
		if (string.IsNullOrEmpty(value))
		{
			return;
		}
		m_BaseParamReader.SetStr(value, '|');
		int num = m_BaseParamReader.Count();
		if (num > retList.Capacity)
		{
			retList.Capacity = num;
		}
		for (int i = 0; i < num; i++)
		{
			m_BaseParamReader2.SetStr(m_BaseParamReader.ReadSubString(), '#');
			int num2 = m_BaseParamReader2.Count();
			List<int> list = new List<int>(num2);
			for (int j = 0; j < num2; j++)
			{
				list.Add(m_BaseParamReader2.ReadInt());
			}
			retList.Add(list);
		}
	}

	public static void ToListList(this VString value, ref List<List<int>> retList, char splitChar, char splitChar2)
	{
		value.value.ToListList(ref retList, splitChar, splitChar2);
	}

	public static void ToListList(this string value, ref List<List<int>> retList, char splitChar, char splitChar2)
	{
		if (retList == null)
		{
			retList = new List<List<int>>(2);
		}
		else
		{
			retList.Clear();
		}
		if (string.IsNullOrEmpty(value))
		{
			return;
		}
		m_BaseParamReader.SetStr(value, splitChar);
		int num = m_BaseParamReader.Count();
		for (int i = 0; i < num; i++)
		{
			m_BaseParamReader2.SetStr(m_BaseParamReader.ReadSubString(), splitChar2);
			int num2 = m_BaseParamReader2.Count();
			List<int> list = new List<int>(num2);
			for (int j = 0; j < num2; j++)
			{
				list.Add(m_BaseParamReader2.ReadInt());
			}
			retList.Add(list);
		}
	}

	public static void ToListList(this VString value, ref List<List<float>> retList, char splitChar, char splitChar2)
	{
		value.value.ToListList(ref retList, splitChar, splitChar2);
	}

	public static void ToListList(this string value, ref List<List<float>> retList, char splitChar, char splitChar2)
	{
		if (retList == null)
		{
			retList = new List<List<float>>(2);
		}
		else
		{
			retList.Clear();
		}
		if (string.IsNullOrEmpty(value))
		{
			return;
		}
		m_BaseParamReader.SetStr(value, splitChar);
		int num = m_BaseParamReader.Count();
		for (int i = 0; i < num; i++)
		{
			m_BaseParamReader2.SetStr(m_BaseParamReader.ReadSubString(), splitChar2);
			int num2 = m_BaseParamReader2.Count();
			List<float> list = new List<float>(num2);
			for (int j = 0; j < num2; j++)
			{
				list.Add(m_BaseParamReader2.ReadFloat());
			}
			retList.Add(list);
		}
	}

	public static void ToListList(this VString value, ref List<List<float>> retList)
	{
		value.value.ToListList(ref retList);
	}

	public static void ToListList(this string value, ref List<List<float>> retList)
	{
		if (retList == null)
		{
			retList = new List<List<float>>(2);
		}
		else
		{
			retList.Clear();
		}
		if (string.IsNullOrEmpty(value))
		{
			return;
		}
		m_BaseParamReader.SetStr(value, '|');
		int num = m_BaseParamReader.Count();
		for (int i = 0; i < num; i++)
		{
			m_BaseParamReader2.SetStr(m_BaseParamReader.ReadSubString(), '#');
			int num2 = m_BaseParamReader2.Count();
			List<float> list = new List<float>(num2);
			for (int j = 0; j < num2; j++)
			{
				list.Add(m_BaseParamReader2.ReadFloat());
			}
			retList.Add(list);
		}
	}

	public static void ToListList(this VString value, ref List<List<string>> retList)
	{
		value.value.ToListList(ref retList);
	}

	public static void ToListList(this string value, ref List<List<string>> retList)
	{
		if (retList == null)
		{
			retList = new List<List<string>>(2);
		}
		else
		{
			retList.Clear();
		}
		if (string.IsNullOrEmpty(value))
		{
			return;
		}
		m_BaseParamReader.SetStr(value, '|');
		int num = m_BaseParamReader.Count();
		for (int i = 0; i < num; i++)
		{
			m_BaseParamReader2.SetStr(m_BaseParamReader.ReadSubString(), '#');
			int num2 = m_BaseParamReader2.Count();
			List<string> list = new List<string>(num2);
			for (int j = 0; j < num2; j++)
			{
				list.Add(m_BaseParamReader2.ReadString());
			}
			retList.Add(list);
		}
	}

	public static void ToListList(this VString value, ref List<List<long>> retList)
	{
		value.value.ToListList(ref retList);
	}

	public static void ToListList(this string value, ref List<List<long>> retList)
	{
		if (retList == null)
		{
			retList = new List<List<long>>(2);
		}
		else
		{
			retList.Clear();
		}
		if (string.IsNullOrEmpty(value))
		{
			return;
		}
		m_BaseParamReader.SetStr(value, '|');
		int num = m_BaseParamReader.Count();
		for (int i = 0; i < num; i++)
		{
			m_BaseParamReader2.SetStr(m_BaseParamReader.ReadSubString(), '#');
			int num2 = m_BaseParamReader2.Count();
			List<long> list = new List<long>(num2);
			for (int j = 0; j < num2; j++)
			{
				list.Add(m_BaseParamReader2.ReadInt64());
			}
			retList.Add(list);
		}
	}

	public static void ToListList(this VString value, ref List<List<Vector3>> retList)
	{
		value.value.ToListList(ref retList);
	}

	public static void ToListList(this string value, ref List<List<Vector3>> retList)
	{
		if (retList == null)
		{
			retList = new List<List<Vector3>>(2);
		}
		else
		{
			retList.Clear();
		}
		if (string.IsNullOrEmpty(value))
		{
			return;
		}
		m_BaseParamReader.SetStr(value, '|');
		int num = m_BaseParamReader.Count();
		for (int i = 0; i < num; i++)
		{
			m_BaseParamReader2.SetStr(m_BaseParamReader.ReadSubString(), '#');
			int num2 = m_BaseParamReader2.Count();
			List<Vector3> list = new List<Vector3>(num2);
			for (int j = 0; j < num2; j += 3)
			{
				list.Add(new Vector3(m_BaseParamReader2.ReadFloat(), m_BaseParamReader2.ReadFloat(), m_BaseParamReader2.ReadFloat()));
			}
			retList.Add(list);
		}
	}

	public static void ToDict(this VString value, ref Dictionary<string, string> dict)
	{
		value.value.ToDict(ref dict);
	}

	public static void ToDict(this string value, ref Dictionary<string, string> dict)
	{
		if (dict == null)
		{
			dict = new Dictionary<string, string>();
		}
		else
		{
			dict.Clear();
		}
		if (string.IsNullOrEmpty(value))
		{
			return;
		}
		m_BaseParamReader.SetStr(value, '|');
		int num = m_BaseParamReader.Count();
		for (int i = 0; i < num; i++)
		{
			m_BaseParamReader2.SetStr(m_BaseParamReader.ReadSubString(), '#');
			int num2 = m_BaseParamReader2.Count();
			for (int j = 0; j < num2 / 2; j++)
			{
				string key = m_BaseParamReader2.ReadString();
				string value2 = m_BaseParamReader2.ReadString();
				dict.set_Item(key, value2);
			}
		}
	}

	public static void ToDict(this VString value, ref Dictionary<int, int> dict)
	{
		value.value.ToDict(ref dict);
	}

	public static void ToDict(this string value, ref Dictionary<int, int> dict)
	{
		if (dict == null)
		{
			dict = new Dictionary<int, int>();
		}
		else
		{
			dict.Clear();
		}
		if (string.IsNullOrEmpty(value))
		{
			return;
		}
		m_BaseParamReader.SetStr(value, '|');
		int num = m_BaseParamReader.Count();
		for (int i = 0; i < num; i++)
		{
			m_BaseParamReader2.SetStr(m_BaseParamReader.ReadSubString(), '#');
			int num2 = m_BaseParamReader2.Count();
			for (int j = 0; j < num2 / 2; j++)
			{
				int key = m_BaseParamReader2.ReadInt();
				int value2 = m_BaseParamReader2.ReadInt();
				dict.set_Item(key, value2);
			}
		}
	}

	public static void ToDict(this VString value, ref Dictionary<int, float> dict)
	{
		value.value.ToDict(ref dict);
	}

	public static void ToDict(this string value, ref Dictionary<int, float> dict)
	{
		if (dict == null)
		{
			dict = new Dictionary<int, float>();
		}
		else
		{
			dict.Clear();
		}
		if (string.IsNullOrEmpty(value))
		{
			return;
		}
		m_BaseParamReader.SetStr(value, '|');
		int num = m_BaseParamReader.Count();
		for (int i = 0; i < num; i++)
		{
			m_BaseParamReader2.SetStr(m_BaseParamReader.ReadSubString(), '#');
			int num2 = m_BaseParamReader2.Count();
			for (int j = 0; j < num2; j += 2)
			{
				int key = m_BaseParamReader2.ReadInt();
				float value2 = m_BaseParamReader2.ReadFloat();
				dict.set_Item(key, value2);
			}
		}
	}

	public static void ToDict(this string value, ref Dictionary<float, int> dict)
	{
		if (dict == null)
		{
			dict = new Dictionary<float, int>();
		}
		else
		{
			dict.Clear();
		}
		if (string.IsNullOrEmpty(value))
		{
			return;
		}
		m_BaseParamReader.SetStr(value, '|');
		int num = m_BaseParamReader.Count();
		for (int i = 0; i < num; i++)
		{
			m_BaseParamReader2.SetStr(m_BaseParamReader.ReadSubString(), '#');
			int num2 = m_BaseParamReader2.Count();
			for (int j = 0; j < num2; j += 2)
			{
				float key = m_BaseParamReader2.ReadFloat();
				int value2 = m_BaseParamReader2.ReadInt();
				dict.set_Item(key, value2);
			}
		}
	}

	public static void ToDict(this VString value, ref Dictionary<int, string> dict)
	{
		value.value.ToDict(ref dict);
	}

	public static void ToDict(this string value, ref Dictionary<int, string> dict)
	{
		if (dict == null)
		{
			dict = new Dictionary<int, string>();
		}
		else
		{
			dict.Clear();
		}
		if (string.IsNullOrEmpty(value))
		{
			return;
		}
		m_BaseParamReader.SetStr(value, '|');
		int num = m_BaseParamReader.Count();
		for (int i = 0; i < num; i++)
		{
			m_BaseParamReader2.SetStr(m_BaseParamReader.ReadSubString(), '#');
			int num2 = m_BaseParamReader2.Count();
			for (int j = 0; j < num2; j += 2)
			{
				int key = m_BaseParamReader2.ReadInt();
				string value2 = m_BaseParamReader2.ReadString();
				dict.set_Item(key, value2);
			}
		}
	}

	public static void ToDict(this VString value, ref Dictionary<int, string> dict, char splitChar, char splitChar2)
	{
		value.value.ToDict(ref dict, splitChar, splitChar2);
	}

	public static void ToDict(this string value, ref Dictionary<int, string> dict, char splitChar, char splitChar2)
	{
		if (dict == null)
		{
			dict = new Dictionary<int, string>();
		}
		else
		{
			dict.Clear();
		}
		if (string.IsNullOrEmpty(value))
		{
			return;
		}
		m_BaseParamReader.SetStr(value, splitChar);
		int num = m_BaseParamReader.Count();
		for (int i = 0; i < num; i++)
		{
			m_BaseParamReader2.SetStr(m_BaseParamReader.ReadSubString(), splitChar2);
			int num2 = m_BaseParamReader2.Count();
			for (int j = 0; j < num2; j += 2)
			{
				int key = m_BaseParamReader2.ReadInt();
				string value2 = m_BaseParamReader2.ReadString();
				dict.set_Item(key, value2);
			}
		}
	}

	public static void ToDict(this VString value, ref Dictionary<int, float> dict, char splitChar, char splitChar2)
	{
		value.value.ToDict(ref dict, splitChar, splitChar2);
	}

	public static void ToDict(this string value, ref Dictionary<int, float> dict, char splitChar, char splitChar2)
	{
		if (dict == null)
		{
			dict = new Dictionary<int, float>();
		}
		else
		{
			dict.Clear();
		}
		if (string.IsNullOrEmpty(value))
		{
			return;
		}
		m_BaseParamReader.SetStr(value, splitChar);
		int num = m_BaseParamReader.Count();
		for (int i = 0; i < num; i++)
		{
			m_BaseParamReader2.SetStr(m_BaseParamReader.ReadSubString(), splitChar2);
			int num2 = m_BaseParamReader2.Count();
			for (int j = 0; j < num2; j += 2)
			{
				int key = m_BaseParamReader2.ReadInt();
				float value2 = m_BaseParamReader2.ReadFloat();
				dict.set_Item(key, value2);
			}
		}
	}

	public static void ToDict(this VString value, ref Dictionary<int, int> dict, char splitChar, char splitChar2)
	{
		value.value.ToDict(ref dict, splitChar, splitChar2);
	}

	public static void ToDict(this string value, ref Dictionary<int, int> dict, char splitChar, char splitChar2)
	{
		if (dict == null)
		{
			dict = new Dictionary<int, int>();
		}
		else
		{
			dict.Clear();
		}
		if (string.IsNullOrEmpty(value))
		{
			return;
		}
		m_BaseParamReader.SetStr(value, splitChar);
		int num = m_BaseParamReader.Count();
		for (int i = 0; i < num; i++)
		{
			m_BaseParamReader2.SetStr(m_BaseParamReader.ReadSubString(), splitChar2);
			int num2 = m_BaseParamReader2.Count();
			for (int j = 0; j < num2; j += 2)
			{
				int key = m_BaseParamReader2.ReadInt();
				int value2 = m_BaseParamReader2.ReadInt();
				dict.set_Item(key, value2);
			}
		}
	}

	public static void ToDict(this VString value, ref Dictionary<string, int> dict)
	{
		value.value.ToDict(ref dict);
	}

	public static void ToDict(this string value, ref Dictionary<string, int> dict)
	{
		if (dict == null)
		{
			dict = new Dictionary<string, int>();
		}
		else
		{
			dict.Clear();
		}
		if (string.IsNullOrEmpty(value))
		{
			return;
		}
		m_BaseParamReader.SetStr(value, '|');
		int num = m_BaseParamReader.Count();
		for (int i = 0; i < num; i++)
		{
			m_BaseParamReader2.SetStr(m_BaseParamReader.ReadSubString(), '#');
			int num2 = m_BaseParamReader2.Count();
			for (int j = 0; j < num2; j += 2)
			{
				string key = m_BaseParamReader2.ReadString();
				int value2 = m_BaseParamReader2.ReadInt();
				dict.set_Item(key, value2);
			}
		}
	}

	public static void ToDict(this VString value, ref Dictionary<string, float> dict)
	{
		value.value.ToDict(ref dict);
	}

	public static void ToDict(this string value, ref Dictionary<string, float> dict)
	{
		if (dict == null)
		{
			dict = new Dictionary<string, float>();
		}
		else
		{
			dict.Clear();
		}
		if (string.IsNullOrEmpty(value))
		{
			return;
		}
		m_BaseParamReader.SetStr(value, '|');
		int num = m_BaseParamReader.Count();
		for (int i = 0; i < num; i++)
		{
			m_BaseParamReader2.SetStr(m_BaseParamReader.ReadSubString(), '#');
			int num2 = m_BaseParamReader2.Count();
			for (int j = 0; j < num2; j += 2)
			{
				string key = m_BaseParamReader2.ReadString();
				float value2 = m_BaseParamReader2.ReadFloat();
				dict.set_Item(key, value2);
			}
		}
	}

	public static void ToDict(this VString value, ref Dictionary<string, bool> dict)
	{
		value.value.ToDict(ref dict);
	}

	public static void ToDict(this string value, ref Dictionary<string, bool> dict)
	{
		if (dict == null)
		{
			dict = new Dictionary<string, bool>();
		}
		else
		{
			dict.Clear();
		}
		if (string.IsNullOrEmpty(value))
		{
			return;
		}
		m_BaseParamReader.SetStr(value, '|');
		int num = m_BaseParamReader.Count();
		for (int i = 0; i < num; i++)
		{
			m_BaseParamReader2.SetStr(m_BaseParamReader.ReadSubString(), '#');
			int num2 = m_BaseParamReader2.Count();
			for (int j = 0; j < num2; j += 2)
			{
				string key = m_BaseParamReader2.ReadString();
				string text = m_BaseParamReader2.ReadString();
				bool value2 = (int.TryParse(text, out var result) ? (result != 0) : text.ToBool());
				dict.set_Item(key, value2);
			}
		}
	}

	public static void ToKeyValueList(this VString value, ref List<KeyValuePair<string, string>> listKT)
	{
		value.value.ToKeyValueList(ref listKT);
	}

	public static void ToKeyValueList(this string value, ref List<KeyValuePair<string, string>> listKT)
	{
		if (listKT == null)
		{
			listKT = new List<KeyValuePair<string, string>>();
		}
		else
		{
			listKT.Clear();
		}
		if (string.IsNullOrEmpty(value))
		{
			return;
		}
		m_BaseParamReader.SetStr(value, '|');
		int num = m_BaseParamReader.Count();
		for (int i = 0; i < num; i++)
		{
			m_BaseParamReader2.SetStr(m_BaseParamReader.ReadSubString(), '#');
			int num2 = m_BaseParamReader2.Count();
			for (int j = 0; j < num2; j += 2)
			{
				string key = m_BaseParamReader2.ReadString();
				string value2 = m_BaseParamReader2.ReadString();
				listKT.Add(new KeyValuePair<string, string>(key, value2));
			}
		}
	}

	public static void ToKeyValueList(this VString value, ref List<KeyValuePair<string, int>> listKT)
	{
		value.value.ToKeyValueList(ref listKT);
	}

	public static void ToKeyValueList(this string value, ref List<KeyValuePair<string, int>> listKT)
	{
		if (listKT == null)
		{
			listKT = new List<KeyValuePair<string, int>>();
		}
		else
		{
			listKT.Clear();
		}
		if (string.IsNullOrEmpty(value))
		{
			return;
		}
		m_BaseParamReader.SetStr(value, '|');
		int num = m_BaseParamReader.Count();
		for (int i = 0; i < num; i++)
		{
			m_BaseParamReader2.SetStr(m_BaseParamReader.ReadSubString(), '#');
			int num2 = m_BaseParamReader2.Count();
			for (int j = 0; j < num2; j += 2)
			{
				string key = m_BaseParamReader2.ReadString();
				int value2 = m_BaseParamReader2.ReadInt();
				listKT.Add(new KeyValuePair<string, int>(key, value2));
			}
		}
	}

	public static void ToKeyValueList(this VString value, ref List<KeyValuePair<string, float>> listKT)
	{
		value.value.ToKeyValueList(ref listKT);
	}

	public static void ToKeyValueList(this string value, ref List<KeyValuePair<string, float>> listKT)
	{
		if (listKT == null)
		{
			listKT = new List<KeyValuePair<string, float>>();
		}
		else
		{
			listKT.Clear();
		}
		if (string.IsNullOrEmpty(value))
		{
			return;
		}
		m_BaseParamReader.SetStr(value, '|');
		int num = m_BaseParamReader.Count();
		for (int i = 0; i < num; i++)
		{
			m_BaseParamReader2.SetStr(m_BaseParamReader.ReadSubString(), '#');
			int num2 = m_BaseParamReader2.Count();
			for (int j = 0; j < num2; j += 2)
			{
				string key = m_BaseParamReader2.ReadString();
				float value2 = m_BaseParamReader2.ReadFloat();
				listKT.Add(new KeyValuePair<string, float>(key, value2));
			}
		}
	}

	public static void ToKeyValueList(this VString value, ref List<KeyValuePair<string, bool>> listKT)
	{
		value.value.ToKeyValueList(ref listKT);
	}

	public static void ToKeyValueList(this string value, ref List<KeyValuePair<string, bool>> listKT)
	{
		if (listKT == null)
		{
			listKT = new List<KeyValuePair<string, bool>>();
		}
		else
		{
			listKT.Clear();
		}
		if (string.IsNullOrEmpty(value))
		{
			return;
		}
		m_BaseParamReader.SetStr(value, '|');
		int num = m_BaseParamReader.Count();
		for (int i = 0; i < num; i++)
		{
			m_BaseParamReader2.SetStr(m_BaseParamReader.ReadSubString(), '#');
			int num2 = m_BaseParamReader2.Count();
			for (int j = 0; j < num2; j += 2)
			{
				string key = m_BaseParamReader2.ReadString();
				bool value2 = m_BaseParamReader2.ReadString() == "True";
				listKT.Add(new KeyValuePair<string, bool>(key, value2));
			}
		}
	}

	public static void ToListInt(this VString value, ref List<int> resultList)
	{
		value.value.ToListInt(ref resultList);
	}

	public static void ToListInt(this string value, ref List<int> resultList)
	{
		if (resultList == null)
		{
			resultList = new List<int>();
		}
		else
		{
			resultList.Clear();
		}
		if (!string.IsNullOrEmpty(value))
		{
			m_BaseParamReader.SetStr(value);
			int num = m_BaseParamReader.Count();
			for (int i = 0; i < num; i++)
			{
				resultList.Add(m_BaseParamReader.ReadInt());
			}
		}
	}

	public static void ToListIntCustom(this VString value, ref List<int> resultList, char splitChar = '\0')
	{
		value.value.ToListIntCustom(ref resultList, splitChar);
	}

	public static void ToListIntCustom(this string value, ref List<int> resultList, char splitChar = '\0')
	{
		if (resultList == null)
		{
			resultList = new List<int>();
		}
		else
		{
			resultList.Clear();
		}
		if (!string.IsNullOrEmpty(value))
		{
			m_BaseParamReader.SetStr(value, splitChar);
			int num = m_BaseParamReader.Count();
			for (int i = 0; i < num; i++)
			{
				resultList.Add(m_BaseParamReader.ReadInt());
			}
		}
	}

	public static void ToListInt(this VString value, List<int> resultList)
	{
		value.value.ToListInt(resultList);
	}

	public static void ToListInt(this string value, List<int> resultList)
	{
		if (resultList == null)
		{
			return;
		}
		resultList.Clear();
		if (!string.IsNullOrEmpty(value))
		{
			m_BaseParamReader.SetStr(value);
			int num = m_BaseParamReader.Count();
			for (int i = 0; i < num; i++)
			{
				resultList.Add(m_BaseParamReader.ReadInt());
			}
		}
	}

	public static void ToListFloat(this VString value, List<float> result)
	{
		value.value.ToListFloat(result);
	}

	public static void ToListFloat(this string value, List<float> result)
	{
		if (result == null)
		{
			return;
		}
		result.Clear();
		if (!string.IsNullOrEmpty(value))
		{
			m_BaseParamReader.SetStr(value);
			int num = m_BaseParamReader.Count();
			for (int i = 0; i < num; i++)
			{
				result.Add(m_BaseParamReader.ReadFloat());
			}
		}
	}

	public static void ToListBool(this VString value, List<bool> result)
	{
		value.value.ToListBool(result);
	}

	public static void ToListBool(this string value, List<bool> result)
	{
		if (result == null)
		{
			return;
		}
		result.Clear();
		if (string.IsNullOrEmpty(value))
		{
			return;
		}
		m_BaseParamReader.SetStr(value);
		int num = m_BaseParamReader.Count();
		for (int i = 0; i < num; i++)
		{
			string text = m_BaseParamReader.ReadString();
			if (int.TryParse(text, out var result2))
			{
				result.Add(result2 == 1);
			}
			else
			{
				result.Add(string.Equals(text.ToLower(), "true"));
			}
		}
	}

	public static void ToListInt64(this VString value, List<long> result)
	{
		value.value.ToListInt64(result);
	}

	public static void ToListInt64(this string value, List<long> result)
	{
		if (result == null)
		{
			return;
		}
		result.Clear();
		if (!string.IsNullOrEmpty(value))
		{
			m_BaseParamReader.SetStr(value);
			int num = m_BaseParamReader.Count();
			for (int i = 0; i < num; i++)
			{
				result.Add(m_BaseParamReader.ReadInt64());
			}
		}
	}

	public static void ToListString(this VString value, List<string> result, char splitChar, bool ignoreEmpty = false)
	{
		value.value.ToListString(result, splitChar, ignoreEmpty);
	}

	public static void ToListString(this string value, List<string> result, char splitChar, bool ignoreEmpty = false)
	{
		if (result == null)
		{
			return;
		}
		result.Clear();
		if (string.IsNullOrEmpty(value))
		{
			return;
		}
		m_BaseParamReader.SetStr(value, splitChar);
		int num = m_BaseParamReader.Count();
		for (int i = 0; i < num; i++)
		{
			string text = m_BaseParamReader.ReadString();
			if (!ignoreEmpty || !string.IsNullOrEmpty(text))
			{
				result.Add(text);
			}
		}
	}

	public static string[] ToStringArray(this VString value, bool ignoreEmpty = false)
	{
		return value.value.ToStringArray(ignoreEmpty);
	}

	public static string[] ToStringArray(this string value, bool ignoreEmpty = false)
	{
		if (string.IsNullOrEmpty(value))
		{
			return Array.Empty<string>();
		}
		m_BaseParamReader.SetStr(value);
		int num = m_BaseParamReader.Count();
		string[] array = new string[num];
		for (int i = 0; i < num; i++)
		{
			string text = m_BaseParamReader.ReadString();
			if (!ignoreEmpty || !string.IsNullOrEmpty(text))
			{
				array[i] = text;
			}
		}
		return array;
	}

	public static void ToListString(this VString value, List<string> result, bool ignoreEmpty = false)
	{
		value.value.ToListString(result, ignoreEmpty);
	}

	public static void ToListString(this string value, List<string> result, bool ignoreEmpty = false)
	{
		if (result == null)
		{
			return;
		}
		result.Clear();
		if (string.IsNullOrEmpty(value))
		{
			return;
		}
		m_BaseParamReader.SetStr(value);
		int num = m_BaseParamReader.Count();
		for (int i = 0; i < num; i++)
		{
			string text = m_BaseParamReader.ReadString();
			if (!ignoreEmpty || !string.IsNullOrEmpty(text))
			{
				result.Add(text);
			}
		}
	}

	public static void ToListListString(this string value, ref List<List<string>> result)
	{
		if (result == null)
		{
			result = new List<List<string>>();
		}
		else
		{
			result.Clear();
		}
		if (string.IsNullOrEmpty(value))
		{
			return;
		}
		string[] array = value.Split('|');
		for (int i = 0; i < array.Length; i++)
		{
			string[] array2 = array[i].Split(',');
			List<string> list = new List<string>(array2.Length);
			for (int j = 0; j < array2.Length; j++)
			{
				list.Add(array2[j]);
			}
			result.Add(list);
		}
	}

	public static void ToLongString(this VString value, List<long> result, bool ignoreEmpty = false)
	{
		value.value.ToLongString(result, ignoreEmpty);
	}

	public static void ToLongString(this string value, List<long> result, bool ignoreEmpty = false)
	{
		if (result == null)
		{
			return;
		}
		result.Clear();
		if (string.IsNullOrEmpty(value))
		{
			return;
		}
		m_BaseParamReader.SetStr(value);
		int num = m_BaseParamReader.Count();
		for (int i = 0; i < num; i++)
		{
			long num2 = m_BaseParamReader.ReadInt64();
			if (!ignoreEmpty || num2 != 0L)
			{
				result.Add(num2);
			}
		}
	}

	public static void ToListLangString(this VString value, List<LangString> result, string group = null)
	{
		value.value.ToListLangString(result, group);
	}

	public static void ToListLangString(this string value, List<LangString> result, string group = null)
	{
		if (result != null)
		{
			result.Clear();
			List<long> list = ListPool2<long>.Get();
			list.Clear();
			value.ToLongString(list);
			for (int i = 0; i < list.Count; i++)
			{
				result.Add(new LangString
				{
					group = group,
					langKey = list.get_Item(i)
				});
			}
			list.Clear();
			ListPool2<long>.Release(list);
		}
	}

	public static Vector2 ToVec2(this VString value)
	{
		return value.value.ToVec2();
	}

	public static Vector2 ToVec2(this string value)
	{
		if (string.IsNullOrEmpty(value))
		{
			return Vector2.zero;
		}
		m_BaseParamReader.SetStr(value);
		if (m_BaseParamReader.Count() < 2)
		{
			return Vector2.zero;
		}
		return new Vector2(m_BaseParamReader.ReadFloat(), m_BaseParamReader.ReadFloat());
	}

	public static Vector3 ToVec3(this VString value)
	{
		return value.value.ToVec3();
	}

	public static Vector3 ToVec3(this string value)
	{
		if (string.IsNullOrEmpty(value))
		{
			return Vector3.zero;
		}
		m_BaseParamReader.SetStr(value);
		if (m_BaseParamReader.Count() < 3)
		{
			return Vector3.zero;
		}
		return new Vector3(m_BaseParamReader.ReadFloat(), m_BaseParamReader.ReadFloat(), m_BaseParamReader.ReadFloat());
	}

	public static void ToListVec3(this VString value, ref List<Vector3> result)
	{
		value.value.ToListVec3(ref result);
	}

	public static void ToListVec3(this string value, ref List<Vector3> result)
	{
		if (result == null)
		{
			result = new List<Vector3>();
		}
		else
		{
			result.Clear();
		}
		if (!string.IsNullOrEmpty(value))
		{
			m_BaseParamReader.SetStr(value);
			int num = m_BaseParamReader.Count();
			for (int i = 0; i < num; i += 3)
			{
				float x = m_BaseParamReader.ReadFloat();
				float y = m_BaseParamReader.ReadFloat();
				float z = m_BaseParamReader.ReadFloat();
				result.Add(new Vector3(x, y, z));
			}
		}
	}
}
