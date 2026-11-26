using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.GameCoroutine;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Log;
using Lens.Framework;
using Lens.Framework.Extension;
using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.Task;

public class TaskCommonControlHandler : TaskBaseHandle
{
	private const int DELETE_NUMBER_CHECK = 5;

	private List<ITaskCommonControl> m_taskCommonList = new List<ITaskCommonControl>();

	private Queue<ITaskCommonControl> m_taskDeleteQueue = new Queue<ITaskCommonControl>();

	private int m_deleteRefCount = 5;

	private Dictionary<int, bool> m_taskCreatDic = new Dictionary<int, bool>();

	private long m_corotineId;

	public int CommonControlCount => m_taskCommonList.Count;

	public void SetTaskContainerGroupData(TaskContainerGroup group)
	{
		if (group == null || (m_taskCreatDic.TryGetValue(group.taskId, out var value) & value) || !m_taskStore.IsExecuteTask(group.taskId) || group.metadata == null || group.metadata.commonControllerData == null || group.metadata.commonControllerData.Count <= 0)
		{
			return;
		}
		Dictionary<int, List<TaskBaseCommonController>> dictionary = new Dictionary<int, List<TaskBaseCommonController>>();
		Dictionary<int, TaskBaseNodeData> dictionary2 = new Dictionary<int, TaskBaseNodeData>();
		List<TaskBaseCommonController> list = new List<TaskBaseCommonController>();
		foreach (TaskBaseCommonController commonControllerDatum in group.metadata.commonControllerData)
		{
			if (!dictionary.ContainsKey(commonControllerDatum.nodeId))
			{
				dictionary.set_Item(commonControllerDatum.nodeId, new List<TaskBaseCommonController>());
			}
			dictionary.get_Item(commonControllerDatum.nodeId).Add(commonControllerDatum);
		}
		if (!group.metadata.nodes.IsNull())
		{
			foreach (TaskBaseNodeData node in group.metadata.nodes)
			{
				dictionary2.set_Item(node.id, node);
			}
		}
		Queue<int> val = new Queue<int>();
		val.Enqueue(group.metadata.rootNodeId);
		while (val.Count != 0)
		{
			int key = val.Dequeue();
			if (dictionary.ContainsKey(key))
			{
				list.AddRange(dictionary.get_Item(key));
			}
			if (!dictionary2.ContainsKey(key))
			{
				continue;
			}
			TaskBaseNodeData taskBaseNodeData = dictionary2.get_Item(key);
			if (!taskBaseNodeData.nextNodeIdList.IsNull())
			{
				for (int i = 0; i < taskBaseNodeData.nextNodeIdList.Size(); i++)
				{
					val.Enqueue(taskBaseNodeData.nextNodeIdList.get_Item(i));
				}
			}
		}
		CreateTaskController(list, group.taskId);
	}

	public void DeleteTaskControl(int taskId)
	{
		if (m_taskCreatDic.ContainsKey(taskId))
		{
			m_taskCreatDic.set_Item(taskId, false);
		}
		for (int num = m_taskCommonList.Count - 1; num >= 0; num--)
		{
			ITaskCommonControl taskCommonControl = m_taskCommonList.get_Item(num);
			if (taskCommonControl.TaskId == taskId)
			{
				m_taskCommonList.RemoveAt(num);
				taskCommonControl.ResetObject();
				m_taskDeleteQueue.Enqueue(taskCommonControl);
			}
		}
	}

	public void ClearRuntimeForFullReconnect()
	{
		if (m_corotineId != 0L)
		{
			CoroutineManager.Stop(m_corotineId);
			m_corotineId = 0L;
		}
		for (int num = m_taskCommonList.Count - 1; num >= 0; num--)
		{
			ITaskCommonControl taskCommonControl = m_taskCommonList.get_Item(num);
			m_taskCommonList.RemoveAt(num);
			taskCommonControl.ResetObject();
			ClassManager.Free(taskCommonControl);
		}
		while (m_taskDeleteQueue.Count > 0)
		{
			ClassManager.Free(m_taskDeleteQueue.Dequeue());
		}
		m_taskCreatDic.Clear();
		m_deleteRefCount = 5;
	}

	public override void OnCreate()
	{
		AzurWorld.TaskMgr.RegisterEvent(ETaskEvent.TaskServerDataSync, OnTaskServerDataSync);
	}

	public override void OnDispose()
	{
		AzurWorld.TaskMgr.UnregisterEvent(ETaskEvent.TaskServerDataSync, OnTaskServerDataSync);
		for (int i = 0; i < m_taskCommonList.Count; i++)
		{
			ITaskCommonControl taskCommonControl = m_taskCommonList.get_Item(i);
			taskCommonControl.ResetObject();
			ClassManager.Free(taskCommonControl);
		}
		if (m_corotineId != 0L)
		{
			CoroutineManager.Stop(m_corotineId);
			m_corotineId = 0L;
		}
	}

	public override void OnUpdate(float deltaTime)
	{
		TryToRefreshObject();
		ToDeleteQueueCtorBox();
	}

	private void OnTaskServerDataSync(ETaskEvent id, VarList args)
	{
		TryToRefreshObject();
	}

	private void TryToRefreshObject()
	{
		for (int i = 0; i < m_taskCommonList.Count; i++)
		{
			ITaskCommonControl taskCommonControl = m_taskCommonList.get_Item(i);
			if (taskCommonControl.IsCanDelete())
			{
				m_taskCommonList.RemoveAt(i);
				taskCommonControl.ResetObject();
				m_taskDeleteQueue.Enqueue(taskCommonControl);
				i--;
			}
			else
			{
				taskCommonControl.UpdateObject();
			}
		}
		m_corotineId = 0L;
	}

	private void ToDeleteQueueCtorBox()
	{
		if (m_taskDeleteQueue.Count > 0)
		{
			if (m_deleteRefCount > 0)
			{
				m_deleteRefCount--;
				return;
			}
			m_deleteRefCount = 5;
			ClassManager.Free(m_taskDeleteQueue.Dequeue());
		}
	}

	private void CreateTaskController(List<TaskBaseCommonController> controlList, int taskId)
	{
		m_taskCreatDic.set_Item(taskId, true);
		for (int i = 0; i < controlList.Count; i++)
		{
			if (controlList.get_Item(i).dataType == ETaskEntityDataProto.TaskBaseCommonController)
			{
				MJLog.LogError("[TaskExec][Control] Type Error Check Type To Task: {0} Node: {1}", taskId, controlList.get_Item(i).nodeId);
				continue;
			}
			ITaskCommonControl taskCommonControl = ClassManager.Get(TaskDefine.taskEnumControllerDic.get_Item((int)controlList.get_Item(i).dataType)) as ITaskCommonControl;
			bool flag = false;
			if (controlList.get_Item(i).overrideNodeIds != null)
			{
				for (int j = 0; j < controlList.get_Item(i).overrideNodeIds.Length; j++)
				{
					if (!AzurWorld.TaskMgr.CheckTaskNodeIsFinished(controlList.get_Item(i).taskId, controlList.get_Item(i).overrideNodeIds[j]))
					{
						flag = true;
					}
				}
			}
			else
			{
				flag = true;
			}
			if (flag)
			{
				taskCommonControl.CreateObject(controlList.get_Item(i), m_taskCore, taskId);
				m_taskCommonList.Add(taskCommonControl);
			}
		}
	}

	public IEnumerable<ITaskCommonControl> GetCommonListYield()
	{
		for (int i = 0; i < m_taskCommonList.Count; i++)
		{
			yield return m_taskCommonList.get_Item(i);
		}
	}

	public ITaskCommonControl GetCommonControl(int index)
	{
		return m_taskCommonList.get_Item(index);
	}
}
