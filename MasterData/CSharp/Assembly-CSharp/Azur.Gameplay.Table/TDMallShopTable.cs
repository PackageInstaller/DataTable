using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDMallShopTable : TDBaseTable<TDMallShopTable, TDMallShop, int>
{
	protected override string tableName => "mall_shop";

	protected override string fingerprint => "97903479f63f3471e36e97d942979332";

	public static int GetShopIdByGoodsId(int goodsId)
	{
		foreach (KeyValuePair<int, TDMallShop> item in TDBaseTable<TDMallShopTable, TDMallShop, int>.GetInstance())
		{
			if (item.Value.goodsList.Contains(goodsId) || item.Value.goodsListPurchase.Contains(goodsId))
			{
				return item.Value.shopId;
			}
		}
		return 0;
	}

	protected override TDMallShop OnGenData(TDMallShop data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(21)
		{
			{ "shopId", 0 },
			{ "shopName", 1 },
			{ "serverMallType", 2 },
			{ "systemUnLockId", 3 },
			{ "gmBlockType", 4 },
			{ "groupId", 5 },
			{ "order", 6 },
			{ "unlockCondition", 7 },
			{ "refreshType", 8 },
			{ "refreshTypeParam", 9 },
			{ "timelimit", 10 },
			{ "goodsList", 11 },
			{ "goodsListPurchase", 12 },
			{ "param", 13 },
			{ "icon", 14 },
			{ "resourceBar", 15 },
			{ "ModulePath", 16 },
			{ "moduleType", 17 },
			{ "tabShowCtrl", 18 },
			{ "fashionType", 19 },
			{ "_note", 20 }
		};
	}
}
