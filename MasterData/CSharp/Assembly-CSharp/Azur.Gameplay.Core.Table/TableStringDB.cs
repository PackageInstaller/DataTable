using System.Collections.Generic;
using Azur.Gameplay.Log;

namespace Azur.Gameplay.Core.Table;

public static class TableStringDB
{
	private const int SUB_HASH_MASK = 536870911;

	private const int SUB_INDEX_SHFIT_COUNT = 29;

	private const int SUB_INDEX_COUNT = 8;

	private static Dictionary<int, List<string>> m_Cache = new Dictionary<int, List<string>>();

	private static Dictionary<int, string> m_TempCache = new Dictionary<int, string>();

	public static void OnAfterReadTable()
	{
		m_TempCache = null;
		m_TempCache = new Dictionary<int, string>();
	}

	public static void OnBeforeReadTable()
	{
		m_Cache = new Dictionary<int, List<string>>(50);
		m_TempCache = new Dictionary<int, string>(200000);
	}

	public static int GenHashCode(string str)
	{
		int num = str.GetHashCode() & 0x1FFFFFFF;
		if (m_TempCache.TryGetValue(num, out var value) && value != str)
		{
			List<string> value2 = null;
			if (m_Cache.TryGetValue(num, out value2))
			{
				if (value2.Count >= 8)
				{
					MJLog.LogError("TableStringDB GenHashCode error {0}", str);
					return num;
				}
			}
			else
			{
				value2 = new List<string>();
				value2.Add(m_TempCache.get_Item(num));
				m_Cache.set_Item(num, value2);
				if (num == 0)
				{
					value2.Add(null);
				}
			}
			int num2 = value2.IndexOf(str, (num == 0) ? 1 : 0);
			if (num2 < 0)
			{
				num2 = value2.Count;
				value2.Add(str);
			}
			return (num2 << 29) | num;
		}
		m_TempCache.set_Item(num, str);
		return num;
	}

	public static int GetHashCode(string str)
	{
		int num = str.GetHashCode() & 0x1FFFFFFF;
		List<string> value = null;
		if (m_Cache.TryGetValue(num, out value))
		{
			int num2 = value.IndexOf(str);
			if (num2 == -1)
			{
				return 0;
			}
			return (num2 << 29) | num;
		}
		return num;
	}

	public static string GetStr(int stringHashCode)
	{
		if (stringHashCode == 0)
		{
			MJLog.LogError("TableStringDB GetStr error {0}", stringHashCode);
			return string.Empty;
		}
		int key = stringHashCode & 0x1FFFFFFF;
		int num = stringHashCode >> 29;
		string value = string.Empty;
		List<string> value2 = null;
		if (m_Cache.TryGetValue(key, out value2))
		{
			if (value2 != null && num < value2.Count && num >= 0)
			{
				return value2.get_Item(num);
			}
			MJLog.LogError("TableStringDB GetStr error {0}", stringHashCode);
		}
		else
		{
			if (m_TempCache.TryGetValue(key, out value))
			{
				return value;
			}
			MJLog.LogError("TableStringDB GetStr error {0}", stringHashCode);
		}
		return value;
	}
}
