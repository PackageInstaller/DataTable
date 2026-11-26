using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDTaskStepTable : TDBaseTable<TDTaskStepTable, TDTaskStep, long>
{
	private Dictionary<long, long> m_TaskStepDic = new Dictionary<long, long>();

	private Dictionary<int, List<int>> keyValuePairs = new Dictionary<int, List<int>>();

	protected override string tableName => "task_step";

	protected override string fingerprint => "0aba19a296783280908f651d09df2848";

	public static long GetDataId(int taskId, int nodeId)
	{
		if (TDBaseTable<TDTaskStepTable, TDTaskStep, long>.GetInstance().m_TaskStepDic.Count == 0)
		{
			TDBaseTable<TDTaskStepTable, TDTaskStep, long>.GetInstance().EnsureDataParsed();
		}
		long key = ((long)taskId << 32) | nodeId;
		if (TDBaseTable<TDTaskStepTable, TDTaskStep, long>.GetInstance().m_TaskStepDic.ContainsKey(key))
		{
			return TDBaseTable<TDTaskStepTable, TDTaskStep, long>.GetInstance().m_TaskStepDic.get_Item(key);
		}
		return -1L;
	}

	protected override void ClearExtend()
	{
		m_TaskStepDic.Clear();
	}

	protected override void CompleteRowAdd(TDTaskStep tdData)
	{
		int taskId = tdData.taskId;
		int nodeId = tdData.nodeId;
		long key = ((long)taskId << 32) | nodeId;
		if (!m_TaskStepDic.ContainsKey(key))
		{
			m_TaskStepDic.set_Item(key, tdData.id);
		}
	}

	protected override TDTaskStep OnGenData(TDTaskStep data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(10)
		{
			{ "id", 0 },
			{ "taskId", 1 },
			{ "nodeId", 2 },
			{ "desc", 3 },
			{ "sign", 4 },
			{ "rewardShow", 5 },
			{ "reward", 6 },
			{ "isLimitStep", 7 },
			{ "rewardMain", 8 },
			{ "mutexSpawnerIdList", 9 }
		};
	}
}
