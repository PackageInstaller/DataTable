using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDGameEventsFollowGroupTable : TDBaseTable<TDGameEventsFollowGroupTable, TDGameEventsFollowGroup, int>
{
	protected override string tableName => "game_events_follow_group";

	protected override string fingerprint => "f24182fd68deaa3028af00265f66d1f5";

	protected override TDGameEventsFollowGroup OnGenData(TDGameEventsFollowGroup data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(3)
		{
			{ "id", 0 },
			{ "showType", 1 },
			{ "followReward", 2 }
		};
	}
}
