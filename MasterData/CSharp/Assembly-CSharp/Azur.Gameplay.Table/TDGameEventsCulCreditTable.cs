using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDGameEventsCulCreditTable : TDBaseTable<TDGameEventsCulCreditTable, TDGameEventsCulCredit, int>
{
	protected override string tableName => "game_events_cul_credit";

	protected override string fingerprint => "2f0e91038b491c227c231d250c845aaf";

	protected override TDGameEventsCulCredit OnGenData(TDGameEventsCulCredit data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(3)
		{
			{ "id", 0 },
			{ "eventsid", 1 },
			{ "desc", 2 }
		};
	}
}
