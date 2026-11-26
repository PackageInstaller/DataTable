using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDGameEventsCulAssistTable : TDBaseTable<TDGameEventsCulAssistTable, TDGameEventsCulAssist, int>
{
	protected override string tableName => "game_events_cul_assist";

	protected override string fingerprint => "f4754959f233d22bef0ed5428502fcf4";

	protected override TDGameEventsCulAssist OnGenData(TDGameEventsCulAssist data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(5)
		{
			{ "assistId", 0 },
			{ "systemId", 1 },
			{ "assisttype", 2 },
			{ "unlockdesc", 3 },
			{ "unlockrule", 4 }
		};
	}
}
