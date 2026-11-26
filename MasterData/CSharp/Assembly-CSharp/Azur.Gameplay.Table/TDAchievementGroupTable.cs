using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDAchievementGroupTable : TDBaseTable<TDAchievementGroupTable, TDAchievementGroup, int>
{
	protected override string tableName => "achievement_group";

	protected override string fingerprint => "c2234b018d9f8f6ce3100731cb6bccc4";

	protected override void ClearExtend()
	{
	}

	protected override TDAchievementGroup OnGenData(TDAchievementGroup data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(10)
		{
			{ "id", 0 },
			{ "achiName", 1 },
			{ "achiType", 2 },
			{ "achiOrder", 3 },
			{ "achiRes", 4 },
			{ "achiGroupId", 5 },
			{ "achiPage", 6 },
			{ "reward", 7 },
			{ "achiPageWord", 8 },
			{ "achiText", 9 }
		};
	}
}
