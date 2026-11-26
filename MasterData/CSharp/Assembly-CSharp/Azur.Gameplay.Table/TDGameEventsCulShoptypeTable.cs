using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDGameEventsCulShoptypeTable : TDBaseTable<TDGameEventsCulShoptypeTable, TDGameEventsCulShoptype, int>
{
	protected override string tableName => "game_events_cul_shoptype";

	protected override string fingerprint => "02d2b54d5e1d3776e6a83ab1d50210b2";

	protected override TDGameEventsCulShoptype OnGenData(TDGameEventsCulShoptype data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(8)
		{
			{ "id", 0 },
			{ "name", 1 },
			{ "systemId", 2 },
			{ "type", 3 },
			{ "iscredit", 4 },
			{ "introductionid", 5 },
			{ "maxcount", 6 },
			{ "icon", 7 }
		};
	}
}
