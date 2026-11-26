using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDTaskEventTable : TDBaseTable<TDTaskEventTable, TDTaskEvent, int>
{
	protected override string tableName => "task_event";

	protected override string fingerprint => "7ed4517ca49c2e21c8d09876e7faf801";

	protected override TDTaskEvent OnGenData(TDTaskEvent data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(2)
		{
			{ "id", 0 },
			{ "desc", 1 }
		};
	}
}
