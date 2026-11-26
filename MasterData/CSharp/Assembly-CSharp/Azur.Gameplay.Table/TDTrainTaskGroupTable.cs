using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDTrainTaskGroupTable : TDBaseTable<TDTrainTaskGroupTable, TDTrainTaskGroup, int>
{
	protected override string tableName => "train_task_group";

	protected override string fingerprint => "abba2c6c84a3fe79a1884737683e11ac";

	protected override TDTrainTaskGroup OnGenData(TDTrainTaskGroup data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(4)
		{
			{ "taskId", 0 },
			{ "trainTaskName", 1 },
			{ "groupId", 2 },
			{ "imgPath", 3 }
		};
	}
}
