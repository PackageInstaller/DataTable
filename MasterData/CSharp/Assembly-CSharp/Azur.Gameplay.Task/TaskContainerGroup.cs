using System.Collections.Generic;
using Lens.Framework;
using Lens.Gameplay.UI;

namespace Azur.Gameplay.Task;

public class TaskContainerGroup
{
	private TaskActiveMetadata m_metadata;

	private List<TaskNodeBase> m_taskNodeList = new List<TaskNodeBase>();

	private List<int> m_newFinishNodeIds = new List<int>();

	public bool refreshTag;

	private TaskNodeBase m_recoveryNode;

	private TaskEntityBase m_pendingRecoveryAction;

	private TaskStore taskStore => StoreManager.GetStore<TaskStore>();

	public TaskCore taskCore { get; set; }

	public TaskActiveMetadata metadata
	{
		get
		{
			return m_metadata;
		}
		set
		{
			m_metadata = value;
		}
	}

	public int taskId => (int)m_metadata.taskId;

	public bool isNull => m_metadata == null;

	public bool HasPendingRecovery => m_pendingRecoveryAction != null;

	private TaskEntityBase GetRecoveryAction()
	{
		if (isNull || m_recoveryNode == null)
		{
			return null;
		}
		TaskStore taskStore = this.taskStore;
		Lens.Gameplay.UI.Task task = taskStore?.GetExecuteTaskById(taskId);
		int nodeId = m_recoveryNode.nodeId;
		if (task?.nodes == null || !task.nodes.TryGetValue(nodeId, out var value) || value == null || taskStore.GetTaskNodeIsFinish(taskId, nodeId))
		{
			return null;
		}
		return m_recoveryNode.GetCurrentAction();
	}

	public void RequestRecovery()
	{
		m_pendingRecoveryAction = GetRecoveryAction();
	}

	public void RequestRecovery(TaskEntityBase taskEntity)
	{
		if (taskEntity != null && GetRecoveryAction() == taskEntity)
		{
			m_pendingRecoveryAction = GetRecoveryAction();
		}
	}

	public void RequestRecovery(int storyId)
	{
		if (storyId > 0 && GetRecoveryAction() is TaskEntityOpenStory taskEntityOpenStory && taskEntityOpenStory.TryRequestStoryEndRecovery(storyId))
		{
			m_pendingRecoveryAction = GetRecoveryAction();
		}
	}

	public void ProcessRecovery(bool canRecover)
	{
		if (m_pendingRecoveryAction != null)
		{
			if (GetRecoveryAction() != m_pendingRecoveryAction)
			{
				m_pendingRecoveryAction = null;
			}
			else if (canRecover)
			{
				m_pendingRecoveryAction = null;
				m_recoveryNode.RefreshCurrentAction();
			}
		}
	}

	public void SetRecoveryNode(TaskNodeBase node)
	{
		if (m_recoveryNode != node)
		{
			TaskRecoveryHandler taskRecoveryHandler = taskCore?.TryGetBaseHandle<TaskRecoveryHandler>();
			taskRecoveryHandler?.UnregisterTaskRecovery(this);
			m_recoveryNode = node;
			m_pendingRecoveryAction = null;
			if (node != null)
			{
				taskRecoveryHandler?.RegisterTaskRecovery(this);
			}
		}
	}

	public List<int> GetTaskExecuteNodeIdList()
	{
		if (isNull)
		{
			return null;
		}
		return taskStore.GetExecuteTaskById(taskId)?.taskNodeIdList;
	}

	public List<int> GetNewFinishTaskNodeIdList()
	{
		Lens.Gameplay.UI.Task executeTaskById = taskStore.GetExecuteTaskById(taskId);
		if (executeTaskById == null)
		{
			return null;
		}
		m_newFinishNodeIds.Clear();
		m_newFinishNodeIds.AddRange(executeTaskById.newFinishNodes);
		return m_newFinishNodeIds;
	}

	public List<TaskNodeBase> GetAllTaskNode()
	{
		return m_taskNodeList;
	}

	public TaskNodeBase CreatTaskNodeBase(int nodeId)
	{
		TaskNodeBase taskNodeBase = TaskHelper.GetTaskNode(m_metadata, nodeId, taskCore) as TaskNodeBase;
		if (taskNodeBase != null)
		{
			m_taskNodeList.Add(taskNodeBase);
		}
		return taskNodeBase;
	}

	public TaskBaseNodeData GetTaskNodeMetaData(int nodeId)
	{
		return TaskHelper.GetTaskBaseNodeData(m_metadata, nodeId);
	}

	public TaskNodeBase GetTaskNodeData(int nodeId, ref bool isCreat)
	{
		Lens.Gameplay.UI.Task executeTaskById = taskStore.GetExecuteTaskById(taskId);
		if (executeTaskById == null)
		{
			return null;
		}
		if (executeTaskById.finishNodes != null && executeTaskById.finishNodes.Contains(nodeId) && !executeTaskById.newFinishNodes.Contains(nodeId))
		{
			isCreat = false;
			return null;
		}
		for (int i = 0; i < m_taskNodeList.Count; i++)
		{
			TaskNodeBase taskNodeBase = m_taskNodeList.get_Item(i);
			if (taskNodeBase.nodeId == nodeId)
			{
				isCreat = false;
				return taskNodeBase;
			}
		}
		isCreat = true;
		return CreatTaskNodeBase(nodeId);
	}

	public TaskNodeBase ForceGetTaskNodeData(int nodeId)
	{
		for (int i = 0; i < m_taskNodeList.Count; i++)
		{
			TaskNodeBase taskNodeBase = m_taskNodeList.get_Item(i);
			if (taskNodeBase.nodeId == nodeId)
			{
				return taskNodeBase;
			}
		}
		return CreatTaskNodeBase(nodeId);
	}

	public void DeleteTaskNodeData()
	{
		Lens.Gameplay.UI.Task executeTaskById = taskStore.GetExecuteTaskById(taskId);
		if (executeTaskById == null)
		{
			return;
		}
		for (int i = 0; i < m_taskNodeList.Count; i++)
		{
			TaskNodeBase taskNodeBase = m_taskNodeList.get_Item(i);
			if (executeTaskById.finishNodes.Contains(taskNodeBase.nodeId))
			{
				if (m_recoveryNode == taskNodeBase)
				{
					SetRecoveryNode(null);
				}
				m_taskNodeList.RemoveAt(i);
				taskNodeBase.NodeDelete();
				ClassManager.Free(taskNodeBase);
				i--;
			}
		}
	}

	public bool CheckNodeIsComplate(int nodeId)
	{
		Lens.Gameplay.UI.Task executeTaskById = taskStore.GetExecuteTaskById(taskId);
		if (executeTaskById == null)
		{
			return true;
		}
		if (executeTaskById.finishNodes != null && executeTaskById.finishNodes.Contains(nodeId))
		{
			return true;
		}
		return false;
	}

	public void DeleteTaskData()
	{
		SetRecoveryNode(null);
		for (int i = 0; i < m_taskNodeList.Count; i++)
		{
			TaskNodeBase taskNodeBase = m_taskNodeList.get_Item(i);
			taskNodeBase.NodeDelete();
			ClassManager.Free(taskNodeBase);
		}
		m_taskNodeList.Clear();
	}
}
