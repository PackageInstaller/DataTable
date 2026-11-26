using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDJourneyPointRewardTable : TDBaseTable<TDJourneyPointRewardTable, TDJourneyPointReward, int>
{
	protected override string tableName => "journey_point_reward";

	protected override string fingerprint => "88bda84daa49a5df64a41ecc05b42773";

	protected override TDJourneyPointReward OnGenData(TDJourneyPointReward data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(5)
		{
			{ "id", 0 },
			{ "point", 1 },
			{ "isBigReward", 2 },
			{ "reward", 3 },
			{ "rewardShow", 4 }
		};
	}
}
