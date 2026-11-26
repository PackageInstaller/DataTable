using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDGameEventsRewardGroupTable : TDBaseTable<TDGameEventsRewardGroupTable, TDGameEventsRewardGroup, int>
{
	protected override string tableName => "game_events_reward_group";

	protected override string fingerprint => "19fda1bbcd3707ccae2fc93d6a5ac6de";

	protected override TDGameEventsRewardGroup OnGenData(TDGameEventsRewardGroup data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(4)
		{
			{ "id", 0 },
			{ "name", 1 },
			{ "parentid", 2 },
			{ "type", 3 }
		};
	}
}
