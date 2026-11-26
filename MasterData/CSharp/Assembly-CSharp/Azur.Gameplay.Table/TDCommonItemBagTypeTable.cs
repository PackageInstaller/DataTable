using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDCommonItemBagTypeTable : TDBaseTable<TDCommonItemBagTypeTable, TDCommonItemBagType, int>
{
	protected override string tableName => "common_item_bag_type";

	protected override string fingerprint => "adb6dfa5cb41332f3ad19298134e35f0";

	public static List<TDCommonItemBagType> GetSortedVisibleBagTypes()
	{
		List<TDCommonItemBagType> list = new List<TDCommonItemBagType>();
		foreach (KeyValuePair<int, TDCommonItemBagType> item in TDBaseTable<TDCommonItemBagTypeTable, TDCommonItemBagType, int>.GetInstance())
		{
			if (item.Value.show == 1)
			{
				list.Add(item.Value);
			}
		}
		list.Sort((TDCommonItemBagType a, TDCommonItemBagType b) => a.order.CompareTo(b.order));
		return list;
	}

	public static int getIdByTabId(int tabId)
	{
		foreach (KeyValuePair<int, TDCommonItemBagType> item in TDBaseTable<TDCommonItemBagTypeTable, TDCommonItemBagType, int>.GetInstance())
		{
			if (item.Value.commonTabId == tabId)
			{
				return item.Value.id;
			}
		}
		return 0;
	}

	public static List<int> getSubTypeById(int id)
	{
		TDCommonItemBagType data = TDBaseTable<TDCommonItemBagTypeTable, TDCommonItemBagType, int>.GetData(id, showErrorTips: false);
		if (data.rowOffset == 0)
		{
			return new List<int>(0);
		}
		return data.subType ?? new List<int>(0);
	}

	protected override TDCommonItemBagType OnGenData(TDCommonItemBagType data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(9)
		{
			{ "id", 0 },
			{ "order", 1 },
			{ "name", 2 },
			{ "show", 3 },
			{ "commonTabId", 4 },
			{ "unlockCondition", 5 },
			{ "subType", 6 },
			{ "sortFilter", 7 },
			{ "nameEn", 8 }
		};
	}
}
