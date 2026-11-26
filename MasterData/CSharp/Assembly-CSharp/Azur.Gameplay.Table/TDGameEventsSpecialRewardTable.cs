using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDGameEventsSpecialRewardTable : TDBaseTable<TDGameEventsSpecialRewardTable, TDGameEventsSpecialReward, int>
{
	protected override string tableName => "game_events_special_reward";

	protected override string fingerprint => "5012053fe00ac8d116f4a9607c2ec742";

	protected override TDGameEventsSpecialReward OnGenData(TDGameEventsSpecialReward data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(9)
		{
			{ "id", 0 },
			{ "groupId", 1 },
			{ "description", 2 },
			{ "reward", 3 },
			{ "rewardShow", 4 },
			{ "finishCondition", 5 },
			{ "para", 6 },
			{ "commonJump", 7 },
			{ "isKeyReward", 8 }
		};
	}
}
