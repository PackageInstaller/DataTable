using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld.Config;
using Lens.Gameplay.UI.Util;

namespace Azur.Gameplay.Table;

public class TDCommonItemTable : TDBaseTable<TDCommonItemTable, TDCommonItem, int>
{
	private List<TDCommonItem> m_AllDataList;

	private static List<TDCommonItem> m_AllFixAndSelectGiftList;

	private Dictionary<int, List<RewardData>> m_GiftBagRewardCache;

	protected override string tableName => "common_item";

	protected override string fingerprint => "9a5eb2caf633948b3db68bbdea40509d";

	protected override void ClearExtend()
	{
		m_AllDataList?.Clear();
		m_AllFixAndSelectGiftList?.Clear();
		m_GiftBagRewardCache?.Clear();
	}

	public static List<int> GetWay(int id)
	{
		return ReviewModeTableHelper.GetIntList(3, "way", TDBaseTable<TDCommonItemTable, TDCommonItem, int>.GetData(id).way);
	}

	public static List<LangString> GetWayDesc(int id)
	{
		return ReviewModeTableHelper.GetLangList(3, "wayDesc", TDBaseTable<TDCommonItemTable, TDCommonItem, int>.GetData(id).wayDesc);
	}

	public static List<RewardData> GetGiftBagRewardList(int id, string rewardConfig)
	{
		TDCommonItemTable instance = TDBaseTable<TDCommonItemTable, TDCommonItem, int>.GetInstance();
		TDCommonItemTable tDCommonItemTable = instance;
		if (tDCommonItemTable.m_GiftBagRewardCache == null)
		{
			tDCommonItemTable.m_GiftBagRewardCache = new Dictionary<int, List<RewardData>>();
		}
		if (instance.m_GiftBagRewardCache.TryGetValue(id, out var value))
		{
			return value;
		}
		value = DataUtil.ParseRewardConfig(rewardConfig);
		instance.m_GiftBagRewardCache.set_Item(id, value);
		return value;
	}

	public static List<TDCommonItem> GetAllData()
	{
		TDBaseTable<TDCommonItemTable, TDCommonItem, int>.GetInstance().TryInit();
		return TDBaseTable<TDCommonItemTable, TDCommonItem, int>.GetInstance().m_AllDataList;
	}

	private void TryInit()
	{
		List<TDCommonItem> allDataList = m_AllDataList;
		if (allDataList != null && allDataList.Count > 0)
		{
			return;
		}
		m_AllDataList = new List<TDCommonItem>(count);
		using TableEnumerator tableEnumerator = GetEnumerator();
		while (tableEnumerator.MoveNext())
		{
			KeyValuePair<int, TDCommonItem> current = tableEnumerator.Current;
			m_AllDataList.Add(current.Value);
		}
	}

	public static List<TDCommonItem> GetAllDataByType(int type)
	{
		List<TDCommonItem> list = new List<TDCommonItem>();
		foreach (TDCommonItem allDatum in GetAllData())
		{
			if (allDatum.type == type)
			{
				list.Add(allDatum);
			}
		}
		return list;
	}

	public static List<TDCommonItem> GetAllDataByTypes(int[] types)
	{
		List<TDCommonItem> list = new List<TDCommonItem>();
		foreach (TDCommonItem allDatum in GetAllData())
		{
			for (int i = 0; i < types.Length; i++)
			{
				if (types[i] == allDatum.type)
				{
					list.Add(allDatum);
				}
			}
		}
		return list;
	}

	public static List<TDCommonItem> OnGetAllFixAndSelectGiftList()
	{
		List<TDCommonItem> allFixAndSelectGiftList = m_AllFixAndSelectGiftList;
		if (allFixAndSelectGiftList != null && allFixAndSelectGiftList.Count > 0)
		{
			return m_AllFixAndSelectGiftList;
		}
		m_AllFixAndSelectGiftList = GetAllDataByType(6);
		m_AllFixAndSelectGiftList.Sort((TDCommonItem a, TDCommonItem b) => (a.rarity == b.rarity) ? a.id.CompareTo(b.id) : a.rarity.CompareTo(b.rarity));
		List<TDCommonItem> allDataByType = GetAllDataByType(7);
		allDataByType.Sort((TDCommonItem a, TDCommonItem b) => (a.rarity == b.rarity) ? a.id.CompareTo(b.id) : a.rarity.CompareTo(b.rarity));
		foreach (TDCommonItem item in allDataByType)
		{
			m_AllFixAndSelectGiftList.Add(item);
		}
		return m_AllFixAndSelectGiftList;
	}

	protected override TDCommonItem OnGenData(TDCommonItem data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(26)
		{
			{ "id", 0 },
			{ "name", 1 },
			{ "desc", 2 },
			{ "specialDesc", 3 },
			{ "icon", 4 },
			{ "filterIcon", 5 },
			{ "rarity", 6 },
			{ "itemGrade", 7 },
			{ "type", 8 },
			{ "showNum", 9 },
			{ "tag", 10 },
			{ "maxNum", 11 },
			{ "stackNum", 12 },
			{ "useType", 13 },
			{ "bagType", 14 },
			{ "subType", 15 },
			{ "giftBagReward", 16 },
			{ "useFunction", 17 },
			{ "subId", 18 },
			{ "rouletteType", 19 },
			{ "rouletteTab", 20 },
			{ "way", 21 },
			{ "wayDesc", 22 },
			{ "wayMaterialFill", 23 },
			{ "isQuickBar", 24 },
			{ "EffectType", 25 }
		};
	}
}
