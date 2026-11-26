using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDGameEventIntegralTable : TDBaseTable<TDGameEventIntegralTable, TDGameEventIntegral, int>
{
	protected override string tableName => "game_event_integral";

	protected override string fingerprint => "172b159c7a6bc483caa7ff9aa10d2243";

	protected override TDGameEventIntegral OnGenData(TDGameEventIntegral data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(7)
		{
			{ "id", 0 },
			{ "eventid", 1 },
			{ "name", 2 },
			{ "_note", 3 },
			{ "currencyid", 4 },
			{ "daynum", 5 },
			{ "intelgralmax", 6 }
		};
	}
}
