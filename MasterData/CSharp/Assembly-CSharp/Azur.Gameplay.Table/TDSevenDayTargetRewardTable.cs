using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDSevenDayTargetRewardTable : TDBaseTable<TDSevenDayTargetRewardTable, TDSevenDayTargetReward, int>
{
	protected override string tableName => "seven_day_target_reward";

	protected override string fingerprint => "9d11fcc92509aec890b563c1312bc09a";

	protected override TDSevenDayTargetReward OnGenData(TDSevenDayTargetReward data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(4)
		{
			{ "id", 0 },
			{ "count", 1 },
			{ "reward", 2 },
			{ "showreward", 3 }
		};
	}
}
