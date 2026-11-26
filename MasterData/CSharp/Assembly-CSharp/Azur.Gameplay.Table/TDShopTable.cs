using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDShopTable : TDBaseTable<TDShopTable, TDShop, int>
{
	protected override string tableName => "shop";

	protected override string fingerprint => "ae0e42f0cd6cc5fa8370403aea3667e6";

	public static int GetShopIdByGoodsId(int goodsId)
	{
		foreach (KeyValuePair<int, TDShop> item in TDBaseTable<TDShopTable, TDShop, int>.GetInstance())
		{
			if (item.Value.goodsList.Contains(goodsId))
			{
				return item.Value.shopId;
			}
		}
		return 0;
	}

	protected override TDShop OnGenData(TDShop data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(25)
		{
			{ "shopId", 0 },
			{ "shopName", 1 },
			{ "serverMallType", 2 },
			{ "groupId", 3 },
			{ "order", 4 },
			{ "systemUnLockId", 5 },
			{ "unlockCondition", 6 },
			{ "unlockConditionDesc", 7 },
			{ "refreshType", 8 },
			{ "refreshTypeParam", 9 },
			{ "startTime", 10 },
			{ "endTime", 11 },
			{ "duration", 12 },
			{ "timelimit", 13 },
			{ "launchType", 14 },
			{ "goodsList", 15 },
			{ "randomGoodsList", 16 },
			{ "goodsListPurchase", 17 },
			{ "param", 18 },
			{ "icon", 19 },
			{ "commonTabId", 20 },
			{ "resourceBar", 21 },
			{ "ModulePath", 22 },
			{ "moduleType", 23 },
			{ "_note", 24 }
		};
	}
}
