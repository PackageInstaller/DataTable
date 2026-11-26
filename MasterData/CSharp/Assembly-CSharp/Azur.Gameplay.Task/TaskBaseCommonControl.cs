using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.UI;

namespace Azur.Gameplay.Task;

public class TaskBaseCommonControl : ITaskCommonControl, IClass
{
	protected int m_taskId;

	protected EStatus m_Status;

	protected TaskBaseCommonController m_saveData;

	public virtual uint objIndex { get; set; }

	public int version { get; set; }

	public int TaskId => m_taskId;

	protected TaskCore m_TaskCore { get; set; }

	public virtual void CreateObject(TaskBaseCommonController controller, TaskCore taskCore, int taskId)
	{
		m_saveData = controller;
		m_taskId = taskId;
		m_TaskCore = taskCore;
		OnCreateObject(controller, taskId);
	}

	public virtual bool IsCanDelete()
	{
		return false;
	}

	public virtual bool IsStopObject()
	{
		return false;
	}

	public virtual void OnReset()
	{
		m_saveData = null;
	}

	public virtual void RefreshObject()
	{
	}

	public virtual void ResetObject()
	{
	}

	public virtual void UpdateObject()
	{
	}

	public virtual bool CheckStateIsAlive()
	{
		if (m_saveData == null || m_saveData.overrideNodeIds == null || m_saveData.overrideNodeIds.Length == 0)
		{
			return false;
		}
		bool flag = false;
		for (int i = 0; i < m_saveData.overrideNodeIds.Length; i++)
		{
			if (AzurWorld.TaskMgr.CheckTaskNodeIsExecuting(m_taskId, m_saveData.overrideNodeIds[i]))
			{
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			return false;
		}
		return true;
	}

	public virtual bool CheckStateIsFinished()
	{
		if (m_saveData == null || m_saveData.overrideNodeIds == null || m_saveData.overrideNodeIds.Length == 0)
		{
			return false;
		}
		for (int i = 0; i < m_saveData.overrideNodeIds.Length; i++)
		{
			if (!AzurWorld.TaskMgr.CheckTaskNodeIsFinished(m_taskId, m_saveData.overrideNodeIds[i]))
			{
				return false;
			}
		}
		return true;
	}

	public bool GetStartNodeBeforeActionOver()
	{
		if (m_saveData == null || m_saveData.overrideNodeIds == null || m_saveData.overrideNodeIds.Length == 0)
		{
			return false;
		}
		int nodeId = m_saveData.overrideNodeIds.SafeGetDataSlient(0, 0);
		return StoreManager.GetStore<TaskStore>().GetTaskNodeBeforIsFinish(m_saveData.taskId, nodeId);
	}

	public virtual bool CheckNowTransTask()
	{
		return AzurWorld.TaskMgr.GetIsTraceTask(m_taskId);
	}

	protected virtual void OnCreateObject(TaskBaseCommonController controller, int taskId)
	{
	}

	protected T TryGetControllerData<T>() where T : TaskBaseCommonController
	{
		if (m_saveData is T)
		{
			return m_saveData as T;
		}
		return null;
	}
}
