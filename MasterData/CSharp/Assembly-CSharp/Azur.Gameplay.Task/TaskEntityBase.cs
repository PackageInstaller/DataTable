using System;
using System.Collections.Generic;
using Azur.Gameplay.Table;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI;

namespace Azur.Gameplay.Task;

public class TaskEntityBase : ITaskEntityBase, IClass
{
	private TaskContentBaseData m_taskContent;

	private bool m_IsExeing;

	private int m_index;

	private long m_regId;

	private Action m_procedureCallback;

	protected TaskNPCEventHandler m_eventHandler;

	protected Action<bool> m_callBack;

	protected bool m_isComplate;

	protected bool m_isStepOver;

	protected int m_taskId { get; private set; }

	protected int m_nodeId { get; private set; }

	protected TaskStore m_taskStore => StoreManager.GetStore<TaskStore>();

	protected TaskCore m_taskCore { get; private set; }

	public uint objIndex { get; set; }

	public int version { get; set; }

	public int index => m_index;

	public virtual void Creat()
	{
	}

	public virtual void Init(int taskId, int nodeId, TaskContentBaseData contentData, Action<bool> callBack)
	{
		m_taskContent = contentData;
		m_callBack = callBack;
		m_index = contentData.index;
		m_taskId = taskId;
		m_nodeId = nodeId;
	}

	public virtual void Update()
	{
	}

	public virtual void Execute()
	{
		m_IsExeing = true;
	}

	public virtual void Refresh()
	{
	}

	public virtual void StepOver(bool isOver = true)
	{
		if (m_taskContent != null && !AzurWorld.TaskMgr.IsFullReconnectPending)
		{
			m_isStepOver = true;
			Action<bool> callBack = m_callBack;
			m_callBack = null;
			callBack?.Invoke(isOver);
		}
	}

	public virtual void Complate()
	{
		m_IsExeing = false;
		m_isComplate = true;
	}

	public virtual void Delete()
	{
	}

	protected bool HasPlayerControlStoryInCurrentNode(long directStoryId)
	{
		if (IsPlayerControlStory(directStoryId))
		{
			return true;
		}
		TaskBaseNodeData taskBaseNodeData = (m_taskCore.GetBaseHandle<TaskDataHandler>()?.GetTaskLoadData(m_taskId, isCreat: false))?.GetTaskNodeMetaData(m_nodeId);
		if (taskBaseNodeData is TaskConditionNodeData taskConditionNodeData)
		{
			if (!HasPlayerControlStory(taskConditionNodeData.afterActionList))
			{
				return HasPlayerControlConditionStory(taskConditionNodeData.taskCondAfterActionList);
			}
			return true;
		}
		if (taskBaseNodeData is TaskConditonBranchNodeData taskConditonBranchNodeData)
		{
			if (!HasPlayerControlStory(taskConditonBranchNodeData.afterActionList))
			{
				return HasPlayerControlConditionStory(taskConditonBranchNodeData.taskCondAfterActionList);
			}
			return true;
		}
		return false;
	}

	private bool HasPlayerControlConditionStory(List<TaskCondAfterActionData> actionGroups)
	{
		if (actionGroups == null)
		{
			return false;
		}
		for (int i = 0; i < actionGroups.Count; i++)
		{
			TaskCondAfterActionData taskCondAfterActionData = actionGroups.get_Item(i);
			if (taskCondAfterActionData != null && taskCondAfterActionData.coditionIndex == index && HasPlayerControlStory(taskCondAfterActionData.conditionAfterAction))
			{
				return true;
			}
		}
		return false;
	}

	private static bool HasPlayerControlStory(IEnumerable<TaskContentBaseData> actions)
	{
		if (actions == null)
		{
			return false;
		}
		foreach (TaskContentBaseData action in actions)
		{
			if (action is TaskOpenStoryData taskOpenStoryData && IsPlayerControlStory(taskOpenStoryData.storyId))
			{
				return true;
			}
		}
		return false;
	}

	private static bool IsPlayerControlStory(long storyId)
	{
		TDStory data = TDBaseTable<TDStoryTable, TDStory, int>.GetData((int)storyId);
		if (data.rowOffset > 0)
		{
			return TaskStoryBattlePolicy.IsPlayerControlStoryType(data.storyType);
		}
		return false;
	}

	public virtual void RegisterLinstener(Action callback, bool needPaused = true, bool allowInBattle = false)
	{
		if (callback != null)
		{
			if (m_taskContent is TaskActionBaseData || m_taskContent is TaskConditionBaseData)
			{
				m_procedureCallback = callback;
			}
			long num = m_taskCore.GetBaseHandle<TaskRegisterEventHandler>().RegProcedureListener(m_taskId, m_nodeId, index, callback, needPaused, allowInBattle);
			if (num != 0L)
			{
				m_regId = num;
			}
		}
	}

	public void OnReset()
	{
		m_callBack = null;
		if (m_taskContent is TaskActionBaseData || m_taskContent is TaskConditionBaseData)
		{
			CancelProcedureListener();
		}
		Delete();
		m_taskContent = null;
		m_IsExeing = false;
		m_isComplate = false;
		m_isStepOver = false;
	}

	private void CancelProcedureListener()
	{
		long regId = m_regId;
		Action procedureCallback = m_procedureCallback;
		m_regId = 0L;
		m_procedureCallback = null;
		m_taskCore?.TryGetBaseHandle<TaskRegisterEventHandler>()?.UnregEventListener(regId, procedureCallback);
	}

	public bool GetState()
	{
		return m_IsExeing;
	}

	public virtual TaskInfoData GetProgress()
	{
		TaskInfoData result = new TaskInfoData
		{
			nowValue = m_taskStore.GetTaskNodeProgressValue(m_taskId, m_nodeId, m_index),
			maxValue = 1
		};
		TaskConditionBaseData taskConditionBaseData = m_taskContent as TaskConditionBaseData;
		result.conditionInfoId = taskConditionBaseData?.conditionInfoId ?? 0;
		result.mergeTarget = taskConditionBaseData?.mergeTarget ?? false;
		result.isComplate = IsComplate();
		result.index = m_index;
		result.nodeId = m_nodeId;
		result.taskId = m_taskId;
		result.isHasSpecial = false;
		result.specialGuidId = 0;
		result.isUnneed = IsUnneedCompleted();
		result.hideOptional = IsHideOptional();
		return result;
	}

	public void SetCore(TaskCore core)
	{
		m_taskCore = core;
		m_eventHandler = m_taskCore.GetBaseHandle<TaskNPCEventHandler>();
	}

	public T GetContentData<T>() where T : TaskContentBaseData
	{
		if (m_taskContent == null)
		{
			return null;
		}
		return m_taskContent as T;
	}

	public virtual bool IsComplate()
	{
		if (m_taskContent is TaskActionBaseData)
		{
			return m_isComplate;
		}
		int entityComplateValue = m_taskStore.GetEntityComplateValue(m_taskId, m_nodeId, index);
		m_isComplate = 1 <= entityComplateValue;
		return m_isComplate;
	}

	public bool IsStepOver()
	{
		return m_isStepOver;
	}

	public bool IsUnneedCompleted()
	{
		if (m_taskContent is TaskConditionBaseData)
		{
			return (m_taskContent as TaskConditionBaseData).unneedCompleted;
		}
		return false;
	}

	public bool IsHideOptional()
	{
		if (m_taskContent is TaskConditionBaseData taskConditionBaseData)
		{
			return taskConditionBaseData.hideOptional;
		}
		return false;
	}

	protected virtual void TryToExecute()
	{
	}

	protected void RegisterEventCallBack(Action callBack)
	{
	}

	protected void TryCreateTaskNpc(TaskBaseOverrideData tempData)
	{
		m_taskCore.GetBaseHandle<TaskObjectControlHandler>().CreateTaskNpc(tempData, m_taskId);
	}
}
