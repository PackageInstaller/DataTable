using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.GameEvent;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Gameplay.Condition;

public class TaskStepExecutingCond : WorldCondBase
{
	private int m_TaskId;

	private int m_NodeId;

	private bool m_IsAddListener;

	protected override ECondType OnGetCondType()
	{
		return ECondType.TaskStepExecuting;
	}

	protected override void OnInit(List<int> cond)
	{
		if (cond != null && cond.Count > 1)
		{
			m_TaskId = cond.SafeGetDataSlient(1, 0);
			m_NodeId = cond.SafeGetDataSlient(2, 0);
			if (!OnCheckCond())
			{
				AzurWorld.TaskMgr.RegisterEvent(ETaskEvent.TaskNodeExecuteOver, OnEventTaskNodeChange);
				AzurWorld.TaskMgr.RegisterEvent(ETaskEvent.TaskAllExecuteOver, OnEventTaskNodeChange);
				AzurWorld.TaskMgr.RegisterEvent(ETaskEvent.TaskServerDataSync, OnEventTaskNodeChange);
				m_IsAddListener = true;
			}
		}
	}

	private void OnEventTaskNodeChange(ETaskEvent id, VarList args)
	{
		if (OnCheckCond())
		{
			NotifyConditionChange();
		}
	}

	protected override bool OnCheckCond()
	{
		return AzurWorld.TaskMgr.CheckTaskNodeIsExecuting(m_TaskId, m_NodeId);
	}

	protected override void OnClear()
	{
		m_TaskId = 0;
		m_NodeId = 0;
		if (m_IsAddListener)
		{
			AzurWorld.TaskMgr.UnregisterEvent(ETaskEvent.TaskNodeExecuteOver, OnEventTaskNodeChange);
			AzurWorld.TaskMgr.UnregisterEvent(ETaskEvent.TaskAllExecuteOver, OnEventTaskNodeChange);
			AzurWorld.TaskMgr.UnregisterEvent(ETaskEvent.TaskServerDataSync, OnEventTaskNodeChange);
		}
		m_IsAddListener = false;
	}
}
