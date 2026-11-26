using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDTaskUnusedTable : TDBaseTable<TDTaskUnusedTable, TDTaskUnused, int>
{
	protected override string tableName => "task_unused";

	protected override string fingerprint => "50a06d680e5b0e2c5125e3a542fb97fc";

	protected override TDTaskUnused OnGenData(TDTaskUnused data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(16)
		{
			{ "id", 0 },
			{ "type", 1 },
			{ "tabType", 2 },
			{ "unlockcondition", 3 },
			{ "filter", 4 },
			{ "autoAccept", 5 },
			{ "newShow", 6 },
			{ "canRepeat", 7 },
			{ "name", 8 },
			{ "desc", 9 },
			{ "taskReward", 10 },
			{ "pic", 11 },
			{ "worldShow", 12 },
			{ "mapShow", 13 },
			{ "levelParameter", 14 },
			{ "difficultIndex", 15 }
		};
	}
}
