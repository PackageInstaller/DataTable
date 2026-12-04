using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.GamePlay;

public static class HeroListUtil
{
	private static HeroSortType[] _allSortTypes;

	private static Dictionary<int, int> _tempFormationCidPosMap = new Dictionary<int, int>();

	private static List<HeroSortType> _tempSortPriority = new List<HeroSortType>();

	private static Dictionary<int, Dictionary<HeroSortType, int>> _tempHeroSortKeyDataMap = new Dictionary<int, Dictionary<HeroSortType, int>>();

	private static readonly HeroSortType[] DefaultSortTypeSeq = new HeroSortType[4]
	{
		HeroSortType.FightPower,
		HeroSortType.Level,
		HeroSortType.Star,
		HeroSortType.Cid
	};

	public static readonly IReadOnlyList<HeroSortType> DefaultSortOptions = new List<HeroSortType>
	{
		HeroSortType.FightPower,
		HeroSortType.Level,
		HeroSortType.Star
	};

	public static IReadOnlyList<HeroSortType> AllSortTypes
	{
		get
		{
			if (_allSortTypes != null)
			{
				return _allSortTypes;
			}
			_allSortTypes = (HeroSortType[])Enum.GetValues(typeof(HeroSortType));
			return _allSortTypes;
		}
	}

	public static void Sort(List<HeroData> list, HeroSortType sortType, bool isDesc, FormationData formationData)
	{
		Dictionary<int, int> dictionary = null;
		if (formationData != null)
		{
			dictionary = DictionaryPool<int, int>.Get();
			foreach (var (value, formationHeroData2) in formationData.heroes)
			{
				if (formationHeroData2.cid != 0)
				{
					dictionary.set_Item(formationHeroData2.cid, value);
				}
			}
		}
		Sort(list, sortType, isDesc, dictionary);
		DictionaryPool<int, int>.Put(dictionary);
	}

	public static void Sort(List<HeroData> list, HeroSortType sortType, bool isDesc = false, Dictionary<int, int> heroCidPosMap = null)
	{
		if (sortType != HeroSortType.None && (sortType < HeroSortType.None || (int)sortType >= AllSortTypes.Count))
		{
			LogGame.LogError("sortType非法");
			return;
		}
		if (heroCidPosMap != null)
		{
			_tempFormationCidPosMap.AddRange(heroCidPosMap);
		}
		_tempSortPriority.AddRange(DefaultSortTypeSeq);
		if (sortType != HeroSortType.None)
		{
			int index = _tempSortPriority.IndexOf(sortType);
			_tempSortPriority.RemoveAt(index);
			_tempSortPriority.Insert(0, sortType);
		}
		foreach (HeroData item in list)
		{
			if (!_tempHeroSortKeyDataMap.TryGetValue(item.cid, out var value))
			{
				value = new Dictionary<HeroSortType, int>(AllSortTypes.Count - 1);
				_tempHeroSortKeyDataMap.set_Item(item.cid, value);
			}
			for (int i = 0; i < AllSortTypes.Count; i++)
			{
				HeroSortType heroSortType = AllSortTypes.get_Item(i);
				if (heroSortType != HeroSortType.None)
				{
					value.set_Item(heroSortType, item.GetPropValueOfSortType(heroSortType));
				}
			}
		}
		list.Sort((HeroData hero1, HeroData hero2) =>
		{
			int num = (_tempFormationCidPosMap.TryGetValue(hero1.cid, out var value3) ? value3 : int.MaxValue);
			int num2 = (_tempFormationCidPosMap.TryGetValue(hero2.cid, out var value4) ? value4 : int.MaxValue);
			if (num != num2)
			{
				return num - num2;
			}
			foreach (HeroSortType item2 in _tempSortPriority)
			{
				int num3 = _tempHeroSortKeyDataMap.get_Item(hero1.cid).get_Item(item2);
				int num4 = _tempHeroSortKeyDataMap.get_Item(hero2.cid).get_Item(item2);
				if (num3 != num4)
				{
					return CompareValues(num3, num4, isDesc);
				}
			}
			return 0;
		});
		_tempFormationCidPosMap.Clear();
		_tempSortPriority.Clear();
		foreach (KeyValuePair<int, Dictionary<HeroSortType, int>> item3 in _tempHeroSortKeyDataMap)
		{
			item3.Deconstruct(out var _, out var value2);
			value2.Clear();
		}
	}

	private static int CompareValues(int value1, int value2, bool isDesc)
	{
		if (isDesc)
		{
			return value2 - value1;
		}
		return value1 - value2;
	}

	public static int GetPropValueOfSortType(this HeroData heroData, HeroSortType sortType)
	{
		switch (sortType)
		{
		case HeroSortType.FightPower:
			return heroData.fightPower;
		case HeroSortType.Level:
			return heroData.level;
		case HeroSortType.Star:
			return heroData.cfgStar.BigStar;
		case HeroSortType.Cid:
			return heroData.cid;
		default:
			LogGame.LogError($"通过排序类型获取英雄属性值错误。不支持排序类型[{sortType}]。");
			return 0;
		}
	}

	public static void Filter(List<HeroData> srcList, HeroFilterData filterData, List<HeroData> result)
	{
		if (srcList == null || result == null)
		{
			throw new ArgumentNullException();
		}
		if (filterData == null || filterData.IsEmpty())
		{
			result.AddRange(srcList);
			return;
		}
		foreach (HeroData src in srcList)
		{
			if ((filterData.classTypes.Count == 0 || filterData.classTypes.Contains(src.cfgData.HeroClass)) && (filterData.elementTypes.Count == 0 || filterData.elementTypes.Contains(src.cfgData.HeroElementType)))
			{
				result.Add(src);
			}
		}
	}
}
