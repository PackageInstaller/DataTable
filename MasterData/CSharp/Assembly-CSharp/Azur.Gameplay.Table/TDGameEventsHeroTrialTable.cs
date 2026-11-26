using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDGameEventsHeroTrialTable : TDBaseTable<TDGameEventsHeroTrialTable, TDGameEventsHeroTrial, int>
{
	protected override string tableName => "game_events_hero_trial";

	protected override string fingerprint => "852c7dda79fbdcbd4e6ae97317b5b0cc";

	protected override TDGameEventsHeroTrial OnGenData(TDGameEventsHeroTrial data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(5)
		{
			{ "id", 0 },
			{ "listId", 1 },
			{ "gachalist", 2 },
			{ "reward", 3 },
			{ "prefab", 4 }
		};
	}
}
