using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Log;
using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.Task;

public class TaskExecuteContentHandler : TaskBaseHandle
{
	private Queue<int> m_nodeQueue = new Queue<int>();

	private TaskContainerGroup taskGroupData;

	private TaskNodeBase m_nowExNode;

	private int m_nowExCount = 30;

	private int m_sessionGeneration;

	public TaskNodeBase CurrentNode => m_nowExNode;

	public int CurrentSessionGeneration => m_sessionGeneration;

	public bool IsTaskExecutionSessionValid(int taskId, int sessionGeneration)
	{
		if (taskGroupData != null && taskGroupData.taskId == taskId && m_nowExNode != null)
		{
			return m_sessionGeneration == sessionGeneration;
		}
		return false;
	}

	public override void OnCreate()
	{
	}

	public override void OnDispose()
	{
		ClearRuntimeForFullReconnect();
	}

	public void ClearRuntimeForFullReconnect()
	{
		taskGroupData?.SetRecoveryNode(null);
		m_nodeQueue.Clear();
		taskGroupData = null;
		m_nowExNode = null;
		m_nowExCount = 30;
		m_sessionGeneration++;
	}

	public void TickReconnectTask()
	{
		if (m_nowExNode != null)
		{
			m_nowExNode.NodeCheck();
		}
	}

	public void OnEventTaskNodeOver(int taskId)
	{
		if (taskGroupData != null && taskId == taskGroupData.taskId)
		{
			taskGroupData.SetRecoveryNode(null);
			if (m_nodeQueue.Count <= 0)
			{
				m_nowExNode = null;
				m_sessionGeneration++;
				taskGroupData.DeleteTaskNodeData();
				SendTaskOverEvent(taskId);
			}
			else
			{
				ToExecuteTaskNode();
			}
		}
	}

	public override void OnUpdate(float detaleTime = 0f)
	{
		if (m_nowExNode == null)
		{
			return;
		}
		if (m_nowExNode.canNextNode)
		{
			OnEventTaskNodeOver(taskGroupData.taskId);
		}
		else
		{
			if (m_taskStore == null)
			{
				return;
			}
			if (m_nowExCount >= 0)
			{
				m_nowExCount--;
			}
			else if (m_nowExNode.taskId > 0)
			{
				m_nowExCount = 30;
				if (m_taskStore.GetTaskNodeIsFinish(m_nowExNode.taskId, m_nowExNode.nodeId))
				{
					OnEventTaskNodeOver(taskGroupData.taskId);
				}
			}
		}
	}

	public void ExecuteTaskNodeData(int taskId, TaskContainerGroup result)
	{
		m_taskStore.GetExecuteTaskById(taskId);
		if (taskGroupData == null || taskGroupData.taskId != taskId)
		{
			m_sessionGeneration++;
		}
		if (taskGroupData != result)
		{
			taskGroupData?.SetRecoveryNode(null);
		}
		taskGroupData = result;
		if (taskGroupData == null || taskGroupData.isNull)
		{
			taskGroupData?.SetRecoveryNode(null);
			SendTaskOverEvent(taskId);
			return;
		}
		List<int> taskExecuteNodeIdList = taskGroupData.GetTaskExecuteNodeIdList();
		if (taskExecuteNodeIdList == null || taskExecuteNodeIdList.Count <= 0)
		{
			taskGroupData?.SetRecoveryNode(null);
			SendTaskOverEvent(taskId);
			return;
		}
		for (int i = 0; i < taskExecuteNodeIdList.Count; i++)
		{
			int num = taskExecuteNodeIdList.get_Item(i);
			m_nodeQueue.Enqueue(num);
		}
		m_taskCore.GetBaseHandle<TaskObjectControlHandler>()?.SetTaskNpcCreatList(taskGroupData);
		ToExecuteTaskNode();
	}

	public void ToExecuteTaskNode()
	{
		int num = m_nodeQueue.Dequeue();
		bool isCreat = false;
		TaskNodeBase taskNodeData = taskGroupData.GetTaskNodeData(num, ref isCreat);
		if (taskNodeData == null)
		{
			MJLog.LogError("[TaskExec][Scheduler] 执行逻辑错误!请检查数据!任务Id:{0},节点Id:{1}", taskGroupData.taskId, num);
			MJLog.LogError("[TaskExec][Scheduler] 执行逻辑 如果是GM产生的效果,请忽略 上面 这条消息");
			OnEventTaskNodeOver(taskGroupData.taskId);
			return;
		}
		m_sessionGeneration++;
		m_nowExNode = taskNodeData;
		taskGroupData.SetRecoveryNode(taskNodeData);
		if (!taskNodeData.isExexuteNode)
		{
			taskNodeData.NodeExecute();
		}
		else
		{
			taskNodeData.NodeRefresh();
		}
	}

	private void SendTaskOverEvent(int taskId)
	{
		AzurWorld.TaskMgr.Dispatch(ETaskEvent.TaskExecuteOver, VarList.Get() < taskId);
	}
}
