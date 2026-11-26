using System;
using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Flows;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Journey;
using Azur.Gameplay.Log;
using Azur.Gameplay.Task;
using Azur.Gameplay.UI;
using Azur.Gameplay.World.Proxy;
using Gameplay.Modules.Integrate;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Managers.I18NManager;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;
using UnityEngine.UI;

namespace Lens.Gameplay.UI;

public sealed class DungeonTask : UIModule, ITaskHudModule, IGamepadTaskHUDFocus
{
	private const string TASK_LIST_ACTIVE = "taskListActive";

	private const string GO_MODULE_TASK = "go_moduleTask";

	private const string MAIN_TASK = "mainTask";

	private const string LAYOUT_TASK = "layoutTask";

	private const string RECT_TASK = "rectTask";

	private const int TaskSystemId = 14;

	private GameObjectBinderWrapBool m_taskListActive;

	private GameObjectBinderWrapBool m_goModuleTask;

	private UIBindingBinderWrap<CellTaskItem> m_mainTask;

	private VerticalLayoutGroup m_layoutTask;

	private RectTransform m_rectTask;

	private readonly Dictionary<int, List<RectTransform>> m_systemToTrans = new Dictionary<int, List<RectTransform>>();

	private readonly Dictionary<int, SystemLocker> m_systemLockers = new Dictionary<int, SystemLocker>();

	private bool m_isShow;

	private bool m_newChallengeTargetShowing;

	private bool m_regularChallengeTargetShowing;

	private bool m_playableChallengeMainActive;

	private bool m_taskRefreshPending;

	private int m_curKeyTargetCount;

	private int m_cutKeyUpdateTargetNum;

	private CellTaskItem m_curSelectedTaskItem;

	public override void BindComponent()
	{
		base.BindComponent();
		m_layoutTask = bind.GetComponent<VerticalLayoutGroup>("layoutTask");
		m_rectTask = bind.GetComponent<RectTransform>("rectTask");
		m_taskListActive = new GameObjectBinderWrapBool("taskListActive", bind);
		m_goModuleTask = new GameObjectBinderWrapBool("go_moduleTask", bind);
		m_mainTask = new UIBindingBinderWrap<CellTaskItem>("mainTask", bind, this);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_mainTask.Dispose();
	}

	public override void Created()
	{
		m_mainTask.Value.DefineIsMainTask(isMain: true);
	}

	public override void OnOpen()
	{
		base.OnOpen();
		I18NManager.RegisterI18NEvent(EI18NEvent.ChangeLanguage, OnLanguageChangeEvent);
		AzurWorld.TaskMgr.RegisterEvent(ETaskEvent.RefreshUITask, OnEventRefreshUITask);
		GameFlow.flowEvent.Listen(EGameFlowEvent.CutWorldComplete, TaskUpdateHandle);
		AzurWorld.ChallengeMgr.RegisterEvent(EChallengeEvent.ChallengeRefresh, OnEventSyncChallengeData);
		EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.OnChallengeTargetOpen, OnChallengeStart);
		EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.OnChallengeTargetCloseDone, OnChallengeStop);
		AzurWorld.TaskMgr.RegisterEvent(ETaskEvent.HasNewTaskComein, RefreshByNewTaskComein);
		AzurWorld.TaskMgr.RegisterEvent(ETaskEvent.ForceUpdateTaskDetailForceStopAnim, OnTaskDetailRefresh);
		AzurWorld.LeftHudFocusMgr?.RegisterEvent(EMainCityLeftHudFocusEvent.Active, OnUpdateFocusState);
		AzurWorld.LeftHudFocusMgr?.RegisterEvent(EMainCityLeftHudFocusEvent.DeActive, OnUpdateFocusState);
		AzurWorld.LeftHudFocusMgr?.RegisterEvent(EMainCityLeftHudFocusEvent.OnFocus, OnUpdateFocusState);
		AzurWorld.LeftHudFocusMgr?.RegisterEvent(EMainCityLeftHudFocusEvent.OnUnFocus, OnUpdateFocusState);
		m_isShow = false;
		m_newChallengeTargetShowing = false;
		m_regularChallengeTargetShowing = false;
		m_playableChallengeMainActive = false;
		m_taskRefreshPending = false;
		if (m_layoutTask != null)
		{
			m_layoutTask.padding.top = (AppConfigManager.IsPcPlatformForUI ? (-11) : 0);
		}
		InitSystem();
	}

	public override void OnShow()
	{
		base.OnShow();
		try
		{
			m_isShow = true;
			if (!IsCurrentTaskHudForModule())
			{
				if (!ShouldKeepChallengeTargetVisible("OnShow.NotCurrentTaskHud"))
				{
					HideTaskHudItems();
					SetTaskModuleActiveByChallengeData();
				}
				return;
			}
			RefreshSelectedTask();
			if (AzurWorld.TaskMgr.IsDungeonTaskHudRefreshWaitingSceneReady())
			{
				if (!ShouldKeepChallengeTargetVisible("OnShow.WaitingSceneReady"))
				{
					HideTaskHudItems();
					SetTaskModuleActiveByChallengeData();
					AzurWorld.TaskMgr.RequestDungeonTaskHudRefreshIfNeeded();
				}
				return;
			}
			SetTaskModuleActiveByChallengeData();
			if (!m_regularChallengeTargetShowing && !m_playableChallengeMainActive)
			{
				if (!TryPlayDungeonTaskExit(AzurWorld.TaskMgr.GetTaskUIModule().TaskShowChangeResult()))
				{
					PlayAllTaskAnim();
				}
				if (LuaShitManager.L_WorldManager.DoFunc<EWorldType>("getCurModule") == EWorldType.Rogue)
				{
					m_goModuleTask.Value = false;
				}
			}
		}
		catch (Exception ex)
		{
			MJLog.LogError("显示副本任务栏逻辑错误，请检查逻辑:{0}", InputManager.GetFullStackTrace(ex), ELogModule.Task);
		}
	}

	public override void OnHide()
	{
		base.OnHide();
		m_isShow = false;
		AzurWorld.TaskMgr.GetTaskUIModule().CompleteDungeonTaskHudPresentation(force: false);
	}

	public override void OnClose()
	{
		base.OnClose();
		AzurWorld.TaskMgr.GetTaskUIModule().CompleteDungeonTaskHudPresentation(force: false);
		I18NManager.UnregisterI18NEvent(EI18NEvent.ChangeLanguage, OnLanguageChangeEvent);
		AzurWorld.TaskMgr.UnregisterEvent(ETaskEvent.RefreshUITask, OnEventRefreshUITask);
		GameFlow.flowEvent.Cancel(EGameFlowEvent.CutWorldComplete, TaskUpdateHandle);
		AzurWorld.ChallengeMgr.UnregisterEvent(EChallengeEvent.ChallengeRefresh, OnEventSyncChallengeData);
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.OnChallengeTargetOpen, OnChallengeStart);
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.OnChallengeTargetCloseDone, OnChallengeStop);
		AzurWorld.TaskMgr.UnregisterEvent(ETaskEvent.HasNewTaskComein, RefreshByNewTaskComein);
		AzurWorld.TaskMgr.UnregisterEvent(ETaskEvent.ForceUpdateTaskDetailForceStopAnim, OnTaskDetailRefresh);
		AzurWorld.LeftHudFocusMgr?.UnregisterEvent(EMainCityLeftHudFocusEvent.Active, OnUpdateFocusState);
		AzurWorld.LeftHudFocusMgr?.UnregisterEvent(EMainCityLeftHudFocusEvent.DeActive, OnUpdateFocusState);
		AzurWorld.LeftHudFocusMgr?.UnregisterEvent(EMainCityLeftHudFocusEvent.OnFocus, OnUpdateFocusState);
		AzurWorld.LeftHudFocusMgr?.UnregisterEvent(EMainCityLeftHudFocusEvent.OnUnFocus, OnUpdateFocusState);
		DestroyAllLocker();
		LuaShitManager.ShortCutManager.DoAction("clearShortKeyFlag", this);
	}

	public CellTaskItem GetSelectedTaskItem()
	{
		return m_curSelectedTaskItem;
	}

	public void RefreshTaskSize()
	{
		m_mainTask.Value?.RefreshTaskSize();
		CheckLayoutSize();
	}

	public void RefreshTaskCutKey()
	{
		m_curKeyTargetCount++;
		if (m_curKeyTargetCount < m_cutKeyUpdateTargetNum)
		{
			m_curKeyTargetCount = 0;
			m_cutKeyUpdateTargetNum = 0;
		}
		else
		{
			RefreshCutKey();
		}
	}

	public void CheckLayoutSize()
	{
		LayoutRebuilder.ForceRebuildLayoutImmediate(m_rectTask);
		bool value = m_rectTask.rect.size.y + (AppConfigManager.IsPcPlatformForUI ? 37.47f : 17f) >= (AppConfigManager.IsPcPlatformForUI ? 290f : 240f);
		VarList varList = VarList.Get();
		varList.AddBool(value);
		AzurWorld.TaskMgr.Dispatch(ETaskEvent.RefreshTaskLayoutMax, varList);
	}

	public void OnTaskItemAnimationFinished()
	{
		if (m_mainTask.Value != null && m_mainTask.Value.GetCurrentTaskId() <= 0 && !HasValidDungeonTaskHudData())
		{
			AzurWorld.TaskMgr.GetTaskUIModule().CompleteDungeonTaskHudPresentation(force: false);
		}
		RefreshTaskCutKey();
		if (m_taskRefreshPending && !TryResumeDungeonTaskEnding())
		{
			RefreshTask();
		}
	}

	private void RefreshSelectedTask()
	{
		int currentTraceTargetId = StoreManager.GetStore<JourneyStore>().GetCurrentTraceTargetId();
		bool num = AzurWorld.JourneyMgr.IsCurrentMainTaskNeedFinishJourneyReward() && currentTraceTargetId > 0;
		m_mainTask.Value.HideCutKey();
		if (!num)
		{
			MemtionJourneyRefresh();
		}
		int currentTaskId = m_mainTask.Value.GetCurrentTaskId();
		m_curSelectedTaskItem = ((currentTaskId > 0 && m_mainTask.Value.IsSelfActive()) ? m_mainTask.Value : null);
		if (m_curSelectedTaskItem != null)
		{
			AzurWorld.TaskMgr.GetTaskUIModule().SetCurrentSelectedTaskId(currentTaskId);
			m_curSelectedTaskItem.SetCutKey(isShowCutKey: false);
			m_mainTask.Value.RefreshTaskSize();
		}
	}

	private void OnLanguageChangeEvent(EI18NEvent evt, object param)
	{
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
		m_newChallengeTargetShowing = HasActiveChallengeContent();
		SetTaskModuleActiveByChallengeData();
	}

	private void OnChallengeStop(EWorldEvent id, VarList args)
	{
		m_newChallengeTargetShowing = false;
		SetTaskModuleActiveByChallengeData();
		if (!m_regularChallengeTargetShowing && !m_playableChallengeMainActive && !TryResumeDungeonTaskEnding())
		{
			m_taskRefreshPending = false;
			RefreshTask();
		}
	}

	private void OnEventRefreshUITask(ETaskEvent id, VarList args)
	{
		RefreshTask();
	}

	private void RefreshTask()
	{
		if (!m_isShow)
		{
			return;
		}
		if (!IsCurrentTaskHudForModule())
		{
			if (!ShouldKeepChallengeTargetVisible("RefreshTask.NotCurrentTaskHud"))
			{
				HideTaskHudItems();
			}
		}
		else if (AzurWorld.TaskMgr.IsDungeonTaskHudRefreshWaitingSceneReady())
		{
			if (!ShouldKeepChallengeTargetVisible("RefreshTask.WaitingSceneReady"))
			{
				HideTaskHudItems();
			}
		}
		else
		{
			if (m_regularChallengeTargetShowing || m_playableChallengeMainActive)
			{
				return;
			}
			List<TraceTaskModuleChangeData> list = AzurWorld.TaskMgr.GetTaskUIModule().TaskShowChangeResult();
			List<int> taskHudList = GetTaskHudList();
			if (!HasValidDungeonTaskHudData(taskHudList))
			{
				TryResumeDungeonTaskEnding();
				return;
			}
			if (list == null || list.Count == 0)
			{
				RefreshTaskHudWithoutChangeData();
				return;
			}
			bool flag = m_mainTask.Value == null || m_mainTask.Value.GetCurrentTaskId() <= 0;
			if ((list.get_Item(0).taskId != taskHudList.get_Item(0)) | flag)
			{
				PlayAllTaskAnim();
				return;
			}
			if (!m_mainTask.Value.IsTaskItemAnimFinished())
			{
				m_taskRefreshPending = true;
				return;
			}
			m_taskRefreshPending = false;
			ShowOrHideTaskList(isShow: true);
			PlayCellTaskAnim(m_mainTask.Value);
			AzurWorld.LeftHudFocusMgr?.TryActivateFocusTaskUI(EGamepadFocusTaskUI.Task);
		}
	}

	private void PlayAllTaskAnim()
	{
		try
		{
			List<int> taskHudList = GetTaskHudList();
			TaskUILogicModule taskUIModule = AzurWorld.TaskMgr.GetTaskUIModule();
			if (HasValidDungeonTaskHudData(taskHudList) && !taskUIModule.IsDungeonTaskHudPresentationActive())
			{
				HideTaskHudItems();
				return;
			}
			taskUIModule.StopAllAnimationProcess();
			TaskItemUIRefreshData taskItemUIRefreshData = taskUIModule.GetTaskItemUIRefreshData(isMain: true);
			bool flag = taskItemUIRefreshData != null && taskItemUIRefreshData.taskId > 0;
			m_curKeyTargetCount = 0;
			m_cutKeyUpdateTargetNum = 1;
			if (!HasValidDungeonTaskHudData(taskHudList))
			{
				HideTaskHudItems();
				return;
			}
			ShowOrHideTaskList(isShow: true);
			int taskId = taskHudList.get_Item(0);
			CellTaskItemData data = CreateTaskData(taskId, TaskChangeStateType.None, TaskAnimType.Title, TaskAnimState.OnlyShow, new Dictionary<int, TaskTargetChangeType>());
			TaskItemUIRefreshData taskItemUIRefreshData2 = CreateTaskUIRefreshData(taskId, TaskChangeStateType.None, TaskAnimType.Title, TaskAnimState.OnlyShow);
			m_mainTask.Value.SetSelfActive(isActive: true);
			m_mainTask.Value.InitData(data);
			m_mainTask.Value.InitUIRefreshData(taskItemUIRefreshData2);
			bool flag2 = taskUIModule.GetActiveMainTaskQueue().Count > 1;
			if (flag & flag2)
			{
				PlayCellTaskAnim(m_mainTask.Value);
			}
			else
			{
				m_mainTask.Value.RefreshInitialPresentationWithoutAnimation(taskItemUIRefreshData2);
			}
		}
		catch (Exception ex)
		{
			MJLog.LogError("副本任务栏动画播放错误，请检查逻辑:{0}", InputManager.GetFullStackTrace(ex), ELogModule.Task);
		}
	}

	private static void PlayCellTaskAnim(CellTaskItem cell)
	{
		if (cell != null)
		{
			cell.SetSelfActive(isActive: true);
			cell.PlayAnimState(isMain: true);
		}
	}

	private void TaskUpdateHandle(EGameFlowEvent id, VarList args)
	{
		if (AzurWorld.TaskMgr.GetTaskUIModule().GetModuleAnimBlock())
		{
			AzurWorld.TaskMgr.GetTaskUIModule().SetModuleAnimBlock(isBlock: false);
			PlayAllTaskAnim();
		}
	}

	private static CellTaskItemData CreateTaskData(int taskId, TaskChangeStateType taskChangeReason, TaskAnimType taskTraceChangeType, TaskAnimState taskTraceChangeState, Dictionary<int, TaskTargetChangeType> index2Details)
	{
		int excuteNode = AzurWorld.TaskMgr.GetExcuteNode(taskId);
		if (taskId > 0)
		{
			return new CellTaskItemData
			{
				taskId = taskId,
				nodeId = excuteNode,
				isEndTask = (excuteNode == -1),
				taskChangeReason = taskChangeReason,
				taskTraceChangeType = taskTraceChangeType,
				taskTraceChangeState = taskTraceChangeState,
				index2Details = new Dictionary<int, TaskTargetChangeType>(index2Details)
			};
		}
		return new CellTaskItemData
		{
			taskId = -1,
			nodeId = -1,
			isEndTask = true,
			taskChangeReason = taskChangeReason,
			taskTraceChangeType = taskTraceChangeType,
			taskTraceChangeState = taskTraceChangeState,
			index2Details = new Dictionary<int, TaskTargetChangeType>(index2Details)
		};
	}

	private static TaskItemUIRefreshData CreateTaskUIRefreshData(int taskId, TaskChangeStateType taskChangeReason, TaskAnimType taskTraceChangeType, TaskAnimState taskTraceChangeState)
	{
		return AzurWorld.TaskMgr.GetTaskUIModule().BuildTaskItemUIRefreshData(taskId, taskChangeReason, taskTraceChangeType, taskTraceChangeState, isMain: true);
	}

	private void RefreshByNewTaskComein(ETaskEvent id, VarList args)
	{
		RefreshCutKey();
	}

	private void RefreshCutKey()
	{
		RefreshSelectedTask();
	}

	private void ShowOrHideTaskList(bool isShow)
	{
		m_taskListActive.Value = isShow;
		if (isShow)
		{
			AzurWorld.LeftHudFocusMgr?.TryActivateFocusTaskUI(EGamepadFocusTaskUI.Task);
		}
		else
		{
			AzurWorld.LeftHudFocusMgr?.DeactivateFocusTaskUI(EGamepadFocusTaskUI.Task);
		}
	}

	private void RefreshTaskHudWithoutChangeData()
	{
		List<int> taskHudList = GetTaskHudList();
		if (!HasValidDungeonTaskHudData(taskHudList))
		{
			HideTaskHudItems();
		}
		else if (NeedRebuildTaskHud(taskHudList))
		{
			PlayAllTaskAnim();
		}
	}

	private bool NeedRebuildTaskHud(List<int> taskIds)
	{
		if (m_mainTask.Value == null)
		{
			return false;
		}
		return IsTaskCellOutOfDate(m_mainTask.Value, taskIds.get_Item(0));
	}

	private static bool IsTaskCellOutOfDate(CellTaskItem cell, int taskId)
	{
		if (cell == null)
		{
			return false;
		}
		if (cell.IsSelfActive() && cell.GetCurrentTaskId() == taskId)
		{
			return cell.GetCurrentNodeId() != AzurWorld.TaskMgr.GetExcuteNode(taskId);
		}
		return true;
	}

	private bool HasValidDungeonTaskHudData()
	{
		return HasValidDungeonTaskHudData(GetTaskHudList());
	}

	private bool TryPlayDungeonTaskExit(List<TraceTaskModuleChangeData> taskResult)
	{
		TaskUILogicModule taskUIModule = AzurWorld.TaskMgr.GetTaskUIModule();
		if (taskUIModule == null || !taskUIModule.IsDungeonTaskHudPresentationActive() || taskResult == null || taskResult.Count == 0 || taskResult.get_Item(0).type != TaskChangeStateType.TaskTraceEnd)
		{
			return false;
		}
		ShowOrHideTaskList(isShow: true);
		if (m_mainTask.Value.IsTaskItemAnimFinished())
		{
			m_taskRefreshPending = false;
			PlayCellTaskAnim(m_mainTask.Value);
		}
		else
		{
			m_taskRefreshPending = true;
		}
		return true;
	}

	private bool TryResumeDungeonTaskEnding()
	{
		if (!m_isShow)
		{
			return true;
		}
		if (m_regularChallengeTargetShowing || m_playableChallengeMainActive)
		{
			m_taskRefreshPending = true;
			return true;
		}
		if (AzurWorld.TaskMgr.IsDungeonTaskHudRefreshWaitingSceneReady())
		{
			m_taskRefreshPending = true;
			HideTaskHudItems();
			AzurWorld.TaskMgr.RequestDungeonTaskHudRefreshIfNeeded();
			return true;
		}
		if (HasValidDungeonTaskHudData())
		{
			return false;
		}
		TaskUILogicModule taskUIModule = AzurWorld.TaskMgr.GetTaskUIModule();
		List<TraceTaskModuleChangeData> taskResult = taskUIModule?.TaskShowChangeResult();
		if (TryPlayDungeonTaskExit(taskResult))
		{
			return true;
		}
		if (!m_mainTask.Value.IsTaskItemAnimFinished())
		{
			m_taskRefreshPending = true;
			return true;
		}
		m_taskRefreshPending = false;
		taskUIModule?.CompleteDungeonTaskHudPresentation(force: false);
		HideTaskHudItems();
		return true;
	}

	private static bool HasValidDungeonTaskHudData(List<int> taskIds)
	{
		if (taskIds == null || taskIds.Count == 0)
		{
			return false;
		}
		int num = taskIds.get_Item(0);
		int excuteNode = AzurWorld.TaskMgr.GetExcuteNode(num);
		if (num > 0 && excuteNode > 0)
		{
			return AzurWorld.TaskMgr.GetNodeType(num, excuteNode) != 50;
		}
		return false;
	}

	private void HideTaskHudItems()
	{
		m_mainTask.Value?.SetTaskEnd();
		m_mainTask.Value?.SetSelfActive(isActive: false);
		ShowOrHideTaskList(isShow: false);
	}

	private bool ShouldKeepChallengeTargetVisible(string source)
	{
		if (!m_regularChallengeTargetShowing && !m_playableChallengeMainActive)
		{
			return false;
		}
		return true;
	}

	private void OnEventSyncChallengeData(EChallengeEvent id, VarList args)
	{
		SetTaskModuleActiveByChallengeData();
	}

	internal void HandlePlayableChallengeTaskUI(VarList args)
	{
		if (args == null || args.count < 3 || !args.GetBool(2))
		{
			return;
		}
		int num = args.GetInt(0);
		CellTaskItem value = m_mainTask.Value;
		string title;
		List<string> list;
		int num2;
		switch (num)
		{
		case 0:
		{
			title = ((args.count > 3) ? args.GetString(3) : string.Empty);
			list = new List<string>();
			for (int i = 4; i < args.count; i++)
			{
				list.Add(args.GetString(i));
			}
			if (!value.IsPlaying())
			{
				num2 = ((!value.IsTaskItemAnimFinished()) ? 1 : 0);
				if (num2 == 0)
				{
					goto IL_008f;
				}
			}
			else
			{
				num2 = 1;
			}
			value.StopTaskItemAnim();
			goto IL_008f;
		}
		case 1:
			value.SetSelfActive(isActive: false);
			break;
		case 2:
			{
				ClearPlayableChallengeTaskState();
				SetTaskModuleActiveByChallengeData();
				if (!m_regularChallengeTargetShowing && !TryResumeDungeonTaskEnding())
				{
					m_taskRefreshPending = false;
					PlayAllTaskAnim();
				}
				break;
			}
			IL_008f:
			if (num2 != 0 || !HasValidDungeonTaskHudData())
			{
				m_taskRefreshPending = true;
			}
			m_playableChallengeMainActive = true;
			ShowOrHideTaskList(isShow: true);
			value.SetSelfActive(isActive: true);
			value.RefreshChallengeTargetUI(title, list, playAnimation: true);
			SetTaskModuleActiveByChallengeData();
			break;
		}
	}

	private void ClearPlayableChallengeTaskState()
	{
		m_playableChallengeMainActive = false;
		m_taskRefreshPending = false;
		m_mainTask.Value?.ReleaseChallengeOccupation();
	}

	private void SetTaskModuleActiveByChallengeData()
	{
		if (m_playableChallengeMainActive)
		{
			m_regularChallengeTargetShowing = false;
			m_goModuleTask.Value = true;
			return;
		}
		bool flag = HasActiveChallengeContent();
		bool flag2 = AzurWorld.ChallengeMgr != null && AzurWorld.ChallengeMgr.CheckChallengeTargetUIOpened();
		m_regularChallengeTargetShowing = flag && (m_newChallengeTargetShowing | flag2);
		if (m_regularChallengeTargetShowing)
		{
			m_taskRefreshPending = true;
		}
		m_goModuleTask.Value = !m_regularChallengeTargetShowing;
	}

	private List<int> GetTaskHudList()
	{
		return AzurWorld.TaskMgr.GetTaskUIModule().GetModuleTaskHudList(isDungeonModule: true);
	}

	private static bool IsCurrentTaskHudForModule()
	{
		TaskUILogicModule taskUIModule = AzurWorld.TaskMgr.GetTaskUIModule();
		if (taskUIModule == null)
		{
			return false;
		}
		if (taskUIModule.GetModuleTaskHudList(isDungeonModule: true).Count <= 0)
		{
			return taskUIModule.IsDungeonTaskHudPresentationActive();
		}
		return true;
	}

	private static bool HasActiveChallengeContent()
	{
		if (AzurWorld.ChallengeMgr != null)
		{
			return AzurWorld.ChallengeMgr.HasActiveChallengeContent();
		}
		return false;
	}

	private void OnTaskDetailRefresh(ETaskEvent id, VarList args)
	{
		if (AzurWorld.TaskMgr.IsDungeonTaskHudRefreshWaitingSceneReady() && !ShouldKeepChallengeTargetVisible("OnTaskDetailRefresh.WaitingSceneReady"))
		{
			HideTaskHudItems();
		}
	}

	private static void MemtionJourneyRefresh()
	{
		if (StoreManager.GetStore<JourneyStore>().GetCurrentShowTraceInfo(out var _, out var _, out var _, out var _) != null)
		{
			AzurWorld.JourneyMgr.Dispatch(EJourneyEvent.UpdateJourneyMemtionRefresh);
		}
	}

	private void SetGamepadFocusKey(bool isShow)
	{
		isShow = isShow && InputManager.IsEnableGamePad;
		if (isShow && IsTaskContentFocusable())
		{
			m_mainTask.Value.SetGamepadKey(isShow: true);
			return;
		}
		m_mainTask.Value.SetGamepadKey(isShow: false);
		if (!isShow)
		{
			RefreshTaskCutKey();
		}
	}

	public void GetNavigationSelectable(out List<LSelectable> selectables)
	{
		selectables = new List<LSelectable>();
		if (!IsTaskContentFocusable())
		{
			return;
		}
		m_mainTask.Value.GetCellTaskDetails(out var selectables2);
		foreach (CellTaskDetail item in selectables2)
		{
			LSelectable selectable = null;
			item?.GetNavigationSelectable(out selectable);
			if (selectable != null)
			{
				selectables.Add(selectable);
			}
		}
	}

	public bool CanGamepadFocus()
	{
		return IsTaskContentFocusable();
	}

	private bool IsTaskContentFocusable()
	{
		if (m_goModuleTask.Value)
		{
			return m_mainTask.Value.IsSelfActive();
		}
		return false;
	}

	private void OnUpdateFocusState(EMainCityLeftHudFocusEvent focusEvent, VarList args)
	{
		if (args != null && args.count != 0 && args.GetInt(0) == 0)
		{
			bool gamepadFocusKey;
			switch (focusEvent)
			{
			case EMainCityLeftHudFocusEvent.OnUnFocus:
			case EMainCityLeftHudFocusEvent.Active:
				gamepadFocusKey = true;
				break;
			default:
				gamepadFocusKey = false;
				break;
			}
			SetGamepadFocusKey(gamepadFocusKey);
		}
	}
}
