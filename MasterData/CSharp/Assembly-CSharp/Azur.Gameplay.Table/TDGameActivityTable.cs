using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDGameActivityTable : TDBaseTable<TDGameActivityTable, TDGameActivity, int>
{
	protected override string tableName => "game_activity";

	protected override string fingerprint => "ff8521f2287b598888a0d857c570f785";

	protected override TDGameActivity OnGenData(TDGameActivity data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(4)
		{
			{ "id", 0 },
			{ "name", 1 },
			{ "tutorialName", 2 },
			{ "tutorialIcon", 3 }
		};
	}
}
