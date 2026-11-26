using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDIconographyTaskTable : TDBaseTable<TDIconographyTaskTable, TDIconographyTask, int>
{
	protected override string tableName => "iconography_task";

	protected override string fingerprint => "6fb9e5c5fdd3d6ae02c0cc95234b07ae";

	protected override TDIconographyTask OnGenData(TDIconographyTask data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(6)
		{
			{ "id", 0 },
			{ "nextTaskId", 1 },
			{ "taskname", 2 },
			{ "taskdesc", 3 },
			{ "taskAward", 4 },
			{ "taskcondition", 5 }
		};
	}
}
