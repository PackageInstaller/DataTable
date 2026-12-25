using System;
using System.Collections.Generic;
using System.Text;

namespace BlackJack.ProjectU.Common;

public static class BattleHepler
{
	public static bool _0024uEb(List<int> p1, List<int> p2)
	{
		if (p1.Count != p2.Count)
		{
			DebugUtility._0024WDb("CheckListEqual srcList.Count != destList.Count, src={0} dest={1}", _0024XEb(p1), _0024XEb(p2));
			return false;
		}
		foreach (int item in p1)
		{
			if (!p2.Contains(item))
			{
				DebugUtility._0024WDb("CheckListEqual !destList.Contains(src), src={0}, dest={1}", _0024XEb(p1), _0024XEb(p2));
				return false;
			}
		}
		return true;
	}

	public static bool _0024UEb<T>(List<T> p1, List<T> p2)
	{
		if (p1.Count != p2.Count)
		{
			DebugUtility._0024WDb("CheckListEqual srcList.Count != destList.Count, type={0}", typeof(T));
			return false;
		}
		foreach (T item in p1)
		{
			if (!p2.Contains(item))
			{
				DebugUtility._0024WDb("CheckListEqual !destList.Contains(src), type={0}", typeof(T));
				return false;
			}
		}
		return true;
	}

	public static bool _0024vEb(List<int> p1, List<int> p2)
	{
		if (p1.Count != p2.Count)
		{
			DebugUtility._0024wDb("CheckListSame srcList.Count != destList.Count, src={0} dest={1}", _0024XEb(p1), _0024XEb(p2));
			return false;
		}
		for (int i = 0; i < p1.Count; i++)
		{
			if (p1.get_Item(i) != p2.get_Item(i))
			{
				DebugUtility._0024wDb("CheckListSame srcList[{0}] != destList[{0}], src={1} dest={2}", i, _0024XEb(p1), _0024XEb(p2));
				return false;
			}
		}
		return true;
	}

	public static bool _0024VEb<T>(List<T> p1, List<T> p2, Func<T, T, bool> p3 = null)
	{
		if (p1 == null && p2 == null)
		{
			return true;
		}
		if (p1 == null || p2 == null)
		{
			DebugUtility._0024wDb("CheckListSame one is null but other isn't null, type={0}", typeof(T));
			return false;
		}
		if (p1.Count != p2.Count)
		{
			DebugUtility._0024wDb("CheckListSame srcList.Count != destList.Count, type={0}", typeof(T));
			return false;
		}
		for (int i = 0; i < p1.Count; i++)
		{
			if (!(p3?.Invoke(p1.get_Item(i), p2.get_Item(i)) ?? p1.get_Item(i).Equals(p2.get_Item(i))))
			{
				DebugUtility._0024wDb("CheckListSame srcList[{0}] != destList[{0}], type={1}", i, typeof(T));
				return false;
			}
		}
		return true;
	}

	public static bool _0024wEb(List<int> p1, List<int> p2)
	{
		if (p1.Count != p2.Count)
		{
			DebugUtility._0024wDb("CheckListEqualAndSameCount srcList.Count != destList.Count, src={0} dest={1}", _0024XEb(p1), _0024XEb(p2));
			return false;
		}
		List<int> list = new List<int>(p1);
		list.Sort();
		List<int> list2 = new List<int>(p2);
		list2.Sort();
		for (int i = 0; i < list.Count; i++)
		{
			if (list.get_Item(i) != list2.get_Item(i))
			{
				DebugUtility._0024wDb("CheckListEqualAndSameCount srcList != destList, src={0} dest={1}", _0024XEb(p1), _0024XEb(p2));
				return false;
			}
		}
		return true;
	}

	public static bool _0024WEb<T>(List<T> p1, List<T> p2) where T : IComparable<T>
	{
		if (p1.Count != p2.Count)
		{
			DebugUtility._0024wDb("CheckListEqualAndSameCount srcList.Count != destList.Count, type={0}", typeof(T));
			return false;
		}
		List<T> list = new List<T>(p1);
		list.Sort();
		List<T> list2 = new List<T>(p2);
		list2.Sort();
		for (int i = 0; i < list.Count; i++)
		{
			if (!list.get_Item(i).Equals(list2.get_Item(i)))
			{
				DebugUtility._0024wDb("CheckListEqualAndSameCount srcList != destList, type={0}", typeof(T));
				return false;
			}
		}
		return true;
	}

	public static bool _0024xEb<T1, T2>(Dictionary<T1, T2> p1, Dictionary<T1, T2> p2)
	{
		if (p1.Count != p2.Count)
		{
			DebugUtility._0024wDb("CheckDictionaryEqual srcDict.Count != dstDict.Count, type1={0} type2={1}", typeof(T1), typeof(T2));
			return false;
		}
		foreach (KeyValuePair<T1, T2> item in p1)
		{
			if (!p2.ContainsKey(item.Key) || !item.Value.Equals(p2.get_Item(item.Key)))
			{
				DebugUtility._0024wDb("CheckDictionaryEqual not equal, type1={0} type2={1}", typeof(T1), typeof(T2));
				return false;
			}
		}
		return true;
	}

	public static string _0024XEb(List<int> p1)
	{
		StringBuilder stringBuilder = new StringBuilder();
		foreach (int item in p1)
		{
			stringBuilder.Append(item);
			stringBuilder.Append(";");
		}
		return stringBuilder.ToString();
	}

	public static int _0024yEb(this Dictionary<string, PlayerBattleStatistics> p1, string p2)
	{
		if (!p1.TryGetValue(p2, out var value))
		{
			return 0;
		}
		int num = 0;
		foreach (CharacterBattleStatistics chacterBattleStatisticsInfo in value.ChacterBattleStatisticsInfos)
		{
			num += chacterBattleStatisticsInfo.BeDamaged;
		}
		return num;
	}

	public static int _0024YEb(this Dictionary<string, PlayerBattleStatistics> p1, string p2)
	{
		if (!p1.TryGetValue(p2, out var value))
		{
			return 0;
		}
		int num = 0;
		foreach (CharacterBattleStatistics chacterBattleStatisticsInfo in value.ChacterBattleStatisticsInfos)
		{
			num += chacterBattleStatisticsInfo.Damage;
		}
		return num;
	}

	public static int _0024zEb(this Dictionary<string, PlayerBattleStatistics> p1, string p2)
	{
		if (!p1.TryGetValue(p2, out var value))
		{
			return 0;
		}
		int num = 0;
		foreach (CharacterBattleStatistics chacterBattleStatisticsInfo in value.ChacterBattleStatisticsInfos)
		{
			num += chacterBattleStatisticsInfo.BossDamgage;
		}
		return num;
	}

	public static int _0024ZEb(this Dictionary<string, PlayerBattleStatistics> p1, string p2, int p3, int p4)
	{
		if (!p1.TryGetValue(p2, out var value))
		{
			return 0;
		}
		int num = 0;
		foreach (CharacterBattleStatistics chacterBattleStatisticsInfo in value.ChacterBattleStatisticsInfos)
		{
			num += chacterBattleStatisticsInfo._0024aFb(p3, p4);
		}
		return num;
	}
}
