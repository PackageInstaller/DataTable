using System;
using System.Collections.Generic;
using System.Linq;
using Azur.Gameplay.ActWait;
using Azur.Gameplay.Condition;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Dungeon;
using Azur.Gameplay.Flows;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Log;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.Task.TaskEventRegisterData;
using Azur.Gameplay.UI;
using Azur.Gameplay.Units.World;
using Azur.Gameplay.World.Proxy;
using Cysharp.Text;
using Lens.Framework;
using Lens.Framework.Utility;
using Lens.Gameplay.Managers.WorldScene;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.Config.Base;
using Lens.Gameplay.Story;
using Lens.Gameplay.UI;
using Lens.Gameplay.UI.Util;
using Protocal.Cs;
using Protocal.ProtoID;
using UnityEngine;
using UnityEngine.Rendering.Azur;

namespace Azur.Gameplay.Task;

public class TaskManager : BasePlay<ETaskEvent>
{
	public struct TaskTimeTriggerInfo
	{
		public int CheckType { get; }

		public int StartTime { get; }

		public int EndTime { get; }

		public bool IsJumpDay { get; }

		public int JumpDay { get; }

		public int DelayTime { get; }

		public TaskTimeTriggerInfo(TaskCondTimeTriggerData data)
		{
			CheckType = data.checkNameType;
			StartTime = data.startTime;
			EndTime = data.endTime;
			IsJumpDay = data.isJumpDay;
			JumpDay = data.jumpDay;
			DelayTime = data.delayTime;
		}
	}

	public class TaskInteractData
	{
		public EntityHandle entity;

		public int interactSID;

		public void RemoveInteract()
		{
			if (entity != null)
			{
				AzurWorld.InteractMgr.RemoveInteractBySId(entity, interactSID);
				entity = null;
			}
		}
	}

	private TaskCore m_taskCore;

	private TaskComparer m_taskComparer;

	private bool m_hasPlayTask;

	private int m_nowPlayId = -1;

	private bool m_passLicense;

	private bool m_IsPauseTask;

	private bool m_isInitialTaskExecution;

	private bool m_hasInitialTaskLoadCompleted;

	private List<int> m_executeIdList = new List<int>();

	private List<int> m_refreshIdList = new List<int>();

	private List<int> m_taskCreateObjectRefreshIds = new List<int>();

	private List<int> m_otherRefreshTaskIdList = new List<int>();

	private TaskQueue m_exeTaskQueue = new TaskQueue();

	private Dictionary<long, int> m_guidedAchievementList = new Dictionary<long, int>();

	private static Dictionary<int, List<TraceInfoBase>> taskTraceInfos = new Dictionary<int, List<TraceInfoBase>>();

	private List<TraceInfoBase> currentMainTraceTasks = new List<TraceInfoBase>();

	public TaskUILogicModule m_Module;

	private int m_taskHudCoalesceDepth;

	private bool m_taskHudRefreshDeferred;

	private Action m_deferredTaskHudRefresh;

	private bool m_taskDetailRefreshDeferred;

	private bool m_taskDetailForceStopDeferred;

	private bool m_taskScreenUiRefreshDeferred;

	private bool m_pageLeftTaskHudLayoutDeferred;

	private Action m_deferredPageLeftTaskHudLayout;

	private AzurPlayCommonDegradeItem m_waypointDegradeItem;

	private AzurPlayCommonDegradeItem m_logicDegradeItem;

	private static List<int> m_TraceTasks = new List<int>();

	private static List<int> m_ShowTaskIds = new List<int>();

	private static List<int> m_ShowHudTaskIds = new List<int>();

	private bool m_DungeonTaskHudPendingRefresh;

	private bool m_DungeonTaskHudTaskDataReady;

	private bool m_DungeonTaskHudDungeonStateReady;

	private bool m_DungeonTaskHudListeningSceneReady;

	private bool m_DungeonTaskHudNeedForceRefresh;

	private int m_DungeonTaskHudLastFlushFrame = -1;

	private int m_DungeonTaskHudFlushedDungeonId = -1;

	private int m_DungeonTaskHudFlushedTaskId = -1;

	private int m_DungeonTaskHudFlushedNodeId = -1;

	private bool m_DungeonTaskExecutePendingRefresh;

	private int m_DungeonTaskExecuteLastFlushFrame = -1;

	private int m_DungeonTaskExecuteFlushedTaskId = -1;

	private int m_DungeonTaskExecuteFlushedNodeId = -1;

	private List<GuideParam> m_GuideParam = new List<GuideParam>();

	private List<int> m_hasTimeTask = new List<int>();

	private List<int> m_needRemoveTask = new List<int>();

	private int m_StohasticTimerId;

	private int m_SyncCounter;

	private double m_nextCheckTime;

	private double m_lastServerTime;

	private DateTime m_lastClearDate = DateTime.MinValue;

	private const string AutoEnterDungeonStatePrefsKey = "TaskAutoEnterDungeonState";

	private List<int> m_tempIds = new List<int>();

	private List<TaskMapTriggerData> m_triggerData = new List<TaskMapTriggerData>();

	private List<Lens.Gameplay.UI.TaskItem> m_taskItems = new List<Lens.Gameplay.UI.TaskItem>();

	private List<TaskInfoData> m_taskInfoData = new List<TaskInfoData>();

	private List<int> m_traceTaskList = new List<int>();

	private HashSet<long> m_ChecksReturn = new HashSet<long>();

	private TaskLockInfo m_lockInfo;

	public List<TaskInfoData> tempJourneyTaskInfo = new List<TaskInfoData>();

	private Dictionary<TaskMapNpcKey, TaskNPCOpRecord> m_controlNpcDic = new Dictionary<TaskMapNpcKey, TaskNPCOpRecord>();

	private Dictionary<long, TaskInteractData> m_npcControlDict = new Dictionary<long, TaskInteractData>();

	private int m_refTrackId;

	private bool m_firstCanOpera;

	private List<TaskGetNpc> m_startTargetNpc = new List<TaskGetNpc>();

	private float m_delayRefreshTime;

	private float m_delayCheckTime;

	private bool m_isCanSendEvent;

	private readonly HashSet<object> m_BlockTraceInfoOwners = new HashSet<object>();

	private Dictionary<int, Dictionary<int, List<TaskMapTriggerData>>> m_CustomTriggerDatas = new Dictionary<int, Dictionary<int, List<TaskMapTriggerData>>>();

	private Dictionary<TaskMapTriggerData, object> m_CustomTriggerRelativeDatas = new Dictionary<TaskMapTriggerData, object>();

	private int m_traceInfoRebuiltFrame = -1;

	private int forceShowTaskId = -1;

	private const float WaypointTraceTickInterval = 0.2f;

	private readonly Dictionary<int, TraceWaypointClientState> m_WaypointClientStates = new Dictionary<int, TraceWaypointClientState>();

	private float m_WaypointTraceTickAccum;

	private TaskStore m_taskStore => StoreManager.GetStore<TaskStore>();

	private TaskRecoveryHandler RecoveryHandler => m_taskCore?.TryGetBaseHandle<TaskRecoveryHandler>();

	public bool IsFullReconnectPending
	{
		get
		{
			if (RecoveryHandler != null)
			{
				return RecoveryHandler.IsFullReconnectPending;
			}
			return false;
		}
	}

	public bool HasFullReconnectFailed
	{
		get
		{
			if (RecoveryHandler != null)
			{
				return RecoveryHandler.HasFullReconnectFailed;
			}
			return false;
		}
	}

	public bool IsTaskRecoveryReady
	{
		get
		{
			if (RecoveryHandler != null)
			{
				return RecoveryHandler.IsTaskRecoveryReady;
			}
			return false;
		}
	}

	public bool CanResumeFullReconnect
	{
		get
		{
			if (RecoveryHandler != null)
			{
				return RecoveryHandler.CanResumeFullReconnect;
			}
			return false;
		}
	}

	public bool CanRefreshCurrentTaskAction
	{
		get
		{
			if (m_firstCanOpera)
			{
				return !m_IsPauseTask;
			}
			return false;
		}
	}

	public bool IsInitialTaskExecution => m_isInitialTaskExecution;

	public bool IsAllHeroDead => (m_taskCore?.TryGetBaseHandle<TaskRegisterEventHandler>())?.IsAllHeroDead ?? false;

	public bool IsTaskExecutionIdle
	{
		get
		{
			if (m_refreshIdList.Count == 0 && m_exeTaskQueue.Count == 0)
			{
				return !m_hasPlayTask;
			}
			return false;
		}
	}

	public void CompleteInitialTaskExecution()
	{
		if (m_isInitialTaskExecution)
		{
			m_isInitialTaskExecution = false;
		}
	}

	protected override void OnCreate()
	{
		RegisterWorldBattleDegradeItems();
		base.OnCreate();
		m_BlockTraceInfoOwners.Clear();
		taskTraceInfos.Clear();
		currentMainTraceTasks.Clear();
		m_isInitialTaskExecution = true;
		m_hasInitialTaskLoadCompleted = false;
		ListenNetMsg(CSProtoIDType.CSProtoTaskSync, OnSocket_9853);
		ListenNetMsg(CSProtoIDType.CSProtoTaskRandomAreaSync, OnSocket_9865);
		RegisterEvent(ETaskEvent.LoadAllTaskOver, OnEventLoadNowTaskOver);
		RegisterEvent(ETaskEvent.LoadAllTaskOver, OnEventTaskServerDataSync);
		RegisterEvent(ETaskEvent.TaskServerDataSync, OnEventTaskServerDataSync);
		RegisterEvent(ETaskEvent.TaskServerTaskDeleteSync, TaskServerTaskDeleteSync);
		RegisterEvent(ETaskEvent.TaskExecuteOver, OnEventTaskExecuteOver);
		RegisterEvent(ETaskEvent.LateUpdateTaskServerData, OnEventRefreshTaskHUD);
		RegisterEvent(ETaskEvent.TaskAllExecuteOver, OnEventRefreshTaskHUD);
		RegisterEvent(ETaskEvent.TaskBeginStart, OnEventTaskBeginStart);
		RegisterEvent(ETaskEvent.TaskChangeTraceTask, OnEventRefreshTaskHUD);
		RegisterEvent(ETaskEvent.TaskNodeExecuteOver, OnEventTaskNodeExecuteOver);
		RegisterEvent(ETaskEvent.TaskToOperationReadiness, OnEventTaskToOperationReadiness);
		RegisterEvent(ETaskEvent.StochasticTaskRefresh, OnEventStochasticTaskRefresh);
		RegisterEvent(ETaskEvent.TaskLogicRunningStaticChange, OnEventTaskLogicRunningStaticChange);
		EventAdapter<EWorldObjectEvent>.instance.Listen(EWorldObjectEvent.DefaultEntityCreated, OnEventEntityCreated);
		AzurWorld.actWaitMgr.RegisterEvent(EActWait.OnQueueModuleStart, OnEventQueueModuleChange);
		AzurWorld.actWaitMgr.RegisterEvent(EActWait.OnAllQueueOver, OnEventQueueModuleChange);
		EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.OnServerTimeSync, OnServerTimeSync);
		AzurWorld.playerMgr.RegisterEvent(EPlayerEvent.ERefreshPlayerBaseDataEvent, OnRefreshPlayerBaseDataEvent);
		m_taskCore = new TaskCore();
		m_Module = new TaskUILogicModule();
		m_taskComparer = new TaskComparer(m_taskCore);
		m_taskCore.OnCreate();
		m_Module.OnCreate();
	}

	protected override void OnInit()
	{
		base.OnInit();
		m_Module.OnInit();
	}

	public bool HasPendingProcedure(int taskId)
	{
		if (m_taskCore == null)
		{
			return false;
		}
		return m_taskCore.TryGetBaseHandle<TaskRegisterEventHandler>()?.HasPendingProcedure(taskId) ?? false;
	}

	protected override void OnDispose()
	{
		UnregisterWorldBattleDegradeItems();
		m_BlockTraceInfoOwners.Clear();
		foreach (KeyValuePair<TaskMapNpcKey, TaskNPCOpRecord> item in m_controlNpcDic)
		{
			TaskNPCOpRecord value = item.Value;
			if (value.regEventData != null)
			{
				ToTaskNpcEventRemove(value.regEventData);
				value.regEventData = null;
			}
			ClassManager.Free(value);
		}
		m_controlNpcDic.Clear();
		foreach (KeyValuePair<long, TaskInteractData> item2 in m_npcControlDict)
		{
			item2.Value.RemoveInteract();
		}
		m_npcControlDict.Clear();
		m_executeIdList.Clear();
		m_refreshIdList.Clear();
		m_exeTaskQueue.Clear();
		m_ChecksReturn.Clear();
		m_hasPlayTask = false;
		m_nowPlayId = -1;
		m_isInitialTaskExecution = false;
		m_hasInitialTaskLoadCompleted = false;
		TaskHelper.ClearPendingTaskItemObtainFlymsgs();
		m_taskCore.OnDispose();
		m_Module.OnDispose();
		UnregisterEvent(ETaskEvent.LoadAllTaskOver, OnEventLoadNowTaskOver);
		UnregisterEvent(ETaskEvent.TaskServerDataSync, OnEventTaskServerDataSync);
		UnregisterEvent(ETaskEvent.LoadAllTaskOver, OnEventTaskServerDataSync);
		UnregisterEvent(ETaskEvent.TaskServerTaskDeleteSync, TaskServerTaskDeleteSync);
		UnregisterEvent(ETaskEvent.TaskExecuteOver, OnEventTaskExecuteOver);
		UnregisterEvent(ETaskEvent.TaskAllExecuteOver, OnEventRefreshTaskHUD);
		UnregisterEvent(ETaskEvent.LateUpdateTaskServerData, OnEventRefreshTaskHUD);
		UnregisterEvent(ETaskEvent.TaskBeginStart, OnEventTaskBeginStart);
		UnregisterEvent(ETaskEvent.TaskChangeTraceTask, OnEventRefreshTaskHUD);
		UnregisterEvent(ETaskEvent.TaskNodeExecuteOver, OnEventTaskNodeExecuteOver);
		UnregisterEvent(ETaskEvent.TaskToOperationReadiness, OnEventTaskToOperationReadiness);
		UnregisterEvent(ETaskEvent.StochasticTaskRefresh, OnEventStochasticTaskRefresh);
		UnregisterEvent(ETaskEvent.TaskLogicRunningStaticChange, OnEventTaskLogicRunningStaticChange);
		EventAdapter<EWorldObjectEvent>.instance.Cancel(EWorldObjectEvent.DefaultEntityCreated, OnEventEntityCreated);
		AzurWorld.actWaitMgr.UnregisterEvent(EActWait.OnQueueModuleStart, OnEventQueueModuleChange);
		AzurWorld.actWaitMgr.UnregisterEvent(EActWait.OnAllQueueOver, OnEventQueueModuleChange);
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.OnServerTimeSync, OnServerTimeSync);
		ResetDungeonTaskHudRefreshState();
		AzurWorld.playerMgr.UnregisterEvent(EPlayerEvent.ERefreshPlayerBaseDataEvent, OnRefreshPlayerBaseDataEvent);
		StohasticTaskDispose();
		base.OnDispose();
	}

	protected override void OnUpdate(float deltaTime)
	{
		if (IsFullReconnectPending)
		{
			return;
		}
		if (m_isInitialTaskExecution && m_hasInitialTaskLoadCompleted && !m_hasPlayTask && m_exeTaskQueue.Count == 0)
		{
			m_isInitialTaskExecution = false;
		}
		if (!m_firstCanOpera)
		{
			return;
		}
		if (m_IsPauseTask)
		{
			deltaTime = 0f;
			return;
		}
		bool flag = m_logicDegradeItem.TryGetUpdateDeltaTime(deltaTime, out var updateDeltaTime);
		bool flag2 = m_waypointDegradeItem.TryGetUpdateDeltaTime(deltaTime, out var updateDeltaTime2);
		if (flag)
		{
			try
			{
				m_taskCore.OnUpdate(updateDeltaTime);
			}
			catch (Exception arg)
			{
				MJLog.LogError("[TaskExec][Scheduler] TaskManager Error ：{0}", arg);
			}
		}
		if (flag2)
		{
			UpdateWaypointTrace(updateDeltaTime2);
		}
		if (flag)
		{
			if (m_delayRefreshTime <= -0.1f)
			{
				m_delayRefreshTime = -1f;
			}
			else
			{
				m_delayRefreshTime -= updateDeltaTime;
			}
			DelayToExecuteTask(updateDeltaTime);
			DoSendStartChange();
		}
	}

	public void SetTaskSpecialId(int taskId, int nodeId, int index, int acGuidId)
	{
		long taskLongRetinKey = TaskHelper.GetTaskLongRetinKey(taskId, nodeId, 0L);
		Dictionary<long, int> guidedAchievementList = m_guidedAchievementList;
		if (!guidedAchievementList.ContainsKey(taskLongRetinKey))
		{
			guidedAchievementList.Add(taskLongRetinKey, acGuidId);
		}
	}

	public void RemoveTaskSpecialId(int taskId, int nodeId, int index, int acGuidId)
	{
		long taskLongRetinKey = TaskHelper.GetTaskLongRetinKey(taskId, nodeId, 0L);
		Dictionary<long, int> guidedAchievementList = m_guidedAchievementList;
		if (guidedAchievementList.ContainsKey(taskLongRetinKey))
		{
			guidedAchievementList.Remove(taskLongRetinKey);
		}
	}

	public void SetTaskCancelled(bool cancell)
	{
		m_firstCanOpera = cancell;
	}

	private void OnEventLoadNowTaskOver(ETaskEvent id, VarList args)
	{
		if (args == null)
		{
			return;
		}
		object obj = args.GetObject(0);
		if (obj == null)
		{
			return;
		}
		List<int> list = obj as List<int>;
		m_isInitialTaskExecution = true;
		m_hasInitialTaskLoadCompleted = true;
		if (IsFullReconnectPending)
		{
			return;
		}
		foreach (int item in list)
		{
			TaskHelper.FlushPendingTaskItemObtainFlymsgs(item);
			m_exeTaskQueue.Enqueue(item);
		}
		SetTaskToRefresh();
		ExecuteTaskData();
		MarkTaskTraceInfoDirty();
		RefreshTaskTraceInfo();
		MarkDungeonTaskHudTaskDataReady();
		if (!RequestDungeonTaskHudRefreshIfNeeded())
		{
			bool num = m_Module?.RefreshModuleTask() ?? false;
			Dispatch(ETaskEvent.RefreshUITask);
			DispatchTaskDetailRefresh(forceStopAnim: false);
			if (!num)
			{
				DispatchTaskScreenUIRefresh();
			}
		}
	}

	private void OnEventTaskServerDataSync(ETaskEvent id, VarList args)
	{
		if (!IsFullReconnectPending)
		{
			m_taskStore.GetRefreshTaskIdList(m_refreshIdList);
			RefreshTaskExecution(args);
		}
	}

	private void RefreshTaskExecution(VarList args)
	{
		TaskDataHandler baseHandle = m_taskCore.GetBaseHandle<TaskDataHandler>();
		TaskBeforConditionGroup taskBeforConditionGroup = baseHandle?.GetTaskStartData();
		bool flag = false;
		if (args != null && args.GetBool(0))
		{
			taskBeforConditionGroup?.CreatBeforNodeData();
			flag = true;
		}
		if (m_refreshIdList.Count <= 0)
		{
			baseHandle.NeedLoadBefor();
			if (flag)
			{
				MarkTaskTraceInfoDirty();
			}
			return;
		}
		for (int i = 0; i < m_refreshIdList.Count; i++)
		{
			int num = m_refreshIdList.get_Item(i);
			if (baseHandle.IsTaskLoadFailed(num))
			{
				m_refreshIdList.RemoveAt(i);
				i--;
				continue;
			}
			TaskContainerGroup taskLoadData = baseHandle.GetTaskLoadData(num, isCreat: false);
			if (taskLoadData != null)
			{
				taskLoadData.refreshTag = true;
				if (!m_exeTaskQueue.Contains(num))
				{
					m_exeTaskQueue.Enqueue(num);
				}
				m_refreshIdList.Remove(num);
				i--;
			}
		}
		taskBeforConditionGroup?.RemoveBeforTaskNode(m_refreshIdList);
		if (m_refreshIdList.Count <= 0)
		{
			if (m_hasPlayTask)
			{
				m_passLicense = true;
			}
			else
			{
				m_passLicense = false;
				SetTaskToRefresh();
				ExecuteTaskData();
			}
			MarkTaskTraceInfoDirty();
		}
		else
		{
			baseHandle.CreatTaskData(m_refreshIdList);
			MarkTaskTraceInfoDirty();
		}
	}

	private void DelayToExecuteTask(float deltaTime)
	{
		if (!m_passLicense)
		{
			return;
		}
		if (m_delayCheckTime > 0f)
		{
			m_delayCheckTime -= deltaTime;
			return;
		}
		m_delayCheckTime = 1f;
		if (!m_hasPlayTask)
		{
			if (m_exeTaskQueue.Count <= 0)
			{
				m_passLicense = false;
				return;
			}
			m_passLicense = false;
			SetTaskToRefresh();
			ExecuteTaskData();
		}
	}

	private void OnEventQueueModuleChange(EActWait id, VarList args)
	{
		PauseTask(GetIsPause());
	}

	private void OnEventTaskLogicRunningStaticChange(ETaskEvent id, VarList args)
	{
		PauseTask(GetIsPause());
	}

	private void OnRefreshPlayerBaseDataEvent(EPlayerEvent id, VarList args)
	{
		BeforDataRefresh();
	}

	private bool GetIsPause()
	{
		if (GameFlow.inLoading)
		{
			return false;
		}
		return AzurWorld.actWaitMgr.GetActWaitIsRunning();
	}

	private void PauseTask(bool isPause)
	{
		if (isPause)
		{
			m_IsPauseTask = true;
			return;
		}
		m_IsPauseTask = false;
		ExecuteTaskData();
	}

	private void TaskServerTaskDeleteSync(ETaskEvent id, VarList args)
	{
		if (args == null)
		{
			return;
		}
		object obj = args.GetObject(0);
		if (obj != null)
		{
			List<int> list = obj as List<int>;
			TaskDataHandler baseHandle = m_taskCore.GetBaseHandle<TaskDataHandler>();
			TaskCommonControlHandler baseHandle2 = m_taskCore.GetBaseHandle<TaskCommonControlHandler>();
			TaskNPCEventHandler baseHandle3 = m_taskCore.GetBaseHandle<TaskNPCEventHandler>();
			for (int i = 0; i < list.Count; i++)
			{
				int taskId = list.get_Item(i);
				ClearAllWaypointStatesForTask(taskId);
				ClearAutoEnterDungeonTaskState(taskId);
				TryClearTaskPlayState(taskId);
				baseHandle.GetTaskLoadData(taskId, isCreat: false)?.DeleteTaskData();
				baseHandle3?.RemoveAllInteractionsByTaskId(taskId);
				baseHandle2.DeleteTaskControl(taskId);
			}
		}
	}

	public void ClearTaskExecutionForRecovery()
	{
		TaskHelper.ClearPendingTaskItemObtainFlymsgs();
		m_exeTaskQueue.Clear();
		m_refreshIdList.Clear();
		m_executeIdList.Clear();
		m_passLicense = false;
		TryClearTaskPlayState();
		ClearWayPointStateForRecovery();
	}

	public void ResetTaskObjectTrackingForRecovery()
	{
		RebuildStartNpcIdList();
		m_refTrackId = 0;
	}

	public void RefreshTaskPauseForRecovery()
	{
		m_IsPauseTask = GetIsPause();
	}

	public void RestoreTaskExecutionAfterRecovery()
	{
		m_Module?.PrepareTaskHudRecoveryRebuild();
		m_taskCore.TryGetBaseHandle<TaskDataHandler>()?.NeedLoadBefor();
		m_taskStore.GetRefreshTaskIdList(m_refreshIdList);
		m_taskStore.GetExecuteTaskIdList(m_refreshIdList);
		bool flag = m_refreshIdList.Count == 0;
		RefreshTaskExecution(null);
		if (flag && m_exeTaskQueue.Count > 0)
		{
			ExecuteTaskData();
		}
		MarkDungeonTaskHudTaskDataReady();
		if (!RequestDungeonTaskHudRefreshIfNeeded())
		{
			RefreshTaskTraceInfo();
			TaskUILogicModule module = m_Module;
			if (module != null && module.RefreshModuleTask())
			{
				Dispatch(ETaskEvent.RefreshUITask);
			}
		}
	}

	public void ResumeFullReconnect()
	{
		RecoveryHandler?.ResumeFullReconnect();
	}

	public TaskUILogicModule GetTaskUIModule()
	{
		return m_Module;
	}

	public void RegisterDeferredTaskHudRefresh(Action refresh)
	{
		m_deferredTaskHudRefresh = (Action)Delegate.Remove(m_deferredTaskHudRefresh, refresh);
		m_deferredTaskHudRefresh = (Action)Delegate.Combine(m_deferredTaskHudRefresh, refresh);
	}

	public void UnregisterDeferredTaskHudRefresh(Action refresh)
	{
		m_deferredTaskHudRefresh = (Action)Delegate.Remove(m_deferredTaskHudRefresh, refresh);
	}

	public void BeginTaskSyncHudCoalesce()
	{
		m_taskHudCoalesceDepth++;
	}

	public bool TryDeferTaskHudRefresh()
	{
		if (m_taskHudCoalesceDepth <= 0)
		{
			return false;
		}
		m_taskHudRefreshDeferred = true;
		return true;
	}

	public void RegisterDeferredPageLeftTaskHudLayout(Action rebuild)
	{
		m_deferredPageLeftTaskHudLayout = (Action)Delegate.Remove(m_deferredPageLeftTaskHudLayout, rebuild);
		m_deferredPageLeftTaskHudLayout = (Action)Delegate.Combine(m_deferredPageLeftTaskHudLayout, rebuild);
	}

	public void UnregisterDeferredPageLeftTaskHudLayout(Action rebuild)
	{
		m_deferredPageLeftTaskHudLayout = (Action)Delegate.Remove(m_deferredPageLeftTaskHudLayout, rebuild);
	}

	public bool TryDeferPageLeftTaskHudLayout()
	{
		if (m_taskHudCoalesceDepth <= 0)
		{
			return false;
		}
		m_pageLeftTaskHudLayoutDeferred = true;
		return true;
	}

	public void DispatchTaskDetailRefresh(bool forceStopAnim)
	{
		if (m_taskHudCoalesceDepth > 0)
		{
			if (forceStopAnim)
			{
				m_taskDetailForceStopDeferred = true;
			}
			else
			{
				m_taskDetailRefreshDeferred = true;
			}
		}
		else
		{
			Dispatch(forceStopAnim ? ETaskEvent.ForceUpdateTaskDetailForceStopAnim : ETaskEvent.ForceUpdateTaskDetail);
		}
	}

	public void DispatchTaskScreenUIRefresh()
	{
		if (m_taskHudCoalesceDepth > 0)
		{
			m_taskScreenUiRefreshDeferred = true;
		}
		else
		{
			Dispatch(ETaskEvent.RefreshScreenUI);
		}
	}

	public void EndTaskSyncHudCoalesce()
	{
		if (m_taskHudCoalesceDepth <= 0)
		{
			return;
		}
		m_taskHudCoalesceDepth--;
		if (m_taskHudCoalesceDepth > 0)
		{
			return;
		}
		bool taskHudRefreshDeferred = m_taskHudRefreshDeferred;
		bool taskDetailRefreshDeferred = m_taskDetailRefreshDeferred;
		bool taskDetailForceStopDeferred = m_taskDetailForceStopDeferred;
		bool taskScreenUiRefreshDeferred = m_taskScreenUiRefreshDeferred;
		bool pageLeftTaskHudLayoutDeferred = m_pageLeftTaskHudLayoutDeferred;
		m_taskHudRefreshDeferred = false;
		m_taskDetailRefreshDeferred = false;
		m_taskDetailForceStopDeferred = false;
		m_taskScreenUiRefreshDeferred = false;
		m_pageLeftTaskHudLayoutDeferred = false;
		if (!taskHudRefreshDeferred && !taskDetailRefreshDeferred && !taskDetailForceStopDeferred && !taskScreenUiRefreshDeferred && !pageLeftTaskHudLayoutDeferred)
		{
			return;
		}
		if (pageLeftTaskHudLayoutDeferred)
		{
			m_deferredPageLeftTaskHudLayout?.Invoke();
		}
		if (taskHudRefreshDeferred)
		{
			m_deferredTaskHudRefresh?.Invoke();
		}
		if (taskDetailForceStopDeferred | taskDetailRefreshDeferred)
		{
			if (taskDetailForceStopDeferred)
			{
				Dispatch(ETaskEvent.ForceUpdateTaskDetailForceStopAnim);
			}
			if (taskDetailRefreshDeferred)
			{
				Dispatch(ETaskEvent.ForceUpdateTaskDetail);
			}
		}
		if (taskScreenUiRefreshDeferred)
		{
			Dispatch(ETaskEvent.RefreshScreenUI);
		}
	}

	public void OnCutWorldComplete(EGameFlowEvent id, VarList args)
	{
	}

	public void ForceReconnectTaskCheck(bool refreshUi = false, bool ensureTaskCreateObjects = true)
	{
		ForceTaskObjectReadyRefreshCheck(refreshUi, ensureTaskCreateObjects);
	}

	public void ForceTaskObjectReadyRefreshCheck(bool refreshUi = false, bool ensureTaskCreateObjects = true)
	{
		if (!IsFullReconnectPending && m_taskCore != null && !m_taskCore.IsDisposed)
		{
			if (ensureTaskCreateObjects)
			{
				EnsureTaskCreateObjectsForExecutingTasks();
			}
			Dispatch(ETaskEvent.TaskObjectReadyRefresh);
			RefreshTaskCheck(refreshUi, ensureTaskCreateObjects: false);
		}
	}

	public void NotifyApplicationPause(bool paused)
	{
		if (m_taskCore != null && !m_taskCore.IsDisposed)
		{
			RecoveryHandler?.NotifyApplicationPause(paused);
		}
	}

	private void RefreshTaskCheck(bool refreshUi, bool ensureTaskCreateObjects = true)
	{
		if (ensureTaskCreateObjects)
		{
			EnsureTaskCreateObjectsForExecutingTasks();
		}
		((m_taskCore?.GetBaseHandle<TaskDataHandler>())?.GetTaskStartData())?.CreatBeforNodeData();
		(m_taskCore?.GetBaseHandle<TaskExecuteContentHandler>())?.TickReconnectTask();
		if (!refreshUi)
		{
			return;
		}
		MarkDungeonTaskHudTaskDataReady();
		if (!RequestDungeonTaskHudRefreshIfNeeded())
		{
			RefreshTaskTraceInfo();
			TaskUILogicModule module = m_Module;
			if (module != null && module.RefreshModuleTask())
			{
				Dispatch(ETaskEvent.RefreshUITask);
			}
		}
	}

	private void EnsureTaskCreateObjectsForExecutingTasks()
	{
		if (m_taskCore == null || m_taskCore.IsDisposed || m_taskStore == null)
		{
			return;
		}
		TaskDataHandler baseHandle = m_taskCore.GetBaseHandle<TaskDataHandler>();
		TaskObjectControlHandler baseHandle2 = m_taskCore.GetBaseHandle<TaskObjectControlHandler>();
		if (baseHandle != null && baseHandle2 != null)
		{
			m_taskStore.GetExecuteTaskIdList(m_taskCreateObjectRefreshIds);
			for (int i = 0; i < m_taskCreateObjectRefreshIds.Count; i++)
			{
				int taskId = m_taskCreateObjectRefreshIds.get_Item(i);
				TaskContainerGroup taskLoadData = baseHandle.GetTaskLoadData(taskId, isCreat: false);
				baseHandle2.SetTaskNpcCreatList(taskLoadData);
			}
		}
	}

	public void PlayStoryToStack()
	{
		if (m_taskCore != null)
		{
			AzurWorld.StoryMgr.GetHandler<WaitFlowPlayStoryHandler>().OutPlayStoryToStack();
		}
	}

	public bool IsWaitPlayStory()
	{
		if (m_taskCore == null)
		{
			return false;
		}
		return AzurWorld.StoryMgr.GetHandler<WaitFlowPlayStoryHandler>().IsWaitPlayStory();
	}

	private void RegisterWorldBattleDegradeItems()
	{
		m_waypointDegradeItem = AzurPlayCommonDegradeItem.Register("TaskManager.UpdateWaypointTrace", Macro.EWorldDegradeSlot.TaskManagerWaypoint);
		m_logicDegradeItem = AzurPlayCommonDegradeItem.Register("TaskManager.OnUpdate.Logic", Macro.EWorldDegradeSlot.TaskManagerLogic);
	}

	private void UnregisterWorldBattleDegradeItems()
	{
		AzurPlayCommonDegradeItem.Unregister(ref m_waypointDegradeItem);
		AzurPlayCommonDegradeItem.Unregister(ref m_logicDegradeItem);
	}

	private void OnEventTaskExecuteOver(ETaskEvent id, VarList args)
	{
		if (args != null && args.count > 0)
		{
			ClearInvalidWaypointStates();
		}
		TryClearTaskPlayState();
		ExecuteTaskData();
	}

	private bool TryClearTaskPlayState(int taskId = 0)
	{
		if (taskId > 0 && m_nowPlayId != taskId)
		{
			return false;
		}
		if (!m_hasPlayTask && m_nowPlayId < 0)
		{
			return false;
		}
		m_hasPlayTask = false;
		m_nowPlayId = -1;
		return true;
	}

	private void OnEventRefreshTaskHUD(ETaskEvent id, VarList args)
	{
		bool flag = id == ETaskEvent.LateUpdateTaskServerData;
		bool flag2 = IsDungeonTaskHudRefreshContext();
		if (id == ETaskEvent.TaskChangeTraceTask)
		{
			if (flag2)
			{
				RefreshTaskTraceInfo();
				RequestDungeonTaskHudRefresh();
			}
			else
			{
				RefreshTaskTraceUI();
			}
			return;
		}
		RefreshTaskTraceInfo();
		if (flag)
		{
			MarkDungeonTaskHudTaskDataReady();
			flag2 = IsDungeonTaskHudRefreshContext();
		}
		if (flag2)
		{
			RequestDungeonTaskHudRefresh();
			return;
		}
		bool flag3 = m_Module.RefreshModuleTask();
		if (flag3)
		{
			Dispatch(ETaskEvent.RefreshUITask);
		}
		DispatchTaskDetailRefresh(forceStopAnim: false);
		if (!flag3)
		{
			DispatchTaskScreenUIRefresh();
		}
	}

	private void OnEventTaskBeginStart(ETaskEvent id, VarList args)
	{
		int item = args.GetInt(0);
		if (AzurWorld.TaskMgr.GetShowTraceTaskHudList().Contains(item))
		{
			MarkTaskTraceInfoDirty();
			RefreshTaskTraceInfo();
			if (IsDungeonTaskHudRefreshContext())
			{
				RequestDungeonTaskHudRefresh();
			}
			else if (m_Module.RefreshModuleTask())
			{
				Dispatch(ETaskEvent.RefreshUITask);
			}
		}
	}

	public List<int> GetCurTaskIdsByType(int type)
	{
		m_TraceTasks.Clear();
		List<int> traceTasks = m_TraceTasks;
		List<int> taskExecuteTaskId = GetTaskExecuteTaskId();
		for (int i = 0; i < taskExecuteTaskId.Count; i++)
		{
			TDTask data = TDBaseTable<TDTaskTable, TDTask, int>.GetData(taskExecuteTaskId.get_Item(i));
			if (!(data == null) && data.type == type)
			{
				traceTasks.Add(taskExecuteTaskId.get_Item(i));
			}
		}
		return traceTasks;
	}

	public List<int> GetShowTraceTaskList()
	{
		TaskManager taskMgr = AzurWorld.TaskMgr;
		AzurWorld.TaskMgr.GetNeedTickOverTask().ToList();
		int nextMainId = taskMgr.m_taskStore.GetNextMainId();
		bool flag = false;
		List<int> nowTransTaskIdList = GetNowTransTaskIdList();
		m_ShowTaskIds.Clear();
		for (int i = 0; i < nowTransTaskIdList.Count; i++)
		{
			TDTask data = TDBaseTable<TDTaskTable, TDTask, int>.GetData(nowTransTaskIdList.get_Item(i));
			if (!(data == null))
			{
				m_ShowTaskIds.Add(nowTransTaskIdList.get_Item(i));
				if (data.type == 1)
				{
					flag = true;
				}
			}
		}
		if (!flag && nextMainId >= 0)
		{
			m_ShowTaskIds.Insert(0, nextMainId);
		}
		else
		{
			m_ShowTaskIds.Sort((int id1, int id2) =>
			{
				TDTask data2 = TDBaseTable<TDTaskTable, TDTask, int>.GetData(id1);
				TDTask data3 = TDBaseTable<TDTaskTable, TDTask, int>.GetData(id2);
				return data2.type.CompareTo(data3.type);
			});
		}
		return m_ShowTaskIds;
	}

	public List<int> GetShowTraceTaskHudList()
	{
		List<int> showTraceTaskList = GetShowTraceTaskList();
		if (!IsInDungeonTaskHudFilterScene())
		{
			return BuildNormalTaskHudList(showTraceTaskList);
		}
		m_ShowHudTaskIds.Clear();
		if (!AzurWorld.DungeonMgr.IsInDungeonTask())
		{
			return m_ShowHudTaskIds;
		}
		int currentDungeonTaskId = AzurWorld.DungeonMgr.GetCurrentDungeonTaskId();
		if (IsValidDungeonTaskHudTask(currentDungeonTaskId))
		{
			m_ShowHudTaskIds.Add(currentDungeonTaskId);
			return m_ShowHudTaskIds;
		}
		for (int i = 0; i < showTraceTaskList.Count; i++)
		{
			int num = showTraceTaskList.get_Item(i);
			if (IsValidDungeonTaskHudTask(num))
			{
				m_ShowHudTaskIds.Add(num);
				break;
			}
		}
		return m_ShowHudTaskIds;
	}

	private static bool IsInDungeonTaskHudFilterScene()
	{
		if (AzurWorld.DungeonMgr != null)
		{
			return AzurWorld.DungeonMgr.IsInDungeonTaskHudFilterScene();
		}
		return false;
	}

	private bool IsValidDungeonTaskHudTask(int taskId)
	{
		if (!IsDungeonTask(taskId))
		{
			return false;
		}
		int excuteNode = GetExcuteNode(taskId);
		if (excuteNode > 0)
		{
			return GetNodeType(taskId, excuteNode) != 50;
		}
		return false;
	}

	private List<int> BuildNormalTaskHudList(List<int> traceTaskIds)
	{
		m_ShowHudTaskIds.Clear();
		if (traceTaskIds == null || traceTaskIds.Count == 0)
		{
			m_ShowHudTaskIds.Add(0);
			return m_ShowHudTaskIds;
		}
		int num = 0;
		bool flag = false;
		m_tempIds.Clear();
		for (int i = 0; i < traceTaskIds.Count; i++)
		{
			int num2 = traceTaskIds.get_Item(i);
			if (num2 <= 0)
			{
				flag = true;
				continue;
			}
			TDTask data = TDBaseTable<TDTaskTable, TDTask, int>.GetData(num2);
			if (data == null || data.type == 11)
			{
				continue;
			}
			if (data.type == 1)
			{
				flag = true;
				if (num <= 0)
				{
					num = num2;
				}
			}
			else
			{
				m_tempIds.Add(num2);
			}
		}
		if (!flag)
		{
			m_ShowHudTaskIds.Add(0);
		}
		else if (num >= 0)
		{
			m_ShowHudTaskIds.Add(num);
		}
		int num3 = ResolveNonMainHudTaskId(m_tempIds);
		if (num3 > 0)
		{
			m_ShowHudTaskIds.Add(num3);
		}
		return m_ShowHudTaskIds;
	}

	private int ResolveNonMainHudTaskId(List<int> nonMainTaskIds)
	{
		if (nonMainTaskIds == null || nonMainTaskIds.Count == 0)
		{
			return 0;
		}
		int num = GetTaskUIModule()?.GetSelectedTaskIdRaw() ?? (-1);
		if (num > 0 && nonMainTaskIds.Contains(num))
		{
			TDTask data = TDBaseTable<TDTaskTable, TDTask, int>.GetData(num);
			if (data != null && data.type != 1)
			{
				return num;
			}
		}
		return nonMainTaskIds.get_Item(0);
	}

	private static bool IsDungeonTask(int taskId)
	{
		if (taskId <= 0)
		{
			return false;
		}
		TDTask data = TDBaseTable<TDTaskTable, TDTask, int>.GetData(taskId);
		if (data != null)
		{
			return data.type == 11;
		}
		return false;
	}

	public List<int> GetTraceTaskList()
	{
		return GetNowTransTaskIdList();
	}

	private void OnEventTaskNodeExecuteOver(ETaskEvent id, VarList args)
	{
		if (args != null && args.count >= 2)
		{
			ClearWaypointState(args.GetInt(0), args.GetInt(1));
		}
	}

	private void ExecuteTaskData()
	{
		if (IsFullReconnectPending || m_hasPlayTask || m_IsPauseTask)
		{
			return;
		}
		if (m_exeTaskQueue.Count <= 0)
		{
			AzurWorld.TaskMgr.Dispatch(ETaskEvent.TaskAllExecuteOver);
			return;
		}
		int taskId = m_exeTaskQueue.Peek();
		if (!m_taskStore.IsExecuteTask(taskId))
		{
			m_exeTaskQueue.Dequeue();
			ExecuteTaskData();
		}
		else if (!DungeonTaskRuntime.TryDelayCurrentTaskUntilSceneReady(taskId, ExecuteTaskData, CanExecuteTaskData))
		{
			m_exeTaskQueue.Dequeue();
			TaskContainerGroup taskLoadData = m_taskCore.GetBaseHandle<TaskDataHandler>().GetTaskLoadData(taskId);
			if (taskLoadData == null)
			{
				ExecuteTaskData();
			}
			else if (m_taskStore.IsExecuteTask(taskId))
			{
				ToExecuteTask(taskId, taskLoadData);
			}
			else if (m_taskStore.IsFinishTask(taskId))
			{
				ExecuteTaskData();
			}
		}
	}

	private bool CanExecuteTaskData()
	{
		if (!IsFullReconnectPending && !m_hasPlayTask)
		{
			return !m_IsPauseTask;
		}
		return false;
	}

	private void ToExecuteTask(int taskId, TaskContainerGroup taskGroupData)
	{
		m_nowPlayId = taskId;
		m_hasPlayTask = true;
		m_taskCore.GetBaseHandle<TaskExecuteContentHandler>().ExecuteTaskNodeData(taskId, taskGroupData);
	}

	private void BeforDataRefresh()
	{
		m_taskCore.GetBaseHandle<TaskDataHandler>().GetTaskStartData()?.CreatBeforNodeData();
	}

	public bool IsDungeonTaskHudRefreshWaitingSceneReady()
	{
		if (IsDungeonTaskHudRefreshContext())
		{
			return !IsDungeonTaskHudSceneReady();
		}
		return false;
	}

	public bool RequestDungeonTaskHudRefreshIfNeeded()
	{
		if (!IsDungeonTaskHudRefreshContext())
		{
			return false;
		}
		RequestDungeonTaskHudRefresh();
		return true;
	}

	public void MarkDungeonTaskHudTaskDataReady()
	{
		m_DungeonTaskHudTaskDataReady = true;
		RequestDungeonTaskExecuteRefreshIfNeeded();
	}

	public void NotifyDungeonTaskHudDungeonStateSync(CampaignInfo info, bool forceRequest)
	{
		if (info == null)
		{
			ResetDungeonTaskHudRefreshState();
			return;
		}
		int dungeonId = (int)info.dungeonId;
		if (info.status != CampaignStatusType.CstStart || dungeonId <= 0 || !TDDungeonTaskTable.TryGetDungeonTask(dungeonId, out var _))
		{
			ResetDungeonTaskHudRefreshState();
			return;
		}
		m_DungeonTaskHudDungeonStateReady = true;
		RequestDungeonTaskExecuteRefreshIfNeeded();
		int num = AzurWorld.DungeonMgr?.GetCurrentDungeonTaskId() ?? 0;
		if (forceRequest || m_DungeonTaskHudPendingRefresh || m_DungeonTaskHudFlushedDungeonId != dungeonId || (num > 0 && m_DungeonTaskHudFlushedTaskId != num))
		{
			RequestDungeonTaskHudRefresh();
		}
	}

	public void NotifyDungeonTaskHudSceneReady()
	{
		TryFlushDungeonTaskHudRefresh();
		TryFlushDungeonTaskExecuteRefresh();
	}

	public void ResetDungeonTaskHudRefreshState()
	{
		m_DungeonTaskHudPendingRefresh = false;
		m_DungeonTaskHudTaskDataReady = false;
		m_DungeonTaskHudDungeonStateReady = false;
		m_DungeonTaskHudNeedForceRefresh = false;
		m_DungeonTaskHudFlushedDungeonId = -1;
		m_DungeonTaskHudFlushedTaskId = -1;
		m_DungeonTaskHudFlushedNodeId = -1;
		m_DungeonTaskExecutePendingRefresh = false;
		m_DungeonTaskExecuteLastFlushFrame = -1;
		m_DungeonTaskExecuteFlushedTaskId = -1;
		m_DungeonTaskExecuteFlushedNodeId = -1;
		UnregisterDungeonTaskHudSceneReadyEvent();
	}

	private bool RequestDungeonTaskExecuteRefreshIfNeeded()
	{
		if (!IsDungeonTaskHudRefreshContext())
		{
			return false;
		}
		RequestDungeonTaskExecuteRefresh();
		return true;
	}

	private void RequestDungeonTaskHudRefresh()
	{
		if (IsDungeonTaskHudRefreshContext())
		{
			m_DungeonTaskHudPendingRefresh = true;
			if (!IsDungeonTaskHudSceneReady())
			{
				m_DungeonTaskHudNeedForceRefresh = true;
				RegisterDungeonTaskHudSceneReadyEvent();
			}
			TryFlushDungeonTaskHudRefresh();
		}
	}

	private void TryFlushDungeonTaskHudRefresh()
	{
		if (!m_DungeonTaskHudPendingRefresh)
		{
			return;
		}
		if (!IsDungeonTaskHudRefreshContext())
		{
			m_DungeonTaskHudPendingRefresh = false;
			UnregisterDungeonTaskHudSceneReadyEventIfIdle();
		}
		else
		{
			if (!m_DungeonTaskHudTaskDataReady || !m_DungeonTaskHudDungeonStateReady)
			{
				return;
			}
			if (!IsDungeonTaskHudSceneReady())
			{
				m_DungeonTaskHudNeedForceRefresh = true;
				RegisterDungeonTaskHudSceneReadyEvent();
				return;
			}
			int num = AzurWorld.DungeonMgr?.GetCurrentDungeonTaskId() ?? 0;
			if (num <= 0)
			{
				if (IsCurrentDungeonTaskChainCompleted())
				{
					m_DungeonTaskHudPendingRefresh = false;
					m_DungeonTaskHudNeedForceRefresh = false;
					m_DungeonTaskHudFlushedTaskId = -1;
					m_DungeonTaskHudFlushedNodeId = -1;
					m_DungeonTaskExecutePendingRefresh = false;
					m_DungeonTaskExecuteFlushedTaskId = -1;
					m_DungeonTaskExecuteFlushedNodeId = -1;
					UnregisterDungeonTaskHudSceneReadyEventIfIdle();
					RefreshDungeonTaskTraceUI(allowForceRefresh: true);
				}
			}
			else if (IsCurrentDungeonTaskClientDataReady(num))
			{
				int excuteNode = GetExcuteNode(num);
				int frameCount = Time.frameCount;
				if (!m_DungeonTaskHudNeedForceRefresh && m_DungeonTaskHudLastFlushFrame == frameCount && m_DungeonTaskHudFlushedTaskId == num && m_DungeonTaskHudFlushedNodeId == excuteNode)
				{
					m_DungeonTaskHudPendingRefresh = false;
					UnregisterDungeonTaskHudSceneReadyEventIfIdle();
					return;
				}
				int num2 = AzurWorld.DungeonMgr?.DungeonID ?? (-1);
				bool allowForceRefresh = m_DungeonTaskHudNeedForceRefresh || m_DungeonTaskHudFlushedDungeonId != num2 || m_DungeonTaskHudFlushedTaskId != num || m_DungeonTaskHudFlushedNodeId != excuteNode;
				m_DungeonTaskHudPendingRefresh = false;
				m_DungeonTaskHudNeedForceRefresh = false;
				UnregisterDungeonTaskHudSceneReadyEventIfIdle();
				m_DungeonTaskHudLastFlushFrame = frameCount;
				m_DungeonTaskHudFlushedDungeonId = num2;
				m_DungeonTaskHudFlushedTaskId = num;
				m_DungeonTaskHudFlushedNodeId = excuteNode;
				RefreshDungeonTaskTraceUI(allowForceRefresh);
			}
		}
	}

	private void RequestDungeonTaskExecuteRefresh()
	{
		if (IsDungeonTaskHudRefreshContext())
		{
			m_DungeonTaskExecutePendingRefresh = true;
			if (!IsDungeonTaskHudSceneReady())
			{
				RegisterDungeonTaskHudSceneReadyEvent();
			}
			TryFlushDungeonTaskExecuteRefresh();
		}
	}

	private void TryFlushDungeonTaskExecuteRefresh()
	{
		if (!m_DungeonTaskExecutePendingRefresh)
		{
			return;
		}
		if (!IsDungeonTaskHudRefreshContext())
		{
			m_DungeonTaskExecutePendingRefresh = false;
			UnregisterDungeonTaskHudSceneReadyEventIfIdle();
		}
		else
		{
			if (!m_DungeonTaskHudTaskDataReady || !m_DungeonTaskHudDungeonStateReady)
			{
				return;
			}
			if (!IsDungeonTaskHudSceneReady())
			{
				RegisterDungeonTaskHudSceneReadyEvent();
				return;
			}
			int num = AzurWorld.DungeonMgr?.GetCurrentDungeonTaskId() ?? 0;
			if (num <= 0)
			{
				if (IsCurrentDungeonTaskChainCompleted())
				{
					m_DungeonTaskExecutePendingRefresh = false;
					m_DungeonTaskExecuteFlushedTaskId = -1;
					m_DungeonTaskExecuteFlushedNodeId = -1;
					UnregisterDungeonTaskHudSceneReadyEventIfIdle();
				}
			}
			else
			{
				if (!IsCurrentDungeonTaskClientDataReady(num))
				{
					return;
				}
				int excuteNode = GetExcuteNode(num);
				int frameCount = Time.frameCount;
				if (m_DungeonTaskExecuteLastFlushFrame == frameCount && m_DungeonTaskExecuteFlushedTaskId == num && m_DungeonTaskExecuteFlushedNodeId == excuteNode)
				{
					m_DungeonTaskExecutePendingRefresh = false;
					UnregisterDungeonTaskHudSceneReadyEventIfIdle();
					return;
				}
				if (m_taskStore == null || !m_taskStore.IsExecuteTask(num))
				{
					m_DungeonTaskExecutePendingRefresh = false;
					UnregisterDungeonTaskHudSceneReadyEventIfIdle();
					return;
				}
				if (m_hasPlayTask && m_nowPlayId == num)
				{
					m_DungeonTaskExecutePendingRefresh = false;
					UnregisterDungeonTaskHudSceneReadyEventIfIdle();
					m_DungeonTaskExecuteLastFlushFrame = frameCount;
					m_DungeonTaskExecuteFlushedTaskId = num;
					m_DungeonTaskExecuteFlushedNodeId = excuteNode;
					return;
				}
				if (!m_exeTaskQueue.Contains(num))
				{
					m_exeTaskQueue.Enqueue(num);
				}
				m_DungeonTaskExecutePendingRefresh = false;
				UnregisterDungeonTaskHudSceneReadyEventIfIdle();
				m_DungeonTaskExecuteLastFlushFrame = frameCount;
				m_DungeonTaskExecuteFlushedTaskId = num;
				m_DungeonTaskExecuteFlushedNodeId = excuteNode;
				SetTaskToRefresh();
				ExecuteTaskData();
			}
		}
	}

	private bool IsCurrentDungeonTaskClientDataReady(int taskId)
	{
		return (m_taskCore?.GetBaseHandle<TaskDataHandler>())?.GetTaskLoadData(taskId, isCreat: false) != null;
	}

	private bool IsCurrentDungeonTaskChainCompleted()
	{
		int num = AzurWorld.DungeonMgr?.DungeonID ?? 0;
		if (num <= 0 || !TDDungeonTaskTable.TryGetDungeonTask(num, out var dungeonTask) || dungeonTask.taskIds == null || dungeonTask.taskIds.Count == 0)
		{
			return true;
		}
		for (int i = 0; i < dungeonTask.taskIds.Count; i++)
		{
			if (!IsTaskFinish(dungeonTask.taskIds.get_Item(i)))
			{
				return false;
			}
		}
		return true;
	}

	private bool IsDungeonTaskHudRefreshContext()
	{
		if (AzurWorld.DungeonMgr == null || !AzurWorld.DungeonMgr.CheckIsDungeonScene())
		{
			return false;
		}
		if (AzurWorld.DungeonMgr.IsInDungeonTaskInstance())
		{
			return true;
		}
		int dungeonID = AzurWorld.DungeonMgr.DungeonID;
		if (dungeonID != 0 && TDDungeonTaskTable.TryGetDungeonTask(dungeonID, out var _))
		{
			return true;
		}
		return HasTraceDungeonTask();
	}

	private bool HasTraceDungeonTask()
	{
		List<int> showTraceTaskList = GetShowTraceTaskList();
		if (showTraceTaskList == null)
		{
			return false;
		}
		for (int i = 0; i < showTraceTaskList.Count; i++)
		{
			if (IsDungeonTask(showTraceTaskList.get_Item(i)))
			{
				return true;
			}
		}
		return false;
	}

	private static bool IsDungeonTaskHudSceneReady()
	{
		if (!GameFlow.inLoading)
		{
			return WorldSceneManager.IsLoadingComplete(null);
		}
		return false;
	}

	private void RegisterDungeonTaskHudSceneReadyEvent()
	{
		if (!m_DungeonTaskHudListeningSceneReady)
		{
			GameFlow.flowEvent.RegisterEvent(EGameFlowEvent.ScenePrepared, OnDungeonTaskHudSceneReady);
			GameFlow.flowEvent.RegisterEvent(EGameFlowEvent.CutWorldEnd, OnDungeonTaskHudSceneReady);
			GameFlow.flowEvent.RegisterEvent(EGameFlowEvent.CutWorldComplete, OnDungeonTaskHudSceneReady);
			GameFlow.flowEvent.RegisterEvent(EGameFlowEvent.TransferSceneEnd, OnDungeonTaskHudSceneReady);
			GameFlow.flowEvent.RegisterEvent(EGameFlowEvent.TransferSceneComplete, OnDungeonTaskHudSceneReady);
			EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.OnSceneLoaded, OnDungeonTaskHudWorldSceneReady);
			EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.OnTransmitOver, OnDungeonTaskHudWorldSceneReady);
			m_DungeonTaskHudListeningSceneReady = true;
		}
	}

	private void UnregisterDungeonTaskHudSceneReadyEvent()
	{
		if (m_DungeonTaskHudListeningSceneReady)
		{
			GameFlow.flowEvent.UnregisterEvent(EGameFlowEvent.ScenePrepared, OnDungeonTaskHudSceneReady);
			GameFlow.flowEvent.UnregisterEvent(EGameFlowEvent.CutWorldEnd, OnDungeonTaskHudSceneReady);
			GameFlow.flowEvent.UnregisterEvent(EGameFlowEvent.CutWorldComplete, OnDungeonTaskHudSceneReady);
			GameFlow.flowEvent.UnregisterEvent(EGameFlowEvent.TransferSceneEnd, OnDungeonTaskHudSceneReady);
			GameFlow.flowEvent.UnregisterEvent(EGameFlowEvent.TransferSceneComplete, OnDungeonTaskHudSceneReady);
			EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.OnSceneLoaded, OnDungeonTaskHudWorldSceneReady);
			EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.OnTransmitOver, OnDungeonTaskHudWorldSceneReady);
			m_DungeonTaskHudListeningSceneReady = false;
		}
	}

	private void UnregisterDungeonTaskHudSceneReadyEventIfIdle()
	{
		if (!m_DungeonTaskHudPendingRefresh && !m_DungeonTaskExecutePendingRefresh)
		{
			UnregisterDungeonTaskHudSceneReadyEvent();
		}
	}

	private void OnDungeonTaskHudSceneReady(EGameFlowEvent id, VarList args)
	{
		NotifyDungeonTaskHudSceneReady();
	}

	private void OnDungeonTaskHudWorldSceneReady(EWorldEvent id, VarList args)
	{
		NotifyDungeonTaskHudSceneReady();
	}

	public bool HasAnyEntrustTrainRedPoint()
	{
		return StoreManager.GetStore<EntrustTaskNewStore>().HasAnyNewState();
	}

	private void OnServerTimeSync(EWorldEvent et, VarList data)
	{
		m_SyncCounter++;
		if (m_SyncCounter <= 1)
		{
			return;
		}
		double nowServer = TimeUtility.NowServer;
		DateTime dateTime = TimeUtility.TimestampToDateTime(nowServer);
		int num = TDGameExtend.intVal(TDGameTable.GetData("RANDOM_EVENTS_REVERT_TIME"));
		bool flag = false;
		if (m_lastServerTime > 0.0 && Math.Abs(nowServer - m_lastServerTime) > 300.0)
		{
			flag = true;
			m_nextCheckTime = 0.0;
		}
		m_lastServerTime = nowServer;
		bool flag2 = false;
		bool flag3 = m_lastClearDate == DateTime.MinValue;
		bool flag4 = m_lastClearDate.Date >= dateTime.Date;
		if (flag3 && dateTime.Hour >= num)
		{
			m_lastClearDate = dateTime.Date;
		}
		else if (!flag4 && dateTime.Hour >= num)
		{
			flag2 = true;
		}
		if (flag2)
		{
			m_taskStore.DayEndClearStochasticTask();
			if (m_StohasticTimerId > 0)
			{
				TimerMgr.instance.Stop(m_StohasticTimerId);
				m_StohasticTimerId = 0;
			}
			m_lastClearDate = dateTime.Date;
		}
		if (!flag && !(m_nextCheckTime < nowServer))
		{
			return;
		}
		m_nextCheckTime = nowServer + 300.0;
		m_taskStore.GetHasFinalTimeTaskIdList(m_hasTimeTask);
		m_needRemoveTask.Clear();
		for (int i = 0; i < m_hasTimeTask.Count; i++)
		{
			int num2 = m_hasTimeTask.get_Item(i);
			long taskFinalTime = m_taskStore.GetTaskFinalTime(num2);
			if (taskFinalTime > 0 && nowServer > (double)taskFinalTime)
			{
				m_needRemoveTask.Add(num2);
			}
		}
		if (m_needRemoveTask.Count > 0)
		{
			m_taskStore.DeleteTaskIsFinal(m_needRemoveTask);
		}
	}

	public void StohasticTaskInit(bool notFirst = false)
	{
		double num = 1.0;
		DateTime dateTime = TimeUtility.TimestampToDateTime(TimeUtility.NowServer);
		DateTime dateTime2 = dateTime;
		if (notFirst)
		{
			num = new TimeSpan(24, 0, 0).TotalMilliseconds;
		}
		else
		{
			string gameTblData = WorldAdapter.GetGameTblData("RANDOM_EVENTS_REVERT_TIME", string.Empty);
			if (gameTblData != string.Empty)
			{
				if (!int.TryParse(gameTblData, out var result))
				{
					MJLog.LogError("[TaskExec][ExtendTask] 每日随机任务刷新时间没有配表！！！！！！！！！");
					result = 4;
				}
				dateTime2 = ((dateTime.Hour >= result) ? dateTime.Date.AddHours(24 + result) : dateTime.Date.AddHours(result));
				num = (dateTime2 - dateTime).TotalSeconds;
			}
		}
		m_StohasticTimerId = TimerMgr.instance.Once((float d) =>
		{
			TimerMgr.instance.Stop(m_StohasticTimerId);
			m_StohasticTimerId = 0;
			StohasticTaskInit(notFirst: true);
		}, (float)num);
	}

	public void StohasticTaskDispose()
	{
		m_lastServerTime = 0.0;
	}

	public void GMRefreshRandomTask(string input, bool btn)
	{
		AzurWorld.TaskMgr.m_taskStore.DayEndClearStochasticTask();
	}

	public void TriggerGuide(int taskId, int nodeId)
	{
		TriggerGuideParamEventArgs e = ClassManager.Get<TriggerGuideParamEventArgs>();
		string arg = TDGameTable.QueryString(ConstType.GUIDE_SENDCHANGE_EVENT, "|");
		GuideParam item = new GuideParam
		{
			type = 1004,
			param = StringTool.Concat(taskId, arg, nodeId)
		};
		if (e.guideParams == null)
		{
			e.guideParams = new List<GuideParam>();
		}
		e.guideParams.Add(item);
		ExternalManager.DispatchEvent(EExternalEventType.TriggerGuideById, e);
		ClassManager.Free(e);
	}

	internal bool CanAutoEnterTaskDungeon(int taskId, int nodeId, int dungeonId)
	{
		if (taskId <= 0 || nodeId <= 0 || dungeonId <= 0)
		{
			return false;
		}
		TaskContainerGroup taskGroupData = m_taskCore.GetBaseHandle<TaskDataHandler>()?.GetTaskLoadData(taskId, isCreat: false);
		bool flag = GetPendingAutoEnterDungeonNodeId(taskId, taskGroupData) == nodeId && HasPendingAutoEnterDungeonTask(taskId, taskGroupData);
		bool flag2 = IsInDungeonTaskInstance();
		bool isTraceTask = GetIsTraceTask(taskId);
		if (flag2 && GetCurrentDungeonId() == dungeonId)
		{
			ConsumePendingAutoEnterDungeonNode(taskId, nodeId);
			return true;
		}
		return !flag2 & flag & isTraceTask;
	}

	internal void OnAutoEnterTaskDungeonCreated(int taskId, int nodeId, int dungeonId)
	{
		ConsumePendingAutoEnterDungeonNode(taskId, nodeId);
	}

	private static bool IsInDungeonTaskInstance()
	{
		if (AzurWorld.DungeonMgr != null && AzurWorld.DungeonMgr.CheckIsDungeonScene())
		{
			return AzurWorld.DungeonMgr.IsInDungeonTaskInstance();
		}
		return false;
	}

	private static int GetCurrentDungeonId()
	{
		if (AzurWorld.DungeonMgr != null)
		{
			return AzurWorld.DungeonMgr.DungeonID;
		}
		return -1;
	}

	private bool HasPendingAutoEnterDungeonTask(int taskId, TaskContainerGroup taskGroupData)
	{
		if (taskId <= 0)
		{
			return false;
		}
		int pendingAutoEnterDungeonNodeId = GetPendingAutoEnterDungeonNodeId(taskId, taskGroupData);
		if (pendingAutoEnterDungeonNodeId <= 0)
		{
			return false;
		}
		ulong num = AzurWorld.playerMgr?.myPlayerId ?? 0;
		if (num == 0L)
		{
			return false;
		}
		string autoEnterDungeonStatePrefsKey = GetAutoEnterDungeonStatePrefsKey(num, taskId);
		if (!PlayerPrefsUtility.HasKey(autoEnterDungeonStatePrefsKey))
		{
			PlayerPrefsUtility.SetInt(autoEnterDungeonStatePrefsKey, pendingAutoEnterDungeonNodeId);
			PlayerPrefsUtility.Save();
			return true;
		}
		int num2 = PlayerPrefsUtility.GetInt(autoEnterDungeonStatePrefsKey);
		if (num2 == -pendingAutoEnterDungeonNodeId)
		{
			return false;
		}
		if (num2 != pendingAutoEnterDungeonNodeId)
		{
			PlayerPrefsUtility.SetInt(autoEnterDungeonStatePrefsKey, pendingAutoEnterDungeonNodeId);
			PlayerPrefsUtility.Save();
		}
		return true;
	}

	private int GetPendingAutoEnterDungeonNodeId(int taskId, TaskContainerGroup taskGroupData)
	{
		List<int> list = taskGroupData?.GetTaskExecuteNodeIdList();
		if (list == null)
		{
			return 0;
		}
		for (int i = 0; i < list.Count; i++)
		{
			int num = list.get_Item(i);
			List<TaskContentBaseData> conditionList = GetConditionList(taskGroupData.GetTaskNodeMetaData(num));
			if (conditionList == null)
			{
				continue;
			}
			for (int j = 0; j < conditionList.Count; j++)
			{
				if (conditionList.get_Item(j) is TaskCondDungeonData { gotoDungeon: not false } && m_taskStore.GetEntityComplateValue(taskId, num, conditionList.get_Item(j).index) < 1)
				{
					return num;
				}
			}
		}
		return 0;
	}

	private bool ConsumePendingAutoEnterDungeonNode(int taskId, int nodeId)
	{
		ulong num = AzurWorld.playerMgr?.myPlayerId ?? 0;
		if (num == 0L)
		{
			return false;
		}
		string autoEnterDungeonStatePrefsKey = GetAutoEnterDungeonStatePrefsKey(num, taskId);
		if (!PlayerPrefsUtility.HasKey(autoEnterDungeonStatePrefsKey))
		{
			return false;
		}
		int num2 = PlayerPrefsUtility.GetInt(autoEnterDungeonStatePrefsKey);
		if (num2 != nodeId)
		{
			return false;
		}
		PlayerPrefsUtility.SetInt(autoEnterDungeonStatePrefsKey, -num2);
		PlayerPrefsUtility.Save();
		return true;
	}

	private void ClearAutoEnterDungeonTaskState(int taskId)
	{
		ulong num = AzurWorld.playerMgr?.myPlayerId ?? 0;
		if (num != 0L)
		{
			string autoEnterDungeonStatePrefsKey = GetAutoEnterDungeonStatePrefsKey(num, taskId);
			if (PlayerPrefsUtility.HasKey(autoEnterDungeonStatePrefsKey))
			{
				PlayerPrefsUtility.DeleteKey(autoEnterDungeonStatePrefsKey);
				PlayerPrefsUtility.Save();
			}
		}
	}

	private static string GetAutoEnterDungeonStatePrefsKey(ulong playerId, int taskId)
	{
		return string.Format("{0}_{1}_{2}", playerId, "TaskAutoEnterDungeonState", taskId);
	}

	private static List<TaskContentBaseData> GetConditionList(TaskBaseNodeData nodeData)
	{
		if (nodeData is TaskConditionNodeData taskConditionNodeData)
		{
			return taskConditionNodeData.conditionList;
		}
		if (nodeData is TaskConditonBranchNodeData taskConditonBranchNodeData)
		{
			return taskConditonBranchNodeData.conditionList;
		}
		if (nodeData is TaskFailConditionNodeData taskFailConditionNodeData)
		{
			return taskFailConditionNodeData.conditionList;
		}
		return null;
	}

	public int GetNowTransTaskId()
	{
		return AzurWorld.TaskMgr.m_taskStore.highestPriorityTraceTask;
	}

	public bool IsTaskNodeTaskBarAnimDisabled(int taskId, int nodeId)
	{
		if (taskId <= 0 || nodeId <= 0)
		{
			return false;
		}
		if (m_taskCore == null)
		{
			return false;
		}
		TaskDataHandler baseHandle = m_taskCore.GetBaseHandle<TaskDataHandler>();
		if (baseHandle == null)
		{
			return false;
		}
		return (baseHandle.GetTaskLoadData(taskId, isCreat: false)?.GetTaskNodeMetaData(nodeId))?.disableTaskBarAnim ?? false;
	}

	public bool HasTaskNodeCompletionActions(int taskId, int nodeId)
	{
		if (taskId <= 0 || nodeId <= 0 || m_taskCore == null)
		{
			return false;
		}
		TaskBaseNodeData taskBaseNodeData = (m_taskCore.GetBaseHandle<TaskDataHandler>()?.GetTaskLoadData(taskId, isCreat: false))?.GetTaskNodeMetaData(nodeId);
		if (taskBaseNodeData is TaskConditionNodeData taskConditionNodeData)
		{
			return HasCompletionActions(taskConditionNodeData.afterActionList, taskConditionNodeData.taskCondAfterActionList);
		}
		if (taskBaseNodeData is TaskConditonBranchNodeData taskConditonBranchNodeData)
		{
			return HasCompletionActions(taskConditonBranchNodeData.afterActionList, taskConditonBranchNodeData.taskCondAfterActionList);
		}
		return false;
	}

	private static bool HasCompletionActions(List<TaskContentBaseData> afterActions, List<TaskCondAfterActionData> conditionAfterActions)
	{
		if (afterActions != null && afterActions.Count > 0)
		{
			return true;
		}
		if (conditionAfterActions == null)
		{
			return false;
		}
		for (int i = 0; i < conditionAfterActions.Count; i++)
		{
			TaskCondAfterActionData taskCondAfterActionData = conditionAfterActions.get_Item(i);
			if (taskCondAfterActionData != null && taskCondAfterActionData.conditionAfterAction?.Count > 0)
			{
				return true;
			}
		}
		return false;
	}

	public List<int> GetNowTransTaskIdList()
	{
		m_traceTaskList.Clear();
		m_traceTaskList.AddRange(m_taskStore.traceTaskList);
		return m_traceTaskList;
	}

	public bool GetIsTraceTask(int taskId)
	{
		return AzurWorld.TaskMgr.m_taskStore.GetIsTraceTask(taskId);
	}

	public List<int> GetTaskExecuteNodeIdList(int taskId)
	{
		TaskManager taskMgr = AzurWorld.TaskMgr;
		m_tempIds.Clear();
		Lens.Gameplay.UI.Task executeTaskById = taskMgr.m_taskStore.GetExecuteTaskById(taskId);
		if (executeTaskById == null)
		{
			return m_tempIds;
		}
		TaskDataHandler baseHandle = taskMgr.m_taskCore.GetBaseHandle<TaskDataHandler>();
		if (baseHandle == null || baseHandle.GetTaskLoadData(taskId, isCreat: false) == null)
		{
			return m_tempIds;
		}
		foreach (int taskNodeId in executeTaskById.taskNodeIdList)
		{
			if (CheckNodeIsShow(taskId, taskNodeId))
			{
				m_tempIds.Add(taskNodeId);
			}
		}
		return m_tempIds;
	}

	public List<int> GetTaskFinishNodeIdList(int taskId)
	{
		TaskManager taskMgr = AzurWorld.TaskMgr;
		m_tempIds.Clear();
		Lens.Gameplay.UI.Task executeTaskById = taskMgr.m_taskStore.GetExecuteTaskById(taskId);
		if (executeTaskById == null)
		{
			return m_tempIds;
		}
		foreach (int finishNode in executeTaskById.finishNodes)
		{
			if (CheckNodeIsShow(taskId, finishNode))
			{
				m_tempIds.Add(finishNode);
			}
		}
		m_tempIds.AddRange(executeTaskById.finishNodes);
		return m_tempIds;
	}

	public List<int> GetTaskAllShowNodeIdList(int taskId)
	{
		TaskManager taskMgr = AzurWorld.TaskMgr;
		m_tempIds.Clear();
		Lens.Gameplay.UI.Task executeTaskById = taskMgr.m_taskStore.GetExecuteTaskById(taskId);
		if (executeTaskById == null)
		{
			return m_tempIds;
		}
		foreach (int taskNodeId in executeTaskById.taskNodeIdList)
		{
			if (CheckNodeIsShow(taskId, taskNodeId))
			{
				m_tempIds.Add(taskNodeId);
			}
		}
		foreach (int finishNode in executeTaskById.finishNodes)
		{
			if (CheckNodeIsShow(taskId, finishNode))
			{
				m_tempIds.Add(finishNode);
			}
		}
		return m_tempIds;
	}

	public List<int> GetTaskExecuteTaskId(bool filter = true)
	{
		AzurWorld.TaskMgr.m_taskStore.GetExecuteTaskIdList(m_tempIds);
		if (filter)
		{
			m_tempIds.RemoveAll((int x) => TDBaseTable<TDTaskTable, TDTask, int>.GetData(x).filter == 0);
		}
		return m_tempIds;
	}

	public List<int> GetFinishTask()
	{
		AzurWorld.TaskMgr.m_taskStore.GetFinishTaskIdList(m_tempIds);
		return m_tempIds;
	}

	public TaskParamData GetNodeParamId(int taskId, int nodeId)
	{
		AzurWorld.TaskMgr.m_taskCore.GetBaseHandle<TaskDataHandler>();
		return default;
	}

	public List<TaskInfoData> GetNodeInfoParam(int taskId, int nodeId)
	{
		TaskContainerGroup taskLoadData = AzurWorld.TaskMgr.m_taskCore.GetBaseHandle<TaskDataHandler>().GetTaskLoadData(taskId, isCreat: false);
		if (taskLoadData == null)
		{
			if (taskId == 106001 || taskId == 106002)
			{
				MJLog.LogError("[TaskExec][GetParamData] 数据错误, 账号正在序章内!!!请勾选进入序章再进入游戏!!!! 任务ID:{0}", taskId, ELogModule.Task);
			}
			return m_taskInfoData;
		}
		taskLoadData.ForceGetTaskNodeData(nodeId).GetNodeProgress(m_taskInfoData);
		for (int i = 0; i < m_taskInfoData.Count; i++)
		{
			TaskInfoData value = m_taskInfoData.get_Item(i);
			TaskMapTriggerData taskNodeCommonData = GetTaskNodeCommonData(taskId, nodeId, value.index);
			if (taskNodeCommonData == null)
			{
				m_taskInfoData.set_Item(i, value);
				continue;
			}
			if (!taskNodeCommonData.isClientCreate || (int)taskNodeCommonData.targetId != 0)
			{
				if (taskNodeCommonData.sceneId == 0)
				{
					value.npcShowTime = 0f;
					value.npcHideTime = 24f;
				}
				else
				{
					long item = ((long)taskNodeCommonData.sceneId << 32) | taskNodeCommonData.targetId;
					if (m_ChecksReturn.Contains(item))
					{
						value.npcShowTime = 0f;
						value.npcHideTime = 24f;
					}
					else
					{
						TDWorldmap value2 = (taskNodeCommonData.isClientCreate ? default(TDWorldmap) : TDWorldmapTable.GetData((int)taskNodeCommonData.targetId, taskNodeCommonData.sceneId));
						if (value2 == null)
						{
							value.npcShowTime = 0f;
							value.npcHideTime = 24f;
						}
						else
						{
							m_tempIds.Clear();
							List<int> conditionParams = ConditionHelper.GetConditionParams(2010, value2.AppearCondList, m_tempIds);
							if (conditionParams != null && conditionParams.Count == 3)
							{
								value.npcShowTime = conditionParams.SafeGetDataSlient(1, 0);
								value.npcHideTime = conditionParams.SafeGetDataSlient(2, 0);
							}
							else
							{
								value.npcShowTime = 0f;
								value.npcHideTime = 24f;
							}
							value.canTraceNpc = ConditionHelper.CheckConditions(value2.AppearCondList);
						}
					}
				}
				value.sceneId = taskNodeCommonData.sceneId;
			}
			if (taskNodeCommonData.targetId != 0L && taskNodeCommonData.triggerType >= 0)
			{
				value.hasNpc = true;
			}
			m_taskInfoData.set_Item(i, value);
		}
		return m_taskInfoData;
	}

	public bool TryGetNodeInfoParam(int taskId, int nodeId, int index, out TaskInfoData data)
	{
		List<TaskInfoData> nodeInfoParam = GetNodeInfoParam(taskId, nodeId);
		for (int i = 0; i < nodeInfoParam.Count; i++)
		{
			if (nodeInfoParam.get_Item(i).index == index)
			{
				data = nodeInfoParam.get_Item(i);
				return true;
			}
		}
		data = default;
		return false;
	}

	public long GetTaskTextId(int taskId, int nodeId)
	{
		TaskContainerGroup taskLoadData = AzurWorld.TaskMgr.m_taskCore.GetBaseHandle<TaskDataHandler>().GetTaskLoadData(taskId, isCreat: false);
		if (taskLoadData == null)
		{
			MJLog.LogError("[TaskExec][GetParamData] 数据错误,检查一下当前的任务是否有被加载,或者已经做完了,任务ID:{0}", taskId);
			return -1L;
		}
		TaskNodeBase taskNodeBase = taskLoadData.ForceGetTaskNodeData(nodeId);
		if (taskNodeBase == null)
		{
			MJLog.LogError("[TaskExec][GetParamData] 任务ID:{0}, 节点ID:{1} 获取不到节点", taskId, nodeId);
			return -1L;
		}
		return taskNodeBase.GetNodeParamId();
	}

	public bool CheckNodeIsShow(int taskId, int nodeId)
	{
		TaskContainerGroup taskLoadData = AzurWorld.TaskMgr.m_taskCore.GetBaseHandle<TaskDataHandler>().GetTaskLoadData(taskId, isCreat: false);
		if (taskLoadData == null || taskLoadData.metadata == null)
		{
			return false;
		}
		TaskNodeBase taskNodeBase = taskLoadData.ForceGetTaskNodeData(nodeId);
		if (taskNodeBase == null)
		{
			MJLog.LogError("[TaskExec][GetParamData] 数据错误, 当然任务无法继续执行 检查数据来源 任务Id:{0} 节点Id:{1}", taskId, nodeId, ELogModule.Task);
			return false;
		}
		ETaskNodeType nodeType = taskNodeBase.GetNodeType();
		if (nodeType != ETaskNodeType.ConditionNode && nodeType != ETaskNodeType.FailedConditionNode && nodeType != ETaskNodeType.BranchConditionNode)
		{
			return nodeType == ETaskNodeType.EndNode;
		}
		return true;
	}

	public bool CheckTaskNodeIsExecuting(int taskId, int nodeId)
	{
		return AzurWorld.TaskMgr.m_taskStore.GetExecuteTaskById(taskId)?.taskNodeIdList.Contains(nodeId) ?? false;
	}

	public bool CheckTaskNodeIsFinished(int taskId, int nodeId)
	{
		TaskManager taskMgr = AzurWorld.TaskMgr;
		Lens.Gameplay.UI.Task executeTaskById = taskMgr.m_taskStore.GetExecuteTaskById(taskId);
		if (executeTaskById == null)
		{
			if (taskMgr.m_taskStore.IsFinishTask(taskId))
			{
				return true;
			}
			return false;
		}
		return executeTaskById.finishNodes.Contains(nodeId);
	}

	public bool CheckTaskIsNew(int taskId)
	{
		return AzurWorld.TaskMgr.m_taskStore.GetExecuteTaskById(taskId)?.isNew ?? false;
	}

	public void SetTaskIsNew(int taskId, bool isNew)
	{
		Lens.Gameplay.UI.Task executeTaskById = AzurWorld.TaskMgr.m_taskStore.GetExecuteTaskById(taskId);
		if (executeTaskById != null)
		{
			executeTaskById.isNew = isNew;
		}
	}

	public int GetNodeType(int taskId, int nodeId)
	{
		return (int)(AzurWorld.TaskMgr.m_taskCore.GetBaseHandle<TaskDataHandler>().GetTaskLoadData(taskId, isCreat: false)?.ForceGetTaskNodeData(nodeId).GetNodeType() ?? ((ETaskNodeType)(-1)));
	}

	public List<TaskMapTriggerData> GetTaskNodeCommonData(int taskId)
	{
		TaskContainerGroup taskLoadData = AzurWorld.TaskMgr.m_taskCore.GetBaseHandle<TaskDataHandler>().GetTaskLoadData(taskId, isCreat: false);
		m_triggerData.Clear();
		if (taskLoadData == null)
		{
			return m_triggerData;
		}
		List<int> taskExecuteNodeIdList = taskLoadData.GetTaskExecuteNodeIdList();
		if (taskExecuteNodeIdList == null)
		{
			return m_triggerData;
		}
		m_tempIds.Clear();
		m_tempIds.AddRange(taskExecuteNodeIdList);
		for (int i = 0; i < m_tempIds.Count; i++)
		{
			int nodeId = m_tempIds.get_Item(i);
			taskLoadData.ForceGetTaskNodeData(nodeId).GetCommmonData(m_triggerData);
		}
		return m_triggerData;
	}

	public TaskMapTriggerData GetTaskNodeCommonData(int taskId, int nodeId, int index)
	{
		TaskContainerGroup taskLoadData = AzurWorld.TaskMgr.m_taskCore.GetBaseHandle<TaskDataHandler>().GetTaskLoadData(taskId, isCreat: false);
		if (taskLoadData == null)
		{
			return null;
		}
		TaskNodeBase taskNodeBase = taskLoadData.ForceGetTaskNodeData(nodeId);
		m_triggerData.Clear();
		taskNodeBase.GetCommmonData(m_triggerData, index, isMerge: false);
		return m_triggerData.SafeGetDataSlient(0);
	}

	public List<TaskMapTriggerData> GetTaskNodeCommonDatas(int taskId, int nodeId, int index)
	{
		TaskContainerGroup taskLoadData = AzurWorld.TaskMgr.m_taskCore.GetBaseHandle<TaskDataHandler>().GetTaskLoadData(taskId, isCreat: false);
		if (taskLoadData == null)
		{
			return null;
		}
		TaskNodeBase taskNodeBase = taskLoadData.ForceGetTaskNodeData(nodeId);
		m_triggerData.Clear();
		taskNodeBase.GetCommmonData(m_triggerData, index, isMerge: false);
		return m_triggerData;
	}

	public List<int> GetSpecialIdList()
	{
		m_tempIds.Clear();
		return m_tempIds;
	}

	public List<TaskGetNpc> GetStartNpcIdList()
	{
		return AzurWorld.TaskMgr.m_startTargetNpc;
	}

	public TaskTargetInfo? GetTaskNpcInfo(int taskID, long npcID, int cityID, bool isTaskCreated)
	{
		TaskTargetInfo value = default;
		if (isTaskCreated)
		{
			TaskBaseObject taskCreateNpc = GetTaskCreateNpc(taskID, npcID);
			TaskBaseOverrideData taskBaseOverrideData;
			if (taskCreateNpc is TaskNpcObject taskNpcObject)
			{
				taskBaseOverrideData = taskNpcObject.taskNpcData;
				value.unit = taskNpcObject.GetTaskWorldUnit();
				if (value.unit != null && value.unit.IsDispose())
				{
					value.unit = null;
				}
			}
			else if (taskCreateNpc is TaskEnemiesObject taskEnemiesObject)
			{
				taskBaseOverrideData = taskEnemiesObject.taskNpcData;
				value.group = taskEnemiesObject.group;
			}
			else
			{
				if (!(taskCreateNpc is TaskPlayableObject taskPlayableObject))
				{
					return null;
				}
				taskBaseOverrideData = taskPlayableObject.taskPlayableData;
			}
			if (taskBaseOverrideData == null)
			{
				return null;
			}
			if (value.unit != null)
			{
				return value;
			}
			if (value.group != null)
			{
				return value;
			}
			value.targetPos = taskBaseOverrideData.vecPos;
			return value;
		}
		if (npcID <= 0 || cityID <= 0)
		{
			return null;
		}
		int num = checked((int)npcID);
		if (cityID == AzurWorld.Instance.CurWorldId)
		{
			WorldUnit worldUnit = AzurWorld.WorldMapMgr.GetWorldMapUnit(num);
			if (worldUnit != null && worldUnit.IsDispose())
			{
				worldUnit = null;
			}
			if (worldUnit is WorldEnemyGroup worldEnemyGroup)
			{
				value.group = worldEnemyGroup.Group;
				if (value.group != null)
				{
					return value;
				}
				value.targetPos = worldEnemyGroup.GetCurrentPos();
				return value;
			}
			if (worldUnit != null)
			{
				value.unit = worldUnit;
				return value;
			}
		}
		TDWorldmap data = TDWorldmapTable.GetData(num, cityID);
		if (data == null)
		{
			return null;
		}
		value.targetPos = data.Position;
		return value;
	}

	public Vector3? GetTaskEntityPos(int taskId, long targetId, int mapId, bool isClientCreate)
	{
		TaskTargetInfo? taskNpcInfo = GetTaskNpcInfo(taskId, targetId, mapId, isClientCreate);
		if (!taskNpcInfo.HasValue)
		{
			return null;
		}
		TaskTargetInfo value = taskNpcInfo.Value;
		if (value.targetPos.HasValue)
		{
			return value.targetPos.Value;
		}
		if (value.unit != null)
		{
			Vector3 currentPos = value.unit.GetCurrentPos();
			WorldEntity instance = value.unit.GetInstance<WorldEntity>();
			if (instance != null && instance.IsValid())
			{
				currentPos += UniversalRenderPipeline.rootNode.position;
			}
			return currentPos;
		}
		if (value.group != null)
		{
			return value.group.GroupCenter + UniversalRenderPipeline.rootNode.position;
		}
		return null;
	}

	public List<Lens.Gameplay.UI.TaskItem> GetTaskItems()
	{
		AzurWorld.TaskMgr.m_taskStore.GetTaskItemList(m_taskItems);
		return m_taskItems;
	}

	public int GetTraceTaskId()
	{
		return AzurWorld.TaskMgr.m_taskStore.highestPriorityTraceTask;
	}

	public bool IsFinishTask(int taskId)
	{
		return AzurWorld.TaskMgr.m_taskStore.IsFinishTask(taskId);
	}

	public bool HasExecuteTaskById(int taskId)
	{
		return AzurWorld.TaskMgr.m_taskStore.GetExecuteTaskById(taskId) != null;
	}

	public bool CheckTaskKiboTransfer(int taskId)
	{
		return AzurWorld.TaskMgr.m_taskCore.GetBaseHandle<TaskGetStaticDataHandler>()?.GetTaskKiboTransferState() ?? false;
	}

	public void HandleHasSpecialNpc(int taskId)
	{
		TaskGetStaticDataHandler baseHandle = AzurWorld.TaskMgr.m_taskCore.GetBaseHandle<TaskGetStaticDataHandler>();
		if (baseHandle.GetTaskHasSpecialNpcState())
		{
			baseHandle.SetTaskHasSpecialNpcHide();
			EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.CollectionBreak);
		}
	}

	public void ReqTaskClientTrace(int taskId, bool isTrace, OnNetMsgCallback callback = null)
	{
		if (!CheckTaskKiboTransfer(taskId))
		{
			HandleHasSpecialNpc(taskId);
			AzurWorld.TaskMgr.m_taskStore.ReqTaskClientTrace(taskId, isTrace, callback);
		}
	}

	public long GetTaskStepId(int taskId, int nodeId)
	{
		return TDTaskStepTable.GetDataId(taskId, nodeId);
	}

	public EnemyGroupUnit GetTaskEnemyGroup(int taskId, long createNpcId)
	{
		TaskEnemiesObject taskObjectByTemplate = m_taskCore.GetBaseHandle<TaskObjectControlHandler>().GetTaskObjectByTemplate<TaskEnemiesObject>(taskId, createNpcId);
		if (taskObjectByTemplate != null)
		{
			return taskObjectByTemplate.group;
		}
		MJLog.LogError("[TaskExec][GetParamData] GetTaskEnemyGroup 获取Handle里面的Enemy 但是获取不到  怪物组ID:{0} TaskId:{1}", createNpcId, taskId);
		return null;
	}

	public int GetTaskEnemyGroupId(int taskId, long createNpcId)
	{
		return m_taskCore.GetBaseHandle<TaskObjectControlHandler>().GetTaskObjectByTemplate<TaskEnemiesObject>(taskId, createNpcId)?.enemyGroupId ?? 0;
	}

	public bool CheckTaskEnemiesComplete(int taskId, long createNpcId)
	{
		return !m_taskStore.CheckTaskEnemiesIsCreate(taskId, createNpcId);
	}

	public TaskBaseObject GetTaskCreateNpc(int taskId, long createNpcId)
	{
		return m_taskCore.GetBaseHandle<TaskObjectControlHandler>().GetTaskWorldObject(taskId, createNpcId);
	}

	public List<TaskBaseObject> GetTaskObjects()
	{
		return m_taskCore.GetBaseHandle<TaskObjectControlHandler>().GetTaskObjects();
	}

	public List<TaskBaseObject> GetAllTracingTasksDynamicObjects()
	{
		return m_taskCore.GetBaseHandle<TaskObjectControlHandler>().GetAllTracingTasksDynamicObjects();
	}

	public bool SetVisableTaskObject(int taskId, long createNpcId, bool isShow, EEntityHideSource source = EEntityHideSource.TaskCreateNpc)
	{
		return m_taskCore.GetBaseHandle<TaskObjectControlHandler>().SetVisableTaskObject(taskId, createNpcId, isShow, source);
	}

	public void SetVisibleAllTaskObjects(bool isShow = false, EEntityHideSource source = EEntityHideSource.TaskCreateNpc)
	{
		List<TaskBaseObject> taskObjects = m_taskCore.GetBaseHandle<TaskObjectControlHandler>().GetTaskObjects();
		if (taskObjects != null)
		{
			for (int i = 0; i < taskObjects.Count; i++)
			{
				taskObjects.get_Item(i).SetVisableObject(isShow, source);
			}
		}
	}

	public bool TryGetTaskRemainTime(int taskId, out TimeSpan deltTime)
	{
		if (TryGetTaskEndTime(taskId, out var endTime))
		{
			double num = TimeUtility.DateTimeToTimestamp(endTime);
			deltTime = TimeSpan.FromSeconds(num - TimeUtility.NowServer);
			return true;
		}
		deltTime = TimeSpan.Zero;
		return false;
	}

	public bool TryGetTaskEndTime(int taskId, out DateTime endTime)
	{
		if (m_taskStore.GetStochasticTaskStartTime(taskId, out var startTimeStamp))
		{
			DateTime dateTime = TimeUtility.TimestampToDateTime(startTimeStamp);
			string gameTblData = WorldAdapter.GetGameTblData("RANDOM_EVENTS_REVERT_TIME", string.Empty);
			if (gameTblData != string.Empty && int.TryParse(gameTblData, out var result))
			{
				if (dateTime.Hour < result)
				{
					endTime = dateTime.Date.AddHours(result);
					return true;
				}
				endTime = dateTime.Date.AddHours(24 + result);
				return true;
			}
		}
		endTime = DateTime.MinValue;
		return false;
	}

	public bool IsStochasticTaskAreaTrigged(int areaId)
	{
		return AzurWorld.TaskMgr.m_taskStore.IsStochasticTaskAreaTrigged(areaId);
	}

	public int CheckTaskDisableInteractTransfer(int worldGuid, EWorldObjectType objectType)
	{
		foreach (ITaskCommonControl item in AzurWorld.TaskMgr.m_taskCore.GetBaseHandle<TaskCommonControlHandler>().GetCommonListYield())
		{
			if (item is TaskDisableTransferControl taskDisableTransferControl && taskDisableTransferControl.CheckIsDisableInteractTransfer(worldGuid, objectType))
			{
				return taskDisableTransferControl.taskId;
			}
		}
		return 0;
	}

	public int CheckTaskDisableMapTransfer()
	{
		foreach (ITaskCommonControl item in AzurWorld.TaskMgr.m_taskCore.GetBaseHandle<TaskCommonControlHandler>().GetCommonListYield())
		{
			if (item is TaskDisableTransferControl taskDisableTransferControl && taskDisableTransferControl.CheckIsDisableMapTransfer())
			{
				return taskDisableTransferControl.taskId;
			}
		}
		return 0;
	}

	public bool ShouldBlockWorldDefaultNpcBubble(EntityHandle entityHandle)
	{
		if (entityHandle == null || !entityHandle.IsValid())
		{
			return false;
		}
		TaskCommonControlHandler taskCommonControlHandler = m_taskCore?.GetBaseHandle<TaskCommonControlHandler>();
		if (taskCommonControlHandler == null)
		{
			return false;
		}
		foreach (ITaskCommonControl item in taskCommonControlHandler.GetCommonListYield())
		{
			if (item is TaskNpcBubbleControl taskNpcBubbleControl && taskNpcBubbleControl.ShouldBlockWorldDefaultBubble(entityHandle))
			{
				return true;
			}
		}
		return false;
	}

	public bool GetTaskTransPoint(ref int pointId)
	{
		return m_taskCore.GetBaseHandle<TaskGetStaticDataHandler>().GetTaskTransferPointId(ref pointId);
	}

	public bool GetTaskTransData(ref int pointId, ref ETranslateLoadingType loadingType)
	{
		return m_taskCore.GetBaseHandle<TaskGetStaticDataHandler>().GetTaskTransferData(ref pointId, ref loadingType);
	}

	public int GetStaticCoverStoryId(int worldMapId)
	{
		return m_taskCore.GetBaseHandle<TaskGetStaticDataHandler>().GetStaticCoverStoryId(worldMapId);
	}

	public string GetCityBorthData(int sceneId, int birthId, bool cancat, out string areaName)
	{
		TDWorldCity data = TDBaseTable<TDWorldCityTable, TDWorldCity, int>.GetData(sceneId);
		if (data == null)
		{
			areaName = "";
			return "";
		}
		TDWorldBorthpos data2 = TDBaseTable<TDWorldBorthposTable, TDWorldBorthpos, int>.GetData(birthId);
		if (data2 == null)
		{
			areaName = "";
			return "";
		}
		Vector3 vector = data2.borthPoint.ToVec3();
		TDWorldArea data3 = TDBaseTable<TDWorldAreaTable, TDWorldArea, int>.GetData(AzurWorld.areaManager.QueryAreaId(sceneId, vector.x, vector.y, vector.z));
		string text = ((data != null) ? data.city.value : "");
		areaName = ((data3 != null) ? data3.name.value : null);
		if (cancat)
		{
			if (string.IsNullOrEmpty(areaName) || areaName == text)
			{
				return text;
			}
			return $"{text}-{areaName}";
		}
		return text;
	}

	public void OpenMapByTaskId(int taskId = -1, int nodeId = -1, int index = -1, Action<bool> cb = null, bool forceShowTask = false)
	{
		if (!m_Module.CheckTimeCondition(taskId))
		{
			WorldAdapter.ShowFlyMsg(TDWordsTable.GetValue("ui_task_trace_tips_outOfTime"), isWordsKey: false, null, 5f);
			OpenPageBigMapAtTaskTrace(taskId, nodeId, index, cb, forceShowTask);
		}
		else
		{
			OpenPageBigMapAtTaskTrace(taskId, nodeId, index, cb, forceShowTask);
		}
	}

	private void OpenPageBigMapAtTaskTrace(int taskId, int nodeId, int index, Action<bool> cb, bool forceShowTask)
	{
		TraceInfoBase traceInfoBase = null;
		List<TraceInfoBase> list = GetTaskTraceInfos(taskId);
		if (list == null)
		{
			return;
		}
		if (nodeId != -1 && index != -1)
		{
			foreach (TraceInfoBase item in list)
			{
				if (item.NodeId == nodeId && item.Index == index)
				{
					traceInfoBase = item;
					break;
				}
			}
		}
		else
		{
			foreach (TraceInfoBase item2 in list)
			{
				if (item2.TriggerData.sceneId > 0 && item2.TriggerData.birthId > 0)
				{
					traceInfoBase = item2;
					break;
				}
			}
		}
		if (traceInfoBase == null)
		{
			return;
		}
		int sceneId = traceInfoBase.TriggerData.sceneId;
		int birthId = traceInfoBase.TriggerData.birthId;
		int num = -1;
		TDWorldCity data = TDBaseTable<TDWorldCityTable, TDWorldCity, int>.GetData(sceneId);
		Dictionary<int, int> enterPoint = data.enterPoint;
		if (enterPoint != null && data.enterPoint.Count > 0)
		{
			int worldMapId = -1;
			int num2 = -1;
			foreach (KeyValuePair<int, int> item3 in enterPoint)
			{
				num2 = item3.Key;
				worldMapId = item3.Value;
			}
			Vector3 position = TDWorldmapTable.GetData(worldMapId, num2).Position;
			num = AzurWorld.areaManager.QueryAreaId(num2, position.x, position.y, position.z);
		}
		else
		{
			TDWorldBorthpos data2 = TDBaseTable<TDWorldBorthposTable, TDWorldBorthpos, int>.GetData(birthId);
			if (data2 == null)
			{
				return;
			}
			Vector3 position = data2.borthPoint.ToVec3();
			num = AzurWorld.areaManager.QueryAreaId(sceneId, position.x, position.y, position.z);
		}
		if (!StoreManager.GetStore<SystemUnlockStore>().GetSystemIsOpen(30))
		{
			string value = TDWordsTable.GetValue("tips_journeytask_map_lock");
			AzurWorld.FlymsgManager.ShowNormalMsg(value);
			return;
		}
		if (num == -1)
		{
			string value2 = TDWordsTable.GetValue("page_task_noMap");
			AzurWorld.FlymsgManager.ShowNormalMsg(value2);
			return;
		}
		UIManager.luaMiddleware.GetLuaOptions();
		traceInfoBase.GetPosition(out var res);
		PageBigMapOptions pageBigMapOptions = ClassManager.Get<PageBigMapOptions>();
		if (res)
		{
			pageBigMapOptions.areaId = num;
			pageBigMapOptions.taskId = taskId;
		}
		else
		{
			pageBigMapOptions.areaId = num;
			pageBigMapOptions.jumpParams = new List<string>
			{
				"3",
				birthId.ToString()
			};
		}
		if (forceShowTask)
		{
			SetForceShowTaskId(taskId);
		}
		else
		{
			SetForceShowTaskId(-1);
		}
		UIManager.Open("pageBigMap", pageBigMapOptions, cb);
	}

	public List<TaskInfoData> GetExecuteNodeInfoParam(int taskId)
	{
		int excuteNode = GetExcuteNode(taskId);
		if (excuteNode != -1)
		{
			return GetNodeInfoParam(taskId, excuteNode);
		}
		return null;
	}

	public List<TaskInfoData> ForceGetExecuteNodeInfoParam(int taskId)
	{
		int excuteNode = GetExcuteNode(taskId);
		if (excuteNode != -1)
		{
			TaskNodeBase taskNodeBase = AzurWorld.TaskMgr.m_taskCore.GetBaseHandle<TaskDataHandler>().GetTaskLoadData(taskId, isCreat: false).ForceGetTaskNodeData(excuteNode);
			tempJourneyTaskInfo.Clear();
			taskNodeBase.GetNodeProgress(tempJourneyTaskInfo);
			return tempJourneyTaskInfo;
		}
		return new List<TaskInfoData>();
	}

	public int GetExcuteNode(int taskId)
	{
		List<int> taskExecuteNodeIdList = GetTaskExecuteNodeIdList(taskId);
		if (taskExecuteNodeIdList != null && taskExecuteNodeIdList.Count > 0)
		{
			if (taskExecuteNodeIdList.Count > 1)
			{
				MJLog.LogError("[TaskExec][GetParamData] %s 任务运行节点数量大于1", taskId);
			}
			return taskExecuteNodeIdList.get_Item(0);
		}
		return -1;
	}

	public TaskActiveMetadata TryGetLoadedTaskMetadata(int taskId)
	{
		return m_taskCore.GetBaseHandle<TaskDataHandler>().TryGetLoadedTaskMetadata(taskId);
	}

	public int GetExternParams(int taskId, int index)
	{
		int result = -1;
		Lens.Gameplay.UI.Task executeTaskById = m_taskStore.GetExecuteTaskById(taskId);
		if (executeTaskById != null && executeTaskById.externParams != null && executeTaskById.externParams.Count > 0)
		{
			result = executeTaskById.externParams.get_Item(index);
		}
		return result;
	}

	public TaskSubmitEventData GetTaskSubmitEventData(int taskId, int nodeId, long entityId)
	{
		return m_taskCore.GetBaseHandle<TaskSubmitEventHandler>().GetTaskSubmitEventData(taskId, nodeId, entityId);
	}

	public List<int> GetNeedTickOverTask()
	{
		m_tempIds.Clear();
		m_taskCore.GetBaseHandle<TaskNodeParamHandler>().GetNeedTickOverTask(m_tempIds);
		return m_tempIds;
	}

	public TaskLockInfo GetTaskIsOpenCondition(int taskId)
	{
		TaskBeforConditionGroup taskStartData = m_taskCore.GetBaseHandle<TaskDataHandler>().GetTaskStartData();
		if (m_lockInfo == null)
		{
			m_lockInfo = new TaskLockInfo();
		}
		m_lockInfo.Reset();
		m_lockInfo.taskId = taskId;
		taskStartData?.CheckTaskBeforDataIsOpen(taskId, m_lockInfo);
		return m_lockInfo;
	}

	public bool IsTaskFinish(int taskId)
	{
		List<int> list = new List<int>();
		m_taskStore.GetFinishTaskIdList(list);
		return list.Contains(taskId);
	}

	public bool TryGetExecutingTimeTriggerInfo(int taskId, int nodeId, out TaskTimeTriggerInfo info)
	{
		TaskCondTimeTriggerData executingTimeTriggerDataInternal = GetExecutingTimeTriggerDataInternal(taskId, nodeId);
		if (executingTimeTriggerDataInternal == null)
		{
			info = default;
			return false;
		}
		info = new TaskTimeTriggerInfo(executingTimeTriggerDataInternal);
		return true;
	}

	private TaskCondTimeTriggerData GetExecutingTimeTriggerDataInternal(int taskId, int nodeId)
	{
		if (!CheckTaskNodeIsExecuting(taskId, nodeId))
		{
			return null;
		}
		List<TaskContentBaseData> conditionList = GetConditionList(((m_taskCore?.GetBaseHandle<TaskDataHandler>())?.GetTaskLoadData(taskId, isCreat: false))?.GetTaskNodeMetaData(nodeId));
		if (conditionList == null)
		{
			return null;
		}
		for (int i = 0; i < conditionList.Count; i++)
		{
			if (conditionList.get_Item(i) is TaskCondTimeTriggerData result)
			{
				return result;
			}
		}
		return null;
	}

	public void PrintNowTaskToExecute(int taskId)
	{
		TaskContainerGroup taskLoadData = m_taskCore.GetBaseHandle<TaskDataHandler>().GetTaskLoadData(taskId, isCreat: false);
		if (taskLoadData == null)
		{
			return;
		}
		List<int> taskExecuteNodeIdList = taskLoadData.GetTaskExecuteNodeIdList();
		string text = "ExeId:";
		for (int i = 0; i < taskExecuteNodeIdList.Count; i++)
		{
			text = text + " , " + taskExecuteNodeIdList.get_Item(i);
		}
		Lens.Gameplay.UI.Task executeTaskById = m_taskStore.GetExecuteTaskById(taskId);
		if (executeTaskById != null)
		{
			string text2 = "FinishId:";
			for (int j = 0; j < executeTaskById.finishNodes.Count; j++)
			{
				text2 = text2 + " , " + executeTaskById.finishNodes.get_Item(j);
			}
		}
		List<TaskNodeBase> allTaskNode = taskLoadData.GetAllTaskNode();
		string text3 = "";
		for (int k = 0; k < allTaskNode.Count; k++)
		{
			TaskNodeBase taskNodeBase = allTaskNode.get_Item(k);
			ETaskNodeType nodeType = taskNodeBase.GetNodeType();
			text3 = string.Concat(text3, $" \n , 节点Id:{taskNodeBase.nodeId}, 节点阶段完成:{taskNodeBase.canNextNode}, 节点内容执行情况:{taskNodeBase.allEntitysOver}" + "\n 节点类型:" + nodeType);
			if (taskNodeBase.allEntitysOver)
			{
				MJLog.LogError("[TaskExec][GMParam] 节点执行异常!!! 任务ID:{0}, 任务节点:{1} 检查任务进度! ! 任务进行阶段:{2} 任务进行阶段位置:{3}", taskId, taskNodeBase.nodeId, taskNodeBase.debugState, taskNodeBase.debugIndex, ELogModule.Task);
				MJLog.LogError("[TaskExec][GMParam] 节点功能异常,如果节点进度为2 后续的任务进行阶段位置 可能并不准确 仅供参考 注:原因在于任务的进行阶段,是玩家手动操作的阶段", ELogModule.Task);
			}
		}
		_ = m_hasPlayTask;
		_ = m_exeTaskQueue.Count;
		_ = 0;
	}

	public bool CheckTaskIsRunning(int taskId)
	{
		return true;
	}

	public void ForceStopTaskPlay(int taskId)
	{
		TryClearTaskPlayState(taskId);
	}

	public void ForceStopTaskNPC()
	{
		TaskObjectControlHandler baseHandle = m_taskCore.GetBaseHandle<TaskObjectControlHandler>();
		List<int> result = new List<int>();
		m_taskStore.GetFinishTaskIdList(result);
		baseHandle.DeleteAllTaskEntity();
	}

	public void ForceStopTaskNPC(int taskId)
	{
		TaskObjectControlHandler baseHandle = m_taskCore.GetBaseHandle<TaskObjectControlHandler>();
		List<int> result = new List<int>();
		m_taskStore.GetFinishTaskIdList(result);
		baseHandle.DeleteTaskEntity(taskId, forceDelete: true);
	}

	public string ShowWorldNpcHasExist()
	{
		AzurWorld.TaskMgr.GetTaskTraceInfosBySceneId(AzurWorld.Instance.CurWorldId);
		List<TaskBaseObject> allTracingTasksDynamicObjects = GetAllTracingTasksDynamicObjects();
		string text = "";
		foreach (TaskBaseObject item in allTracingTasksDynamicObjects)
		{
			if (item.sceneId == AzurWorld.Instance.CurWorldId && AzurWorld.worldNpcMgr.hasNormalStaticNpc(item.spawnerId, out var worldMapId) && !AzurWorld.visbleMgr.IsWorldUnitHideInScene(VisibleManager.EVisibleSetterChannel.Logic, EEntityHideSource.TaskDeleteNpc, worldMapId, AzurWorld.Instance.CurWorldId))
			{
				TDWorldSpawner data = TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetData(item.spawnerId);
				string text2 = $"TaskId: {item.taskId} 大世界已有相同的  SpawnerId {item.spawnerId} Spawner名称: {data.name}  动态对象ID：{item.createNpcId}";
				text = text + text2 + "\n";
			}
		}
		if (text.Length > 0)
		{
			Debug.LogError(text);
			GameUtil.ShowCommonTip(new PageCommonTipParams
			{
				txtContent = text,
				hideConfirm = true,
				hideCancel = true
			});
		}
		return string.Empty;
	}

	public void OnEventTaskToOperationReadiness(ETaskEvent id, VarList args)
	{
		SetTaskToRefresh();
		BeforDataRefresh();
	}

	public void OnEventStochasticTaskRefresh(ETaskEvent id, VarList args)
	{
		TaskBeforConditionGroup taskStartData = m_taskCore.GetBaseHandle<TaskDataHandler>().GetTaskStartData();
		taskStartData?.RemoveBeforTaskNode(m_refreshIdList);
		taskStartData?.CreatBeforNodeData();
	}

	public void OnEventEntityCreated(EWorldObjectEvent id, VarList args)
	{
		int num = args.GetInt(0);
		int curWorldId = AzurWorld.Instance.CurWorldId;
		TaskMapNpcKey key = new TaskMapNpcKey
		{
			npcId = num,
			worldId = curWorldId
		};
		if (!m_controlNpcDic.ContainsKey(key) || m_controlNpcDic.get_Item(key).eTypes == null || m_controlNpcDic.get_Item(key).eTypes.Count <= 0)
		{
			return;
		}
		TaskNPCOpRecord opData = m_controlNpcDic.get_Item(key);
		List<ETaskOperationType> eTypes = m_controlNpcDic.get_Item(key).eTypes;
		for (int i = 0; i < m_controlNpcDic.get_Item(key).eTypes.Count; i++)
		{
			switch (eTypes.get_Item(i))
			{
			case ETaskOperationType.TaskNPCCreat:
				ToTaskNpcCreat(key.npcId);
				break;
			case ETaskOperationType.TaskNPCDelete:
				ToTaskNpcDelete(key.npcId);
				break;
			case ETaskOperationType.TaskNPCStory:
				opData.regEventData = ToTaskNpcEventAdd(key.npcId, key.worldId, 15, m_refTrackId, 838860, 254, opData.btnId, (bool isOver) =>
				{
					TryPlayTaskNpcStory(opData.stroyId);
				}, OnInteractAdd);
				break;
			}
		}
	}

	private void OnInteractAdd(int arg2)
	{
	}

	public void SetTaskToRefresh()
	{
		if (IsFullReconnectPending || !m_firstCanOpera)
		{
			return;
		}
		TaskDataHandler baseHandle = m_taskCore.GetBaseHandle<TaskDataHandler>();
		TaskObjectControlHandler baseHandle2 = m_taskCore.GetBaseHandle<TaskObjectControlHandler>();
		TaskCommonControlHandler baseHandle3 = m_taskCore.GetBaseHandle<TaskCommonControlHandler>();
		m_taskCore.GetBaseHandle<TaskObjectMutexHandler>().RefreshAllData();
		m_taskStore.GetExecuteTaskIdList(m_tempIds);
		for (int i = 0; i < m_tempIds.Count; i++)
		{
			int taskId = m_tempIds.get_Item(i);
			TaskContainerGroup taskLoadData = baseHandle.GetTaskLoadData(taskId, isCreat: false);
			if (taskLoadData != null && taskLoadData.metadata != null)
			{
				ToTaskNPCRefresh(taskLoadData);
				baseHandle2.SetTaskNpcCreatList(taskLoadData);
				baseHandle3.SetTaskContainerGroupData(taskLoadData);
			}
		}
		baseHandle2.RefreshAllTaskObject();
	}

	public void TaskNpcDelete()
	{
		m_taskCore.GetBaseHandle<TaskObjectControlHandler>().DeleteAllTaskEntity();
	}

	public void SetStartNpcIdList(int taskId, long npcId, bool isCreate, int sceneId, Vector3 pos)
	{
		List<TaskGetNpc> startTargetNpc = m_startTargetNpc;
		for (int i = 0; i < startTargetNpc.Count; i++)
		{
			if (startTargetNpc.get_Item(i).taskId == taskId && startTargetNpc.get_Item(i).npcId == npcId)
			{
				return;
			}
		}
		startTargetNpc.Add(new TaskGetNpc
		{
			isCreateNpc = isCreate,
			taskId = taskId,
			npcId = npcId,
			sceneId = sceneId,
			posX = pos.x,
			posY = pos.y,
			posZ = pos.z
		});
		m_isCanSendEvent = true;
	}

	public void RemoveStartNpcIdList(int taskId, long npcId, bool isCreate)
	{
		List<TaskGetNpc> startTargetNpc = m_startTargetNpc;
		for (int i = 0; i < startTargetNpc.Count; i++)
		{
			if (startTargetNpc.get_Item(i).npcId == npcId && startTargetNpc.get_Item(i).taskId == taskId)
			{
				startTargetNpc.RemoveAt(i);
				m_isCanSendEvent = true;
				break;
			}
		}
	}

	public void RebuildStartNpcIdList(List<int> removedTaskIds = null)
	{
		if (removedTaskIds != null && removedTaskIds.Count > 0)
		{
			HashSet<int> hashSet = new HashSet<int>(removedTaskIds);
			for (int num = m_startTargetNpc.Count - 1; num >= 0; num--)
			{
				if (hashSet.Contains(m_startTargetNpc.get_Item(num).taskId))
				{
					m_startTargetNpc.RemoveAt(num);
					m_isCanSendEvent = true;
				}
			}
		}
		else if (m_startTargetNpc.Count > 0)
		{
			m_startTargetNpc.Clear();
			m_isCanSendEvent = true;
		}
	}

	private void ToTaskNPCRefresh(TaskContainerGroup taskGroup, bool isRefresh = false)
	{
		List<TaskNpcOperatioData> operatios = taskGroup.metadata.operatios;
		if (operatios != null && operatios.Count > 0)
		{
			m_taskStore.GetExecuteTaskNodeIdList(taskGroup.taskId, m_executeIdList);
			ToTaskNpcStateCheck(taskGroup, isRefresh);
		}
	}

	private void ToTaskNpcStateCheck(TaskContainerGroup taskGroup, bool isRefresh = false)
	{
		if (m_refTrackId != taskGroup.taskId)
		{
			foreach (KeyValuePair<TaskMapNpcKey, TaskNPCOpRecord> item in m_controlNpcDic)
			{
				TaskNPCOpRecord value = item.Value;
				FreeControlNpc(value);
				ClassManager.Free(value);
			}
			m_controlNpcDic.Clear();
			m_refTrackId = taskGroup.taskId;
		}
		if (isRefresh)
		{
			foreach (KeyValuePair<TaskMapNpcKey, TaskNPCOpRecord> item2 in m_controlNpcDic)
			{
				RefreshControlNpc(item2.Value);
			}
			return;
		}
		if (taskGroup.metadata == null)
		{
			MJLog.LogError("[TaskExec][NPC] 这个任务数据没有被Load出来,检查一下任务数据!任务ID:{0}", m_taskStore.highestPriorityTraceTask);
			return;
		}
		List<TaskNpcOperatioData> operatios = taskGroup.metadata.operatios;
		if (operatios.Count > 0)
		{
			for (int i = 0; i < operatios.Count; i++)
			{
				CheckNPCControl(operatios.get_Item(i));
			}
		}
	}

	private void CheckNPCControl(TaskNpcOperatioData data)
	{
		if (data != null)
		{
			int npcId = data.npcId;
			int mapId = data.mapId;
			TaskMapNpcKey key = new TaskMapNpcKey
			{
				npcId = npcId,
				worldId = mapId
			};
			TaskNPCOpRecord record = null;
			if (m_controlNpcDic.ContainsKey(key))
			{
				record = m_controlNpcDic.get_Item(key);
			}
			for (int i = 0; i < m_executeIdList.Count; i++)
			{
				int nodeId = m_executeIdList.get_Item(i);
				RefreshTaskNPCCreat(nodeId, record, data);
				RefreshTaskNPCDestroy(nodeId, record, data);
				RefreshTaskNPCStroy(nodeId, record, data);
			}
		}
	}

	private void FreeControlNpc(TaskNPCOpRecord value)
	{
		if (value.npcId == 0L)
		{
			return;
		}
		for (int i = 0; i < value.eTypes.Count; i++)
		{
			switch (value.eTypes.get_Item(i))
			{
			case ETaskOperationType.TaskNPCCreat:
				ToTaskNpcDelete(value.npcId);
				break;
			case ETaskOperationType.TaskNPCDelete:
				ToTaskNpcCreat(value.npcId);
				break;
			case ETaskOperationType.TaskNPCStory:
			{
				if (m_npcControlDict.TryGetValue(value.npcId, out var value2))
				{
					ToTaskNpcEventRemove(value.regEventData);
					value2.RemoveInteract();
					value.regEventData = null;
					m_npcControlDict.Remove(value.npcId);
				}
				else
				{
					ToTaskNpcEventRemove(value.regEventData);
					value.regEventData = null;
				}
				break;
			}
			}
		}
	}

	private void RefreshControlNpc(TaskNPCOpRecord value)
	{
		if (value.npcId == 0L || value.isOperated)
		{
			return;
		}
		value.isOperated = true;
		for (int i = 0; i < value.eTypes.Count; i++)
		{
			switch (value.eTypes.get_Item(i))
			{
			case ETaskOperationType.TaskNPCCreat:
				ToTaskNpcCreat(value.npcId);
				break;
			case ETaskOperationType.TaskNPCDelete:
				ToTaskNpcDelete(value.npcId);
				break;
			case ETaskOperationType.TaskNPCStory:
				value.regEventData = ToTaskNpcEventAdd(value.npcId, value.sceneId, 15, m_refTrackId, 838860, 254, value.btnId, (bool isOver) =>
				{
					TryPlayTaskNpcStory(value.stroyId);
				}, OnInteractAdd);
				break;
			}
		}
		value.isOperated = true;
	}

	private void ToTaskNpcCreat(long npcId)
	{
		int objId = TaskDerivedIdUtility.ToLegacyIntId(npcId);
		EntityHandle entityHandle = AzurWorld.WorldMapMgr.TryGetEntity(objId);
		if (entityHandle != null)
		{
			EntityManager.SetEntityHide(entityHandle, EEntityHideSource.TaskDisableNpc, hide: false);
		}
	}

	private void ToTaskNpcDelete(long npcId, NpcDeletType deletType = NpcDeletType.DeactivNPC)
	{
		int objId = TaskDerivedIdUtility.ToLegacyIntId(npcId);
		EntityHandle entityHandle = AzurWorld.WorldMapMgr.TryGetEntity(objId);
		if (entityHandle != null)
		{
			switch (deletType)
			{
			case NpcDeletType.DeactivNPC:
				EntityManager.SetEntityHide(entityHandle, EEntityHideSource.TaskDisableNpc, hide: true);
				break;
			case NpcDeletType.Dissolve:
				WorldHelper.DissolveEntity(entityHandle);
				break;
			case NpcDeletType.BlackMaskDeactive:
				WorldHelper.BlackMaskDeactiveEntity(entityHandle, destroy: false, 0.5f, 1f, 0.5f);
				break;
			case NpcDeletType.FadeOut:
				WorldHelper.FadeOutEntity(entityHandle);
				break;
			default:
				MJLog.LogError(ZString.Format("[TaskExec][NPC] 未知的NPC消失类型: {0}", deletType));
				break;
			}
		}
	}

	private void ToTaskNpcEventRemove(RegistEventData regData)
	{
		m_taskCore.GetBaseHandle<TaskNPCEventHandler>().RemoveTaskNpcEvent(regData);
	}

	private RegistEventData ToTaskNpcEventAdd(long npcId, int sceneId, int eventType, int taskId, int nodeId, int index, long btnId, Action<bool> eventFunc, Action<int> interactAddCb)
	{
		return m_taskCore.GetBaseHandle<TaskNPCEventHandler>().SetTaskNpcEvent(npcId, sceneId, eventType, taskId, nodeId, index, btnId, eventFunc, interactAddCb);
	}

	private void RefreshTaskNPCDestroy(int nodeId, TaskNPCOpRecord record, TaskNpcOperatioData data)
	{
	}

	private void RefreshTaskNPCCreat(int nodeId, TaskNPCOpRecord record, TaskNpcOperatioData data)
	{
	}

	private void RefreshTaskNPCStroy(int nodeId, TaskNPCOpRecord record, TaskNpcOperatioData data)
	{
		int npcId = data.npcId;
		int mapId = data.mapId;
		if (data.storyList == null || AzurWorld.Instance.CurWorldId != mapId)
		{
			return;
		}
		if (data.storyList.Contains(nodeId))
		{
			TaskMapNpcKey key = new TaskMapNpcKey
			{
				npcId = npcId,
				worldId = mapId
			};
			if (record == null)
			{
				record = ClassManager.Get<TaskNPCOpRecord>();
				record.npcId = npcId;
				record.eTypes.Add(ETaskOperationType.TaskNPCStory);
				record.isOperated = false;
				m_controlNpcDic.set_Item(key, record);
			}
			else if (!record.eTypes.Contains(ETaskOperationType.TaskNPCStory))
			{
				record.eTypes.Add(ETaskOperationType.TaskNPCStory);
				record.isOperated = false;
			}
			record.stroyId = data.storyId;
			record.btnId = data.btnId;
			record.regEventData = ToTaskNpcEventAdd(npcId, record.sceneId, 15, m_refTrackId, 838860, 254, record.btnId, (bool isOver) =>
			{
				TryPlayTaskNpcStory(data.storyId);
			}, OnInteractAdd);
			record.isOperated = true;
		}
		else if (record != null && record.eTypes.Contains(ETaskOperationType.TaskNPCStory))
		{
			record.eTypes.Remove(ETaskOperationType.TaskNPCStory);
			record.isOperated = true;
			if (m_npcControlDict.TryGetValue(npcId, out var value))
			{
				ToTaskNpcEventRemove(record.regEventData);
				value.RemoveInteract();
				record.regEventData = null;
				m_npcControlDict.Remove(npcId);
			}
			else
			{
				ToTaskNpcEventRemove(record.regEventData);
				record.regEventData = null;
			}
		}
	}

	private void TryPlayTaskNpcStory(int storyId)
	{
		AzurWorld.StoryMgr.GetHandler<WaitFlowPlayStoryHandler>().PlayStory(storyId.ToString());
	}

	private void DoSendStartChange()
	{
		if (m_isCanSendEvent)
		{
			Dispatch(ETaskEvent.TaskStartDataRefresh);
			m_isCanSendEvent = false;
		}
	}

	public TaskBaseObject GetTaskObjectByTaskNpcCreateId(long createId)
	{
		foreach (TaskBaseObject taskObject in GetTaskObjects())
		{
			if (createId == taskObject.createNpcId)
			{
				return taskObject;
			}
		}
		return null;
	}

	public TaskNpcObject GetTaskObjectByEntityId(int entityId)
	{
		foreach (TaskBaseObject taskObject in GetTaskObjects())
		{
			if (taskObject is TaskNpcObject taskNpcObject)
			{
				EntityHandle aliveEntity = taskNpcObject.GetAliveEntity();
				if (aliveEntity != null && aliveEntity.IsValid() && aliveEntity.entity.data.entityId == entityId)
				{
					return taskNpcObject;
				}
				int aliveEntityId = taskNpcObject.GetAliveEntityId();
				if (taskNpcObject.IsTaskNpcRuntimeReady() && aliveEntityId > 0 && aliveEntityId == entityId)
				{
					return taskNpcObject;
				}
			}
		}
		return null;
	}

	public bool IsTaskObjectValid(int entityId)
	{
		foreach (TaskBaseObject taskObject in GetTaskObjects())
		{
			if (taskObject is TaskNpcObject taskNpcObject)
			{
				EntityHandle aliveEntity = taskNpcObject.GetAliveEntity();
				if (aliveEntity != null && aliveEntity.IsValid() && aliveEntity.entity.data.entityId == entityId)
				{
					return true;
				}
				int aliveEntityId = taskNpcObject.GetAliveEntityId();
				if (taskNpcObject.IsTaskNpcRuntimeReady() && aliveEntityId > 0 && aliveEntityId == entityId)
				{
					return true;
				}
			}
			else
			{
				if (!(taskObject is TaskEnemiesObject taskEnemiesObject))
				{
					continue;
				}
				WorldEntity worldEntity = EntityManager.GetEntity(entityId)?.GetEntity<WorldEntity>();
				if (worldEntity == null)
				{
					return true;
				}
				if (worldEntity is MonsterEntity monsterEntity)
				{
					if (worldEntity?.worldData.worldMapId == taskEnemiesObject.createNpcId)
					{
						return true;
					}
					if (monsterEntity.data == null || monsterEntity.data.BelongGroup == null)
					{
						return true;
					}
					if (taskEnemiesObject.enemyGroupId == monsterEntity.data?.BelongGroup?.GroupID)
					{
						return true;
					}
					return taskEnemiesObject.group == monsterEntity.data?.BelongGroup;
				}
			}
		}
		return false;
	}

	public bool CheckIsTaskSpecialNpc(int targetEntityId)
	{
		foreach (TaskBaseObject taskObject in GetTaskObjects())
		{
			if (taskObject is TaskNpcObject taskNpcObject)
			{
				EntityHandle aliveEntity = taskNpcObject.GetAliveEntity();
				if (aliveEntity != null && aliveEntity.IsValid() && aliveEntity.entity.data.entityId == targetEntityId)
				{
					taskNpcObject.TriggerSpecialCallback();
					return true;
				}
			}
		}
		return false;
	}

	private void OnSocket_9853(int protoId, object data)
	{
		SCTaskSync sCTaskSync = data as SCTaskSync;
		TaskRecoveryHandler recoveryHandler = RecoveryHandler;
		if (recoveryHandler != null && recoveryHandler.IsReconnectTypePending)
		{
			return;
		}
		try
		{
			m_taskStore.SetSyncData(sCTaskSync);
			if (sCTaskSync != null)
			{
				RecoveryHandler?.OnTaskSyncApplied();
			}
		}
		catch (Exception)
		{
			RecoveryHandler?.OnTaskSyncFailed();
			throw;
		}
	}

	private void OnSocket_9865(int protoId, object data)
	{
		SCTaskRandomAreaSync stochasticTaskSyncData = data as SCTaskRandomAreaSync;
		m_taskStore.SetStochasticTaskSyncData(stochasticTaskSyncData);
	}

	public bool ShouldHideMapNodeByTaskClearWorld(Vector3 nodePos, EWorldObjectType objectType, int playableId = 0)
	{
		foreach (ITaskCommonControl item in m_taskCore.GetBaseHandle<TaskCommonControlHandler>().GetCommonListYield())
		{
			if (item is TaskClearWorldControl taskClearWorldControl && taskClearWorldControl.ShouldHideRadarMapNode(nodePos, objectType, playableId))
			{
				return true;
			}
		}
		return false;
	}

	public void SetBlockTraceInfo(object owner, bool val)
	{
		if (owner != null)
		{
			IsBlockTraceInfo();
			if (val)
			{
				m_BlockTraceInfoOwners.Add(owner);
			}
			else
			{
				m_BlockTraceInfoOwners.Remove(owner);
			}
		}
	}

	public bool IsBlockTraceInfo()
	{
		return m_BlockTraceInfoOwners.Count > 0;
	}

	public TraceInfoBase GetTraceInfo(int taskId, int nodeId, int index)
	{
		List<TaskMapTriggerData> traceTriggerDatas = GetTraceTriggerDatas(taskId, nodeId, index);
		if (traceTriggerDatas == null || traceTriggerDatas.Count == 0)
		{
			return null;
		}
		TaskMapTriggerData taskMapTriggerData = traceTriggerDatas.get_Item(0);
		TaskMapTriggerData effectiveData = taskMapTriggerData;
		bool waypointTraceActive = TryResolveWaypointTraceData(taskId, nodeId, index, 0, taskMapTriggerData, out effectiveData);
		TraceInfoBase traceInfoBase = CreateTraceInfo((ETaskTraceType)taskMapTriggerData.triggerType, taskMapTriggerData.targetId);
		traceInfoBase.SetWaypointTraceActive(waypointTraceActive);
		traceInfoBase.Init(taskId, nodeId, index, effectiveData);
		return traceInfoBase;
	}

	public int GetPlayableIdFromTrace(TraceInfoBase trace, out bool isHideTrace)
	{
		isHideTrace = false;
		if (trace == null || m_taskCore == null)
		{
			return 0;
		}
		TaskDataHandler baseHandle = m_taskCore.GetBaseHandle<TaskDataHandler>();
		if (baseHandle == null)
		{
			return 0;
		}
		TaskContainerGroup taskLoadData = baseHandle.GetTaskLoadData(trace.TaskId, isCreat: false);
		if (taskLoadData == null)
		{
			return 0;
		}
		TaskNodeBase taskNodeBase = taskLoadData.ForceGetTaskNodeData(trace.NodeId);
		if (taskNodeBase == null)
		{
			return 0;
		}
		int index = trace.Index;
		TaskConditionNodeData nodeData = taskNodeBase.GetNodeData<TaskConditionNodeData>();
		if (nodeData?.conditionList != null && TryGetPlayableIdFromConditionList(nodeData.conditionList, index, out var playableId, out var isHidePalyableTrace))
		{
			isHideTrace = isHidePalyableTrace;
			return playableId;
		}
		TaskConditonBranchNodeData nodeData2 = taskNodeBase.GetNodeData<TaskConditonBranchNodeData>();
		if (nodeData2?.conditionList != null && TryGetPlayableIdFromConditionList(nodeData2.conditionList, index, out playableId, out isHidePalyableTrace))
		{
			isHideTrace = isHidePalyableTrace;
			return playableId;
		}
		TaskFailConditionNodeData nodeData3 = taskNodeBase.GetNodeData<TaskFailConditionNodeData>();
		if (nodeData3?.conditionList != null && TryGetPlayableIdFromConditionList(nodeData3.conditionList, index, out playableId, out isHidePalyableTrace))
		{
			isHideTrace = isHidePalyableTrace;
			return playableId;
		}
		return 0;
	}

	private static bool TryGetPlayableIdFromConditionList(List<TaskContentBaseData> list, int index, out int playableId, out bool isHidePalyableTrace)
	{
		playableId = 0;
		isHidePalyableTrace = false;
		if (list == null || index < 0 || index >= list.Count)
		{
			return false;
		}
		if (list.get_Item(index) is TaskCondCompletePlayableData taskCondCompletePlayableData)
		{
			playableId = taskCondCompletePlayableData.playableId;
			isHidePalyableTrace = taskCondCompletePlayableData.isHidePalyableTrace;
			return true;
		}
		return false;
	}

	public void AddCustomTriggerData(int taskId, int nodeId, TaskMapTriggerData triggerData, object relativeData = null)
	{
		if (triggerData != null)
		{
			if (!m_CustomTriggerDatas.TryGetValue(taskId, out var value))
			{
				m_CustomTriggerDatas.Add(taskId, value = new Dictionary<int, List<TaskMapTriggerData>>());
			}
			if (!value.TryGetValue(nodeId, out var value2))
			{
				value.Add(nodeId, value2 = new List<TaskMapTriggerData>());
			}
			value2.Add(triggerData);
			if (relativeData != null)
			{
				m_CustomTriggerRelativeDatas.set_Item(triggerData, relativeData);
			}
		}
	}

	public void RemoveCustomTriggerData(int taskId, int nodeId, TaskMapTriggerData triggerData)
	{
		if (triggerData == null)
		{
			return;
		}
		if (m_CustomTriggerDatas.TryGetValue(taskId, out var value))
		{
			if (value.TryGetValue(nodeId, out var value2))
			{
				value2.Remove(triggerData);
				if (value2.Count == 0)
				{
					value.Remove(nodeId);
				}
			}
			if (value.Count == 0)
			{
				m_CustomTriggerDatas.Remove(taskId);
			}
		}
		m_CustomTriggerRelativeDatas.Remove(triggerData);
	}

	public object GetCustomTriggerRelativeData(TaskMapTriggerData triggerData)
	{
		if (triggerData == null)
		{
			return null;
		}
		if (!m_CustomTriggerRelativeDatas.TryGetValue(triggerData, out var value))
		{
			return null;
		}
		return value;
	}

	public List<TaskMapTriggerData> GetCustomTriggerDatas(int taskId, int nodeId)
	{
		if (m_CustomTriggerDatas.TryGetValue(taskId, out var value) && value.TryGetValue(nodeId, out var value2) && value2.Count > 0)
		{
			return value2;
		}
		return null;
	}

	private List<TaskMapTriggerData> GetTraceTriggerDatas(int taskId, int nodeId, int index)
	{
		List<TaskMapTriggerData> customTriggerDatas = GetCustomTriggerDatas(taskId, nodeId);
		if (customTriggerDatas != null && customTriggerDatas.Count > 0)
		{
			return customTriggerDatas;
		}
		TaskInfoData taskInfoData = default;
		bool flag = false;
		for (int i = 0; i < m_taskInfoData.Count; i++)
		{
			TaskInfoData taskInfoData2 = m_taskInfoData.get_Item(i);
			if (taskInfoData2.taskId == taskId && taskInfoData2.nodeId == nodeId && taskInfoData2.index == index)
			{
				taskInfoData = taskInfoData2;
				flag = true;
				break;
			}
		}
		if (flag && taskInfoData.mergeTarget && taskInfoData.mergedMapDatas != null && taskInfoData.mergedMapDatas.Count > 0)
		{
			return taskInfoData.mergedMapDatas;
		}
		return GetTaskNodeCommonDatas(taskId, nodeId, index);
	}

	public List<TraceInfoBase> GetTraceInfos(int taskId, int nodeId, int index)
	{
		List<TaskMapTriggerData> traceTriggerDatas = GetTraceTriggerDatas(taskId, nodeId, index);
		if (traceTriggerDatas == null || traceTriggerDatas.Count == 0)
		{
			return null;
		}
		return GetTraceInfos(taskId, nodeId, index, traceTriggerDatas);
	}

	private List<TraceInfoBase> GetTraceInfos(int taskId, int nodeId, int index, List<TaskMapTriggerData> triggerDatas)
	{
		if (triggerDatas == null || triggerDatas.Count == 0)
		{
			return null;
		}
		int num = m_taskInfoData.FindIndex((TaskInfoData info) => info.taskId == taskId && info.nodeId == nodeId && info.index == index);
		if (num < 0)
		{
			MJLog.LogError("[TaskExec][Trace] GetTraceInfos 找不到任务目标数据 taskId:{0}, nodeId:{1}, index:{2}, count:{3}", taskId, nodeId, index, m_taskInfoData.Count, ELogModule.Task);
			return null;
		}
		TaskInfoData taskInfoData = m_taskInfoData.get_Item(num);
		bool mergeTarget = taskInfoData.mergeTarget;
		List<bool> mergedCompleteIndex = taskInfoData.mergedCompleteIndex;
		List<bool> list = new List<bool>();
		List<int> list2 = new List<int>();
		List<TaskMapTriggerData> list3 = new List<TaskMapTriggerData>();
		Dictionary<int, int> dictionary = null;
		for (int num2 = 0; num2 < triggerDatas.Count; num2++)
		{
			TaskMapTriggerData taskMapTriggerData = triggerDatas.get_Item(num2);
			if (taskMapTriggerData == null)
			{
				continue;
			}
			bool flag = mergeTarget && mergedCompleteIndex != null && num2 < mergedCompleteIndex.Count && mergedCompleteIndex.get_Item(num2);
			if (taskMapTriggerData.isNeedMerge && taskMapTriggerData.mergeId != 0)
			{
				if (dictionary == null)
				{
					dictionary = new Dictionary<int, int>();
				}
				if (dictionary.TryGetValue(taskMapTriggerData.mergeId, out var value))
				{
					list.get_Item(value) &= flag;
					if (list2.get_Item(value) < 0 && !flag)
					{
						list2.set_Item(value, num2);
						list3.set_Item(value, taskMapTriggerData);
					}
					continue;
				}
				dictionary.set_Item(taskMapTriggerData.mergeId, list.Count);
			}
			list.Add(flag);
			list2.Add(flag ? (-1) : num2);
			list3.Add(taskMapTriggerData);
		}
		List<TraceInfoBase> list4 = new List<TraceInfoBase>();
		for (int num3 = 0; num3 < list.Count; num3++)
		{
			if (!mergeTarget || !list.get_Item(num3))
			{
				TaskMapTriggerData taskMapTriggerData2 = list3.get_Item(num3);
				int num4 = ((list2.get_Item(num3) >= 0) ? list2.get_Item(num3) : 0);
				TraceInfoBase traceInfoBase = CreateTraceInfo((ETaskTraceType)taskMapTriggerData2.triggerType, taskMapTriggerData2.targetId);
				TaskMapTriggerData effectiveData = taskMapTriggerData2;
				bool waypointTraceActive = TryResolveWaypointTraceData(taskId, nodeId, index, num4, taskMapTriggerData2, out effectiveData);
				traceInfoBase.SetWaypointTraceActive(waypointTraceActive);
				traceInfoBase.Init(taskId, nodeId, index, effectiveData);
				traceInfoBase.multiTraceDataIndex = num4;
				traceInfoBase.useForDetail = list4.Count == 0;
				list4.Add(traceInfoBase);
			}
		}
		return list4;
	}

	private TraceInfoBase CreateTraceInfo(ETaskTraceType triggerType, long targetId = 0L)
	{
		switch (triggerType)
		{
		case ETaskTraceType.Guide:
			return ClassManager.Get<TraceInfoCondition>();
		case ETaskTraceType.TargetPos:
			return ClassManager.Get<TraceInfoPosition>();
		default:
			if (targetId > 0)
			{
				return ClassManager.Get<TraceInfoEntity>();
			}
			return ClassManager.Get<TraceInfoNo>();
		}
	}

	public void ReleaseTraceInfo(TraceInfoBase info)
	{
		ClassManager.Free(info);
	}

	public void MarkTaskTraceInfoDirty()
	{
		m_traceInfoRebuiltFrame = -1;
	}

	public void RefreshTaskTraceInfo()
	{
		if (IsFullReconnectPending)
		{
			return;
		}
		int frameCount = Time.frameCount;
		if (m_traceInfoRebuiltFrame == frameCount)
		{
			return;
		}
		m_traceInfoRebuiltFrame = frameCount;
		ClearAllTaskTraceInfos();
		taskTraceInfos.Clear();
		currentMainTraceTasks.Clear();
		List<int> traceTaskList = GetTraceTaskList();
		for (int i = 0; i < traceTaskList.Count; i++)
		{
			int num = traceTaskList.get_Item(i);
			List<TaskInfoData> executeNodeInfoParam = GetExecuteNodeInfoParam(num);
			List<TraceInfoBase> list = new List<TraceInfoBase>();
			taskTraceInfos.set_Item(num, list);
			if (TDBaseTable<TDTaskTable, TDTask, int>.GetData(num).tabType == 1)
			{
				currentMainTraceTasks = taskTraceInfos.get_Item(num);
			}
			if (executeNodeInfoParam == null || executeNodeInfoParam.Count <= 0)
			{
				continue;
			}
			for (int j = 0; j < executeNodeInfoParam.Count; j++)
			{
				TaskInfoData taskInfoData = executeNodeInfoParam.get_Item(j);
				List<TaskMapTriggerData> customTriggerDatas = GetCustomTriggerDatas(num, taskInfoData.nodeId);
				if (customTriggerDatas != null)
				{
					list.AddRange(GetTraceInfos(num, taskInfoData.nodeId, taskInfoData.index, customTriggerDatas));
				}
				else if (!taskInfoData.isComplate)
				{
					List<TraceInfoBase> traceInfos = GetTraceInfos(num, taskInfoData.nodeId, taskInfoData.index);
					if (traceInfos != null)
					{
						list.AddRange(traceInfos);
					}
				}
			}
		}
	}

	public void ClearAllTaskTraceInfos()
	{
		if (taskTraceInfos == null || taskTraceInfos.Count <= 0)
		{
			return;
		}
		foreach (KeyValuePair<int, List<TraceInfoBase>> taskTraceInfo in taskTraceInfos)
		{
			for (int i = 0; i < taskTraceInfo.Value.Count; i++)
			{
				taskTraceInfo.Value.get_Item(i).Dispose();
			}
		}
	}

	public TraceInfoBase GetTaskTraceInfo(int taskId, int nodeId, int index)
	{
		foreach (TraceInfoBase taskTraceInfo in GetTaskTraceInfos(taskId))
		{
			if (taskTraceInfo.NodeId == nodeId && taskTraceInfo.Index == index)
			{
				return taskTraceInfo;
			}
		}
		return null;
	}

	public Dictionary<int, List<TraceInfoBase>> GetAllTaskTraceInfos()
	{
		return taskTraceInfos;
	}

	public TraceInfoBase GetTaskSpecifiedTraceInfo(int taskId, int nodeId, int index, int sceneId = -1, int mapDataIndex = -1)
	{
		if (sceneId == -1)
		{
			sceneId = AzurWorld.Instance.CurWorldId;
		}
		foreach (TraceInfoBase taskTraceInfo in GetTaskTraceInfos(taskId))
		{
			if (taskTraceInfo.CanTrace() && (taskTraceInfo.IsInScene(sceneId) || taskTraceInfo.CheckHaveRelationScene(sceneId)) && taskTraceInfo.NodeId == nodeId && taskTraceInfo.Index == index && taskTraceInfo.multiTraceDataIndex == mapDataIndex)
			{
				return taskTraceInfo;
			}
		}
		return null;
	}

	public List<TraceInfoBase> GetTaskTraceInfos(int taskId)
	{
		if (!taskTraceInfos.ContainsKey(taskId))
		{
			return new List<TraceInfoBase>();
		}
		return taskTraceInfos.get_Item(taskId);
	}

	public List<TraceInfoBase> GetTaskTraceInfosBySceneId(int sceneId = -1, bool ingoreCanTrace = false)
	{
		if (sceneId == -1)
		{
			sceneId = AzurWorld.Instance.CurWorldId;
		}
		Dictionary<int, List<TraceInfoBase>> allTaskTraceInfos = GetAllTaskTraceInfos();
		List<TraceInfoBase> list = new List<TraceInfoBase>();
		foreach (KeyValuePair<int, List<TraceInfoBase>> item in allTaskTraceInfos)
		{
			foreach (TraceInfoBase item2 in item.Value)
			{
				bool flag = item2.CanTrace();
				bool flag2 = item2.IsNpcAppearCondMet();
				if (((ingoreCanTrace & flag2) | flag) && (item2.IsInScene(sceneId) || item2.CheckHaveRelationScene(sceneId)))
				{
					list.Add(item2);
				}
			}
		}
		return list;
	}

	public void RefreshTaskTraceUI(bool forceStopAnim = false)
	{
		if (!IsFullReconnectPending)
		{
			MarkTaskTraceInfoDirty();
			RefreshTaskTraceInfo();
			bool num = GetTaskUIModule()?.RefreshModuleTask() ?? false;
			Dispatch(ETaskEvent.RefreshUITask);
			DispatchTaskDetailRefresh(forceStopAnim);
			if (!num)
			{
				DispatchTaskScreenUIRefresh();
			}
		}
	}

	public void RefreshDungeonTaskTraceUI(bool allowForceRefresh)
	{
		if (!IsFullReconnectPending)
		{
			MarkTaskTraceInfoDirty();
			RefreshTaskTraceInfo();
			bool num = GetTaskUIModule()?.RefreshModuleTask() ?? false;
			Dispatch(ETaskEvent.RefreshUITask);
			if (!num & allowForceRefresh)
			{
				Dispatch(ETaskEvent.UpdateModuleTaskServerData);
				DispatchTaskDetailRefresh(forceStopAnim: true);
			}
			if (!num)
			{
				DispatchTaskScreenUIRefresh();
			}
		}
	}

	public void SetForceShowTaskId(int taskId)
	{
		forceShowTaskId = taskId;
	}

	public bool IsForceShowTaskOnBigMap(int taskId)
	{
		return forceShowTaskId == taskId;
	}

	public bool IsTaskShouldShowOnBigMap(TraceInfoBase trace, bool addHeight = false, int targetSceneId = -1)
	{
		if (forceShowTaskId < 0)
		{
			return IsTaskShouldShow(trace, addHeight, targetSceneId);
		}
		if (forceShowTaskId == trace.TaskId)
		{
			return true;
		}
		List<TraceInfoBase> list = GetTaskTraceInfos(forceShowTaskId);
		if (targetSceneId == -1)
		{
			targetSceneId = AzurWorld.Instance.CurWorldId;
		}
		for (int i = 0; i < list.Count; i++)
		{
			Vector3 position = trace.GetPosition(out var _, addHeight, targetSceneId);
			Vector3 position2 = list.get_Item(i).GetPosition(out var _, addHeight, targetSceneId);
			if (list.get_Item(i).IsInScene(targetSceneId) && trace.IsInScene(targetSceneId) && Vector3.Distance(position, position2) < 0.1f)
			{
				return false;
			}
		}
		return true;
	}

	public bool IsTaskShouldShow(TraceInfoBase trace, bool addHeight = false, int targetSceneId = -1)
	{
		if (targetSceneId == -1)
		{
			targetSceneId = AzurWorld.Instance.CurWorldId;
		}
		if (currentMainTraceTasks.Count > 0)
		{
			if (currentMainTraceTasks.get_Item(0).IsInScene(targetSceneId) && trace.IsInScene(targetSceneId))
			{
				for (int i = 0; i < currentMainTraceTasks.Count; i++)
				{
					if (currentMainTraceTasks.get_Item(i).TaskId == trace.TaskId)
					{
						return true;
					}
				}
				for (int j = 0; j < currentMainTraceTasks.Count; j++)
				{
					Vector3 position = currentMainTraceTasks.get_Item(j).GetPosition(out var _, addHeight, targetSceneId);
					Vector3 position2 = trace.GetPosition(out var _, addHeight, targetSceneId);
					if (position == position2)
					{
						return false;
					}
				}
				return true;
			}
			return true;
		}
		return true;
	}

	public bool ShouldShowNpcStartTaskTip(int taskId, bool requestShow)
	{
		bool flag = taskId > 0 && GetIsTraceTask(taskId);
		bool flag2 = taskId > 0 && HasExecuteTaskById(taskId);
		bool flag3 = taskId > 0 && IsFinishTask(taskId);
		if (!requestShow || taskId <= 0)
		{
			return false;
		}
		if (flag)
		{
			return false;
		}
		if (flag2)
		{
			return false;
		}
		if (flag3)
		{
			return false;
		}
		return true;
	}

	private bool ShouldHideNpcStartTaskTipByBranchTrace(int taskId, int traceTaskId)
	{
		if (taskId <= 0 || traceTaskId <= 0 || taskId == traceTaskId)
		{
			return false;
		}
		TDTaskTable instance = TDBaseTable<TDTaskTable, TDTask, int>.GetInstance();
		if (!instance.HasKey(taskId) || !instance.HasKey(traceTaskId))
		{
			return false;
		}
		TDTask data = TDBaseTable<TDTaskTable, TDTask, int>.GetData(taskId);
		TDTask data2 = TDBaseTable<TDTaskTable, TDTask, int>.GetData(traceTaskId);
		if (data.tabType == 2)
		{
			return data2.tabType == 2;
		}
		return false;
	}

	public bool HasStartNpcTask(int taskId)
	{
		if (taskId <= 0)
		{
			return false;
		}
		for (int i = 0; i < m_startTargetNpc.Count; i++)
		{
			if (m_startTargetNpc.get_Item(i).taskId == taskId)
			{
				return true;
			}
		}
		return false;
	}

	public bool IsTaskInScene(TraceInfoBase info, int sceneId = -1)
	{
		if (sceneId == -1)
		{
			sceneId = AzurWorld.Instance.CurWorldId;
		}
		if (info.TriggerData != null && (info.IsInScene(sceneId) || info.CheckHaveRelationScene(sceneId)))
		{
			return true;
		}
		return false;
	}

	public int GetTaskEntityMutex(int spawnerId)
	{
		if (spawnerId == 0)
		{
			return 0;
		}
		return ((m_taskCore != null) ? m_taskCore.GetBaseHandle<TaskObjectMutexHandler>() : null)?.GetTaskEntityMutex(spawnerId) ?? 0;
	}

	public bool CheckObjectIsOccupied(int spawnerId, int taskId)
	{
		if (spawnerId == 0)
		{
			return false;
		}
		return ((m_taskCore != null) ? m_taskCore.GetBaseHandle<TaskObjectMutexHandler>() : null)?.CheckObjectIsOccupied(spawnerId, taskId) ?? false;
	}

	public bool CheckTaskNodeMutexOccupiedByOther(int taskId)
	{
		if (taskId == 0)
		{
			return false;
		}
		return ((m_taskCore != null) ? m_taskCore.GetBaseHandle<TaskObjectMutexHandler>() : null)?.CheckTaskNodeMutexOccupiedByOther(taskId) ?? false;
	}

	private bool TryResolveWaypointTraceData(int taskId, int nodeId, int index, int multiDataIndex, TaskMapTriggerData triggerData, out TaskMapTriggerData effectiveData)
	{
		effectiveData = triggerData;
		if (!TaskHelper.HasWaypoints(triggerData))
		{
			return false;
		}
		TaskWaypointData taskWaypointData = TryGetCurrentWaypointForDisplay(taskId, nodeId, index, multiDataIndex);
		if (taskWaypointData?.position == null)
		{
			return false;
		}
		effectiveData = TaskHelper.CreateWaypointOverrideTriggerData(triggerData, taskWaypointData);
		return true;
	}

	private TaskWaypointData TryGetCurrentWaypointForDisplay(int taskId, int nodeId, int index, int multiDataIndex)
	{
		List<TaskWaypointData> waypointDatas = GetWaypointDatas(taskId, nodeId, index, multiDataIndex);
		if (waypointDatas == null || waypointDatas.Count == 0)
		{
			return null;
		}
		if (TryGetClientState(taskId, nodeId, out var state))
		{
			TaskWaypointData taskWaypointData = TaskHelper.FindWaypointById(waypointDatas, state.currentWaypointId);
			if (taskWaypointData != null)
			{
				return taskWaypointData;
			}
		}
		int targetWaypointIdFromStore = GetTargetWaypointIdFromStore(taskId, nodeId);
		return TaskHelper.FindWaypointById(waypointDatas, targetWaypointIdFromStore) ?? TaskHelper.FindWaypointById(waypointDatas, TaskHelper.GetDefaultTrackingWaypointId(waypointDatas));
	}

	private List<TaskWaypointData> GetWaypointDatas(int taskId, int nodeId, int index, int multiDataIndex)
	{
		List<TaskMapTriggerData> traceTriggerDatas = GetTraceTriggerDatas(taskId, nodeId, index);
		if (traceTriggerDatas == null || multiDataIndex < 0 || multiDataIndex >= traceTriggerDatas.Count)
		{
			return null;
		}
		return traceTriggerDatas.get_Item(multiDataIndex)?.waypoints;
	}

	private void UpdateWaypointTrace(float deltaTime)
	{
		m_WaypointTraceTickAccum -= deltaTime;
		if (!(m_WaypointTraceTickAccum > 0f))
		{
			m_WaypointTraceTickAccum = 0.2f;
			TickWaypointTrace();
		}
	}

	public void SyncWaypointStateFromTaskStore()
	{
		if (m_taskStore == null)
		{
			return;
		}
		ClearInvalidWaypointStates();
		List<int> nowTransTaskIdList = GetNowTransTaskIdList();
		if (nowTransTaskIdList == null)
		{
			return;
		}
		for (int i = 0; i < nowTransTaskIdList.Count; i++)
		{
			int taskId = nowTransTaskIdList.get_Item(i);
			int excuteNode = GetExcuteNode(taskId);
			if (excuteNode < 0 || !TryGetClientState(taskId, excuteNode, out var state))
			{
				continue;
			}
			int targetWaypointIdFromStore = GetTargetWaypointIdFromStore(taskId, excuteNode);
			if (targetWaypointIdFromStore > 0)
			{
				if (state.currentWaypointId == 0)
				{
					state.currentWaypointId = targetWaypointIdFromStore;
				}
				if (state.pendingSyncWaypointId == targetWaypointIdFromStore)
				{
					state.pendingSyncWaypointId = 0;
				}
			}
		}
	}

	private void ClearWaypointState(int taskId, int nodeId)
	{
		if (m_WaypointClientStates.TryGetValue(taskId, out var value) && value.nodeId == nodeId)
		{
			RemoveShowAreaChecks(value);
			m_WaypointClientStates.Remove(taskId);
		}
	}

	private void ClearAllWaypointStatesForTask(int taskId)
	{
		if (m_WaypointClientStates.TryGetValue(taskId, out var value))
		{
			RemoveShowAreaChecks(value);
		}
		m_WaypointClientStates.Remove(taskId);
	}

	private void TickWaypointTrace()
	{
		ClearInvalidWaypointStates();
		List<int> nowTransTaskIdList = GetNowTransTaskIdList();
		if (nowTransTaskIdList == null || nowTransTaskIdList.Count == 0)
		{
			return;
		}
		Vector3 waypointTracePlayerPosition = TaskHelper.GetWaypointTracePlayerPosition();
		bool flag = false;
		for (int i = 0; i < nowTransTaskIdList.Count; i++)
		{
			int taskId = nowTransTaskIdList.get_Item(i);
			if (!GetIsTraceTask(taskId))
			{
				continue;
			}
			int excuteNode = GetExcuteNode(taskId);
			if (excuteNode < 0)
			{
				continue;
			}
			List<TaskInfoData> executeNodeInfoParam = GetExecuteNodeInfoParam(taskId);
			if (executeNodeInfoParam == null || executeNodeInfoParam.Count == 0)
			{
				continue;
			}
			for (int j = 0; j < executeNodeInfoParam.Count; j++)
			{
				TaskInfoData taskInfoData = executeNodeInfoParam.get_Item(j);
				if (taskInfoData.isComplate)
				{
					continue;
				}
				List<TaskMapTriggerData> traceTriggerDatas = GetTraceTriggerDatas(taskId, taskInfoData.nodeId, taskInfoData.index);
				if (traceTriggerDatas == null || traceTriggerDatas.Count == 0)
				{
					continue;
				}
				for (int k = 0; k < traceTriggerDatas.Count; k++)
				{
					if (!TaskHelper.HasWaypoints(traceTriggerDatas.get_Item(k)))
					{
						continue;
					}
					int num = (TryGetClientState(taskId, excuteNode, out var state) ? state.currentWaypointId : 0);
					List<TaskWaypointData> waypoints = traceTriggerDatas.get_Item(k).waypoints;
					if (EnsureRuntimeState(taskId, taskInfoData.nodeId, taskInfoData.index, k, waypoints, out var state2))
					{
						UpdateRuntimeState(taskId, taskInfoData.nodeId, waypoints, state2, waypointTracePlayerPosition);
						if (num != state2.currentWaypointId)
						{
							flag = true;
						}
					}
				}
			}
		}
		if (flag)
		{
			RefreshTaskTraceUI();
		}
	}

	private TraceWaypointClientState GetOrCreateClientState(int taskId, int nodeId)
	{
		if (!m_WaypointClientStates.TryGetValue(taskId, out var value))
		{
			value = new TraceWaypointClientState();
			value.Reset(nodeId);
			m_WaypointClientStates.set_Item(taskId, value);
			return value;
		}
		if (value.nodeId != nodeId)
		{
			RemoveShowAreaChecks(value);
			value.Reset(nodeId);
		}
		return value;
	}

	private bool TryGetClientState(int taskId, int nodeId, out TraceWaypointClientState state)
	{
		state = null;
		if (!m_WaypointClientStates.TryGetValue(taskId, out state))
		{
			return false;
		}
		if (state.nodeId != nodeId)
		{
			state = null;
			return false;
		}
		return true;
	}

	private bool IsActiveTraceTarget(int taskId, int nodeId)
	{
		if (!GetIsTraceTask(taskId))
		{
			return false;
		}
		return GetExcuteNode(taskId) == nodeId;
	}

	private void ClearInvalidWaypointStates()
	{
		if (m_WaypointClientStates.Count == 0)
		{
			return;
		}
		List<int> nowTransTaskIdList = GetNowTransTaskIdList();
		List<int> list = null;
		foreach (KeyValuePair<int, TraceWaypointClientState> waypointClientState in m_WaypointClientStates)
		{
			int key = waypointClientState.Key;
			if (nowTransTaskIdList == null || !nowTransTaskIdList.Contains(key))
			{
				if (list == null)
				{
					list = new List<int>();
				}
				list.Add(key);
				continue;
			}
			int excuteNode = GetExcuteNode(key);
			if (excuteNode < 0 || waypointClientState.Value.nodeId != excuteNode)
			{
				if (list == null)
				{
					list = new List<int>();
				}
				list.Add(key);
			}
		}
		if (list == null)
		{
			return;
		}
		for (int i = 0; i < list.Count; i++)
		{
			if (m_WaypointClientStates.TryGetValue(list.get_Item(i), out var value))
			{
				RemoveShowAreaChecks(value);
			}
			m_WaypointClientStates.Remove(list.get_Item(i));
		}
	}

	private bool EnsureRuntimeState(int taskId, int nodeId, int index, int multiDataIndex, List<TaskWaypointData> waypoints, out TraceWaypointClientState state)
	{
		state = null;
		if (!IsActiveTraceTarget(taskId, nodeId) || waypoints == null || waypoints.Count == 0)
		{
			return false;
		}
		state = GetOrCreateClientState(taskId, nodeId);
		SyncWaypointDefinitions(state, waypoints);
		InitCurrentWaypointIdFromStore(taskId, nodeId, waypoints, state);
		if (!TaskHelper.IsConfiguredWaypointId(waypoints, state.currentWaypointId))
		{
			state.currentWaypointId = TaskHelper.GetDefaultTrackingWaypointId(waypoints);
		}
		if (!state.stopTraceOnSyncError)
		{
			SyncShowAreaChecks(taskId, nodeId, waypoints, state);
		}
		return true;
	}

	private void SyncWaypointDefinitions(TraceWaypointClientState state, List<TaskWaypointData> waypoints)
	{
		state.waypoints.Clear();
		if (waypoints == null)
		{
			return;
		}
		for (int i = 0; i < waypoints.Count; i++)
		{
			if (waypoints.get_Item(i) != null)
			{
				state.waypoints.Add(waypoints.get_Item(i));
			}
		}
	}

	private void UpdateRuntimeState(int taskId, int nodeId, List<TaskWaypointData> waypoints, TraceWaypointClientState state, Vector3 playerPosition)
	{
		if (state == null || state.stopTraceOnSyncError)
		{
			return;
		}
		TaskWaypointData taskWaypointData = TaskHelper.FindBestTriggeredWaypoint(waypoints, playerPosition, state);
		if (taskWaypointData != null)
		{
			state.suppressedWaypointIds.Add(taskWaypointData.waypointId);
			state.currentWaypointId = TaskHelper.GetNextTrackingWaypointId(waypoints, taskWaypointData.waypointId);
			if (!TaskHelper.IsConfiguredWaypointId(waypoints, state.currentWaypointId))
			{
				state.currentWaypointId = TaskHelper.GetDefaultTrackingWaypointId(waypoints);
			}
		}
		if (TaskHelper.IsConfiguredWaypointId(waypoints, state.currentWaypointId) && GetTargetWaypointIdFromStore(taskId, nodeId) != state.currentWaypointId)
		{
			SyncTrackingWaypointToServer(taskId, nodeId, state.currentWaypointId, waypoints);
		}
	}

	private void InitCurrentWaypointIdFromStore(int taskId, int nodeId, List<TaskWaypointData> waypoints, TraceWaypointClientState state)
	{
		if (state.currentWaypointId <= 0)
		{
			int targetWaypointIdFromStore = GetTargetWaypointIdFromStore(taskId, nodeId);
			state.currentWaypointId = (TaskHelper.IsConfiguredWaypointId(waypoints, targetWaypointIdFromStore) ? targetWaypointIdFromStore : TaskHelper.GetDefaultTrackingWaypointId(waypoints));
		}
	}

	private void SyncShowAreaChecks(int taskId, int nodeId, List<TaskWaypointData> waypoints, TraceWaypointClientState state)
	{
		if (state == null || waypoints == null || AzurWorld.areaManager == null)
		{
			return;
		}
		for (int i = 0; i < waypoints.Count; i++)
		{
			TaskWaypointData taskWaypointData = waypoints.get_Item(i);
			if (taskWaypointData != null && !state.showAreaUids.ContainsKey(taskWaypointData.waypointId))
			{
				RegisterShowAreaCheck(taskId, nodeId, taskWaypointData, state);
			}
		}
	}

	private void RegisterShowAreaCheck(int taskId, int nodeId, TaskWaypointData waypoint, TraceWaypointClientState state)
	{
		if (waypoint != null && TaskHelper.TryCreateWaypointCylinderCustomShapeArg(waypoint, out var customArg))
		{
			int waypointId = waypoint.waypointId;
			AzurWorld.areaManager.AddCustomAreaCheck(customArg, out var uid, (IAreaUint unit, bool isPlayerChange) =>
			{
				OnShowAreaIn(taskId, nodeId, waypointId, unit);
			}, (IAreaUint unit, bool isPlayerChange) =>
			{
				OnShowAreaOut(taskId, nodeId, waypointId, unit);
			});
			if (uid != 0)
			{
				state.showAreaUids.set_Item(waypointId, uid);
			}
		}
	}

	private void RemoveShowAreaChecks(TraceWaypointClientState state)
	{
		if (state != null && state.showAreaUids.Count != 0)
		{
			List<int> list = new List<int>(state.showAreaUids.Keys);
			for (int i = 0; i < list.Count; i++)
			{
				RemoveShowAreaCheck(state, list.get_Item(i));
			}
		}
	}

	private void RemoveShowAreaCheck(TraceWaypointClientState state, int waypointId)
	{
		if (state != null && state.showAreaUids.TryGetValue(waypointId, out var value))
		{
			if (value != 0 && AzurWorld.areaManager != null)
			{
				AzurWorld.areaManager.RemoveAreaCheck(value);
			}
			state.showAreaUids.Remove(waypointId);
			state.showAreaWaypointIds.Remove(waypointId);
			state.suppressedWaypointIds.Remove(waypointId);
		}
	}

	private void OnShowAreaIn(int taskId, int nodeId, int waypointId, IAreaUint unit)
	{
		if (!TaskHelper.IsWaypointControlHeroUnit(unit) || !TryGetClientState(taskId, nodeId, out var state))
		{
			return;
		}
		state.showAreaWaypointIds.Add(waypointId);
		if (!state.stopTraceOnSyncError)
		{
			TaskWaypointData taskWaypointData = TaskHelper.FindBestShowAreaWaypoint(state.waypoints, state);
			if (taskWaypointData != null && state.currentWaypointId != taskWaypointData.waypointId)
			{
				_ = state.currentWaypointId;
				state.currentWaypointId = taskWaypointData.waypointId;
				SyncTrackingWaypointToServer(taskId, nodeId, state.currentWaypointId, state.waypoints);
				RefreshTaskTraceUI();
			}
		}
	}

	private void OnShowAreaOut(int taskId, int nodeId, int waypointId, IAreaUint unit)
	{
		if (TaskHelper.IsWaypointControlHeroUnit(unit) && TryGetClientState(taskId, nodeId, out var state))
		{
			state.showAreaWaypointIds.Remove(waypointId);
			state.suppressedWaypointIds.Remove(waypointId);
		}
	}

	private void SyncTrackingWaypointToServer(int taskId, int nodeId, int syncTrackingId, List<TaskWaypointData> waypoints)
	{
		if (IsFullReconnectPending || !IsActiveTraceTarget(taskId, nodeId) || !TaskHelper.IsConfiguredWaypointId(waypoints, syncTrackingId))
		{
			return;
		}
		TraceWaypointClientState state = GetOrCreateClientState(taskId, nodeId);
		if (state.pendingSyncWaypointId != 0 || GetTargetWaypointIdFromStore(taskId, nodeId) == syncTrackingId)
		{
			return;
		}
		TaskStore taskStore = m_taskStore;
		if (taskStore == null)
		{
			return;
		}
		state.pendingSyncWaypointId = syncTrackingId;
		int syncSessionVersion = ++state.syncSessionVersion;
		taskStore.ReqTaskNodeTargetWaypoint(taskId, nodeId, syncTrackingId, (int errorCode, object rspData) =>
		{
			if (!IsFullReconnectPending && TryGetClientState(taskId, nodeId, out var state2) && state == state2 && syncSessionVersion == state2.syncSessionVersion)
			{
				state2.pendingSyncWaypointId = 0;
				if (errorCode != ClientProtocal.ClientCallBackErrorCode)
				{
					if (errorCode != 0)
					{
						state2.stopTraceOnSyncError = true;
						RemoveShowAreaChecks(state2);
					}
					else
					{
						RefreshTaskTraceUI();
					}
				}
			}
		});
	}

	public void ClearWayPointStateForRecovery()
	{
		foreach (TraceWaypointClientState value in m_WaypointClientStates.Values)
		{
			RemoveShowAreaChecks(value);
		}
		m_WaypointClientStates.Clear();
	}

	private int GetTargetWaypointIdFromStore(int taskId, int nodeId)
	{
		return m_taskStore?.GetTaskNodeTargetWaypointId(taskId, nodeId) ?? 0;
	}
}
