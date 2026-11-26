using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDGameActivityLevelTable : TDBaseTable<TDGameActivityLevelTable, TDGameActivityLevel, int>
{
	protected override string tableName => "game_activity_level";

	protected override string fingerprint => "83f6d58196cf8d4e9af7770cf0fea5c4";

	protected override TDGameActivityLevel OnGenData(TDGameActivityLevel data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(11)
		{
			{ "id", 0 },
			{ "activityid", 1 },
			{ "groupid", 2 },
			{ "difficulty", 3 },
			{ "dungeonId", 4 },
			{ "level", 5 },
			{ "dungeonTarget", 6 },
			{ "trialrole", 7 },
			{ "stamina", 8 },
			{ "taskUnlock", 9 },
			{ "starttimenum", 10 }
		};
	}
}
