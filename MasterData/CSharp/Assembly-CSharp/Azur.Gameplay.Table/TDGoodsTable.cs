using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDGoodsTable : TDBaseTable<TDGoodsTable, TDGoods, int>
{
	protected override string tableName => "goods";

	protected override string fingerprint => "cb7cf26a75f2f8e94a14d1e9222a7889";

	protected override TDGoods OnGenData(TDGoods data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(31)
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
			{ "recommend", 9 },
			{ "specialPrice", 10 },
			{ "specialTips", 11 },
			{ "order", 12 },
			{ "refreshType", 13 },
			{ "refreshTypeParam", 14 },
			{ "monthlyRefreshFirstSkip", 15 },
			{ "startTime", 16 },
			{ "endTime", 17 },
			{ "duration", 18 },
			{ "timelimit", 19 },
			{ "launchType", 20 },
			{ "icon", 21 },
			{ "rarity", 22 },
			{ "goodsNum", 23 },
			{ "limitTxt", 24 },
			{ "disappearType", 25 },
			{ "showCondition", 26 },
			{ "redDots", 27 },
			{ "shiningflashfx", 28 },
			{ "isDelete", 29 },
			{ "_note", 30 }
		};
	}
}
