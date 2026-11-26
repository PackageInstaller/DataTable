using System;
using System.Collections.Generic;
using Azur.Gameplay.ActWait;
using Azur.Gameplay.Log;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.Task;

public class TaskNodeBase : ITaskNodeBase, IClass
{
	private TaskBaseNodeData m_taskNode;

	private int m_NodeId;

	protected TaskCore m_taskCore;

	private bool m_allEntitysOver;

	private bool m_canNextNode;

	public int taskId = -1;

	public int debugIndex;

	public int debugState;

	public bool isComplate;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public bool isExexuteNode { get; private set; }

	public int nodeId
	{
		get
		{
			if (m_taskNode != null)
			{
				return m_taskNode.id;
			}
			return m_NodeId;
		}
	}

	public bool allEntitysOver
	{
		get
		{
			return m_allEntitysOver;
		}
		protected set
		{
			m_allEntitysOver = value;
		}
	}

	public bool canNextNode
	{
		get
		{
			return m_canNextNode;
		}
		protected set
		{
			m_canNextNode = value;
		}
	}

	public virtual void NodeCreat()
	{
		isExexuteNode = false;
	}

	public virtual void NodeInit(int taskId, TaskBaseNodeData nodeData)
	{
		this.taskId = taskId;
		m_taskNode = nodeData;
		m_NodeId = ((m_taskNode != null) ? m_taskNode.id : 0);
	}

	public virtual void NodeDelete()
	{
		if (isComplate)
		{
			AzurWorld.TaskMgr.TriggerGuide(taskId, m_NodeId);
		}
	}

	public virtual void NodeExecute()
	{
		isExexuteNode = true;
	}

	public virtual void NodeCheck()
	{
	}

	public virtual void NodeRefresh()
	{
	}

	public virtual void RefreshCurrentAction()
	{
	}

	public virtual TaskEntityBase GetCurrentAction()
	{
		return null;
	}

	protected void RefreshAction(TaskEntityBase entity)
	{
		if (!canNextNode && entity != null && entity.GetState() && !entity.IsComplate() && !entity.IsStepOver())
		{
			entity.Refresh();
		}
	}

	public virtual void GetCommmonData(List<TaskMapTriggerData> triggerData, int index = 0, bool isMerge = true, bool isClear = false)
	{
	}

	public virtual void OnReset()
	{
		m_taskNode = null;
		taskId = -1;
		m_NodeId = 0;
		allEntitysOver = false;
		canNextNode = false;
		isComplate = false;
		isExexuteNode = false;
		NodeDelete();
	}

	public void TaskCoreSet(TaskCore core)
	{
		m_taskCore = core;
	}

	public T GetNodeData<T>() where T : TaskBaseNodeData
	{
		return m_taskNode as T;
	}

	public long GetNodeParamId()
	{
		if (m_taskNode == null)
		{
			return 0L;
		}
		return m_taskNode.nodeText;
	}

	public ETaskNodeType GetNodeType()
	{
		if (m_taskNode == null)
		{
			return ETaskNodeType.BeforConditionNode;
		}
		return (ETaskNodeType)m_taskNode.nodeType;
	}

	protected void SetTaskEntityContent(List<TaskContentBaseData> metaResult, List<TaskEntityBase> entityResult, int taskId, int nodeId, Action<bool> callBack)
	{
		if (metaResult == null || entityResult == null)
		{
			return;
		}
		for (int i = 0; i < metaResult.Count; i++)
		{
			TaskContentBaseData taskContentBaseData = metaResult.get_Item(i);
			if (!(TaskHelper.GetTaskEntityBase(taskContentBaseData) is TaskEntityBase taskEntityBase))
			{
				MJLog.LogError("[TaskExec][Node] 数据加载失败，失败任务{0},节点{1},位置{2}", taskId, nodeId, i);
				continue;
			}
			taskEntityBase.SetCore(m_taskCore);
			taskEntityBase.Init(taskId, nodeId, taskContentBaseData, callBack);
			entityResult.Add(taskEntityBase);
		}
	}

	protected void SetTaskEntityContent(List<TaskActionBaseData> metaResult, List<TaskEntityBase> entityResult, int taskId, int nodeId, Action<bool> callBack)
	{
		if (metaResult == null || entityResult == null)
		{
			return;
		}
		for (int i = 0; i < metaResult.Count; i++)
		{
			TaskContentBaseData taskContentBaseData = metaResult.get_Item(i);
			if (!(TaskHelper.GetTaskEntityBase(taskContentBaseData) is TaskEntityBase taskEntityBase))
			{
				MJLog.LogError("[TaskExec][Node] 数据加载失败，失败任务{0},节点{1},位置{2}", taskId, nodeId, i);
				continue;
			}
			taskEntityBase.SetCore(m_taskCore);
			taskEntityBase.Init(taskId, nodeId, taskContentBaseData, callBack);
			entityResult.Add(taskEntityBase);
		}
	}

	protected void SendTaskNodeOver()
	{
		canNextNode = true;
	}

	protected void AfterCreateActQueue()
	{
		CreateActQueue();
	}

	protected void SendTaskNodeAllOver()
	{
		canNextNode = true;
		isComplate = true;
	}

	public virtual void GetNodeProgress(List<TaskInfoData> taskInfoData)
	{
		taskInfoData?.Clear();
	}

	private void CreateActQueue()
	{
		if (m_taskNode == null || !m_taskNode.showActWait || m_taskNode.waitTypes == null || m_taskNode.waitTypes.Count <= 0)
		{
			return;
		}
		List<ActWaitGroupData> cacheHandle = AzurWorld.actWaitMgr.GetCacheHandle(EActWaitCreateOrigin.TaskOrigin);
		for (int i = 0; i < m_taskNode.waitTypes.Count; i++)
		{
			if (m_taskNode.waitTypes.get_Item(i) == 10)
			{
				ActWaitHelper.InsertOriginData<ActWaitGroupData>(cacheHandle, EActWaitCreateOrigin.TaskOrigin, EActWaitObjectType.UI);
			}
			else if (m_taskNode.waitTypes.get_Item(i) == 20)
			{
				ActWaitHelper.InsertOriginData<ActWaitUIData>(cacheHandle, EActWaitCreateOrigin.TaskOrigin, EActWaitObjectType.PetCatch);
			}
		}
		if (cacheHandle.Count > 0)
		{
			ActWaitQueEnd actWaitQueEnd = AzurWorld.actWaitMgr.GetActWaitQueEnd<ActWaitQueEnd>();
			actWaitQueEnd.dialogType = (EDialogType)m_taskNode.actWaitEnd;
			AzurWorld.actWaitMgr.NeedCreateQueue(EActWaitCreateOrigin.TaskOrigin, cacheHandle, actWaitQueEnd);
		}
	}
}
