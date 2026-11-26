using System.Collections.Generic;
using Lens.Gameplay.UI.Util;

namespace Azur.Gameplay.Table;

public class TDCommonTimelimitItemTable : TDBaseTable<TDCommonTimelimitItemTable, TDCommonTimelimitItem, int>
{
	private static HashSet<int> s_expiredItemIdSet;

	protected override string tableName => "common_timelimit_item";

	protected override string fingerprint => "acac038f6f3534ca145cd04de2a0f4dc";

	private static void EnsureExpiredItemIdSet()
	{
		if (s_expiredItemIdSet != null)
		{
			return;
		}
		HashSet<int> hashSet = new HashSet<int>();
		foreach (KeyValuePair<int, TDCommonTimelimitItem> item in TDBaseTable<TDCommonTimelimitItemTable, TDCommonTimelimitItem, int>.GetInstance())
		{
			TDCommonTimelimitItem value = item.Value;
			if (value.id != 0 && value.itemId > 0)
			{
				hashSet.Add(value.itemId);
			}
		}
		s_expiredItemIdSet = hashSet;
	}

	public static bool IsExpiredItem(int itemId)
	{
		if (itemId <= 0)
		{
			return false;
		}
		EnsureExpiredItemIdSet();
		if (s_expiredItemIdSet != null)
		{
			return s_expiredItemIdSet.Contains(itemId);
		}
		return false;
	}

	public static List<RewardData> GetReward(int id, bool needSort = false, string orderRwdStr = "")
	{
		return GetReward(TDBaseTable<TDCommonTimelimitItemTable, TDCommonTimelimitItem, int>.GetData(id), needSort, orderRwdStr);
	}

	public static List<RewardData> GetReward(TDCommonTimelimitItem tpl, bool needSort = false, string orderRwdStr = "")
	{
		if (tpl.id == 0)
		{
			return new List<RewardData>(0);
		}
		string exchangeItem = tpl.exchangeItem;
		if (string.IsNullOrEmpty(exchangeItem))
		{
			return new List<RewardData>(0);
		}
		return DataUtil.ParseRewardConfig(exchangeItem, needSort, orderRwdStr);
	}

	protected override TDCommonTimelimitItem OnGenData(TDCommonTimelimitItem data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(11)
		{
			{ "id", 0 },
			{ "type", 1 },
			{ "itemId", 2 },
			{ "itemNum", 3 },
			{ "existType", 4 },
			{ "existParam", 5 },
			{ "existParam2", 6 },
			{ "existParam3", 7 },
			{ "exchangeItem", 8 },
			{ "mailId", 9 },
			{ "mailgroudId", 10 }
		};
	}
}
