using System.Collections.Generic;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;

namespace Azur.Gameplay.Task;

public class TaskComparer : IComparer<int>
{
	private IReadOnlyList<int> m_TaskPriorityList = new List<int>();

	private Dictionary<int, int> m_TaskPriorityDic = new Dictionary<int, int>();

	private readonly TaskCore m_taskCore;

	public TaskComparer(TaskCore taskCore)
	{
		m_taskCore = taskCore;
		if (m_TaskPriorityList == null || m_TaskPriorityList.Count <= 0)
		{
			m_TaskPriorityList = TDGameExtend.listVal(TDGameTable.GetData("TASK_PRIORITY_ORDER"));
			for (int i = 0; i < m_TaskPriorityList.Count; i++)
			{
				m_TaskPriorityDic.set_Item(m_TaskPriorityList.get_Item(i), i + 1);
			}
		}
	}

	public int Compare(int taskIdA, int taskIdB)
	{
		return SortTask(taskIdA, taskIdB);
	}

	private int SortTask(int taskIdA, int taskIdB)
	{
		TDTask data = TDBaseTable<TDTaskTable, TDTask, int>.GetData(taskIdA);
		if (data == null)
		{
			MJLog.LogError("[TaskExec][Comparer] [task表缺少{0}配置]", taskIdA, ELogModule.Task);
			return 0;
		}
		TDTask data2 = TDBaseTable<TDTaskTable, TDTask, int>.GetData(taskIdB);
		if (data2 == null)
		{
			MJLog.LogError("[TaskExec][Comparer] [task表缺少{0}配置]", taskIdB, ELogModule.Task);
			return 0;
		}
		if (data.type == data2.type)
		{
			return data.id.CompareTo(data2.id);
		}
		m_TaskPriorityDic.TryGetValue(data.type, out var value);
		m_TaskPriorityDic.TryGetValue(data2.type, out var value2);
		value = ((value == 0) ? 9999 : value);
		value2 = ((value2 == 0) ? 9999 : value2);
		if (value == value2)
		{
			return data.id.CompareTo(data2.id);
		}
		return value2.CompareTo(value);
	}
}
