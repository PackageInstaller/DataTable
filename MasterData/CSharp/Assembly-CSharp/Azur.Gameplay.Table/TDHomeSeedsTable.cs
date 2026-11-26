using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDHomeSeedsTable : TDBaseTable<TDHomeSeedsTable, TDHomeSeeds, int>
{
	private static readonly Dictionary<int, int> s_growTimeCache = new Dictionary<int, int>();

	private static readonly Dictionary<int, int> s_harvestTimeCache = new Dictionary<int, int>();

	private Dictionary<int, int> m_itemIdToSeedIdDict = new Dictionary<int, int>();

	protected override string tableName => "home_seeds";

	protected override string fingerprint => "a1f618d7156a15d1ca16ae96fa54d1de";

	protected override void ClearExtend()
	{
		s_growTimeCache.Clear();
		s_harvestTimeCache.Clear();
		m_itemIdToSeedIdDict.Clear();
	}

	public static int GetGrowTime(int seedId)
	{
		EnsureTimeCache(seedId);
		if (!s_growTimeCache.TryGetValue(seedId, out var value))
		{
			return 0;
		}
		return value;
	}

	public static int GetHarvestTime(int seedId)
	{
		EnsureTimeCache(seedId);
		if (!s_harvestTimeCache.TryGetValue(seedId, out var value))
		{
			return 0;
		}
		return value;
	}

	private static void EnsureTimeCache(int seedId)
	{
		if (s_growTimeCache.ContainsKey(seedId))
		{
			return;
		}
		TDHomeSeeds data = TDBaseTable<TDHomeSeedsTable, TDHomeSeeds, int>.GetData(seedId);
		if (data.id == 0)
		{
			s_growTimeCache.set_Item(seedId, 0);
			s_harvestTimeCache.set_Item(seedId, 0);
			return;
		}
		int num = 0;
		if (data.preHarvestParam != null && data.preHarvestParam.Count > 1)
		{
			num += data.preHarvestParam.get_Item(1);
		}
		s_harvestTimeCache.set_Item(seedId, num);
		if (data.growParam != null)
		{
			foreach (List<int> item in data.growParam)
			{
				if (item != null && item.Count > 1)
				{
					num += item.get_Item(1);
				}
			}
		}
		int num2 = s_harvestTimeCache.get_Item(seedId);
		s_growTimeCache.set_Item(seedId, num - num2);
	}

	private static Dictionary<int, int> GetItemIdToSeedIdDict()
	{
		Dictionary<int, int> itemIdToSeedIdDict = TDBaseTable<TDHomeSeedsTable, TDHomeSeeds, int>.GetInstance().m_itemIdToSeedIdDict;
		if (itemIdToSeedIdDict.Count <= 0)
		{
			List<TDCommonItem> allDataByType = TDCommonItemTable.GetAllDataByType(310);
			for (int i = 0; i < allDataByType.Count; i++)
			{
				TDCommonItem tDCommonItem = allDataByType.get_Item(i);
				TDHomeSeeds data = TDBaseTable<TDHomeSeedsTable, TDHomeSeeds, int>.GetData(tDCommonItem.subId);
				if (data != null)
				{
					itemIdToSeedIdDict.Add(tDCommonItem.id, data.id);
				}
			}
		}
		return itemIdToSeedIdDict;
	}

	public static bool IsSeed(int itemId)
	{
		return GetItemIdToSeedIdDict().ContainsKey(itemId);
	}

	public static TDHomeSeeds GetConfigByItemId(int itemId)
	{
		Dictionary<int, int> itemIdToSeedIdDict = GetItemIdToSeedIdDict();
		return TDBaseTable<TDHomeSeedsTable, TDHomeSeeds, int>.GetData(itemIdToSeedIdDict.ContainsKey(itemId) ? itemIdToSeedIdDict.get_Item(itemId) : 0);
	}

	public static bool IsSeedSizeSatisfied(int itemId)
	{
		TDHomeSeeds configByItemId = GetConfigByItemId(itemId);
		if (configByItemId == null)
		{
			return false;
		}
		List<int> homeItemSize = configByItemId.homeItemSize;
		if (homeItemSize != null && homeItemSize.Count == 2 && homeItemSize.get_Item(0) <= 2)
		{
			return homeItemSize.get_Item(1) <= 2;
		}
		return false;
	}

	protected override TDHomeSeeds OnGenData(TDHomeSeeds data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(34)
		{
			{ "id", 0 },
			{ "fieldType", 1 },
			{ "cropType", 2 },
			{ "cropName", 3 },
			{ "cropStar", 4 },
			{ "nextLevelSeedId", 5 },
			{ "cropID", 6 },
			{ "cropUnlockCondition", 7 },
			{ "upgradeCondition", 8 },
			{ "harvestType", 9 },
			{ "numShow", 10 },
			{ "dropType", 11 },
			{ "corpUpgrade", 12 },
			{ "homeDropId", 13 },
			{ "homeDropId_exp", 14 },
			{ "upgrade", 15 },
			{ "harvestUpgrade", 16 },
			{ "harvestSurprise", 17 },
			{ "harvestSurprise_exp", 18 },
			{ "cancelWithdraw", 19 },
			{ "homeDropSeedId", 20 },
			{ "homeDropNextSeedId", 21 },
			{ "needWater", 22 },
			{ "needWaterCycle", 23 },
			{ "technologyExpSow", 24 },
			{ "technologyExp", 25 },
			{ "dropPath", 26 },
			{ "dropOffset", 27 },
			{ "homeItemSize", 28 },
			{ "seedParam", 29 },
			{ "growParam", 30 },
			{ "preHarvestParam", 31 },
			{ "harvestParam", 32 },
			{ "goldHarvestParam", 33 }
		};
	}
}
