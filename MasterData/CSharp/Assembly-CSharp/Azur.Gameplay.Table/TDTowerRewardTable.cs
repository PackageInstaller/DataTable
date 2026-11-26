using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDTowerRewardTable : TDBaseTable<TDTowerRewardTable, TDTowerReward, int>
{
	protected override string tableName => "tower_reward";

	protected override string fingerprint => "fb979f95c9cde5d0e2bbd1c4d9d79ddd";

	protected override TDTowerReward OnGenData(TDTowerReward data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(3)
		{
			{ "id", 0 },
			{ "score", 1 },
			{ "reward", 2 }
		};
	}
}
