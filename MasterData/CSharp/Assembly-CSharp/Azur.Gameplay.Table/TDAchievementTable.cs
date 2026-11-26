using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDAchievementTable : TDBaseTable<TDAchievementTable, TDAchievement, int>
{
	protected override string tableName => "achievement";

	protected override string fingerprint => "fd923dc43cac8c2d4763b0701a6f85cc";

	protected override void ClearExtend()
	{
	}

	private void GetGroupInfo()
	{
	}

	protected override TDAchievement OnGenData(TDAchievement data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(13)
		{
			{ "id", 0 },
			{ "groupId", 1 },
			{ "achiLevel", 2 },
			{ "achiName", 3 },
			{ "achiDesc", 4 },
			{ "finishCondition", 5 },
			{ "param", 6 },
			{ "nextAchi", 7 },
			{ "firstAchi", 8 },
			{ "reward", 9 },
			{ "achPoint", 10 },
			{ "gcId", 11 },
			{ "ps5Id", 12 }
		};
	}
}
