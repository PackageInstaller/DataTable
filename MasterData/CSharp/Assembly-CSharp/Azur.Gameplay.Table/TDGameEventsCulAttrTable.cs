using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDGameEventsCulAttrTable : TDBaseTable<TDGameEventsCulAttrTable, TDGameEventsCulAttr, int>
{
	protected override string tableName => "game_events_cul_attr";

	protected override string fingerprint => "62c26fe94ac82f326e71c9410c33b7f8";

	protected override TDGameEventsCulAttr OnGenData(TDGameEventsCulAttr data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(4)
		{
			{ "AttrId", 0 },
			{ "systemId", 1 },
			{ "name", 2 },
			{ "icon", 3 }
		};
	}
}
