using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDGameEventsSubitemTable : TDBaseTable<TDGameEventsSubitemTable, TDGameEventsSubitem, int>
{
	protected override string tableName => "game_events_subitem";

	protected override string fingerprint => "edbc75da41e972262fb4c519924f2d05";

	protected override TDGameEventsSubitem OnGenData(TDGameEventsSubitem data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(7)
		{
			{ "id", 0 },
			{ "groupId", 1 },
			{ "name", 2 },
			{ "desc", 3 },
			{ "subItem", 4 },
			{ "reward", 5 },
			{ "unlockTime", 6 }
		};
	}
}
