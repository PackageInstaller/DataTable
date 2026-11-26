using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDRogueRewardTable : TDBaseTable<TDRogueRewardTable, TDRogueReward, int>
{
	protected override string tableName => "rogue_reward";

	protected override string fingerprint => "ccbac2a86a7f6c75df15847edd513d58";

	protected override TDRogueReward OnGenData(TDRogueReward data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(7)
		{
			{ "id", 0 },
			{ "rewardGroupId", 1 },
			{ "difficulty", 2 },
			{ "rewardDisplay", 3 },
			{ "rewardDisplayShow", 4 },
			{ "firstPassReward", 5 },
			{ "difficultygather", 6 }
		};
	}
}
