using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDHomeExchangeSellExtrarewardTable : TDBaseTable<TDHomeExchangeSellExtrarewardTable, TDHomeExchangeSellExtrareward, int>
{
	protected override string tableName => "home_exchange_sell_extrareward";

	protected override string fingerprint => "5e02de0f8baa3986d76011cfa725b1a5";

	protected override TDHomeExchangeSellExtrareward OnGenData(TDHomeExchangeSellExtrareward data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(6)
		{
			{ "RewardLevel", 0 },
			{ "SellNum", 1 },
			{ "ItemReward", 2 },
			{ "YieldIncreases", 3 },
			{ "RewardIcon", 4 },
			{ "TiTiIcon", 5 }
		};
	}
}
