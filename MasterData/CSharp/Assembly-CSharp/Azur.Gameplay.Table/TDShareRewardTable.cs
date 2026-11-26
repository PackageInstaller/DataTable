using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDShareRewardTable : TDBaseTable<TDShareRewardTable, TDShareReward, int>
{
	protected override string tableName => "share_reward";

	protected override string fingerprint => "4975636569d66e1eb0fee6fd55e4f074";

	protected override TDShareReward OnGenData(TDShareReward data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(3)
		{
			{ "rewardId", 0 },
			{ "rewardType", 1 },
			{ "shareDrop", 2 }
		};
	}
}
