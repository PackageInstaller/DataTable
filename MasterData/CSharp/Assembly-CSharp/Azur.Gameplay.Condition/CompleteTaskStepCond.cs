using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Gameplay.Condition;

public class CompleteTaskStepCond : WorldCondBase
{
	private int m_TaskId;

	private int m_NodeId;

	private bool m_IsAddListener;

	private readonly IEventDispatcher<ETaskEvent>.Listener m_TaskEventListener;

	public CompleteTaskStepCond()
	{
		m_TaskEventListener = OnEventTaskNodeExecuteOver;
	}

	protected override ECondType OnGetCondType()
	{
		return ECondType.CompleteTaskStep;
	}

	protected override void OnInit(List<int> cond)
	{
		if (cond != null && cond.Count > 1)
		{
			m_TaskId = cond.SafeGetDataSlient(1, 0);
			m_NodeId = cond.SafeGetDataSlient(2, 0);
			if (!OnCheckCond() && !m_IsAddListener && GetChangeCallback != null)
			{
				AzurWorld.TaskMgr.RegisterEvent(ETaskEvent.TaskNodeExecuteOver, m_TaskEventListener);
				AzurWorld.TaskMgr.RegisterEvent(ETaskEvent.TaskAllExecuteOver, m_TaskEventListener);
				AzurWorld.TaskMgr.RegisterEvent(ETaskEvent.TaskServerDataSync, m_TaskEventListener);
				m_IsAddListener = true;
			}
		}
	}

	private void OnEventTaskNodeExecuteOver(ETaskEvent id, VarList args)
	{
		if (OnCheckCond())
		{
			NotifyConditionChange();
		}
	}

	protected override bool OnCheckCond()
	{
		return AzurWorld.TaskMgr.CheckTaskNodeIsFinished(m_TaskId, m_NodeId);
	}

	protected override void OnClear()
	{
		m_TaskId = 0;
		m_NodeId = 0;
		if (m_IsAddListener)
		{
			AzurWorld.TaskMgr.UnregisterEvent(ETaskEvent.TaskNodeExecuteOver, m_TaskEventListener);
			AzurWorld.TaskMgr.UnregisterEvent(ETaskEvent.TaskAllExecuteOver, m_TaskEventListener);
			AzurWorld.TaskMgr.UnregisterEvent(ETaskEvent.TaskServerDataSync, m_TaskEventListener);
		}
		m_IsAddListener = false;
	}

	protected override string OnShowMsg()
	{
		TDCommonCondition data = TDBaseTable<TDCommonConditionTable, TDCommonCondition, int>.GetData((int)OnGetCondType());
		if (data == null)
		{
			return string.Empty;
		}
		TDTask data2 = TDBaseTable<TDTaskTable, TDTask, int>.GetData(m_TaskId);
		return StringTool.Format(data.descShow.value, data2.name);
	}
}
