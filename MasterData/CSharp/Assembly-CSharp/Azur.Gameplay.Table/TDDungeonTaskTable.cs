using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDDungeonTaskTable : TDBaseTable<TDDungeonTaskTable, TDDungeonTask, int>
{
	protected override string tableName => "dungeon_task";

	protected override string fingerprint => "048be3e7d269f4fd259d100d38b828ad";

	protected override void ClearExtend()
	{
	}

	public static bool TryGetDungeonTask(int dungeonId, out TDDungeonTask dungeonTask)
	{
		dungeonTask = TDBaseTable<TDDungeonTaskTable, TDDungeonTask, int>.GetData(dungeonId);
		return dungeonTask != null;
	}

	public static List<int> GetTaskIds(int dungeonId)
	{
		TDDungeonTask data = TDBaseTable<TDDungeonTaskTable, TDDungeonTask, int>.GetData(dungeonId);
		if (!(data == null))
		{
			return data.taskIds;
		}
		return null;
	}

	public static List<int> GetTaskTeleportIds(int dungeonId)
	{
		TDDungeonTask data = TDBaseTable<TDDungeonTaskTable, TDDungeonTask, int>.GetData(dungeonId);
		if (!(data == null))
		{
			return data.taskTeleportIds;
		}
		return null;
	}

	public static int GetTaskTeleportId(int dungeonId, int taskIndex)
	{
		List<int> taskTeleportIds = GetTaskTeleportIds(dungeonId);
		if (taskTeleportIds == null || taskIndex < 0 || taskIndex >= taskTeleportIds.Count)
		{
			return 0;
		}
		return taskTeleportIds.get_Item(taskIndex);
	}

	protected override TDDungeonTask OnGenData(TDDungeonTask data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(5)
		{
			{ "dungeonId", 0 },
			{ "taskIds", 1 },
			{ "taskTeleportIds", 2 },
			{ "autoExit", 3 },
			{ "disableSaveTip", 4 }
		};
	}
}
