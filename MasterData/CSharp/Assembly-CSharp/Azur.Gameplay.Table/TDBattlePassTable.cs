using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDBattlePassTable : TDBaseTable<TDBattlePassTable, TDBattlePass, int>
{
	protected override string tableName => "battle_pass";

	protected override string fingerprint => "ddc9f2f47fc66223d13565a62abb2776";

	protected override TDBattlePass OnGenData(TDBattlePass data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(24)
		{
			{ "id", 0 },
			{ "commonName", 1 },
			{ "advancedName", 2 },
			{ "advancedRewardShow", 3 },
			{ "luxuryName", 4 },
			{ "luxuryDesc", 5 },
			{ "advancedReward", 6 },
			{ "luxuryReward", 7 },
			{ "importantReward", 8 },
			{ "luxuryLevelReward", 9 },
			{ "startTime", 10 },
			{ "endTime", 11 },
			{ "rewardId", 12 },
			{ "taskIdDay", 13 },
			{ "taskIdWeek", 14 },
			{ "taskIdForever", 15 },
			{ "resourceId", 16 },
			{ "shorttermTip", 17 },
			{ "video", 18 },
			{ "advancedSdkId", 19 },
			{ "luxurySdkId", 20 },
			{ "upgradeSdkId", 21 },
			{ "upgradeName", 22 },
			{ "EmailID", 23 }
		};
	}
}
