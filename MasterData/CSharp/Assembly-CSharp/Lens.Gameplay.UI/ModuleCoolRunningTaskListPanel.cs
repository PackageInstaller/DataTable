using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.UI;
using Lens.Gameplay.Modules.Azur;

namespace Lens.Gameplay.UI;

public class ModuleCoolRunningTaskListPanel : UIModule
{
	private const string NEW_TASK_LIST = "newTaskList";

	private const string ACTIVE_NEW_TASK_LIST = "activeNewTaskList";

	private LListBinderModuleWrap<CellNewTaskItem> m_newTaskList;

	private GameObjectBinderWrapBool m_activeNewTaskList;

	public override void Created()
	{
		m_newTaskList = new LListBinderModuleWrap<CellNewTaskItem>("newTaskList", bind, this);
		m_activeNewTaskList = new GameObjectBinderWrapBool("activeNewTaskList", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_newTaskList.Dispose();
	}

	protected void RegisterListeners()
	{
		AzurWorld.ChallengeMgr.RegisterEvent(EChallengeEvent.ChallengeRefresh, OnChallengeRefresh);
		EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.OnChallengeTargetOpen, OnChallengeStart);
		EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.OnChallengeTargetCloseDone, OnChallengeStop);
		Refresh();
	}

	protected void RemoveListeners()
	{
		AzurWorld.ChallengeMgr.UnregisterEvent(EChallengeEvent.ChallengeRefresh, OnChallengeRefresh);
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.OnChallengeTargetOpen, OnChallengeStart);
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.OnChallengeTargetCloseDone, OnChallengeStop);
	}

	protected virtual void Refresh()
	{
		List<int> showTraceTaskList = AzurWorld.TaskMgr.GetShowTraceTaskList();
		bool flag = showTraceTaskList != null && showTraceTaskList.Count > 0;
		m_activeNewTaskList.Value = flag;
		if (m_newTaskList.ModuleTable != null)
		{
			m_newTaskList.Count = (flag ? showTraceTaskList.Count : 0);
		}
		OnRefreshExtra(showTraceTaskList);
	}

	protected virtual void OnRefreshExtra(List<int> taskIds)
	{
	}

	private void OnChallengeRefresh(EChallengeEvent id, VarList args)
	{
		Refresh();
	}

	private void OnChallengeStart(EWorldEvent id, VarList args)
	{
		m_activeNewTaskList.Value = false;
	}

	private void OnChallengeStop(EWorldEvent id, VarList args)
	{
		Refresh();
	}
}
