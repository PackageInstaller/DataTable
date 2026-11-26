using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDMallShopGroupTable : TDBaseTable<TDMallShopGroupTable, TDMallShopGroup, int>
{
	private static List<int> s_allShopGroupIds;

	protected override string tableName => "mall_shop_group";

	protected override string fingerprint => "8e70d4a3b6b6e50f8d950837877e26ed";

	protected override void ClearExtend()
	{
		s_allShopGroupIds = null;
	}

	public static List<int> GetAllShopGroupIds()
	{
		if (s_allShopGroupIds != null)
		{
			return s_allShopGroupIds;
		}
		List<int> list = new List<int>();
		foreach (KeyValuePair<int, TDMallShopGroup> item in TDBaseTable<TDMallShopGroupTable, TDMallShopGroup, int>.GetInstance())
		{
			list.Add(item.Value.shopGroupId);
		}
		list.Sort((int a, int b) => TDBaseTable<TDMallShopGroupTable, TDMallShopGroup, int>.GetData(a).point.CompareTo(TDBaseTable<TDMallShopGroupTable, TDMallShopGroup, int>.GetData(b).point));
		s_allShopGroupIds = list;
		return s_allShopGroupIds;
	}

	public static List<int> GetShopIdsByGroupId(int shopGroupId)
	{
		TDMallShopGroup data = TDBaseTable<TDMallShopGroupTable, TDMallShopGroup, int>.GetData(shopGroupId, showErrorTips: false);
		if (data.shopList == null || data.shopList.Count == 0)
		{
			return new List<int>();
		}
		List<int> list = new List<int>(data.shopList);
		bool isMall = data.isMall;
		list.Sort((int a, int b) =>
		{
			int order;
			int order2;
			if (isMall)
			{
				order = TDBaseTable<TDMallShopTable, TDMallShop, int>.GetData(a, showErrorTips: false).order;
				order2 = TDBaseTable<TDMallShopTable, TDMallShop, int>.GetData(b, showErrorTips: false).order;
			}
			else
			{
				order = TDBaseTable<TDShopTable, TDShop, int>.GetData(a, showErrorTips: false).order;
				order2 = TDBaseTable<TDShopTable, TDShop, int>.GetData(b, showErrorTips: false).order;
			}
			return order.CompareTo(order2);
		});
		return list;
	}

	public static int GetShopGroupIdByShopId(int shopId)
	{
		if (shopId == 0)
		{
			return 0;
		}
		foreach (int allShopGroupId in GetAllShopGroupIds())
		{
			foreach (int shop in TDBaseTable<TDMallShopGroupTable, TDMallShopGroup, int>.GetData(allShopGroupId).shopList)
			{
				if (shop == shopId)
				{
					return allShopGroupId;
				}
			}
		}
		return 0;
	}

	protected override TDMallShopGroup OnGenData(TDMallShopGroup data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(11)
		{
			{ "shopGroupId", 0 },
			{ "shopGroupName", 1 },
			{ "point", 2 },
			{ "order", 3 },
			{ "shopList", 4 },
			{ "unlockCondition", 5 },
			{ "isMall", 6 },
			{ "shopType", 7 },
			{ "icon", 8 },
			{ "ShowSubTab", 9 },
			{ "_note", 10 }
		};
	}
}
