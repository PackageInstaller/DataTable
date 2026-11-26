using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDGameEventsCultServerrankTable : TDBaseTable<TDGameEventsCultServerrankTable, TDGameEventsCultServerrank, int>
{
	protected override string tableName => "game_events_cult_serverrank";

	protected override string fingerprint => "4871f8838c6f6129c1b91bffc65cc70c";

	protected override TDGameEventsCultServerrank OnGenData(TDGameEventsCultServerrank data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(5)
		{
			{ "id", 0 },
			{ "gameeventid", 1 },
			{ "needscore", 2 },
			{ "predictpercent", 3 },
			{ "isrank", 4 }
		};
	}
}
