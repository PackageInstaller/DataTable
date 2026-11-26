using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.UI;

namespace Azur.Gameplay.Condition;

public class CompleteTask : WorldCondBase
{
	private int m_taskId;

	private bool m_listened;

	protected override ECondType OnGetCondType()
	{
		return ECondType.CompleteTask;
	}

	protected override void OnInit(List<int> cond)
	{
		if (cond != null && cond.Count > 1)
		{
			m_taskId = cond.SafeGetDataSlient(1, 0);
			if (!CheckCond() && !m_listened && GetChangeCallback != null)
			{
				AzurWorld.TaskMgr.RegisterEvent(ETaskEvent.TaskFinished, OnTaskFinished);
				AzurWorld.TaskMgr.RegisterEvent(ETaskEvent.TaskServerDataSync, OnTaskFinished);
				AzurWorld.TaskMgr.RegisterEvent(ETaskEvent.TaskAllExecuteOver, OnEventTaskAllExecuteOver);
				m_listened = true;
			}
		}
	}

	protected override bool OnCheckCond()
	{
		return StoreManager.GetStore<TaskStore>().IsFinishTask(m_taskId);
	}

	protected override void OnClear()
	{
		m_taskId = 0;
		if (m_listened)
		{
			AzurWorld.TaskMgr.UnregisterEvent(ETaskEvent.TaskFinished, OnTaskFinished);
			AzurWorld.TaskMgr.UnregisterEvent(ETaskEvent.TaskServerDataSync, OnTaskFinished);
			AzurWorld.TaskMgr.UnregisterEvent(ETaskEvent.TaskAllExecuteOver, OnEventTaskAllExecuteOver);
			m_listened = false;
		}
	}

	protected override string OnShowMsg()
	{
		TDCommonCondition data = TDBaseTable<TDCommonConditionTable, TDCommonCondition, int>.GetData((int)GetCondType());
		if (data == null)
		{
			return string.Empty;
		}
		TDTask data2 = TDBaseTable<TDTaskTable, TDTask, int>.GetData(m_taskId);
		if (data2 == null)
		{
			return string.Empty;
		}
		return data.descShow.value.Replace("{name}", data2.name.value);
	}

	private void OnTaskFinished(ETaskEvent tEvent, VarList args)
	{
		if (CheckCond())
		{
			NotifyConditionChange();
		}
	}

	private void OnEventTaskAllExecuteOver(ETaskEvent id, VarList args)
	{
		if (OnCheckCond())
		{
			NotifyConditionChange();
		}
	}
}
