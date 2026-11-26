using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDGachaUpRewardTable : TDBaseTable<TDGachaUpRewardTable, TDGachaUpReward, int>
{
	protected override string tableName => "gacha_up_reward";

	protected override string fingerprint => "82e579d752805928bcb674adad667c74";

	protected override TDGachaUpReward OnGenData(TDGachaUpReward data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(4)
		{
			{ "id", 0 },
			{ "upRewardId", 1 },
			{ "upCount", 2 },
			{ "reward", 3 }
		};
	}
}
