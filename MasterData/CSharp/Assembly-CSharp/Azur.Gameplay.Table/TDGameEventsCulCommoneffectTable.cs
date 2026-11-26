using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDGameEventsCulCommoneffectTable : TDBaseTable<TDGameEventsCulCommoneffectTable, TDGameEventsCulCommoneffect, int>
{
	protected override string tableName => "game_events_cul_commoneffect";

	protected override string fingerprint => "080ead5151dbd981249345f2dd87538d";

	protected override TDGameEventsCulCommoneffect OnGenData(TDGameEventsCulCommoneffect data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(6)
		{
			{ "commoneventid", 0 },
			{ "systemId", 1 },
			{ "triggertimingid", 2 },
			{ "weight", 3 },
			{ "commoneventgroup", 4 },
			{ "triggereffect", 5 }
		};
	}
}
