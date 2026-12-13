using System;
using System.Collections.Generic;
using System.Text;

namespace BlackJack.ProjectU.Common;

public static class BattleHepler
{
	public static bool _0024oeb(List<int> _1, List<int> _1)
	{
		if (_1.Count != _1.Count)
		{
			DebugUtility._0024rdb("CheckListEqual srcList.Count != destList.Count, src={0} dest={1}", _0024Reb(_1), _0024Reb(_1));
			return false;
		}
		foreach (int item in _1)
		{
			if (!_1.Contains(item))
			{
				DebugUtility._0024rdb("CheckListEqual !destList.Contains(src), src={0}, dest={1}", _0024Reb(_1), _0024Reb(_1));
				return false;
			}
		}
		return true;
	}

	public static bool _0024Oeb<T>(List<T> _1, List<T> _1)
	{
		if (_1.Count != _1.Count)
		{
			DebugUtility._0024rdb("CheckListEqual srcList.Count != destList.Count, type={0}", typeof(T));
			return false;
		}
		foreach (T item in _1)
		{
			if (!_1.Contains(item))
			{
				DebugUtility._0024rdb("CheckListEqual !destList.Contains(src), type={0}", typeof(T));
				return false;
			}
		}
		return true;
	}

	public static bool _0024peb(List<int> _1, List<int> _1)
	{
		if (_1.Count != _1.Count)
		{
			DebugUtility._0024Qdb("CheckListSame srcList.Count != destList.Count, src={0} dest={1}", _0024Reb(_1), _0024Reb(_1));
			return false;
		}
		for (int i = 0; i < _1.Count; i++)
		{
			if (_1.get_Item(i) != _1.get_Item(i))
			{
				DebugUtility._0024Qdb("CheckListSame srcList[{0}] != destList[{0}], src={1} dest={2}", i, _0024Reb(_1), _0024Reb(_1));
				return false;
			}
		}
		return true;
	}

	public static bool _0024Peb<T>(List<T> _1, List<T> _1, Func<T, T, bool> _1 = null)
	{
		if (_1 == null && _1 == null)
		{
			return true;
		}
		if (_1 == null || _1 == null)
		{
			DebugUtility._0024Qdb("CheckListSame one is null but other isn't null, type={0}", typeof(T));
			return false;
		}
		if (_1.Count != _1.Count)
		{
			DebugUtility._0024Qdb("CheckListSame srcList.Count != destList.Count, type={0}", typeof(T));
			return false;
		}
		for (int i = 0; i < _1.Count; i++)
		{
			if (!(_1?.Invoke(_1.get_Item(i), _1.get_Item(i)) ?? _1.get_Item(i).Equals(_1.get_Item(i))))
			{
				DebugUtility._0024Qdb("CheckListSame srcList[{0}] != destList[{0}], type={1}", i, typeof(T));
				return false;
			}
		}
		return true;
	}

	public static bool _0024qeb(List<int> _1, List<int> _1)
	{
		if (_1.Count != _1.Count)
		{
			DebugUtility._0024Qdb("CheckListEqualAndSameCount srcList.Count != destList.Count, src={0} dest={1}", _0024Reb(_1), _0024Reb(_1));
			return false;
		}
		List<int> list = new List<int>(_1);
		list.Sort();
		List<int> list2 = new List<int>(_1);
		list2.Sort();
		for (int i = 0; i < list.Count; i++)
		{
			if (list.get_Item(i) != list2.get_Item(i))
			{
				DebugUtility._0024Qdb("CheckListEqualAndSameCount srcList != destList, src={0} dest={1}", _0024Reb(_1), _0024Reb(_1));
				return false;
			}
		}
		return true;
	}

	public static bool _0024Qeb<T>(List<T> _1, List<T> _1) where T : IComparable<T>
	{
		if (_1.Count != _1.Count)
		{
			DebugUtility._0024Qdb("CheckListEqualAndSameCount srcList.Count != destList.Count, type={0}", typeof(T));
			return false;
		}
		List<T> list = new List<T>(_1);
		list.Sort();
		List<T> list2 = new List<T>(_1);
		list2.Sort();
		for (int i = 0; i < list.Count; i++)
		{
			if (!list.get_Item(i).Equals(list2.get_Item(i)))
			{
				DebugUtility._0024Qdb("CheckListEqualAndSameCount srcList != destList, type={0}", typeof(T));
				return false;
			}
		}
		return true;
	}

	public static bool _0024reb<T1, T2>(Dictionary<T1, T2> _1, Dictionary<T1, T2> _1)
	{
		if (_1.Count != _1.Count)
		{
			DebugUtility._0024Qdb("CheckDictionaryEqual srcDict.Count != dstDict.Count, type1={0} type2={1}", typeof(T1), typeof(T2));
			return false;
		}
		foreach (KeyValuePair<T1, T2> item in _1)
		{
			if (!_1.ContainsKey(item.Key) || !item.Value.Equals(_1.get_Item(item.Key)))
			{
				DebugUtility._0024Qdb("CheckDictionaryEqual not equal, type1={0} type2={1}", typeof(T1), typeof(T2));
				return false;
			}
		}
		return true;
	}

	public static string _0024Reb(List<int> _1)
	{
		StringBuilder stringBuilder = new StringBuilder();
		foreach (int item in _1)
		{
			stringBuilder.Append(item);
			stringBuilder.Append(";");
		}
		return stringBuilder.ToString();
	}

	public static int _0024seb(this Dictionary<string, PlayerBattleStatistics> _1, string _1)
	{
		if (!_1.TryGetValue(_1, out var value))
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

	public static int _0024Seb(this Dictionary<string, PlayerBattleStatistics> _1, string _1)
	{
		if (!_1.TryGetValue(_1, out var value))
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

	public static int _0024teb(this Dictionary<string, PlayerBattleStatistics> _1, string _1)
	{
		if (!_1.TryGetValue(_1, out var value))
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

	public static int _0024Teb(this Dictionary<string, PlayerBattleStatistics> _1, string _1, int _1, int _1)
	{
		if (!_1.TryGetValue(_1, out var value))
		{
			return 0;
		}
		int num = 0;
		foreach (CharacterBattleStatistics chacterBattleStatisticsInfo in value.ChacterBattleStatisticsInfos)
		{
			num += chacterBattleStatisticsInfo._0024uEb(_1, _1);
		}
		return num;
	}
}
