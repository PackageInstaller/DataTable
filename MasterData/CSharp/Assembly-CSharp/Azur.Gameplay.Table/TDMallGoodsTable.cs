using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDMallGoodsTable : TDBaseTable<TDMallGoodsTable, TDMallGoods, int>
{
	protected override string tableName => "mall_goods";

	protected override string fingerprint => "9244b54c80f1f4cb01a5b64c5a6f7636";

	protected override TDMallGoods OnGenData(TDMallGoods data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(25)
		{
			{ "goodsId", 0 },
			{ "item", 1 },
			{ "goodsName", 2 },
			{ "desc", 3 },
			{ "autoOpen", 4 },
			{ "costId", 5 },
			{ "commonCondition", 6 },
			{ "unlockParam", 7 },
			{ "unlockDesc", 8 },
			{ "specialPrice", 9 },
			{ "specialTips", 10 },
			{ "order", 11 },
			{ "refreshType", 12 },
			{ "refreshTypeParam", 13 },
			{ "timelimit", 14 },
			{ "giftType", 15 },
			{ "icon", 16 },
			{ "rarity", 17 },
			{ "goodsNum", 18 },
			{ "limitTxt", 19 },
			{ "disappearType", 20 },
			{ "showCondition", 21 },
			{ "redDots", 22 },
			{ "shiningflashfx", 23 },
			{ "_note", 24 }
		};
	}
}
