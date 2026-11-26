using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDTaskTriggerTable : TDBaseTable<TDTaskTriggerTable, TDTaskTrigger, int>
{
	protected override string tableName => "task_trigger";

	protected override string fingerprint => "d3887914f745a676d566592088bb5a49";

	protected override TDTaskTrigger OnGenData(TDTaskTrigger data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(3)
		{
			{ "Id", 0 },
			{ "triggerCondition", 1 },
			{ "taskId", 2 }
		};
	}
}
