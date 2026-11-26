using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDGameEventsCulShopTable : TDBaseTable<TDGameEventsCulShopTable, TDGameEventsCulShop, int>
{
	protected override string tableName => "game_events_cul_shop";

	protected override string fingerprint => "381fe90331ecc2e41cce41b86363ffdd";

	protected override TDGameEventsCulShop OnGenData(TDGameEventsCulShop data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(14)
		{
			{ "id", 0 },
			{ "name", 1 },
			{ "desc", 2 },
			{ "icon", 3 },
			{ "typeicon", 4 },
			{ "systemId", 5 },
			{ "staringId", 6 },
			{ "type", 7 },
			{ "order", 8 },
			{ "goodstype", 9 },
			{ "cost", 10 },
			{ "debt", 11 },
			{ "latesttime", 12 },
			{ "duration", 13 }
		};
	}
}
