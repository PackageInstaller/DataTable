using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDMallRechargeDiamondTable : TDBaseTable<TDMallRechargeDiamondTable, TDMallRechargeDiamond, int>
{
	protected override string tableName => "mall_recharge_diamond";

	protected override string fingerprint => "3174029440db04fa406d6bfdbba859fc";

	protected override TDMallRechargeDiamond OnGenData(TDMallRechargeDiamond data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(14)
		{
			{ "purchaseSdkID", 0 },
			{ "goodsName", 1 },
			{ "rechargeDiamondNum", 2 },
			{ "firstRechargeBonus", 3 },
			{ "rechargeBonus", 4 },
			{ "order", 5 },
			{ "firstspecialTips", 6 },
			{ "specialTips", 7 },
			{ "icon", 8 },
			{ "iconSpine", 9 },
			{ "hoverAudio", 10 },
			{ "rarity", 11 },
			{ "resetTimeStamp", 12 },
			{ "_note", 13 }
		};
	}
}
