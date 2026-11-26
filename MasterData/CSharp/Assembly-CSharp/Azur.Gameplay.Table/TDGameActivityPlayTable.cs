using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDGameActivityPlayTable : TDBaseTable<TDGameActivityPlayTable, TDGameActivityPlay, int>
{
	protected override string tableName => "game_activity_play";

	protected override string fingerprint => "d1d8916e962ff2308c47552fd84e6233";

	protected override TDGameActivityPlay OnGenData(TDGameActivityPlay data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(8)
		{
			{ "id", 0 },
			{ "name", 1 },
			{ "activityid", 2 },
			{ "sortId", 3 },
			{ "introduce", 4 },
			{ "dungeonId", 5 },
			{ "taskShow", 6 },
			{ "taskUnlock", 7 }
		};
	}
}
