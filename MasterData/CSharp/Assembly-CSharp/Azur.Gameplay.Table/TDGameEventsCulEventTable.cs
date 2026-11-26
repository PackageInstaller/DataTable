using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDGameEventsCulEventTable : TDBaseTable<TDGameEventsCulEventTable, TDGameEventsCulEvent, int>
{
	protected override string tableName => "game_events_cul_event";

	protected override string fingerprint => "c818f24810e8d61adec12a6b42bed20b";

	protected override TDGameEventsCulEvent OnGenData(TDGameEventsCulEvent data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(17)
		{
			{ "id", 0 },
			{ "systemId", 1 },
			{ "eventType", 2 },
			{ "unlockCondition", 3 },
			{ "postype", 4 },
			{ "eventName", 5 },
			{ "heroId", 6 },
			{ "randweight", 7 },
			{ "eventDesc", 8 },
			{ "icon", 9 },
			{ "pic", 10 },
			{ "posX", 11 },
			{ "posY", 12 },
			{ "repeattime", 13 },
			{ "duration", 14 },
			{ "iconName", 15 },
			{ "icontype", 16 }
		};
	}
}
