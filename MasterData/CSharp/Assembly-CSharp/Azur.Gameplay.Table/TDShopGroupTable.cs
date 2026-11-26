using System.Collections.Generic;
using Lens.Gameplay.UI;
using Lens.Gameplay.UI.Shop;

namespace Azur.Gameplay.Table;

public class TDShopGroupTable : TDBaseTable<TDShopGroupTable, TDShopGroup, int>
{
	private static List<int> s_allShopGroupIds;

	private static List<int> s_allHomeShopGroupIds;

	protected override string tableName => "shop_group";

	protected override string fingerprint => "fd4cd83ae9a0266b4aa539a50726270a";

	protected override void ClearExtend()
	{
		s_allShopGroupIds = null;
		s_allHomeShopGroupIds = null;
	}

	public static List<int> GetAllShopGroupIds()
	{
		if (s_allShopGroupIds != null)
		{
			return s_allShopGroupIds;
		}
		List<int> list = new List<int>();
		foreach (KeyValuePair<int, TDShopGroup> item in TDBaseTable<TDShopGroupTable, TDShopGroup, int>.GetInstance())
		{
			if (item.Value.isMall)
			{
				list.Add(item.Value.shopGroupId);
			}
		}
		list.Sort((int a, int b) => TDBaseTable<TDShopGroupTable, TDShopGroup, int>.GetData(a).point.CompareTo(TDBaseTable<TDShopGroupTable, TDShopGroup, int>.GetData(b).point));
		s_allShopGroupIds = list;
		return s_allShopGroupIds;
	}

	public static List<int> GetShopIdsByGroupId(int shopGroupId)
	{
		TDShopGroup data = TDBaseTable<TDShopGroupTable, TDShopGroup, int>.GetData(shopGroupId, showErrorTips: false);
		if (data.shopList == null || data.shopList.Count == 0)
		{
			return new List<int>();
		}
		List<int> list = new List<int>(data.shopList);
		list.Sort((int a, int b) =>
		{
			int order = TDBaseTable<TDShopTable, TDShop, int>.GetData(a, showErrorTips: false).order;
			int order2 = TDBaseTable<TDShopTable, TDShop, int>.GetData(b, showErrorTips: false).order;
			return order.CompareTo(order2);
		});
		return list;
	}

	public static List<int> GetHomeShopGroupIds()
	{
		if (s_allHomeShopGroupIds != null)
		{
			return s_allHomeShopGroupIds;
		}
		List<int> list = new List<int>();
		int homeShopType = StoreManager.GetStore<ShopStore>().GetHomeShopType();
		foreach (KeyValuePair<int, TDShopGroup> item in TDBaseTable<TDShopGroupTable, TDShopGroup, int>.GetInstance())
		{
			if (!item.Value.isMall && item.Value.shopType == homeShopType)
			{
				list.Add(item.Value.shopGroupId);
			}
		}
		list.Sort((int a, int b) => TDBaseTable<TDShopGroupTable, TDShopGroup, int>.GetData(a).order.CompareTo(TDBaseTable<TDShopGroupTable, TDShopGroup, int>.GetData(b).order));
		s_allHomeShopGroupIds = list;
		return s_allHomeShopGroupIds;
	}

	protected override TDShopGroup OnGenData(TDShopGroup data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(12)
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
			{ "npcShopIcon", 9 },
			{ "npcParam", 10 },
			{ "_note", 11 }
		};
	}
}
