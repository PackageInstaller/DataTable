using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDGameEventsCulEndTable : TDBaseTable<TDGameEventsCulEndTable, TDGameEventsCulEnd, int>
{
	protected override string tableName => "game_events_cul_end";

	protected override string fingerprint => "2369e08b162d9885af2c41fcc82c4afd";

	protected override TDGameEventsCulEnd OnGenData(TDGameEventsCulEnd data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(9)
		{
			{ "endingId", 0 },
			{ "systemId", 1 },
			{ "endingName", 2 },
			{ "trial", 3 },
			{ "endingDesc", 4 },
			{ "endingPic", 5 },
			{ "unlockTime", 6 },
			{ "condition", 7 },
			{ "unlockDesc", 8 }
		};
	}
}
