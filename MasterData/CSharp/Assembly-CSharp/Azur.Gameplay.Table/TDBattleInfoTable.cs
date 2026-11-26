using System;
using System.Collections.Generic;
using System.Globalization;

namespace Azur.Gameplay.Table;

public class TDBattleInfoTable : TDBaseTable<TDBattleInfoTable, TDBattleInfo, int>
{
	internal readonly struct AttrCalculationMetadata
	{
		internal readonly bool HasGroup;

		internal readonly int BaseAttrId;

		internal readonly int GroupType;

		internal readonly bool IsRatio;

		internal AttrCalculationMetadata(bool hasGroup, int baseAttrId, int groupType, bool isRatio)
		{
			HasGroup = hasGroup;
			BaseAttrId = baseAttrId;
			GroupType = groupType;
			IsRatio = isRatio;
		}
	}

	public struct ResolvedAttrGroup
	{
		public bool hasGroup;

		public int groupId;

		public int basicId;

		public int perId;

		public int extraId;
	}

	private static Dictionary<int, Dictionary<int, TDBattleInfo>> s_attrGroupMap;

	private static Dictionary<int, Dictionary<int, int>> s_groupCache;

	private static Dictionary<int, AttrCalculationMetadata> s_attrCalculationMetadata;

	private static HashSet<int> s_petWeakenAttrIds;

	protected override string tableName => "battle_info";

	protected override string fingerprint => "e7b15486cc48a154316123218f199386";

	internal static AttrCalculationMetadata GetAttrCalculationMetadata(int attrId)
	{
		TDBaseTable<TDBattleInfoTable, TDBattleInfo, int>.GetInstance().EnsureDataParsed();
		if (s_attrCalculationMetadata == null)
		{
			s_attrCalculationMetadata = new Dictionary<int, AttrCalculationMetadata>();
		}
		if (s_attrCalculationMetadata.TryGetValue(attrId, out var value))
		{
			return value;
		}
		TDBattleInfo data = TDBaseTable<TDBattleInfoTable, TDBattleInfo, int>.GetData(attrId, showErrorTips: false);
		int num = attrId;
		int groupType = 0;
		bool hasGroup = false;
		bool isRatio = false;
		if (data.rowOffset != 0)
		{
			List<int> attrGroup = data.attrGroup;
			if (attrGroup != null && attrGroup.Count >= 2)
			{
				num = attrGroup.get_Item(0);
				groupType = attrGroup.get_Item(1);
				hasGroup = num > 0;
			}
			isRatio = data.isRatio == 1;
		}
		value = new AttrCalculationMetadata(hasGroup, num, groupType, isRatio);
		s_attrCalculationMetadata.set_Item(attrId, value);
		return value;
	}

	private static void EnsureGroupCache()
	{
		if (s_groupCache != null)
		{
			return;
		}
		s_groupCache = new Dictionary<int, Dictionary<int, int>>();
		foreach (KeyValuePair<int, TDBattleInfo> item in TDBaseTable<TDBattleInfoTable, TDBattleInfo, int>.GetInstance())
		{
			TDBattleInfo value = item.Value;
			if (value.rowOffset == 0)
			{
				continue;
			}
			List<int> attrGroup = value.attrGroup;
			if (attrGroup != null && attrGroup.Count >= 2)
			{
				int key = attrGroup.get_Item(0);
				int key2 = attrGroup.get_Item(1);
				if (!s_groupCache.ContainsKey(key))
				{
					s_groupCache.set_Item(key, new Dictionary<int, int>());
				}
				s_groupCache.get_Item(key).set_Item(key2, value.attrVal);
			}
		}
	}

	public static ResolvedAttrGroup ResolveAttrGroup(int attId)
	{
		List<int> attrGroup = TDBaseTable<TDBattleInfoTable, TDBattleInfo, int>.GetData(attId, showErrorTips: false).attrGroup;
		if (attrGroup == null || attrGroup.Count == 0)
		{
			return new ResolvedAttrGroup
			{
				hasGroup = false
			};
		}
		EnsureGroupCache();
		int num = attrGroup.get_Item(0);
		if (!s_groupCache.TryGetValue(num, out var value))
		{
			return new ResolvedAttrGroup
			{
				hasGroup = false
			};
		}
		int value2;
		int value3;
		int value4;
		return new ResolvedAttrGroup
		{
			hasGroup = true,
			groupId = num,
			basicId = (value.TryGetValue(1, out value2) ? value2 : 0),
			perId = (value.TryGetValue(2, out value3) ? value3 : 0),
			extraId = (value.TryGetValue(3, out value4) ? value4 : 0)
		};
	}

	private static void EnsureAttrGroupMap()
	{
		if (s_attrGroupMap != null)
		{
			return;
		}
		s_attrGroupMap = new Dictionary<int, Dictionary<int, TDBattleInfo>>();
		foreach (KeyValuePair<int, TDBattleInfo> item in TDBaseTable<TDBattleInfoTable, TDBattleInfo, int>.GetInstance())
		{
			TDBattleInfo value = item.Value;
			if (value.rowOffset != 0 && value.attrGroup != null && value.attrGroup.Count >= 2)
			{
				int key = value.attrGroup.get_Item(0);
				int key2 = value.attrGroup.get_Item(1);
				if (!s_attrGroupMap.TryGetValue(key, out var value2))
				{
					value2 = new Dictionary<int, TDBattleInfo>();
					s_attrGroupMap.set_Item(key, value2);
				}
				value2.set_Item(key2, value);
			}
		}
	}

	public static bool HasAttrGroup(int battleInfoId)
	{
		TDBattleInfo data = TDBaseTable<TDBattleInfoTable, TDBattleInfo, int>.GetData(battleInfoId, showErrorTips: false);
		if (data.rowOffset != 0 && data.attrGroup != null)
		{
			return data.attrGroup.Count > 0;
		}
		return false;
	}

	public static int GetAttrGroupId(TDBattleInfo tpl)
	{
		if (tpl.attrGroup == null || tpl.attrGroup.Count <= 0)
		{
			return 0;
		}
		return tpl.attrGroup.get_Item(0);
	}

	public static int GetAttrGroupType(TDBattleInfo tpl)
	{
		if (tpl.attrGroup == null || tpl.attrGroup.Count <= 1)
		{
			return 0;
		}
		return tpl.attrGroup.get_Item(1);
	}

	public static Dictionary<int, TDBattleInfo> GetAttrGroupMembers(int battleInfoId)
	{
		EnsureAttrGroupMap();
		TDBattleInfo data = TDBaseTable<TDBattleInfoTable, TDBattleInfo, int>.GetData(battleInfoId, showErrorTips: false);
		if (data.rowOffset == 0 || data.attrGroup == null || data.attrGroup.Count == 0)
		{
			return null;
		}
		int key = data.attrGroup.get_Item(0);
		if (!s_attrGroupMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public static float CalcGroupExtraDisplayValue(TDBattleInfo tpl, float baseValue, Func<TDBattleInfo, float> getMemberAttrValue, bool skipBaseType = true)
	{
		int attrGroupId = GetAttrGroupId(tpl);
		if (attrGroupId == 0 || !HasAttrGroup(attrGroupId))
		{
			return 0f;
		}
		Dictionary<int, TDBattleInfo> attrGroupMembers = GetAttrGroupMembers(attrGroupId);
		if (attrGroupMembers == null || attrGroupMembers.Count == 0)
		{
			return 0f;
		}
		float num = 0f;
		foreach (TDBattleInfo value in attrGroupMembers.Values)
		{
			if (value.rowOffset == 0)
			{
				continue;
			}
			float num2 = getMemberAttrValue(value);
			switch (GetAttrGroupType(value))
			{
			case 1:
				if (!skipBaseType)
				{
					num += num2;
				}
				break;
			case 2:
				if (value.isRatio == 1)
				{
					num2 /= 10000f;
				}
				num += baseValue * num2;
				break;
			case 3:
				num += num2;
				break;
			}
		}
		return num;
	}

	public static int GetPetWeaken(TDBattleInfo tpl)
	{
		if (tpl.rowOffset == 0)
		{
			return 0;
		}
		return tpl.petWeaken;
	}

	public static HashSet<int> GetPetWeakenAttrIds()
	{
		if (s_petWeakenAttrIds != null)
		{
			return s_petWeakenAttrIds;
		}
		s_petWeakenAttrIds = new HashSet<int>();
		foreach (KeyValuePair<int, TDBattleInfo> item in TDBaseTable<TDBattleInfoTable, TDBattleInfo, int>.GetInstance())
		{
			TDBattleInfo value = item.Value;
			if (value.rowOffset != 0 && !value.isObsolete && GetPetWeaken(value) == 1)
			{
				s_petWeakenAttrIds.Add(value.attrVal);
			}
		}
		return s_petWeakenAttrIds;
	}

	public static bool NeedPetWeaken(int attrId)
	{
		return GetPetWeaken(TDBaseTable<TDBattleInfoTable, TDBattleInfo, int>.GetData(attrId, showErrorTips: false)) == 1;
	}

	protected override void ClearExtend()
	{
		s_attrCalculationMetadata = null;
		s_attrGroupMap = null;
		s_groupCache = null;
		s_petWeakenAttrIds = null;
	}

	public static List<int> getAttIdListByShowType(int showType)
	{
		List<(int, int)> list = new List<(int, int)>();
		foreach (KeyValuePair<int, TDBattleInfo> item in TDBaseTable<TDBattleInfoTable, TDBattleInfo, int>.GetInstance())
		{
			TDBattleInfo value = item.Value;
			if (value.rowOffset != 0 && !value.isObsolete && value.showType == showType)
			{
				list.Add((value.sort, value.attrVal));
			}
		}
		list.Sort(((int sort, int attrVal) a, (int sort, int attrVal) b) =>
		{
			int num2 = a.sort.CompareTo(b.sort);
			return (num2 == 0) ? a.attrVal.CompareTo(b.attrVal) : num2;
		});
		List<int> list2 = new List<int>(list.Count);
		for (int num = 0; num < list.Count; num++)
		{
			list2.Add(list.get_Item(num).Item2);
		}
		return list2;
	}

	public static List<int> getAttIdListByShowTypeLvUp()
	{
		List<(int, int)> list = new List<(int, int)>();
		foreach (KeyValuePair<int, TDBattleInfo> item in TDBaseTable<TDBattleInfoTable, TDBattleInfo, int>.GetInstance())
		{
			TDBattleInfo value = item.Value;
			if (value.rowOffset != 0 && !value.isObsolete && value.showTypeLvUp > 0)
			{
				list.Add((value.showTypeLvUp, value.attrVal));
			}
		}
		list.Sort(((int showTypeLvUp, int attrVal) a, (int showTypeLvUp, int attrVal) b) =>
		{
			int num2 = a.showTypeLvUp.CompareTo(b.showTypeLvUp);
			return (num2 == 0) ? a.attrVal.CompareTo(b.attrVal) : num2;
		});
		List<int> list2 = new List<int>(list.Count);
		for (int num = 0; num < list.Count; num++)
		{
			list2.Add(list.get_Item(num).Item2);
		}
		return list2;
	}

	public static string getShowTxt(int id, float value)
	{
		TDBattleInfo data = TDBaseTable<TDBattleInfoTable, TDBattleInfo, int>.GetData(id, showErrorTips: false);
		if (data.rowOffset == 0)
		{
			return Math.Floor(value).ToString(CultureInfo.InvariantCulture);
		}
		if (data.isRatio == 0)
		{
			return Math.Floor(value).ToString(CultureInfo.InvariantCulture);
		}
		return ((float)Math.Floor(value / 10f) / 10f).ToString("F1", CultureInfo.InvariantCulture) + "%";
	}

	public static string getShowTxt(int id, int value)
	{
		return getShowTxt(id, (float)value);
	}

	public static int GetValue(int type, float val)
	{
		if (TDHeroTable.SpecialAttList.Contains(type))
		{
			if (type != 5)
			{
				return (int)Math.Round(val);
			}
			return (int)Math.Floor(val);
		}
		return (int)Math.Round(val);
	}

	protected override TDBattleInfo OnGenData(TDBattleInfo data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(25)
		{
			{ "attrVal", 0 },
			{ "attrID", 1 },
			{ "isRatio", 2 },
			{ "name", 3 },
			{ "attrGroup", 4 },
			{ "infoDesc", 5 },
			{ "icon", 6 },
			{ "iconRogue", 7 },
			{ "showType", 8 },
			{ "sort", 9 },
			{ "showTypeOutside", 10 },
			{ "showTypeLvUp", 11 },
			{ "petShowType", 12 },
			{ "petSort", 13 },
			{ "petWeaken", 14 },
			{ "attrDefault", 15 },
			{ "isCalRatio", 16 },
			{ "useMininumValue", 17 },
			{ "minimumValue", 18 },
			{ "useMaximumValue", 19 },
			{ "maximumValue", 20 },
			{ "pixelEffect", 21 },
			{ "pixelEffectFrame", 22 },
			{ "elementType", 23 },
			{ "isObsolete", 24 }
		};
	}
}
