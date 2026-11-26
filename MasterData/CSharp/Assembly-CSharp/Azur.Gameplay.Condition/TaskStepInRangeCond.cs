using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Log;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI;

namespace Azur.Gameplay.Condition;

public class TaskStepInRangeCond : WorldCondBase
{
	private int m_TaskID;

	private int m_StartTaskNodeID;

	private int m_EndTaskNodeID;

	protected override void OnInit(List<int> cond)
	{
		if (cond == null || cond.Count <= 3)
		{
			MJLog.LogError("TaskStepInRangeCond的参数错误！");
			return;
		}
		m_TaskID = cond.get_Item(1);
		m_StartTaskNodeID = cond.get_Item(2);
		m_EndTaskNodeID = cond.get_Item(3);
		AddListener();
	}

	protected override bool OnCheckCond()
	{
		if (StoreManager.GetStore<TaskStore>().GetExecuteTaskById(m_TaskID) != null)
		{
			bool num = AzurWorld.TaskMgr.CheckTaskNodeIsFinished(m_TaskID, m_StartTaskNodeID) || AzurWorld.TaskMgr.CheckTaskNodeIsExecuting(m_TaskID, m_StartTaskNodeID);
			bool flag = !AzurWorld.TaskMgr.CheckTaskNodeIsFinished(m_TaskID, m_EndTaskNodeID) || AzurWorld.TaskMgr.CheckTaskNodeIsExecuting(m_TaskID, m_EndTaskNodeID);
			return num & flag;
		}
		return false;
	}

	protected override void OnClear()
	{
		RemoveListener();
	}

	protected override ECondType OnGetCondType()
	{
		return ECondType.TaskStepInRange;
	}

	private void AddListener()
	{
		AzurWorld.TaskMgr.RegisterEvent(ETaskEvent.TaskServerDataSync, OnTaskNodeChange);
	}

	private void RemoveListener()
	{
		AzurWorld.TaskMgr.UnregisterEvent(ETaskEvent.TaskServerDataSync, OnTaskNodeChange);
	}

	private void OnTaskNodeChange(ETaskEvent id, VarList args)
	{
		NotifyConditionChange();
	}
}
