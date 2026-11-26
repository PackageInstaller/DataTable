using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDTaskRandomgroupTable : TDBaseTable<TDTaskRandomgroupTable, TDTaskRandomgroup, int>
{
	private struct RandomTaskAreaInfo
	{
		public List<int> tasks;
	}

	private Dictionary<int, RandomTaskAreaInfo> Areas = new Dictionary<int, RandomTaskAreaInfo>();

	private Dictionary<int, int> Task2AreaMap = new Dictionary<int, int>();

	protected override string tableName => "task_randomgroup";

	protected override string fingerprint => "43bd73b089ef8fa495aa1cc055388065";

	protected override void ClearExtend()
	{
	}

	protected override void CompleteRowAdd(TDTaskRandomgroup tdData)
	{
		if (!Areas.ContainsKey(tdData.groupId))
		{
			Areas.set_Item(tdData.groupId, new RandomTaskAreaInfo
			{
				tasks = new List<int>()
			});
		}
		Areas.get_Item(tdData.groupId).tasks.Add(tdData.taskid);
		Task2AreaMap.set_Item(tdData.taskid, tdData.groupId);
	}

	public static int GetTaskGroupId(int taskId)
	{
		TDBaseTable<TDTaskRandomgroupTable, TDTaskRandomgroup, int>.GetInstance().EnsureDataParsed();
		if (TDBaseTable<TDTaskRandomgroupTable, TDTaskRandomgroup, int>.GetInstance().Task2AreaMap.TryGetValue(taskId, out var value))
		{
			return value;
		}
		return -1;
	}

	public static bool HasGroupId(int groupId)
	{
		TDTaskRandomgroupTable instance = TDBaseTable<TDTaskRandomgroupTable, TDTaskRandomgroup, int>.GetInstance();
		instance.EnsureDataParsed();
		return instance.Areas.ContainsKey(groupId);
	}

	protected override TDTaskRandomgroup OnGenData(TDTaskRandomgroup data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(8)
		{
			{ "id", 0 },
			{ "groupId", 1 },
			{ "cityId", 2 },
			{ "position", 3 },
			{ "checkarea", 4 },
			{ "randomnum", 5 },
			{ "taskid", 6 },
			{ "taskrandom", 7 }
		};
	}
}
