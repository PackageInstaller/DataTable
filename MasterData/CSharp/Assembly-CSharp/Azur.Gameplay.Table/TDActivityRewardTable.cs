using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDActivityRewardTable : TDBaseTable<TDActivityRewardTable, TDActivityReward, int>
{
	protected override string tableName => "activity_reward";

	protected override string fingerprint => "0e306effd63b7e7f44550c32a7bb427b";

	protected override TDActivityReward OnGenData(TDActivityReward data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(4)
		{
			{ "id", 0 },
			{ "taskType", 1 },
			{ "requireActivity", 2 },
			{ "reward", 3 }
		};
	}
}
