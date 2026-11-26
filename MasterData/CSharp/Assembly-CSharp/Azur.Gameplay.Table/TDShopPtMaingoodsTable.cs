using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDShopPtMaingoodsTable : TDBaseTable<TDShopPtMaingoodsTable, TDShopPtMaingoods, int>
{
	protected override string tableName => "shop_pt_maingoods";

	protected override string fingerprint => "e765cd7df32550422ac1bad19f93141e";

	protected override TDShopPtMaingoods OnGenData(TDShopPtMaingoods data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(6)
		{
			{ "showId", 0 },
			{ "shopGroupId", 1 },
			{ "goodsId", 2 },
			{ "shopId", 3 },
			{ "mainGoodspic", 4 },
			{ "mainGoodstype", 5 }
		};
	}
}
