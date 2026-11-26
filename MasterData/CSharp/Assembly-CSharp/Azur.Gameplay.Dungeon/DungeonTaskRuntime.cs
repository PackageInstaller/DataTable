using System;
using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Flows;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Table;
using Azur.Gameplay.World.Proxy;
using Lens.Gameplay.Managers.WorldScene;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI;
using Protocal.Cs;

namespace Azur.Gameplay.Dungeon;

public class DungeonTaskRuntime
{
	private const float AutoExitDelay = 1f;

	private const float SceneReadyExecuteRetryInterval = 0.1f;

	private static DungeonTaskRuntime s_runningRuntime;

	private static DungeonTaskRuntime s_pendingRuntime;

	private int m_dungeonId;

	private int m_currentIndex = -1;

	private int m_lastIndex = -1;

	private bool m_hasTaskSyncBaseline;

	private bool m_isRunning;

	private bool m_isChainCompleted;

	private int m_autoExitTimerId;

	private bool m_autoExitRequested;

	private bool m_enableAutoExit;

	private bool m_isTaskDataSyncListening;

	private bool m_hasReceivedTaskDataSync;

	private bool m_hasObservedUnfinishedTask;

	private bool m_hasRetainedTaskHudFilterContext;

	private bool m_isWaitingSceneReadyToExecuteTask;

	private int m_waitingSceneReadyTaskId;

	private int m_sceneReadyExecuteRetryTimerId;

	private Action m_waitingSceneReadyExecuteTask;

	private Func<bool> m_waitingSceneReadyCanExecuteTask;

	private List<int> m_taskIds;

	public int DungeonId => m_dungeonId;

	public int CurrentIndex => m_currentIndex;

	public bool IsRunning => GetCurrentTaskId() != 0;

	public bool IsChainCompleted => m_isChainCompleted;

	public bool IsDungeonTaskInstance => m_dungeonId != 0;

	public bool HasTaskHudFilterContext
	{
		get
		{
			if (!IsDungeonTaskInstance)
			{
				return m_hasRetainedTaskHudFilterContext;
			}
			return true;
		}
	}

	public static bool TryDelayCurrentTaskUntilSceneReady(int taskId, Action executeTask, Func<bool> canExecuteTask)
	{
		if (s_runningRuntime != null && s_runningRuntime.IsDungeonRuntimeTask(taskId))
		{
			return s_runningRuntime.TryDelayExecuteTaskUntilSceneReady(taskId, executeTask, canExecuteTask);
		}
		if (IsUnrelatedDungeonTaskInCurrentDungeon(taskId))
		{
			return false;
		}
		if (!TryGetDungeonTaskByTaskId(taskId, out var dungeonId, out var taskIds))
		{
			return false;
		}
		if (s_pendingRuntime == null)
		{
			s_pendingRuntime = new DungeonTaskRuntime();
		}
		s_pendingRuntime.PreparePendingDungeonTask(dungeonId, taskIds);
		return s_pendingRuntime.TryDelayExecuteTaskUntilSceneReady(taskId, executeTask, canExecuteTask);
	}

	private static bool IsUnrelatedDungeonTaskInCurrentDungeon(int taskId)
	{
		if (AzurWorld.DungeonMgr == null)
		{
			return false;
		}
		int currentDungeonTaskId = AzurWorld.DungeonMgr.GetCurrentDungeonTaskId();
		if (currentDungeonTaskId > 0)
		{
			return currentDungeonTaskId != taskId;
		}
		ServerDungeonInfo serverDungeonInfo = AzurWorld.DungeonMgr.GetServerDungeonInfo();
		if ((serverDungeonInfo.state != CampaignStatusType.CstStart && serverDungeonInfo.state != CampaignStatusType.CstWin) || serverDungeonInfo.dungeonId == 0 || !TDDungeonTaskTable.TryGetDungeonTask(serverDungeonInfo.dungeonId, out var dungeonTask) || dungeonTask.taskIds == null)
		{
			return false;
		}
		return !dungeonTask.taskIds.Contains(taskId);
	}

	private bool RefreshAndCheckChainCompleted()
	{
		RefreshCurrentIndexFromTaskStore();
		return m_isChainCompleted;
	}

	public bool Start(int dungeonId, bool requestTraceRefresh = true)
	{
		if (!TDDungeonTaskTable.TryGetDungeonTask(dungeonId, out var dungeonTask))
		{
			return false;
		}
		List<int> taskIds = dungeonTask.taskIds;
		if (taskIds == null || taskIds.Count == 0)
		{
			return false;
		}
		if (m_dungeonId == dungeonId && m_taskIds != null)
		{
			RefreshCurrentIndexFromTaskStore();
			if (requestTraceRefresh)
			{
				RequestTraceRefresh();
			}
			RegisterTaskDataSyncEvent();
			return true;
		}
		Stop(EDungeonTaskStopReason.Restart);
		m_dungeonId = dungeonId;
		m_taskIds = new List<int>(taskIds);
		m_currentIndex = 0;
		m_lastIndex = 0;
		m_hasTaskSyncBaseline = false;
		m_isRunning = true;
		m_isChainCompleted = false;
		m_autoExitRequested = false;
		m_enableAutoExit = dungeonTask.autoExit != 0;
		m_hasReceivedTaskDataSync = false;
		m_hasObservedUnfinishedTask = false;
		s_runningRuntime = this;
		RefreshCurrentIndexFromTaskStore();
		if (requestTraceRefresh)
		{
			RequestTraceRefresh();
		}
		RegisterTaskDataSyncEvent();
		return true;
	}

	public void Stop(EDungeonTaskStopReason reason = EDungeonTaskStopReason.None)
	{
		m_hasRetainedTaskHudFilterContext = false;
		if (m_isRunning || m_taskIds != null)
		{
			m_dungeonId = 0;
			m_currentIndex = -1;
			m_lastIndex = -1;
			m_hasTaskSyncBaseline = false;
			m_isRunning = false;
			m_isChainCompleted = false;
			m_autoExitRequested = false;
			m_enableAutoExit = false;
			m_hasReceivedTaskDataSync = false;
			m_hasObservedUnfinishedTask = false;
			ClearSceneReadyExecuteWait();
			if (s_runningRuntime == this)
			{
				s_runningRuntime = null;
			}
			if (s_pendingRuntime == this)
			{
				s_pendingRuntime = null;
			}
			UnregisterTaskDataSyncEvent();
			ClearAutoExitTimer();
			m_taskIds = null;
		}
	}

	public void OnDungeonServerInfoSync(ServerDungeonInfo oldInfo, CampaignInfo info)
	{
		if (info != null)
		{
			if (info.status == CampaignStatusType.CstStart)
			{
				m_hasRetainedTaskHudFilterContext = false;
				TryStartByDungeonInfo(info);
			}
			else if (info.status == CampaignStatusType.CstQuit || info.status == CampaignStatusType.CstLose)
			{
				bool hasRetainedTaskHudFilterContext = info.status == CampaignStatusType.CstLose && (IsDungeonTaskInstance || TDDungeonTaskTable.TryGetDungeonTask((int)info.dungeonId, out var _));
				Stop((info.status == CampaignStatusType.CstQuit) ? EDungeonTaskStopReason.DungeonQuit : EDungeonTaskStopReason.DungeonLose);
				m_hasRetainedTaskHudFilterContext = hasRetainedTaskHudFilterContext;
			}
		}
	}

	private bool TryDelayExecuteTaskUntilSceneReady(int taskId, Action executeTask, Func<bool> canExecuteTask)
	{
		if (!NeedWaitSceneReadyToExecuteTask(taskId))
		{
			return false;
		}
		m_waitingSceneReadyTaskId = taskId;
		m_waitingSceneReadyExecuteTask = executeTask;
		m_waitingSceneReadyCanExecuteTask = canExecuteTask;
		if (m_isWaitingSceneReadyToExecuteTask)
		{
			ScheduleSceneReadyExecuteRetry();
			return true;
		}
		m_isWaitingSceneReadyToExecuteTask = true;
		if (GameFlow.flowEvent != null)
		{
			RegisterSceneReadyExecuteEvents();
		}
		ScheduleSceneReadyExecuteRetry();
		return true;
	}

	public int GetCurrentTaskId()
	{
		RefreshCurrentIndexFromTaskStore();
		if (m_taskIds == null || m_currentIndex < 0 || m_currentIndex >= m_taskIds.Count)
		{
			return 0;
		}
		return m_taskIds.get_Item(m_currentIndex);
	}

	private void TryStartByDungeonInfo(CampaignInfo info)
	{
		if (m_isChainCompleted)
		{
			return;
		}
		int dungeonId = (int)info.dungeonId;
		if (dungeonId == 0 || !TDDungeonTaskTable.TryGetDungeonTask(dungeonId, out var _))
		{
			return;
		}
		if (m_dungeonId == dungeonId && m_taskIds != null)
		{
			int currentTaskIdWithoutRefresh = GetCurrentTaskIdWithoutRefresh();
			RefreshCurrentIndexFromTaskStore();
			int currentTaskIdWithoutRefresh2 = GetCurrentTaskIdWithoutRefresh();
			if (currentTaskIdWithoutRefresh != currentTaskIdWithoutRefresh2)
			{
				RequestTraceRefresh();
			}
		}
		else
		{
			Start(dungeonId);
		}
	}

	private void PreparePendingDungeonTask(int dungeonId, List<int> taskIds)
	{
		m_dungeonId = dungeonId;
		m_taskIds = taskIds;
		m_isRunning = true;
		m_isChainCompleted = false;
	}

	private bool NeedWaitSceneReadyToExecuteTask(int taskId)
	{
		if (!IsDungeonRuntimeTask(taskId))
		{
			return false;
		}
		if (AzurWorld.DungeonMgr == null)
		{
			return false;
		}
		if (!TryGetCurrentDungeonWorldId(out var worldId))
		{
			return true;
		}
		return !IsDungeonSceneReadyToExecuteTask(worldId);
	}

	private static bool TryGetDungeonTaskByTaskId(int taskId, out int dungeonId, out List<int> taskIds)
	{
		dungeonId = 0;
		taskIds = null;
		if (taskId == 0)
		{
			return false;
		}
		if (TryGetCurrentServerDungeonTaskByTaskId(taskId, out dungeonId, out taskIds))
		{
			return true;
		}
		if (!IsTaskTypeDungeon(taskId))
		{
			return false;
		}
		foreach (KeyValuePair<int, TDDungeonTask> item in TDBaseTable<TDDungeonTaskTable, TDDungeonTask, int>.GetInstance())
		{
			List<int> taskIds2 = item.Value.taskIds;
			if (taskIds2 != null && taskIds2.Contains(taskId))
			{
				dungeonId = item.Key;
				taskIds = taskIds2;
				return true;
			}
		}
		return false;
	}

	private static bool TryGetCurrentServerDungeonTaskByTaskId(int taskId, out int dungeonId, out List<int> taskIds)
	{
		dungeonId = 0;
		taskIds = null;
		if (AzurWorld.DungeonMgr == null)
		{
			return false;
		}
		ServerDungeonInfo serverDungeonInfo = AzurWorld.DungeonMgr.GetServerDungeonInfo();
		if ((serverDungeonInfo.state != CampaignStatusType.CstStart && serverDungeonInfo.state != CampaignStatusType.CstWin) || serverDungeonInfo.dungeonId == 0 || !TDDungeonTaskTable.TryGetDungeonTask(serverDungeonInfo.dungeonId, out var dungeonTask))
		{
			return false;
		}
		List<int> taskIds2 = dungeonTask.taskIds;
		if (taskIds2 == null || !taskIds2.Contains(taskId))
		{
			return false;
		}
		dungeonId = serverDungeonInfo.dungeonId;
		taskIds = taskIds2;
		return true;
	}

	private static bool IsTaskTypeDungeon(int taskId)
	{
		TDTask data = TDBaseTable<TDTaskTable, TDTask, int>.GetData(taskId);
		if (data != null)
		{
			return data.type == 11;
		}
		return false;
	}

	private bool IsDungeonRuntimeTask(int taskId)
	{
		if (taskId == 0 || m_taskIds == null)
		{
			return false;
		}
		return m_taskIds.Contains(taskId);
	}

	private bool IsSceneFlowRunning()
	{
		switch (GameFlow.CurRunningFlow)
		{
		case EFlowType.CutWorld:
		case EFlowType.SameSceneTransfer:
		case EFlowType.ReloadWorld:
		case EFlowType.SameSceneTransfer_KiboDuel:
		case EFlowType.CutWorld_KiboDuel:
		case EFlowType.SameSceneTransfer_Near:
			return true;
		default:
			return false;
		}
	}

	private bool TryGetCurrentDungeonWorldId(out int worldId)
	{
		worldId = 0;
		if (AzurWorld.DungeonMgr == null)
		{
			return false;
		}
		ServerDungeonInfo serverDungeonInfo = AzurWorld.DungeonMgr.GetServerDungeonInfo();
		if ((serverDungeonInfo.state != CampaignStatusType.CstStart && serverDungeonInfo.state != CampaignStatusType.CstWin) || serverDungeonInfo.dungeonId != m_dungeonId || serverDungeonInfo.curSceneId <= 0)
		{
			return false;
		}
		TDDungeonScene data = TDBaseTable<TDDungeonSceneTable, TDDungeonScene, int>.GetData(serverDungeonInfo.curSceneId);
		if (data == null || data.mapId <= 0)
		{
			return false;
		}
		worldId = data.mapId;
		return true;
	}

	private bool IsSceneReadyWaitCanceled()
	{
		if (AzurWorld.DungeonMgr == null)
		{
			return false;
		}
		ServerDungeonInfo serverDungeonInfo = AzurWorld.DungeonMgr.GetServerDungeonInfo();
		if (serverDungeonInfo.state == CampaignStatusType.CstQuit || serverDungeonInfo.state == CampaignStatusType.CstLose)
		{
			return true;
		}
		if (serverDungeonInfo.state == CampaignStatusType.CstStart && serverDungeonInfo.dungeonId != 0)
		{
			return serverDungeonInfo.dungeonId != m_dungeonId;
		}
		return false;
	}

	private bool IsDungeonSceneReadyToExecuteTask(int worldId)
	{
		ProxyManager proxyCenter = AzurWorld.proxyCenter;
		if (proxyCenter == null || proxyCenter.curWorldId != worldId || proxyCenter.curWorldType != EWorldType.Dungeon || !proxyCenter.worldStarted)
		{
			return false;
		}
		if (!GameFlow.inLoading && WorldSceneManager.IsLoadingComplete(null))
		{
			return !IsSceneFlowRunning();
		}
		return false;
	}

	private void OnSceneReadyToExecuteTask(EGameFlowEvent id, VarList args)
	{
		if (id == EGameFlowEvent.ScenePrepared || id == EGameFlowEvent.CutWorldEnd || id == EGameFlowEvent.CutWorldComplete || id == EGameFlowEvent.TransferSceneEnd || id == EGameFlowEvent.TransferSceneComplete)
		{
			if (m_sceneReadyExecuteRetryTimerId != 0)
			{
				TimerMgr.instance.Stop(m_sceneReadyExecuteRetryTimerId);
				m_sceneReadyExecuteRetryTimerId = 0;
			}
			TryExecuteWaitingTaskWhenSceneReady();
		}
	}

	private void RegisterSceneReadyExecuteEvents()
	{
		GameFlow.flowEvent.RegisterEvent(EGameFlowEvent.ScenePrepared, OnSceneReadyToExecuteTask);
		GameFlow.flowEvent.RegisterEvent(EGameFlowEvent.CutWorldEnd, OnSceneReadyToExecuteTask);
		GameFlow.flowEvent.RegisterEvent(EGameFlowEvent.CutWorldComplete, OnSceneReadyToExecuteTask);
		GameFlow.flowEvent.RegisterEvent(EGameFlowEvent.TransferSceneEnd, OnSceneReadyToExecuteTask);
		GameFlow.flowEvent.RegisterEvent(EGameFlowEvent.TransferSceneComplete, OnSceneReadyToExecuteTask);
	}

	private void UnregisterSceneReadyExecuteEvents()
	{
		GameFlow.flowEvent.UnregisterEvent(EGameFlowEvent.ScenePrepared, OnSceneReadyToExecuteTask);
		GameFlow.flowEvent.UnregisterEvent(EGameFlowEvent.CutWorldEnd, OnSceneReadyToExecuteTask);
		GameFlow.flowEvent.UnregisterEvent(EGameFlowEvent.CutWorldComplete, OnSceneReadyToExecuteTask);
		GameFlow.flowEvent.UnregisterEvent(EGameFlowEvent.TransferSceneEnd, OnSceneReadyToExecuteTask);
		GameFlow.flowEvent.UnregisterEvent(EGameFlowEvent.TransferSceneComplete, OnSceneReadyToExecuteTask);
	}

	private void OnSceneReadyExecuteRetry(float deltaTime)
	{
		m_sceneReadyExecuteRetryTimerId = 0;
		TryExecuteWaitingTaskWhenSceneReady();
	}

	private void TryExecuteWaitingTaskWhenSceneReady()
	{
		int waitingSceneReadyTaskId = m_waitingSceneReadyTaskId;
		int worldId;
		if (!IsDungeonRuntimeTask(waitingSceneReadyTaskId))
		{
			ClearSceneReadyExecuteWait();
		}
		else if (!TryGetCurrentDungeonWorldId(out worldId))
		{
			if (IsSceneReadyWaitCanceled())
			{
				ClearSceneReadyExecuteWait();
			}
			else
			{
				ScheduleSceneReadyExecuteRetry();
			}
		}
		else if (!IsDungeonSceneReadyToExecuteTask(worldId))
		{
			ScheduleSceneReadyExecuteRetry();
		}
		else if (m_waitingSceneReadyCanExecuteTask != null && !m_waitingSceneReadyCanExecuteTask())
		{
			ScheduleSceneReadyExecuteRetry();
		}
		else
		{
			Action waitingSceneReadyExecuteTask = m_waitingSceneReadyExecuteTask;
			ClearSceneReadyExecuteWait();
			waitingSceneReadyExecuteTask?.Invoke();
		}
	}

	private void ScheduleSceneReadyExecuteRetry()
	{
		if (!m_isWaitingSceneReadyToExecuteTask)
		{
			return;
		}
		if (m_sceneReadyExecuteRetryTimerId != 0)
		{
			if (TimerMgr.instance.Find(m_sceneReadyExecuteRetryTimerId))
			{
				return;
			}
			m_sceneReadyExecuteRetryTimerId = 0;
		}
		m_sceneReadyExecuteRetryTimerId = TimerMgr.instance.Once(OnSceneReadyExecuteRetry, 0.1f, "DungeonTaskSceneReadyExecute");
	}

	private void ClearSceneReadyExecuteWait()
	{
		if (m_sceneReadyExecuteRetryTimerId != 0)
		{
			TimerMgr.instance.Stop(m_sceneReadyExecuteRetryTimerId);
			m_sceneReadyExecuteRetryTimerId = 0;
		}
		if (!m_isWaitingSceneReadyToExecuteTask)
		{
			m_waitingSceneReadyTaskId = 0;
			m_waitingSceneReadyExecuteTask = null;
			m_waitingSceneReadyCanExecuteTask = null;
			ClearPendingRuntimeReference();
			return;
		}
		m_isWaitingSceneReadyToExecuteTask = false;
		m_waitingSceneReadyTaskId = 0;
		m_waitingSceneReadyExecuteTask = null;
		m_waitingSceneReadyCanExecuteTask = null;
		if (GameFlow.flowEvent == null)
		{
			ClearPendingRuntimeReference();
			return;
		}
		UnregisterSceneReadyExecuteEvents();
		ClearPendingRuntimeReference();
	}

	private void ClearPendingRuntimeReference()
	{
		if (s_pendingRuntime == this)
		{
			s_pendingRuntime = null;
		}
	}

	public void RequestTraceRefresh()
	{
		AzurWorld.TaskMgr?.RequestDungeonTaskHudRefreshIfNeeded();
	}

	private void RegisterTaskDataSyncEvent()
	{
		if (!m_isTaskDataSyncListening && AzurWorld.TaskMgr != null)
		{
			AzurWorld.TaskMgr.RegisterEvent(ETaskEvent.LateUpdateTaskServerData, OnLateUpdateTaskServerData);
			m_isTaskDataSyncListening = true;
		}
	}

	private void UnregisterTaskDataSyncEvent()
	{
		if (!m_isTaskDataSyncListening || AzurWorld.TaskMgr == null)
		{
			m_isTaskDataSyncListening = false;
			return;
		}
		AzurWorld.TaskMgr.UnregisterEvent(ETaskEvent.LateUpdateTaskServerData, OnLateUpdateTaskServerData);
		m_isTaskDataSyncListening = false;
	}

	private void OnLateUpdateTaskServerData(ETaskEvent id, VarList args)
	{
		TryShowCheckPointTip();
		TryScheduleAutoExit();
	}

	private void TryShowCheckPointTip()
	{
		if (TDBaseTable<TDDungeonTaskTable, TDDungeonTask, int>.GetData(DungeonId).disableSaveTip != 0)
		{
			return;
		}
		RefreshCurrentIndexFromTaskStore();
		if (!m_hasTaskSyncBaseline)
		{
			m_hasTaskSyncBaseline = true;
			m_lastIndex = m_currentIndex;
			return;
		}
		int lastIndex = m_lastIndex;
		int currentIndex = m_currentIndex;
		if (lastIndex < 0 || currentIndex <= lastIndex || m_taskIds == null || currentIndex >= m_taskIds.Count)
		{
			return;
		}
		int num = m_taskIds.get_Item(currentIndex);
		if (num == 0)
		{
			return;
		}
		TaskStore store = StoreManager.GetStore<TaskStore>();
		if (store != null && store.IsNewTaskInLatestServerSync(num))
		{
			string value = TDWordsTable.GetValue("notice_RespawnPoint_update");
			if (!string.IsNullOrEmpty(value))
			{
				AzurWorld.PriorityQueueManager?.AddNormalMsg(value);
			}
		}
	}

	private void TryScheduleAutoExit()
	{
		if (CanAutoExit())
		{
			bool flag = RefreshAndCheckChainCompleted();
			if (!m_hasReceivedTaskDataSync)
			{
				m_hasReceivedTaskDataSync = true;
				m_hasObservedUnfinishedTask = !flag;
			}
			else if (!flag)
			{
				m_hasObservedUnfinishedTask = true;
			}
			else if (m_hasObservedUnfinishedTask && m_autoExitTimerId <= 0)
			{
				ScheduleAutoExitTimer();
			}
		}
	}

	private void ScheduleAutoExitTimer()
	{
		if (m_autoExitTimerId <= 0)
		{
			m_autoExitTimerId = TimerMgr.instance.Once((float _) =>
			{
				OnAutoExitTimer();
			}, 1f, "DungeonTaskAutoExit");
		}
	}

	private void OnAutoExitTimer()
	{
		m_autoExitTimerId = 0;
		if (CanAutoExit() && m_hasObservedUnfinishedTask && RefreshAndCheckChainCompleted())
		{
			m_autoExitRequested = true;
			AzurWorld.DungeonMgr?.ReqExitDungeon();
		}
	}

	private bool CanAutoExit()
	{
		if (IsDungeonTaskInstance && m_enableAutoExit && !m_autoExitRequested && AzurWorld.DungeonMgr != null)
		{
			return !AzurWorld.DungeonMgr.GetIsReqExitDungeon;
		}
		return false;
	}

	private void ClearAutoExitTimer()
	{
		if (m_autoExitTimerId > 0)
		{
			TimerMgr.instance.Stop(m_autoExitTimerId);
			m_autoExitTimerId = 0;
		}
	}

	private int GetCurrentTaskIdWithoutRefresh()
	{
		if (m_taskIds == null || m_currentIndex < 0 || m_currentIndex >= m_taskIds.Count)
		{
			return 0;
		}
		return m_taskIds.get_Item(m_currentIndex);
	}

	private void RefreshCurrentIndexFromTaskStore()
	{
		if (m_taskIds == null || m_taskIds.Count == 0)
		{
			m_currentIndex = -1;
			m_isRunning = false;
			return;
		}
		TaskStore store = StoreManager.GetStore<TaskStore>();
		if (store == null)
		{
			m_currentIndex = -1;
			m_isRunning = false;
			return;
		}
		for (int i = 0; i < m_taskIds.Count; i++)
		{
			int num = m_taskIds.get_Item(i);
			if (num != 0 && store.IsExecuteTask(num))
			{
				m_currentIndex = i;
				m_isRunning = true;
				return;
			}
		}
		m_currentIndex = -1;
		m_isRunning = false;
		for (int j = 0; j < m_taskIds.Count; j++)
		{
			int num2 = m_taskIds.get_Item(j);
			if (num2 != 0 && !store.IsFinishTask(num2))
			{
				return;
			}
		}
		m_isChainCompleted = true;
	}
}
