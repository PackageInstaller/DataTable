using System;
using System.Collections.Generic;
using System.Threading;
using Azur.Gameplay;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Flows;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Journey;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.Task;
using Azur.Gameplay.UI;
using Azur.Gameplay.World.Proxy;
using Cysharp.Threading.Tasks;
using Gameplay.Manager.UIManager;
using Gameplay.Modules.Integrate;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Managers.I18NManager;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI.BlackMask;
using UnityEngine;
using UnityEngine.UI;

namespace Lens.Gameplay.UI;

public class ModuleTask : UIModule, ITaskHudModule, IGamepadTaskHUDFocus
{
	private readonly struct LayoutRefreshBatch(ModuleTask owner) : IDisposable
	{
		private readonly ModuleTask m_owner = owner;

		public void Dispose()
		{
			m_owner.EndLayoutRefreshBatch();
		}
	}

	private const string TASK_LIST_ACTIVE = "taskListActive";

	private const string GO_MODULE_TASK = "go_moduleTask";

	private const string MAIN_TASK = "mainTask";

	private const string SUB_TASK = "subTask";

	private const string SUB_TASK_SHOW = "subTaskShow";

	private GameObjectBinderWrapBool m_taskListActive;

	private GameObjectBinderWrapBool m_goModuleTask;

	private UIBindingBinderWrap<CellTaskItem> m_mainTask;

	private UIBindingBinderWrap<CellTaskItem> m_subTask;

	private GameObjectBinderWrapBool m_subTaskShow;

	private const string LAYOUT_TASK = "layoutTask";

	private const string RECT_TASK = "rectTask";

	private const string CONTENT_SIZE_FILTER = "contentSizeFilter";

	private VerticalLayoutGroup m_layoutTask;

	private RectTransform m_rectTask;

	private ContentSizeFitter m_contentSizeFilter;

	private const int TaskSystemId = 14;

	private const int InitialPlayerTaskId = 106001;

	private const int InitialPlayerTaskTraceStartNodeId = 5;

	private readonly Dictionary<int, List<RectTransform>> m_systemToTrans = new Dictionary<int, List<RectTransform>>();

	private readonly Dictionary<int, SystemLocker> m_systemLockers = new Dictionary<int, SystemLocker>();

	private bool m_isShow;

	private bool m_isPlayAnimation;

	private bool m_newChallengeTargetShowing;

	private int m_curKeyTargetCount;

	private int m_cutKeyUpdateTargetNum;

	private string m_lastHandledMainTaskAnimKey = string.Empty;

	private string m_lastHandledNonMainTaskAnimKey = string.Empty;

	private bool m_isRebuildingTaskHudForSelection;

	private bool m_playableChallengeMainActive;

	private bool m_playableChallengeNonMainActive;

	private bool m_taskRefreshPending;

	private bool m_pendingInitialPlayerTaskTraceStart;

	private bool m_initialPlayerTaskTraceStartHandled;

	private CancellationTokenSource m_initialPlayerTaskTraceStartCts;

	private CellTaskItem curSelectedTaskItem;

	private bool m_dirty;

	private bool m_onTop;

	private bool m_layoutDirty;

	private int m_layoutRefreshBatchDepth;

	private bool m_closeNoDestroy;

	internal bool IsBatchingLayoutRefresh => m_layoutRefreshBatchDepth > 0;

	public override void BindComponent()
	{
		base.BindComponent();
		m_layoutTask = bind.GetComponent<VerticalLayoutGroup>("layoutTask");
		m_rectTask = bind.GetComponent<RectTransform>("rectTask");
		m_contentSizeFilter = bind.GetComponent<ContentSizeFitter>("contentSizeFilter");
		m_taskListActive = new GameObjectBinderWrapBool("taskListActive", bind);
		m_goModuleTask = new GameObjectBinderWrapBool("go_moduleTask", bind);
		m_mainTask = new UIBindingBinderWrap<CellTaskItem>("mainTask", bind, this);
		m_subTask = new UIBindingBinderWrap<CellTaskItem>("subTask", bind, this);
		m_subTaskShow = new GameObjectBinderWrapBool("subTaskShow", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_mainTask.Dispose();
		m_subTask.Dispose();
	}

	public override void Created()
	{
		m_mainTask.Value.DefineIsMainTask(isMain: true);
		m_subTask.Value.DefineIsMainTask(isMain: false);
	}

	public override void OnOpen()
	{
		base.OnOpen();
		I18NManager.RegisterI18NEvent(EI18NEvent.ChangeLanguage, OnLanguageChangeEvent);
		AzurWorld.TaskMgr.RegisterEvent(ETaskEvent.RefreshUITask, OnEventRefreshUITask);
		AzurWorld.TaskMgr.RegisterDeferredTaskHudRefresh(RefreshTask);
		EventAdapter<EStoryEvent>.instance.RegisterEvent(EStoryEvent.StoryRealEnd, OnStoryRealEnd);
		GameFlow.flowEvent.Listen(EGameFlowEvent.CutWorldComplete, TaskUpdateHandle);
		AzurWorld.ChallengeMgr.RegisterEvent(EChallengeEvent.ChallengeRefresh, OnEventSyncChallengeData);
		EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.OnChallengeTargetOpen, OnChallengeStart);
		EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.OnChallengeTargetCloseDone, OnChallengeStop);
		EventAdapter<EMainCityEvents>.instance.Listen(EMainCityEvents.SubTaskSetShow, MainCityTaskShow);
		EventAdapter<EMainCityEvents>.instance.Listen(EMainCityEvents.SubTaskSetHide, MainCityTaskHide);
		AzurWorld.TaskMgr.RegisterEvent(ETaskEvent.HasNewTaskComein, RefreshByNewTaskComein);
		AzurWorld.TaskMgr.RegisterEvent(ETaskEvent.ForceUpdateTaskDetailForceStopAnim, OnTaskDetailRefresh);
		AzurWorld.LeftHudFocusMgr?.RegisterEvent(EMainCityLeftHudFocusEvent.Active, OnUpdateFocusState);
		AzurWorld.LeftHudFocusMgr?.RegisterEvent(EMainCityLeftHudFocusEvent.DeActive, OnUpdateFocusState);
		AzurWorld.LeftHudFocusMgr?.RegisterEvent(EMainCityLeftHudFocusEvent.OnFocus, OnUpdateFocusState);
		AzurWorld.LeftHudFocusMgr?.RegisterEvent(EMainCityLeftHudFocusEvent.OnUnFocus, OnUpdateFocusState);
		m_isPlayAnimation = false;
		if (m_layoutTask != null)
		{
			m_layoutTask.padding.top = (AppConfigManager.IsPcPlatformForUI ? (-11) : 0);
		}
		if (!m_closeNoDestroy)
		{
			InitSystem();
		}
	}

	public void HandleTopChange()
	{
		bool flag = IsMainCityOnTop();
		if (m_onTop != flag)
		{
			m_onTop = flag;
			if (!flag)
			{
				SetGamepadFocusKey(isShow: false);
				return;
			}
			ApplyPendingTopResponses();
			RestoreTaskModuleVisibility();
			SettlePendingSubTaskAnimationAfterTopRestore();
		}
	}

	public override void OnShow()
	{
		if (m_closeNoDestroy)
		{
			m_closeNoDestroy = false;
			m_isShow = true;
			m_onTop = IsMainCityOnTop();
			m_mainTask.Value?.SetTaskAnimationSuppressedForPageHide(suppressed: false);
			m_subTask.Value?.SetTaskAnimationSuppressedForPageHide(suppressed: false);
			RefreshTask();
			RestoreTaskModuleVisibility();
			SettlePendingSubTaskAnimationAfterTopRestore();
			ApplyPendingTopResponses();
			return;
		}
		base.OnShow();
		try
		{
			m_isShow = true;
			m_onTop = IsMainCityOnTop();
			m_isPlayAnimation = true;
			m_mainTask.Value?.SetTaskAnimationSuppressedForPageHide(suppressed: false);
			m_subTask.Value?.SetTaskAnimationSuppressedForPageHide(suppressed: false);
			if (!CanApplyTopResponse() || m_playableChallengeMainActive || m_playableChallengeNonMainActive)
			{
				RefreshSelectedTask();
			}
			RefreshTask();
			RestoreTaskModuleVisibility();
			SettlePendingSubTaskAnimationAfterTopRestore();
			ApplyPendingTopResponses();
		}
		catch (Exception)
		{
		}
	}

	public override void OnHide()
	{
		m_isShow = false;
		m_mainTask.Value?.SetTaskAnimationSuppressedForPageHide(suppressed: true);
		m_subTask.Value?.SetTaskAnimationSuppressedForPageHide(suppressed: true);
		base.OnHide();
	}

	public override void OnClose()
	{
		base.OnClose();
		AzurWorld.TaskMgr.UnregisterDeferredTaskHudRefresh(RefreshTask);
		I18NManager.UnregisterI18NEvent(EI18NEvent.ChangeLanguage, OnLanguageChangeEvent);
		AzurWorld.TaskMgr.UnregisterEvent(ETaskEvent.RefreshUITask, OnEventRefreshUITask);
		EventAdapter<EStoryEvent>.instance.UnregisterEvent(EStoryEvent.StoryRealEnd, OnStoryRealEnd);
		GameFlow.flowEvent.Cancel(EGameFlowEvent.CutWorldComplete, TaskUpdateHandle);
		AzurWorld.ChallengeMgr.UnregisterEvent(EChallengeEvent.ChallengeRefresh, OnEventSyncChallengeData);
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.OnChallengeTargetOpen, OnChallengeStart);
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.OnChallengeTargetCloseDone, OnChallengeStop);
		EventAdapter<EMainCityEvents>.instance.Cancel(EMainCityEvents.SubTaskSetShow, MainCityTaskShow);
		EventAdapter<EMainCityEvents>.instance.Cancel(EMainCityEvents.SubTaskSetHide, MainCityTaskHide);
		AzurWorld.TaskMgr.UnregisterEvent(ETaskEvent.HasNewTaskComein, RefreshByNewTaskComein);
		AzurWorld.TaskMgr.UnregisterEvent(ETaskEvent.ForceUpdateTaskDetailForceStopAnim, OnTaskDetailRefresh);
		AzurWorld.LeftHudFocusMgr?.UnregisterEvent(EMainCityLeftHudFocusEvent.Active, OnUpdateFocusState);
		AzurWorld.LeftHudFocusMgr?.UnregisterEvent(EMainCityLeftHudFocusEvent.DeActive, OnUpdateFocusState);
		AzurWorld.LeftHudFocusMgr?.UnregisterEvent(EMainCityLeftHudFocusEvent.OnFocus, OnUpdateFocusState);
		AzurWorld.LeftHudFocusMgr?.UnregisterEvent(EMainCityLeftHudFocusEvent.OnUnFocus, OnUpdateFocusState);
		m_dirty = false;
		m_onTop = false;
		m_layoutDirty = false;
		m_closeNoDestroy = true;
		m_pendingInitialPlayerTaskTraceStart = false;
		m_initialPlayerTaskTraceStartCts?.Cancel();
		m_initialPlayerTaskTraceStartCts?.Dispose();
		m_initialPlayerTaskTraceStartCts = null;
		BlackMaskCallBackHelper.Unregister(BlackMaskCallBackHelper.Stage.Closed, OnStoryEndMaskClosedForInitialTask);
	}

	public override void Destroy()
	{
		LuaShitManager.ShortCutManager.DoAction("clearShortKeyFlag", this);
		DestroyAllLocker();
		m_closeNoDestroy = false;
		base.Destroy();
	}

	public CellTaskItem GetSelectedTaskItem()
	{
		return curSelectedTaskItem;
	}

	private void RefreshSelectedTask(List<int> hudTaskIds = null)
	{
		if (hudTaskIds == null)
		{
			hudTaskIds = GetTaskHudList();
		}
		using (BeginLayoutRefreshBatch())
		{
			int currentTraceTargetId = StoreManager.GetStore<JourneyStore>().GetCurrentTraceTargetId();
			bool flag = AzurWorld.JourneyMgr.IsCurrentMainTaskNeedFinishJourneyReward() && currentTraceTargetId > 0;
			int currentSelectedTraceTaskId = AzurWorld.TaskMgr.GetTaskUIModule().GetCurrentSelectedTraceTaskId();
			m_mainTask.Value.HideCutKey();
			m_subTask.Value.HideCutKey();
			if (!flag)
			{
				MemtionJourneyRefresh();
			}
			int currentTaskId = m_mainTask.Value.GetCurrentTaskId();
			int currentTaskId2 = m_subTask.Value.GetCurrentTaskId();
			CellTaskItem selectedTaskItem;
			if (currentSelectedTraceTaskId == -1)
			{
				int pendingMainTaskId = GetPendingMainTaskId(hudTaskIds);
				if (pendingMainTaskId > 0)
				{
					curSelectedTaskItem = m_mainTask.Value;
					AzurWorld.TaskMgr.GetTaskUIModule().SetCurrentSelectedTaskId(pendingMainTaskId);
				}
				else if (currentTaskId <= 0)
				{
					if (currentTaskId2 == -1)
					{
						if (curSelectedTaskItem != null)
						{
							curSelectedTaskItem = null;
						}
						return;
					}
					curSelectedTaskItem = m_subTask.Value;
					AzurWorld.TaskMgr.GetTaskUIModule().SetCurrentSelectedTaskId(currentTaskId2);
				}
				else
				{
					curSelectedTaskItem = m_mainTask.Value;
					AzurWorld.TaskMgr.GetTaskUIModule().SetCurrentSelectedTaskId(currentTaskId);
				}
			}
			else if (currentTaskId == currentSelectedTraceTaskId)
			{
				if (currentTaskId != 0)
				{
					curSelectedTaskItem = m_mainTask.Value;
				}
				else
				{
					curSelectedTaskItem = m_subTask.Value;
				}
			}
			else if (currentTaskId2 == currentSelectedTraceTaskId)
			{
				curSelectedTaskItem = m_subTask.Value;
			}
			else if (TryGetPendingSelectedTaskItem(currentSelectedTraceTaskId, currentTaskId, currentTaskId2, hudTaskIds, out selectedTaskItem))
			{
				curSelectedTaskItem = selectedTaskItem;
			}
			if (curSelectedTaskItem != null && !flag)
			{
				curSelectedTaskItem.SetCutKey(isShowCutKey: true);
			}
			m_mainTask.Value.RefreshTaskSize();
			m_subTask.Value.RefreshTaskSize();
			if (m_layoutDirty)
			{
				m_layoutDirty = false;
				CheckLayoutSize();
			}
		}
	}

	public void RefreshTaskSize()
	{
		if (!CanApplyTopResponse())
		{
			m_layoutDirty = true;
			return;
		}
		using (BeginLayoutRefreshBatch())
		{
			m_layoutDirty = false;
			RefreshTaskCellSizes();
			CheckLayoutSize();
		}
	}

	private void RefreshTaskCellSizes()
	{
		m_mainTask.Value?.RefreshTaskSize();
		m_subTask.Value?.RefreshTaskSize();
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
			m_isPlayAnimation = false;
			RefreshCutKey();
		}
	}

	public void CheckLayoutSize()
	{
		if (IsBatchingLayoutRefresh || !CanApplyTopResponse())
		{
			m_layoutDirty = true;
			return;
		}
		LayoutRebuilder.ForceRebuildLayoutImmediate(m_rectTask);
		bool flag = LayoutUtility.GetPreferredHeight(m_rectTask) + (AppConfigManager.IsPcPlatformForUI ? 37.47f : 17f) >= (AppConfigManager.IsPcPlatformForUI ? 290f : 240f);
		if (m_contentSizeFilter != null && flag != m_contentSizeFilter.enabled)
		{
			m_contentSizeFilter.enabled = flag;
			LayoutRebuilder.ForceRebuildLayoutImmediate(m_rectTask);
		}
		VarList varList = VarList.Get();
		varList.AddBool(flag);
		AzurWorld.TaskMgr.Dispatch(ETaskEvent.RefreshTaskLayoutMax, varList);
	}

	private LayoutRefreshBatch BeginLayoutRefreshBatch()
	{
		m_layoutRefreshBatchDepth++;
		return new LayoutRefreshBatch(this);
	}

	private void EndLayoutRefreshBatch()
	{
		if (--m_layoutRefreshBatchDepth == 0)
		{
			if (m_layoutDirty)
			{
				m_layoutDirty = false;
				CheckLayoutSize();
			}
			if (CanApplyTopResponse())
			{
				m_mainTask.Value?.FlushPendingDetailTextMeshRefresh();
				m_subTask.Value?.FlushPendingDetailTextMeshRefresh();
			}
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

	private void OnChallengeStart(EWorldEvent id, VarList args)
	{
		m_newChallengeTargetShowing = true;
		SetTaskModuleActiveByChallengeData();
	}

	private void OnChallengeStop(EWorldEvent id, VarList args)
	{
		m_newChallengeTargetShowing = false;
		SetTaskModuleActiveByChallengeData();
	}

	private void MainCityTaskShow(EMainCityEvents id, VarList args)
	{
		if (AzurWorld.TaskMgr.GetTaskUIModule().IsNonMainTraceTaskIsRunningEnd())
		{
			SetSubTaskShowActive(isActive: true);
			ShowOrHideSubTaskList(isShow: true);
			if (CanApplyTopResponse())
			{
				m_subTask.Value?.SetTaskAnimationSuppressedForPageHide(suppressed: false);
			}
			PlayCellTaskAnim(m_subTask.Value, isMain: false);
		}
	}

	private void MainCityTaskHide(EMainCityEvents id, VarList args)
	{
		m_subTaskShow.Value = false;
		ShowOrHideSubTaskList(isShow: false);
	}

	private void ShowOrHideSubTaskList(bool isShow)
	{
		m_subTask.Value.SetSelfActive(isShow && CanShowSubTaskHud() && m_subTask.Value.GetCurrentTaskId() > 0);
	}

	private static bool CanShowSubTaskHud()
	{
		return StoreManager.GetStore<MainCityTaskUIControlStore>().GetCurrentTraceUIType() == MainCityTaskUIType.Task;
	}

	private void SetSubTaskShowActive(bool isActive)
	{
		if (m_subTaskShow.bindData.obj != null)
		{
			m_subTaskShow.Value = isActive;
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

	private void OnEventRefreshUITask(ETaskEvent id, VarList args)
	{
		RefreshTask();
	}

	private void RefreshTask()
	{
		if (AzurWorld.TaskMgr.TryDeferTaskHudRefresh() || !TryBeginTaskHudRefresh())
		{
			return;
		}
		if (m_playableChallengeMainActive || m_playableChallengeNonMainActive)
		{
			m_taskRefreshPending = true;
			return;
		}
		List<int> taskHudList = GetTaskHudList();
		RefreshSelectedTask(taskHudList);
		TaskUILogicModule taskUIModule = AzurWorld.TaskMgr.GetTaskUIModule();
		List<TraceTaskModuleChangeData> list = taskUIModule.TaskShowChangeResult();
		if (taskHudList == null || taskHudList.Count == 0)
		{
			m_taskRefreshPending = false;
			HideTaskHudItems();
			return;
		}
		if (list == null || list.Count == 0)
		{
			RefreshTaskHudWithoutChangeData(taskHudList);
			return;
		}
		m_taskRefreshPending = false;
		ShowOrHideTaskList(isShow: true);
		TaskItemUIRefreshData presentableTaskData = taskUIModule.GetPresentableTaskData(isMain: true);
		if (!TryDelayInitialPlayerTaskTraceStart(m_mainTask.Value, presentableTaskData))
		{
			PlayCellTaskAnim(m_mainTask.Value, isMain: true, DefaultPlay: false, taskHudList);
		}
		TaskItemUIRefreshData presentableTaskData2 = taskUIModule.GetPresentableTaskData(isMain: false);
		bool flag = ShouldPlayFirstSubTaskTraceStart(m_subTask.Value, presentableTaskData2);
		bool flag2 = taskUIModule.GetActiveSubTaskQueue().Count > 1;
		if ((taskHudList.Count > 1) | flag2 | flag)
		{
			if (taskHudList.Count <= 1)
			{
				m_taskRefreshPending = true;
			}
			if (flag2)
			{
				PlayCellTaskAnim(m_subTask.Value, isMain: false, DefaultPlay: false, taskHudList);
			}
			else if (flag)
			{
				PlayCellTaskAnim(m_subTask.Value, isMain: false, DefaultPlay: false, taskHudList);
			}
			else
			{
				bool flag3 = presentableTaskData2 != null && presentableTaskData2.isValid && presentableTaskData2.taskId > 0;
				m_subTask.Value.SetSelfActive(CanShowSubTaskHud() && ((m_subTask.Value.GetCurrentTaskId() > 0) | flag3));
				TryRefreshSingleSubTaskWithoutAnimation(taskHudList);
			}
		}
		else
		{
			m_subTask.Value.SetTaskEnd();
		}
		AzurWorld.LeftHudFocusMgr?.TryActivateFocusTaskUI(EGamepadFocusTaskUI.Task);
	}

	private void TryRefreshSingleSubTaskWithoutAnimation(List<int> taskIds)
	{
		if (taskIds == null || taskIds.Count <= 1 || !CanShowSubTaskHud() || m_subTask.Value == null)
		{
			return;
		}
		int nonMainHudTaskId = GetNonMainHudTaskId(taskIds);
		if (nonMainHudTaskId > 0 && IsTaskCellOutOfDate(m_subTask.Value, nonMainHudTaskId) && m_subTask.Value.IsTaskItemAnimFinished())
		{
			TaskItemUIRefreshData presentableTaskData = AzurWorld.TaskMgr.GetTaskUIModule().GetPresentableTaskData(isMain: false);
			if (presentableTaskData != null && presentableTaskData.isValid && presentableTaskData.taskId == nonMainHudTaskId)
			{
				m_subTask.Value.RefreshInitialPresentationWithoutAnimation(presentableTaskData);
			}
		}
	}

	private void PlayAllTaskAnim()
	{
		if (TryBeginTaskHudRefresh() && TryGetOwnedTaskHudList(out var taskIds))
		{
			PlayAllTaskAnim(taskIds);
		}
	}

	private bool TryBeginTaskHudRefresh()
	{
		if (!CanApplyTopResponse())
		{
			m_dirty = true;
			return false;
		}
		m_dirty = false;
		return true;
	}

	private static bool IsMainCityOnTop()
	{
		return UIManager.GetTopPage(EUIGroup.Stack)?.name == UIPageName.pageMainCity;
	}

	private bool CanApplyTopResponse()
	{
		if (m_isShow && m_onTop)
		{
			return IsMainCityOnTop();
		}
		return false;
	}

	private void ApplyPendingTopResponses()
	{
		if (CanApplyTopResponse())
		{
			if (m_dirty)
			{
				RefreshTask();
			}
			if (m_layoutDirty)
			{
				RefreshTaskSize();
			}
		}
	}

	private void SettlePendingSubTaskAnimationAfterTopRestore()
	{
		if (!CanApplyTopResponse() || !CanShowSubTaskHud() || (m_subTask.Value != null && m_subTask.Value.IsPlaying() && !m_subTask.Value.IsTaskItemAnimFinished()))
		{
			return;
		}
		TaskUILogicModule taskUIModule = AzurWorld.TaskMgr.GetTaskUIModule();
		List<TaskItemUIRefreshData> activeSubTaskQueue = taskUIModule.GetActiveSubTaskQueue();
		if (activeSubTaskQueue.Count <= 1)
		{
			return;
		}
		int selectedTaskIdRaw = taskUIModule.GetSelectedTaskIdRaw();
		bool flag = false;
		for (int i = 0; i < activeSubTaskQueue.Count; i++)
		{
			TaskItemUIRefreshData taskItemUIRefreshData = activeSubTaskQueue.get_Item(i);
			if (taskItemUIRefreshData != null && taskItemUIRefreshData.taskId == selectedTaskIdRaw && taskItemUIRefreshData.isExplicitTraceTaskSelection)
			{
				flag = true;
				break;
			}
		}
		if (flag)
		{
			TaskItemUIRefreshData taskItemUIRefreshData2 = taskUIModule.BuildTaskItemUIRefreshData(selectedTaskIdRaw, isLimitDetail: false);
			if (taskItemUIRefreshData2 != null && taskItemUIRefreshData2.isValid && taskItemUIRefreshData2.taskId == selectedTaskIdRaw && taskItemUIRefreshData2.nodeId > 0 && (taskItemUIRefreshData2.detailDatas?.Count ?? 0) > 0)
			{
				m_subTask.Value.RefreshInitialPresentationWithoutAnimation(taskItemUIRefreshData2);
				m_subTask.Value.SetSelfActive(isActive: true);
				return;
			}
		}
		TaskItemUIRefreshData presentableTaskData = taskUIModule.GetPresentableTaskData(isMain: false);
		if (presentableTaskData != null)
		{
			m_subTask.Value.RefreshInitialPresentationWithoutAnimation(presentableTaskData);
			m_subTask.Value.SetSelfActive(isActive: true);
		}
	}

	private void PlayAllTaskAnim(List<int> taskIds)
	{
		try
		{
			if (taskIds == null || taskIds.Count == 0)
			{
				m_taskRefreshPending = false;
				HideTaskHudItems();
				return;
			}
			AzurWorld.TaskMgr.GetTaskUIModule().StopAllAnimationProcess();
			m_curKeyTargetCount = 0;
			m_cutKeyUpdateTargetNum = 1;
			ShowOrHideTaskList(isShow: true);
			if (taskIds != null && taskIds.Count > 0)
			{
				taskIds.get_Item(0);
			}
			m_mainTask.Value.SetSelfActive(isActive: true);
			PlayCellTaskAnimOrRefresh(m_mainTask.Value, isMain: true, DefaultPlay: true, taskIds);
			if (taskIds != null && taskIds.Count > 1)
			{
				int nonMainHudTaskId = GetNonMainHudTaskId(taskIds);
				if (nonMainHudTaskId > 0 && !m_playableChallengeNonMainActive && !m_playableChallengeMainActive)
				{
					m_cutKeyUpdateTargetNum++;
					PlayCellTaskAnimOrRefresh(m_subTask.Value, isMain: false, DefaultPlay: true, taskIds);
				}
				else if (nonMainHudTaskId <= 0)
				{
					m_subTask.Value.SetTaskEnd();
				}
			}
			else
			{
				m_subTask.Value.SetTaskEnd();
			}
			AzurWorld.TaskMgr.GetTaskUIModule().TaskShowChangeResult();
		}
		catch (Exception ex)
		{
			MJLog.LogError("任务栏动画播放错误，请检查逻辑:{0}", InputManager.GetFullStackTrace(ex), ELogModule.ModuleTask);
		}
	}

	private void PlayCellTaskAnim(CellTaskItem cell, bool isMain, bool DefaultPlay = false, List<int> hudTaskIds = null)
	{
		if (cell == null)
		{
			return;
		}
		TaskUILogicModule taskUIModule = AzurWorld.TaskMgr.GetTaskUIModule();
		if (!isMain && !CanShowSubTaskHud())
		{
			cell.SetSelfActive(isActive: false);
			cell.PlayAnimState(isMain: false);
			return;
		}
		if (hudTaskIds == null)
		{
			hudTaskIds = taskUIModule.GetModuleTaskHudList(isDungeonModule: false);
		}
		bool flag = isMain && hudTaskIds != null && hudTaskIds.Count > 0 && hudTaskIds.get_Item(0) == 0;
		TaskItemUIRefreshData presentableTaskData = taskUIModule.GetPresentableTaskData(isMain);
		if (flag)
		{
			TaskItemUIRefreshData taskItemUIRefreshData = presentableTaskData ?? taskUIModule.GetTaskItemUIRefreshData(isMain: true);
			if (taskItemUIRefreshData != null && taskItemUIRefreshData.isValid && taskItemUIRefreshData.taskId <= 0 && (taskItemUIRefreshData.detailDatas?.Count ?? 0) > 0)
			{
				cell.RefreshInitialPresentationWithoutAnimation(taskItemUIRefreshData);
				cell.SetSelfActive(isActive: true);
				return;
			}
		}
		if (cell.GetCurrentTaskId() <= 0 && !flag)
		{
			if (presentableTaskData == null)
			{
				if (!isMain && HasPendingSubTaskTraceStart(taskUIModule))
				{
					cell.SetSelfActive(isActive: true);
					cell.PlayAnimState(isMain, DefaultPlay);
				}
				else
				{
					cell.SetSelfActive(isActive: false);
				}
				return;
			}
			if (ShouldRestoreRebuiltTaskWithoutAnimation(taskUIModule, cell, presentableTaskData, isMain))
			{
				cell.RefreshInitialPresentationWithoutAnimation(presentableTaskData);
				cell.SetSelfActive(isActive: true);
				return;
			}
			if (!ShouldPlayFirstSubTaskTraceStart(cell, presentableTaskData))
			{
				cell.RefreshInitialPresentationWithoutAnimation(presentableTaskData);
				cell.SetSelfActive(isActive: true);
				return;
			}
			cell.PrepareTaskTraceStartPresentation(presentableTaskData);
		}
		cell.SetSelfActive(isActive: true);
		cell.PlayAnimState(isMain, DefaultPlay);
	}

	private static bool ShouldRestoreRebuiltTaskWithoutAnimation(TaskUILogicModule taskUIModule, CellTaskItem cell, TaskItemUIRefreshData presentableData, bool isMain)
	{
		if (cell != null && cell.GetCurrentTaskId() <= 0 && presentableData != null && presentableData.isValid)
		{
			List<CellTaskDetailData> detailDatas = presentableData.detailDatas;
			if (detailDatas != null && detailDatas.Count != 0)
			{
				TaskItemUIRefreshData taskItemUIRefreshData = taskUIModule.GetTaskItemUIRefreshData(isMain);
				if (taskItemUIRefreshData != null && taskItemUIRefreshData.isValid && taskItemUIRefreshData.taskId == presentableData.taskId)
				{
					return taskItemUIRefreshData.nodeId == presentableData.nodeId;
				}
				return false;
			}
		}
		return false;
	}

	private static bool HasPendingSubTaskTraceStart(TaskUILogicModule taskUIModule)
	{
		List<TaskItemUIRefreshData> activeSubTaskQueue = taskUIModule.GetActiveSubTaskQueue();
		for (int i = 0; i < activeSubTaskQueue.Count; i++)
		{
			TaskItemUIRefreshData taskItemUIRefreshData = activeSubTaskQueue.get_Item(i);
			if (taskItemUIRefreshData != null && taskItemUIRefreshData.isValid && taskItemUIRefreshData.taskId > 0 && taskItemUIRefreshData.nodeId > 0 && !taskItemUIRefreshData.isInitialTaskLoad && taskItemUIRefreshData.taskChangeReason == TaskChangeStateType.TaskTraceStart)
			{
				return true;
			}
		}
		return false;
	}

	private static bool ShouldPlayFirstSubTaskTraceStart(CellTaskItem cell, TaskItemUIRefreshData data)
	{
		if (cell != null && cell.GetCurrentTaskId() <= 0 && data != null && data.isValid && data.taskChangeReason == TaskChangeStateType.TaskTraceStart && data.isRealTaskTraceStart && !data.isInitialTaskLoad)
		{
			return !data.isExplicitTraceTaskSelection;
		}
		return false;
	}

	private void PlayCellTaskAnimOrRefresh(CellTaskItem cell, bool isMain, bool DefaultPlay = true, List<int> hudTaskIds = null)
	{
		if (cell != null)
		{
			PlayCellTaskAnim(cell, isMain, DefaultPlay, hudTaskIds);
		}
	}

	public void OnTaskItemAnimationFinished()
	{
		if (!CanApplyTopResponse())
		{
			if (m_taskRefreshPending)
			{
				m_dirty = true;
			}
			return;
		}
		RefreshTaskCutKey();
		if (m_taskRefreshPending)
		{
			RefreshTask();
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

	private bool TryDelayInitialPlayerTaskTraceStart(CellTaskItem cell, TaskItemUIRefreshData data)
	{
		if (!IsInitialPlayerTaskTraceStartData(data))
		{
			m_pendingInitialPlayerTaskTraceStart = false;
			return false;
		}
		if (cell != null && cell.GetCurrentTaskId() == data.taskId && cell.GetCurrentNodeId() == data.nodeId)
		{
			return m_pendingInitialPlayerTaskTraceStart;
		}
		if (m_initialPlayerTaskTraceStartHandled)
		{
			return false;
		}
		cell?.RefreshInitialPresentationWithoutAnimation(data);
		cell?.SetSelfActive(isActive: true);
		m_pendingInitialPlayerTaskTraceStart = true;
		m_initialPlayerTaskTraceStartHandled = true;
		return true;
	}

	private static bool IsInitialPlayerTaskTraceStartData(TaskItemUIRefreshData data)
	{
		if (data != null && data.isValid && data.taskId == 106001 && data.nodeId == 5 && data.taskChangeReason == TaskChangeStateType.TaskTraceStart)
		{
			return data.isRealTaskTraceStart;
		}
		return false;
	}

	private void OnStoryRealEnd(EStoryEvent id, VarList args)
	{
		if (!m_pendingInitialPlayerTaskTraceStart)
		{
			return;
		}
		TaskUILogicModule taskUIModule = AzurWorld.TaskMgr.GetTaskUIModule();
		if (taskUIModule == null)
		{
			return;
		}
		TaskItemUIRefreshData taskItemUIRefreshData = taskUIModule.BuildTaskItemUIRefreshData(106001, TaskChangeStateType.TaskTraceStart, TaskAnimType.None, TaskAnimState.None, isMain: true);
		if (taskItemUIRefreshData != null && taskItemUIRefreshData.isValid && taskItemUIRefreshData.taskId == 106001 && taskItemUIRefreshData.nodeId == 5)
		{
			List<CellTaskDetailData> detailDatas = taskItemUIRefreshData.detailDatas;
			if (detailDatas != null && detailDatas.Count != 0)
			{
				if (BlackMaskManager.Instance != null && BlackMaskManager.Instance.IsShowing(EBlackMaskSource.StoryEnd))
				{
					BlackMaskCallBackHelper.Unregister(BlackMaskCallBackHelper.Stage.Closed, OnStoryEndMaskClosedForInitialTask);
					BlackMaskCallBackHelper.Register(BlackMaskCallBackHelper.Stage.Closed, OnStoryEndMaskClosedForInitialTask);
				}
				else
				{
					PlayInitialPlayerTaskTraceStartAfterStory();
				}
				return;
			}
		}
		m_pendingInitialPlayerTaskTraceStart = false;
	}

	private void OnStoryEndMaskClosedForInitialTask(BlackMaskRecord record)
	{
		if (record == null || record.Source != EBlackMaskSource.StoryEnd)
		{
			return;
		}
		BlackMaskCallBackHelper.Unregister(BlackMaskCallBackHelper.Stage.Closed, OnStoryEndMaskClosedForInitialTask);
		if (!m_pendingInitialPlayerTaskTraceStart)
		{
			return;
		}
		m_initialPlayerTaskTraceStartCts?.Cancel();
		m_initialPlayerTaskTraceStartCts?.Dispose();
		m_initialPlayerTaskTraceStartCts = new CancellationTokenSource();
		CancellationToken token = m_initialPlayerTaskTraceStartCts.Token;
		UniTask.DelayFrame(2, PlayerLoopTiming.Update, token).ContinueWith(() =>
		{
			if (!token.IsCancellationRequested && m_pendingInitialPlayerTaskTraceStart)
			{
				PlayInitialPlayerTaskTraceStartAfterStory();
			}
		}).Forget();
	}

	private void PlayInitialPlayerTaskTraceStartAfterStory()
	{
		m_pendingInitialPlayerTaskTraceStart = false;
		TaskItemUIRefreshData taskItemUIRefreshData = AzurWorld.TaskMgr.GetTaskUIModule()?.BuildTaskItemUIRefreshData(106001, TaskChangeStateType.TaskTraceStart, TaskAnimType.None, TaskAnimState.None, isMain: true);
		if (taskItemUIRefreshData != null && taskItemUIRefreshData.isValid && taskItemUIRefreshData.taskId == 106001 && taskItemUIRefreshData.nodeId == 5)
		{
			List<CellTaskDetailData> detailDatas = taskItemUIRefreshData.detailDatas;
			if (detailDatas != null && detailDatas.Count != 0)
			{
				m_mainTask.Value?.PlayInitialPlayerTaskTraceStart(taskItemUIRefreshData);
			}
		}
	}

	private CellTaskItemData CreateTaskData(int taskId, TaskChangeStateType taskChangeReason, TaskAnimType taskTraceChangeType, TaskAnimState taskTraceChangeState, Dictionary<int, TaskTargetChangeType> index2Details)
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

	private TaskItemUIRefreshData CreateTaskUIRefreshData(int taskId, TaskChangeStateType taskChangeReason, TaskAnimType taskTraceChangeType, TaskAnimState taskTraceChangeState, bool isMain)
	{
		return AzurWorld.TaskMgr.GetTaskUIModule().BuildTaskItemUIRefreshData(taskId, taskChangeReason, taskTraceChangeType, taskTraceChangeState, isMain);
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

	private void RefreshTaskHudWithoutChangeData(List<int> taskIds)
	{
		if (!CanShowSubTaskHud())
		{
			m_subTask.Value?.SetSelfActive(isActive: false);
		}
		if (taskIds == null || taskIds.Count == 0)
		{
			m_taskRefreshPending = false;
			HideTaskHudItems();
		}
		else if (NeedRebuildTaskHud(taskIds))
		{
			PlayAllTaskAnim();
		}
	}

	private bool TryGetOwnedTaskHudList(out List<int> taskIds)
	{
		taskIds = GetTaskHudList();
		if (taskIds != null && taskIds.Count > 0)
		{
			return true;
		}
		m_taskRefreshPending = false;
		HideTaskHudItems();
		return false;
	}

	private bool NeedRebuildTaskHud(List<int> taskIds)
	{
		if (m_mainTask.Value == null || m_subTask.Value == null)
		{
			return false;
		}
		if (taskIds.Count > 0 && IsTaskCellOutOfDate(m_mainTask.Value, taskIds.get_Item(0)))
		{
			return true;
		}
		if (taskIds.Count > 1)
		{
			if (!CanShowSubTaskHud())
			{
				return false;
			}
			return IsTaskCellOutOfDate(m_subTask.Value, GetNonMainHudTaskId(taskIds));
		}
		if (CanShowSubTaskHud())
		{
			return m_subTask.Value.IsSelfActive();
		}
		return false;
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

	private void HideTaskHudItems()
	{
		m_mainTask.Value?.SetTaskEnd();
		m_mainTask.Value?.SetSelfActive(isActive: false);
		m_subTask.Value?.SetTaskEnd();
		m_subTask.Value?.SetSelfActive(isActive: false);
		ShowOrHideTaskList(isShow: false);
	}

	private void OnEventSyncChallengeData(EChallengeEvent id, VarList args)
	{
		SetTaskModuleActiveByChallengeData();
	}

	internal void HandlePlayableChallengeTaskUI(VarList args)
	{
		if (args == null || args.count < 3 || args.GetBool(2))
		{
			return;
		}
		int num = args.GetInt(0);
		bool flag = args.GetBool(1);
		CellTaskItem cellTaskItem = (flag ? m_mainTask.Value : m_subTask.Value);
		if (cellTaskItem == null)
		{
			return;
		}
		switch (num)
		{
		case 0:
		{
			string title = ((args.count > 3) ? args.GetString(3) : string.Empty);
			List<string> list = new List<string>();
			for (int i = 4; i < args.count; i++)
			{
				list.Add(args.GetString(i));
			}
			if (cellTaskItem.IsPlaying() || !cellTaskItem.IsTaskItemAnimFinished())
			{
				cellTaskItem.StopTaskItemAnim();
				m_taskRefreshPending = true;
			}
			if (flag)
			{
				m_playableChallengeMainActive = true;
				m_subTask.Value.SetSelfActive(isActive: false);
			}
			else
			{
				m_playableChallengeNonMainActive = true;
				m_mainTask.Value.SetSelfActive(isActive: false);
			}
			ShowOrHideTaskList(isShow: true);
			cellTaskItem.RefreshChallengeTargetUI(title, list, playAnimation: true);
			cellTaskItem.SetSelfActive(isActive: true);
			SetTaskModuleActiveByChallengeData();
			break;
		}
		case 1:
			cellTaskItem.HideChallengeTemporary();
			break;
		case 2:
			if (flag)
			{
				m_playableChallengeMainActive = false;
			}
			else
			{
				m_playableChallengeNonMainActive = false;
			}
			cellTaskItem.ReleaseChallengeOccupation();
			SetTaskModuleActiveByChallengeData();
			PlayAllTaskAnim();
			break;
		}
	}

	private void SetTaskModuleActiveByChallengeData()
	{
		bool flag = IsMainCityOnTop();
		if (!m_isShow || !m_onTop || !flag)
		{
			return;
		}
		if (m_playableChallengeMainActive || m_playableChallengeNonMainActive)
		{
			if (!m_goModuleTask.Value)
			{
				m_goModuleTask.Value = true;
			}
		}
		else
		{
			IReadOnlyList<ChallengeItemDungeon> currentDungeonItems = AzurWorld.ChallengeMgr.GetCurrentDungeonItems();
			bool value = (currentDungeonItems == null || currentDungeonItems.Count == 0) && !m_newChallengeTargetShowing;
			m_goModuleTask.Value = value;
		}
	}

	private void RestoreTaskModuleVisibility()
	{
		SyncChallengeTargetShowing();
		SetTaskModuleActiveByChallengeData();
		if (LuaShitManager.L_WorldManager.DoFunc<EWorldType>("getCurModule") == EWorldType.Rogue)
		{
			m_goModuleTask.Value = false;
		}
	}

	private void SyncChallengeTargetShowing()
	{
		m_newChallengeTargetShowing = AzurWorld.ChallengeMgr != null && AzurWorld.ChallengeMgr.CheckChallengeTargetUIOpened();
	}

	private List<int> GetTaskHudList()
	{
		return AzurWorld.TaskMgr.GetTaskUIModule().GetModuleTaskHudList(isDungeonModule: false);
	}

	private int GetPendingMainTaskId(List<int> taskIds)
	{
		if (taskIds == null || taskIds.Count == 0 || taskIds.get_Item(0) <= 0)
		{
			return -1;
		}
		int num = taskIds.get_Item(0);
		if (!TDBaseTable<TDTaskTable, TDTask, int>.GetInstance().HasKey(num))
		{
			return -1;
		}
		TDTask data = TDBaseTable<TDTaskTable, TDTask, int>.GetData(num);
		if (!(data != null) || data.type != 1)
		{
			return -1;
		}
		return num;
	}

	private void OnTaskDetailRefresh(ETaskEvent id, VarList args)
	{
	}

	private static int GetNonMainHudTaskId(List<int> taskIds)
	{
		if (taskIds == null || taskIds.Count <= 1)
		{
			return 0;
		}
		return taskIds.get_Item(1);
	}

	private bool TryGetPendingSelectedTaskItem(int taskId, int mainTaskId, int nonMainTaskId, List<int> hudTaskIds, out CellTaskItem selectedTaskItem)
	{
		selectedTaskItem = null;
		if (taskId <= 0 || taskId == mainTaskId || taskId == nonMainTaskId)
		{
			return false;
		}
		if (hudTaskIds == null || hudTaskIds.Count == 0)
		{
			return false;
		}
		if (hudTaskIds.get_Item(0) == taskId)
		{
			selectedTaskItem = m_mainTask.Value;
			return true;
		}
		if (GetNonMainHudTaskId(hudTaskIds) == taskId)
		{
			selectedTaskItem = m_subTask.Value;
			return true;
		}
		return false;
	}

	private void MemtionJourneyRefresh()
	{
		if (StoreManager.GetStore<JourneyStore>().GetCurrentShowTraceInfo(out var _, out var _, out var _, out var _) != null)
		{
			AzurWorld.JourneyMgr.Dispatch(EJourneyEvent.UpdateJourneyMemtionRefresh);
		}
	}

	private void SetGamepadFocusKey(bool isShow)
	{
		isShow = isShow && InputManager.IsEnableGamePad;
		if (isShow)
		{
			if (m_mainTask.Value.IsSelfActive())
			{
				m_mainTask.Value.SetGamepadKey(isShow: true);
				m_subTask.Value.SetGamepadKey(isShow: false);
			}
			else if (m_subTask.Value.IsSelfActive())
			{
				m_mainTask.Value.SetGamepadKey(isShow: false);
				m_subTask.Value.SetGamepadKey(isShow: true);
			}
		}
		else
		{
			m_mainTask.Value.SetGamepadKey(isShow: false);
			m_subTask.Value.SetGamepadKey(isShow: false);
			RefreshTaskCutKey();
		}
	}

	public void GetNavigationSelectable(out List<LSelectable> selectables)
	{
		selectables = new List<LSelectable>();
		if (m_mainTask.Value.IsSelfActive())
		{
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
		if (!m_subTask.Value.IsSelfActive())
		{
			return;
		}
		m_subTask.Value.GetCellTaskDetails(out var selectables3);
		foreach (CellTaskDetail item2 in selectables3)
		{
			LSelectable selectable2 = null;
			item2?.GetNavigationSelectable(out selectable2);
			if (selectable2 != null)
			{
				selectables.Add(selectable2);
			}
		}
	}

	public bool CanGamepadFocus()
	{
		if (!m_mainTask.Value.IsSelfActive())
		{
			return m_subTask.Value.IsSelfActive();
		}
		return true;
	}

	private void OnUpdateFocusState(EMainCityLeftHudFocusEvent focusEvent, VarList args)
	{
		if (m_onTop && args != null && args.count != 0 && args.GetInt(0) == 0)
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
