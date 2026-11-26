using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.Units.World;
using Azur.Gameplay.World.Proxy;
using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.Task;

public class TaskGetStaticDataHandler : TaskBaseHandle
{
	private Dictionary<int, TaskNodeTransposData> m_TempTransferData = new Dictionary<int, TaskNodeTransposData>();

	private Dictionary<int, int> m_TempNodeData = new Dictionary<int, int>();

	private List<int> m_TaskKiboTransferData = new List<int>();

	private List<long> m_TaskHasSpecialNpcData = new List<long>();

	public bool GetTaskTransferPointId(ref int pointId)
	{
		ETranslateLoadingType loadingType = ETranslateLoadingType.Default;
		return GetTaskTransferData(ref pointId, ref loadingType);
	}

	public bool GetTaskTransferData(ref int pointId, ref ETranslateLoadingType loadingType)
	{
		if (!GetMetaData(out var metaData, out var group))
		{
			_ = m_taskStore.highestPriorityTraceTask;
			return false;
		}
		if (metaData.otherData == null || metaData.otherData.Count == 0)
		{
			return false;
		}
		List<int> taskExecuteNodeIdList = group.GetTaskExecuteNodeIdList();
		m_TempTransferData.Clear();
		for (int i = 0; i < metaData.otherData.Count; i++)
		{
			if (metaData.otherData.get_Item(i).dataStaticType != 540020 || !(metaData.otherData.get_Item(i) is TaskNodeTransposData { taskKeepList: not null } taskNodeTransposData))
			{
				continue;
			}
			for (int j = 0; j < taskNodeTransposData.taskKeepList.Count; j++)
			{
				int num = taskNodeTransposData.taskKeepList.get_Item(j);
				if (m_TempTransferData.ContainsKey(num))
				{
					MJLog.LogError("[TaskExec][Data] 配置错误! 这个节点已经存在了跳转, 清检查任务配置! 任务Id:{0} 检查节点Id:{1} 存在冗余配置!", group.taskId, num, ELogModule.Task);
				}
				else
				{
					m_TempTransferData.set_Item(num, taskNodeTransposData);
				}
			}
		}
		bool flag = false;
		for (int k = 0; k < taskExecuteNodeIdList.Count; k++)
		{
			if (m_TempTransferData.TryGetValue(taskExecuteNodeIdList.get_Item(k), out var value))
			{
				pointId = value.transPoint;
				loadingType = (ETranslateLoadingType)value.showType;
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			return false;
		}
		TDWorldBorthpos data = TDBaseTable<TDWorldBorthposTable, TDWorldBorthpos, int>.GetData(pointId);
		if (data == null)
		{
			MJLog.LogError("[TaskExec][Data] 配置错误! 这个任务要传送的传送点不存在! 任务Id:{0} 传送点Id:{1}", group.taskId, group.taskId, ELogModule.Task);
			return false;
		}
		if (data.cityId != AzurWorld.Instance.CurWorldId)
		{
			return false;
		}
		return true;
	}

	public int GetStaticCoverStoryId(int worldMapId)
	{
		if (!GetMetaData(out var metaData, out var group))
		{
			_ = m_taskStore.highestPriorityTraceTask;
			return 0;
		}
		if (metaData.otherData == null || metaData.otherData.Count == 0)
		{
			return 0;
		}
		List<int> taskExecuteNodeIdList = group.GetTaskExecuteNodeIdList();
		m_TempNodeData.Clear();
		for (int i = 0; i < taskExecuteNodeIdList.Count; i++)
		{
			m_TempNodeData.set_Item(taskExecuteNodeIdList.get_Item(i), 0);
		}
		for (int j = 0; j < metaData.otherData.Count; j++)
		{
			if (metaData.otherData.get_Item(j).dataStaticType != 540040 || !(metaData.otherData.get_Item(j) is TaskNodeNPCTalkData { taskKeepList: not null } taskNodeNPCTalkData))
			{
				continue;
			}
			bool flag = false;
			for (int k = 0; k < taskNodeNPCTalkData.taskKeepList.Count; k++)
			{
				int key = taskNodeNPCTalkData.taskKeepList.get_Item(k);
				if (m_TempNodeData.ContainsKey(key))
				{
					flag = true;
					break;
				}
			}
			if (!flag || taskNodeNPCTalkData.coverDatas == null)
			{
				continue;
			}
			for (int l = 0; l < taskNodeNPCTalkData.coverDatas.Count; l++)
			{
				TaskValueTuple taskValueTuple = taskNodeNPCTalkData.coverDatas.get_Item(l);
				if (taskValueTuple.argKey1 == worldMapId && taskValueTuple.argKey2 == AzurWorld.Instance.CurWorldId)
				{
					return taskValueTuple.argKey3;
				}
			}
		}
		return 0;
	}

	public bool GetTaskKiboTransferState()
	{
		return m_TaskKiboTransferData.Count > 0;
	}

	public bool GetTaskHasSpecialNpcState()
	{
		return m_TaskHasSpecialNpcData.Count > 0;
	}

	public void SetTaskHasSpecialNpcHide()
	{
		foreach (long taskHasSpecialNpcDatum in m_TaskHasSpecialNpcData)
		{
			if (AzurWorld.TaskMgr.GetTaskObjectByTaskNpcCreateId(taskHasSpecialNpcDatum) is TaskNpcObject taskNpcObject && taskNpcObject.GetTaskWorldUnit() is BreakableItem breakableItem)
			{
				breakableItem.SetObjActive(active: false);
			}
		}
	}

	private void OnTaskKiboTransfer(ETaskEvent id, VarList args)
	{
		if (args != null)
		{
			int item = args.GetInt(0);
			if (!args.GetBool(1))
			{
				m_TaskKiboTransferData.Remove(item);
			}
			else if (!m_TaskKiboTransferData.Contains(item))
			{
				m_TaskKiboTransferData.Add(item);
			}
		}
	}

	private void OnTaskServerTaskDeleteSync(ETaskEvent id, VarList args)
	{
		if (args != null && args.GetObject(0) is List<int> list)
		{
			for (int i = 0; i < list.Count; i++)
			{
				m_TaskKiboTransferData.Remove(list.get_Item(i));
			}
		}
	}

	private void OnTaskHasSpecialNpc(ETaskEvent id, VarList args)
	{
		if (args == null)
		{
			return;
		}
		args.GetInt(0);
		bool flag = !args.GetBool(1);
		long item = args.GetLong(2);
		if (flag)
		{
			if (m_TaskHasSpecialNpcData.Contains(item))
			{
				m_TaskHasSpecialNpcData.Remove(item);
			}
		}
		else if (!m_TaskHasSpecialNpcData.Contains(item))
		{
			m_TaskHasSpecialNpcData.Add(item);
		}
	}

	public override void OnCreate()
	{
		AzurWorld.TaskMgr.RegisterEvent(ETaskEvent.TaskKiboTransfer, OnTaskKiboTransfer);
		AzurWorld.TaskMgr.RegisterEvent(ETaskEvent.TaskServerTaskDeleteSync, OnTaskServerTaskDeleteSync);
		AzurWorld.TaskMgr.RegisterEvent(ETaskEvent.TaskHasSpecialNpc, OnTaskHasSpecialNpc);
	}

	public override void OnDispose()
	{
		m_TaskKiboTransferData.Clear();
		m_TaskHasSpecialNpcData.Clear();
		m_TempTransferData.Clear();
		m_TempNodeData.Clear();
		AzurWorld.TaskMgr.UnregisterEvent(ETaskEvent.TaskKiboTransfer, OnTaskKiboTransfer);
		AzurWorld.TaskMgr.UnregisterEvent(ETaskEvent.TaskServerTaskDeleteSync, OnTaskServerTaskDeleteSync);
		AzurWorld.TaskMgr.UnregisterEvent(ETaskEvent.TaskHasSpecialNpc, OnTaskHasSpecialNpc);
	}

	public override void OnUpdate(float deltaTime)
	{
	}

	private bool GetMetaData(out TaskActiveMetadata metaData, out TaskContainerGroup group)
	{
		int highestPriorityTraceTask = m_taskStore.highestPriorityTraceTask;
		TaskDataHandler baseHandle = m_taskCore.GetBaseHandle<TaskDataHandler>();
		if (highestPriorityTraceTask <= 0 || baseHandle.ChangeTaskExcuteData(highestPriorityTraceTask) == null)
		{
			metaData = null;
			group = null;
			return false;
		}
		group = baseHandle.GetTaskLoadData(highestPriorityTraceTask);
		if (group == null)
		{
			metaData = null;
			return false;
		}
		metaData = group.metadata;
		return true;
	}
}
