using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDTalentRankRewardTable : TDBaseTable<TDTalentRankRewardTable, TDTalentRankReward, int>
{
	protected override string tableName => "talent_rank_reward";

	protected override string fingerprint => "a4946d5acc9d249397d28d2aadd28e7e";

	protected override TDTalentRankReward OnGenData(TDTalentRankReward data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(4)
		{
			{ "id", 0 },
			{ "level", 1 },
			{ "item", 2 },
			{ "icon", 3 }
		};
	}
}
