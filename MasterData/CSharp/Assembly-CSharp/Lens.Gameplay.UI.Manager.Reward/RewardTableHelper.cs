using System.Collections.Generic;
using Azur.Gameplay.Table;

namespace Lens.Gameplay.UI.Manager.Reward;

public static class RewardTableHelper
{
	private class ItemRewardFormCacheNode
	{
		public int form;

		public Dictionary<int, int> subtypeDict;
	}

	private static Dictionary<int, ItemRewardFormCacheNode> s_itemTypeDict;

	private static bool s_itemRewardFormBuilt;

	public static int? GetReasonFormType(int src, int itemType, int? subType)
	{
		TDReasonItemnumChange data = TDBaseTable<TDReasonItemnumChangeTable, TDReasonItemnumChange, int>.GetData(src, showErrorTips: false);
		if (data.rowOffset == 0)
		{
			return null;
		}
		List<int> itemType2 = data.itemType;
		int num = -1;
		for (int i = 0; i < itemType2.Count; i++)
		{
			if (itemType2.get_Item(i) == itemType)
			{
				num = i;
				break;
			}
		}
		if (num < 0)
		{
			return null;
		}
		if (!subType.HasValue)
		{
			return data.form;
		}
		List<List<int>> itemSubtype = data.itemSubtype;
		if (num >= itemSubtype.Count)
		{
			return null;
		}
		List<int> list = itemSubtype.get_Item(num);
		if (list == null)
		{
			return null;
		}
		for (int j = 0; j < list.Count; j++)
		{
			if (list.get_Item(j) == subType.Value)
			{
				return data.form;
			}
		}
		return null;
	}

	public static int GetItemRewardFormType(int itemType, int? subType)
	{
		BuildItemRewardFormCache();
		if (!s_itemTypeDict.TryGetValue(itemType, out var value))
		{
			return 3;
		}
		if (value.subtypeDict == null || !subType.HasValue)
		{
			return value.form;
		}
		if (value.subtypeDict.TryGetValue(subType.Value, out var value2))
		{
			return value2;
		}
		return value.form;
	}

	public static int? GetShowTypeByTpl(RewardCommonItem item, int srcId)
	{
		int? subType = null;
		if (item.itemtype == 3)
		{
			TDCommonItem data = TDBaseTable<TDCommonItemTable, TDCommonItem, int>.GetData(item.itemid, showErrorTips: false);
			if (data.rowOffset != 0)
			{
				subType = data.type;
			}
		}
		else if (item.itemtype == 10)
		{
			subType = item.itemid;
		}
		int? result = GetReasonFormType(srcId, item.itemtype, subType);
		if (!result.HasValue)
		{
			result = GetItemRewardFormType(item.itemtype, subType);
		}
		return result;
	}

	public static bool IsSoulEssenceValid(int configId)
	{
		TDSoulessence data = TDBaseTable<TDSoulessenceTable, TDSoulessence, int>.GetData(configId, showErrorTips: false);
		if (data.rowOffset == 0)
		{
			return false;
		}
		return data.isValid == 1;
	}

	public static int GetSoulEssenceRarity(int configId)
	{
		TDSoulessence data = TDBaseTable<TDSoulessenceTable, TDSoulessence, int>.GetData(configId, showErrorTips: false);
		if (data.rowOffset == 0)
		{
			return 0;
		}
		return data.rarity;
	}

	private static void BuildItemRewardFormCache()
	{
		if (s_itemRewardFormBuilt)
		{
			return;
		}
		s_itemTypeDict = new Dictionary<int, ItemRewardFormCacheNode>();
		foreach (KeyValuePair<int, TDItemRewardForm> item in TDBaseTable<TDItemRewardFormTable, TDItemRewardForm, int>.GetInstance())
		{
			TDItemRewardForm value = item.Value;
			int type = value.type;
			List<int> subtype = value.subtype;
			int form = value.form;
			if (!s_itemTypeDict.TryGetValue(type, out var value2))
			{
				value2 = new ItemRewardFormCacheNode();
				s_itemTypeDict.set_Item(type, value2);
			}
			if (subtype == null || subtype.Count == 0)
			{
				value2.form = form;
				continue;
			}
			ItemRewardFormCacheNode itemRewardFormCacheNode = value2;
			if (itemRewardFormCacheNode.subtypeDict == null)
			{
				itemRewardFormCacheNode.subtypeDict = new Dictionary<int, int>();
			}
			foreach (int item2 in subtype)
			{
				value2.subtypeDict.set_Item(item2, form);
			}
		}
		s_itemRewardFormBuilt = true;
	}
}
