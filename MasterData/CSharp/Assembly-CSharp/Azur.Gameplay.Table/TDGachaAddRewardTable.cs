using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDGachaAddRewardTable : TDBaseTable<TDGachaAddRewardTable, TDGachaAddReward, int>
{
	protected override string tableName => "gacha_add_reward";

	protected override string fingerprint => "18d48c5deeac8750fc07e7d717c76eb4";

	protected override TDGachaAddReward OnGenData(TDGachaAddReward data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(6)
		{
			{ "id", 0 },
			{ "type", 1 },
			{ "rarity", 2 },
			{ "minCount", 3 },
			{ "maxCount", 4 },
			{ "reward", 5 }
		};
	}
}
