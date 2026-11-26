using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDGameEventsHeroTrialListTable : TDBaseTable<TDGameEventsHeroTrialListTable, TDGameEventsHeroTrialList, int>
{
	protected override string tableName => "game_events_hero_trial_list";

	protected override string fingerprint => "cc6dd5eea6cfb14ac5593e47076be106";

	protected override TDGameEventsHeroTrialList OnGenData(TDGameEventsHeroTrialList data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(4)
		{
			{ "id", 0 },
			{ "trainTaskId", 1 },
			{ "mainbg", 2 },
			{ "color", 3 }
		};
	}
}
