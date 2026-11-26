using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Table;
using Azur.Gameplay.Task;
using Azur.Gameplay.UI;
using Azur.Gameplay.World.Proxy;
using Gameplay.Modules.Integrate;
using Lens.Framework.Managers;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;
using UnityEngine.UI;

namespace Lens.Gameplay.UI;

public class ModuleNewTask : UIModule
{
	private const string TASK_LIST_ACTIVE = "taskListActive";

	private const string GO_MODULE_TASK = "go_moduleTask";

	private const string ACTIVE_NEW_TASK_LIST = "activeNewTaskList";

	private const string NEW_TASK_LIST = "newTaskList";

	private GameObjectBinderWrapBool m_taskListActive;

	private GameObjectBinderWrapBool m_goModuleTask;

	private GameObjectBinderWrapBool m_activeNewTaskList;

	private LListBinderModuleWrap<CellNewTaskItem> m_newTaskList;

	private const string RECT_TASK_LAYOUT = "rectTaskLayout";

	private VerticalLayoutGroup m_rectTaskLayout;

	private const int TaskSystemId = 14;

	private const float MainCityShowDelayTime = 0.8f;

	private readonly List<CellNewTaskItemData> m_data = new List<CellNewTaskItemData>();

	private readonly List<CellNewTaskItemData> m_newTaskListData = new List<CellNewTaskItemData>();

	private readonly Dictionary<int, CellNewTaskItem> m_newTaskCellDic = new Dictionary<int, CellNewTaskItem>();

	private readonly Dictionary<int, List<RectTransform>> m_systemToTrans = new Dictionary<int, List<RectTransform>>();

	private readonly Dictionary<int, SystemLocker> m_systemLockers = new Dictionary<int, SystemLocker>();

	private float m_newTaskShowTime = 2f;

	private int m_tipTimerId = -1;

	private int m_refreshTimerId = -1;

	private float m_timeCount = -1f;

	private bool m_isPlayingCompleteOrNewAnim;

	private bool m_newChallengeTargetShowing;

	private bool m_isShow;

	private bool m_tipTimerHiddenSkipLogged;

	private int m_showTransitionDelayTimerId = -1;

	private int currentNewTaskId = -1;

	public override void BindComponent()
	{
		base.BindComponent();
		m_rectTaskLayout = bind.GetComponent<VerticalLayoutGroup>("rectTaskLayout");
		m_taskListActive = new GameObjectBinderWrapBool("taskListActive", bind);
		m_goModuleTask = new GameObjectBinderWrapBool("go_moduleTask", bind);
		m_activeNewTaskList = new GameObjectBinderWrapBool("activeNewTaskList", bind);
		m_newTaskList = new LListBinderModuleWrap<CellNewTaskItem>("newTaskList", bind, this);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_newTaskList.Dispose();
	}

	public override void Created()
	{
		m_newTaskShowTime = (float)TDGameTable.GetData("NEWTASK_TIME").intVal / 1000f;
		m_newTaskList.SetOnAddAction(OnNewTaskItemAdd);
	}

	public override void OnOpen()
	{
		base.OnOpen();
		AzurWorld.TaskMgr.RegisterEvent(ETaskEvent.NewTaskComeInRefresh, OnEventTaskUpdateHandle);
		AzurWorld.ChallengeMgr.RegisterEvent(EChallengeEvent.ChallengeRefresh, OnEventSyncChallengeData);
		EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.OnChallengeTargetOpen, OnChallengeStart);
		EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.OnChallengeTargetCloseDone, OnChallengeStop);
		EventAdapter<EMainCityEvents>.instance.Listen(EMainCityEvents.SubTaskSetShow, MainCityTaskShow);
		EventAdapter<EMainCityEvents>.instance.Listen(EMainCityEvents.SubTaskSetHide, MainCityTaskHide);
		m_isShow = false;
		StopTipTimer();
		StopRefreshTimer();
		m_timeCount = -1f;
		SetNewTaskListActive(active: false);
		m_taskListActive.Value = false;
		if (m_rectTaskLayout != null)
		{
			m_rectTaskLayout.padding.top = (AppConfigManager.IsPcPlatformForUI ? (-11) : 0);
		}
		InitSystem();
		SetTaskModuleActiveByChallengeData();
	}

	public override void OnShow()
	{
		base.OnShow();
		m_isShow = true;
		bool num = m_tipTimerId > 0 || m_timeCount >= 0f;
		if (m_tipTimerId > 0)
		{
			_ = m_timeCount;
			_ = 0f;
		}
		if (num)
		{
			SetTaskShortcutBlockedByNewTask(blocked: true);
			m_tipTimerHiddenSkipLogged = false;
		}
		int newTaskId2;
		if (AzurWorld.TaskMgr.GetTaskUIModule().PeekNewTaskCache(out var _))
		{
			if (m_showTransitionDelayTimerId <= 0)
			{
				float num2 = 0.8f;
				if (num2 <= 0f)
				{
					ConsumeCacheNewTaskAfterShowTransition();
				}
				else
				{
					m_showTransitionDelayTimerId = TimerMgr.instance.Once((float _) =>
					{
						ConsumeCacheNewTaskAfterShowTransition();
					}, num2, "ModuleNewTaskShowTransitionDelay");
				}
			}
		}
		else if (AzurWorld.TaskMgr.GetTaskUIModule().IsFristNewTask(out newTaskId2))
		{
			NewTaskUpdate(newTaskId2);
		}
		if (LuaShitManager.L_WorldManager.DoFunc<EWorldType>("getCurModule") == EWorldType.Rogue)
		{
			m_goModuleTask.Value = false;
		}
	}

	public override void OnHide()
	{
		base.OnHide();
		if (m_tipTimerId <= 0)
		{
			_ = m_timeCount;
			_ = 0f;
		}
		m_isShow = false;
		SetTaskShortcutBlockedByNewTask(blocked: false);
		StopShowTransitionDelayTimer();
	}

	public override void OnClose()
	{
		base.OnClose();
		StopTipTimer();
		StopRefreshTimer();
		StopShowTransitionDelayTimer();
		SetTaskShortcutBlockedByNewTask(blocked: false);
		AzurWorld.TaskMgr.UnregisterEvent(ETaskEvent.NewTaskComeInRefresh, OnEventTaskUpdateHandle);
		AzurWorld.ChallengeMgr.UnregisterEvent(EChallengeEvent.ChallengeRefresh, OnEventSyncChallengeData);
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.OnChallengeTargetOpen, OnChallengeStart);
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.OnChallengeTargetCloseDone, OnChallengeStop);
		EventAdapter<EMainCityEvents>.instance.Cancel(EMainCityEvents.SubTaskSetShow, MainCityTaskShow);
		EventAdapter<EMainCityEvents>.instance.Cancel(EMainCityEvents.SubTaskSetHide, MainCityTaskHide);
		DestroyAllLocker();
		LuaShitManager.ShortCutManager.DoAction("clearShortKeyFlag", this);
	}

	public void RefreshTask(int transferTaskId)
	{
		if (!m_isShow)
		{
			List<TaskInfoData> list = ((transferTaskId > 0) ? AzurWorld.TaskMgr.GetExecuteNodeInfoParam(transferTaskId) : null);
			if (transferTaskId > 0 && AzurWorld.TaskMgr.GetExcuteNode(transferTaskId) != -1 && list != null && list.Count > 0)
			{
				AzurWorld.TaskMgr.GetTaskUIModule().AddNewTaskCache(transferTaskId);
			}
		}
		else
		{
			NewTaskUpdate(transferTaskId);
		}
	}

	public void CheckNewFinishTask(int newTaskId)
	{
		SetNewTaskListActive(active: false);
		NewTaskUpdate(newTaskId);
	}

	public void RefreshTaskCutKey()
	{
	}

	public void ClearTask()
	{
		StopTipTimer();
		m_timeCount = -1f;
		ShowOrHideTaskList(isShow: false);
	}

	private void OnNewTaskItemAdd(GameObject go, int index, bool isReload, CellNewTaskItem cell)
	{
		m_newTaskCellDic.set_Item(index, cell);
		if (index < m_newTaskListData.Count)
		{
			cell.SetDataContent(m_newTaskListData.get_Item(index), index);
		}
	}

	private void OnEventTaskUpdateHandle(ETaskEvent id, VarList args)
	{
		int num = args.GetInt(0);
		if (m_isShow)
		{
			if (m_showTransitionDelayTimerId > 0)
			{
				AzurWorld.TaskMgr.GetTaskUIModule().AddNewTaskCache(num);
				return;
			}
			AzurWorld.TaskMgr.GetTaskUIModule().RemoveNewTaskCache(num);
		}
		RefreshTask(num);
	}

	private void InitSystem()
	{
		m_systemToTrans.Clear();
		m_systemToTrans.set_Item(14, new List<RectTransform> { gameObject.GetComponent<RectTransform>() });
		foreach (KeyValuePair<int, List<RectTransform>> systemToTran in m_systemToTrans)
		{
			int key = systemToTran.Key;
			SystemLocker systemLocker = AzurWorld.IntegrateMgr.SystemUnlockModule.TryGenerateLocker(key);
			if (systemLocker != null)
			{
				m_systemLockers.set_Item(key, systemLocker);
				RefreshSystem(key, isUnlock: false);
				systemLocker.SetCallback(RefreshSystem, null, gameObject);
			}
		}
	}

	private void RefreshSystem(int systemId, bool isUnlock)
	{
		if (!m_systemToTrans.TryGetValue(systemId, out var value) || !m_systemLockers.TryGetValue(systemId, out var value2) || value2 == null)
		{
			return;
		}
		foreach (RectTransform item in value)
		{
			if (item != null)
			{
				value2.TryShowOrHide(item, isUnlock);
			}
		}
	}

	private void DestroyAllLocker()
	{
		foreach (KeyValuePair<int, SystemLocker> systemLocker in m_systemLockers)
		{
			if (systemLocker.Value != null)
			{
				AzurWorld.IntegrateMgr.SystemUnlockModule.RemoveLocker(systemLocker.Value);
			}
		}
		m_systemLockers.Clear();
	}

	private void OnChallengeStart(EWorldEvent id, VarList args)
	{
		m_newChallengeTargetShowing = !IsInDungeonTaskHudFilterScene() || HasActiveChallengeContent();
		SetTaskModuleActiveByChallengeData();
	}

	private void OnChallengeStop(EWorldEvent id, VarList args)
	{
		m_newChallengeTargetShowing = false;
		SetTaskModuleActiveByChallengeData();
	}

	private void MainCityTaskShow(EMainCityEvents id, VarList args)
	{
	}

	private void MainCityTaskHide(EMainCityEvents id, VarList args)
	{
	}

	private void NewTaskUpdate(int transfernewTaskId = -1)
	{
		int? andSetFirstNewTask = GetAndSetFirstNewTask();
		int num;
		if (transfernewTaskId > 0)
		{
			num = transfernewTaskId;
		}
		else
		{
			num = (andSetFirstNewTask.HasValue ? andSetFirstNewTask.Value : (-1));
		}
		if (num < 0)
		{
			AzurWorld.TaskMgr.GetTaskUIModule().SetIsNewTaskRunnning(hasNew: false);
		}
		else
		{
			if (AzurWorld.TaskMgr.GetIsTraceTask(num))
			{
				return;
			}
			List<TaskInfoData> executeNodeInfoParam = AzurWorld.TaskMgr.GetExecuteNodeInfoParam(num);
			if (executeNodeInfoParam == null || executeNodeInfoParam.Count == 0)
			{
				return;
			}
			if (!TDBaseTable<TDTaskTable, TDTask, int>.GetInstance().HasKey(num))
			{
				AzurWorld.TaskMgr.GetTaskUIModule().SetIsNewTaskRunnning(hasNew: false);
				return;
			}
			TDTask data = TDBaseTable<TDTaskTable, TDTask, int>.GetData(num);
			if (data.tabType == 1 || data.tabType == 0)
			{
				AzurWorld.TaskMgr.GetTaskUIModule().SetIsNewTaskRunnning(hasNew: false);
				return;
			}
			CellNewTaskItemData cellNewTaskItemData = CreateTaskData(num);
			if (cellNewTaskItemData == null)
			{
				return;
			}
			if (m_isPlayingCompleteOrNewAnim)
			{
				AzurWorld.TaskMgr.GetTaskUIModule().AddNewTaskCache(num);
				return;
			}
			SetNewTaskListActive(active: true);
			m_isPlayingCompleteOrNewAnim = true;
			cellNewTaskItemData.isNewTask = true;
			m_newTaskListData.Clear();
			m_newTaskListData.Add(cellNewTaskItemData);
			if (m_data.Count == 0)
			{
				m_data.Add(cellNewTaskItemData);
			}
			else
			{
				m_data.set_Item(0, cellNewTaskItemData);
			}
			for (int i = 1; i < m_data.Count; i++)
			{
				m_data.get_Item(i).isNewTask = false;
			}
			currentNewTaskId = num;
			m_newTaskList.Count = m_newTaskListData.Count;
			ShowOrHideTaskList(isShow: true);
			AzurWorld.TaskMgr.SetTaskIsNew(currentNewTaskId, isNew: false);
			m_timeCount = 0f;
			m_tipTimerHiddenSkipLogged = false;
			StopTipTimer();
			RefreshNewTaskTip(0f);
			m_tipTimerId = TimerMgr.instance.Repeat(RefreshNewTaskTip, 0.01f, -1, "ModuleNewTaskTip");
		}
	}

	private void RefreshNewTaskTip(float delta)
	{
		if (!m_isShow)
		{
			if (!m_tipTimerHiddenSkipLogged)
			{
				m_tipTimerHiddenSkipLogged = true;
			}
		}
		else
		{
			if (m_timeCount < 0f)
			{
				return;
			}
			m_timeCount += delta;
			CellNewTaskItem value;
			if (m_timeCount > m_newTaskShowTime)
			{
				StopTipTimer();
				m_timeCount = -1f;
				foreach (CellNewTaskItem value2 in m_newTaskCellDic.Values)
				{
					value2.ResetBindData();
					value2.HideCutKey();
				}
				m_isPlayingCompleteOrNewAnim = false;
				AzurWorld.TaskMgr.SetTaskIsNew(currentNewTaskId, isNew: false);
				int newTaskId2;
				if (AzurWorld.TaskMgr.GetTaskUIModule().GetCahceNewTaskCache(out var newTaskId))
				{
					NewTaskUpdate(newTaskId);
				}
				else if (AzurWorld.TaskMgr.GetTaskUIModule().IsFristNewTask(out newTaskId2))
				{
					NewTaskUpdate(newTaskId2);
				}
				else
				{
					AzurWorld.TaskMgr.GetTaskUIModule().SetIsNewTaskRunnning(hasNew: false);
					SetNewTaskListActive(active: false);
				}
				if (!AzurWorld.TaskMgr.GetTaskUIModule().GetIsNewTaskRunnning())
				{
					VarList varList = VarList.Get();
					varList.AddBool(value: false);
					AzurWorld.TaskMgr.Dispatch(ETaskEvent.HasNewTaskComein, varList);
				}
			}
			else if (m_newTaskCellDic.TryGetValue(0, out value))
			{
				value.RefreshWaitBar(m_timeCount / m_newTaskShowTime);
			}
		}
	}

	public void SetAnimState(bool isStop)
	{
		m_isPlayingCompleteOrNewAnim = isStop;
	}

	private int? GetAndSetFirstNewTask()
	{
		List<int> taskExecuteTaskId = AzurWorld.TaskMgr.GetTaskExecuteTaskId();
		List<int> list = new List<int>();
		if (taskExecuteTaskId == null || taskExecuteTaskId.Count <= 0)
		{
			return null;
		}
		for (int i = 0; i < taskExecuteTaskId.Count; i++)
		{
			int num = taskExecuteTaskId.get_Item(i);
			if (TDBaseTable<TDTaskTable, TDTask, int>.GetInstance().HasKey(num))
			{
				TDTask data = TDBaseTable<TDTaskTable, TDTask, int>.GetData(num);
				if (data.newShow == 1 && data.type != 3 && AzurWorld.TaskMgr.CheckTaskIsNew(num))
				{
					list.Add(num);
				}
			}
		}
		bool flag = LuaShitManager.LoadingManager.DoFunc<bool>("isLoading");
		if (flag && list.Count > 0 && m_refreshTimerId <= 0)
		{
			m_refreshTimerId = TimerMgr.instance.Repeat((float _) =>
			{
				if (!LuaShitManager.LoadingManager.DoFunc<bool>("isLoading"))
				{
					NewTaskUpdate();
					StopRefreshTimer();
				}
			}, 0.1f, -1, "ModuleNewTaskLoadingRefresh");
		}
		if (!flag && UIManager.IsPageShowed("pageMainCity"))
		{
			for (int num2 = 0; num2 < list.Count; num2++)
			{
				int num3 = list.get_Item(num2);
				if (AzurWorld.TaskMgr.GetExcuteNode(num3) != -1)
				{
					AzurWorld.TaskMgr.SetTaskIsNew(num3, isNew: false);
					return num3;
				}
			}
		}
		return null;
	}

	private CellNewTaskItemData CreateTaskData(int taskId)
	{
		int excuteNode = AzurWorld.TaskMgr.GetExcuteNode(taskId);
		if (taskId > 0)
		{
			return new CellNewTaskItemData
			{
				taskId = taskId,
				nodeId = excuteNode,
				isEndTask = (excuteNode == -1),
				isNewTask = false
			};
		}
		return new CellNewTaskItemData
		{
			taskId = 0,
			nodeId = -1,
			isEndTask = true,
			isNewTask = false
		};
	}

	private void ShowOrHideTaskList(bool isShow)
	{
		m_taskListActive.Value = isShow;
	}

	private void OnEventSyncChallengeData(EChallengeEvent id, VarList args)
	{
		SetTaskModuleActiveByChallengeData();
	}

	private void SetTaskModuleActiveByChallengeData()
	{
		bool value;
		if (IsInDungeonTaskHudFilterScene())
		{
			value = !HasActiveChallengeContent() && !m_newChallengeTargetShowing;
		}
		else
		{
			IReadOnlyList<ChallengeItemDungeon> currentDungeonItems = AzurWorld.ChallengeMgr.GetCurrentDungeonItems();
			value = (currentDungeonItems == null || currentDungeonItems.Count == 0) && !m_newChallengeTargetShowing;
		}
		m_goModuleTask.Value = value;
	}

	private static bool IsInDungeonTaskHudFilterScene()
	{
		if (AzurWorld.DungeonMgr != null)
		{
			return AzurWorld.DungeonMgr.IsInDungeonTaskHudFilterScene();
		}
		return false;
	}

	private static bool HasActiveChallengeContent()
	{
		if (AzurWorld.ChallengeMgr != null)
		{
			return AzurWorld.ChallengeMgr.HasActiveChallengeContent();
		}
		return false;
	}

	private void StopTipTimer()
	{
		if (m_tipTimerId > 0)
		{
			TimerMgr.instance.Stop(m_tipTimerId);
			m_tipTimerId = -1;
		}
	}

	private void StopRefreshTimer()
	{
		if (m_refreshTimerId > 0)
		{
			TimerMgr.instance.Stop(m_refreshTimerId);
			m_refreshTimerId = -1;
		}
	}

	private void StopShowTransitionDelayTimer()
	{
		if (m_showTransitionDelayTimerId > 0)
		{
			TimerMgr.instance.Stop(m_showTransitionDelayTimerId);
			m_showTransitionDelayTimerId = -1;
		}
	}

	private void SetTaskShortcutBlockedByNewTask(bool blocked)
	{
		TaskUILogicModule taskUIModule = AzurWorld.TaskMgr.GetTaskUIModule();
		if (taskUIModule != null && taskUIModule.GetIsNewTaskRunnning() != blocked)
		{
			taskUIModule.SetIsNewTaskRunnning(blocked);
			VarList varList = VarList.Get();
			varList.AddBool(value: false);
			AzurWorld.TaskMgr.Dispatch(ETaskEvent.HasNewTaskComein, varList);
		}
	}

	private void ConsumeCacheNewTaskAfterShowTransition()
	{
		m_showTransitionDelayTimerId = -1;
		if (m_isShow && AzurWorld.TaskMgr.GetTaskUIModule().GetCahceNewTaskCache(out var newTaskId))
		{
			NewTaskUpdate(newTaskId);
		}
	}

	private void SetNewTaskListActive(bool active)
	{
		m_activeNewTaskList.Value = active;
		AzurWorld.LeftHudFocusMgr.isNewTaskActive = active;
		if (parent is PageMainCity pageMainCity)
		{
			pageMainCity.RequestTaskHudLayout();
		}
	}
}
