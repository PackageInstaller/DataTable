using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDAchievementAwardTable : TDBaseTable<TDAchievementAwardTable, TDAchievementAward, int>
{
	protected override string tableName => "achievement_award";

	protected override string fingerprint => "a75a0425d9f934ce055e9fcf0d9eaf4e";

	protected override void ClearExtend()
	{
	}

	protected override TDAchievementAward OnGenData(TDAchievementAward data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(3)
		{
			{ "id", 0 },
			{ "achiPoint", 1 },
			{ "reward", 2 }
		};
	}
}
