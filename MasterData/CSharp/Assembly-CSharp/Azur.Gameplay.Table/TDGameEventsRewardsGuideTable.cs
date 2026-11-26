using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDGameEventsRewardsGuideTable : TDBaseTable<TDGameEventsRewardsGuideTable, TDGameEventsRewardsGuide, int>
{
	protected override string tableName => "game_events_rewards_guide";

	protected override string fingerprint => "d8b44a6f94b9c236777169c7ae57ab66";

	protected override TDGameEventsRewardsGuide OnGenData(TDGameEventsRewardsGuide data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(15)
		{
			{ "id", 0 },
			{ "name", 1 },
			{ "sort", 2 },
			{ "type", 3 },
			{ "rewardShow", 4 },
			{ "bannerBg", 5 },
			{ "desc", 6 },
			{ "buttonGray", 7 },
			{ "moduleShow", 8 },
			{ "moduleGray", 9 },
			{ "modulelock", 10 },
			{ "timelimit", 11 },
			{ "jump", 12 },
			{ "actId", 13 },
			{ "redDotName", 14 }
		};
	}
}
