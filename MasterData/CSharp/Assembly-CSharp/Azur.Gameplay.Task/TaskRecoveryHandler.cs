using System;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Log;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.Story.NpcDialog;
using Lens.Gameplay.Story;

namespace Azur.Gameplay.Task;

public sealed class TaskRecoveryHandler : TaskBaseHandle
{
	private enum FullReconnectState
	{
		None,
		WaitingForData,
		WaitingForWorld,
		Completed,
		Failed
	}

	private TaskManager m_taskManager;

	private TaskListener m_taskListener;

	private OnTimer m_taskRecoveryCallback;

	private int m_taskRecoveryTimerId;

	private const float TaskRecoveryRetryDelay = 0.5f;

	private bool m_isCreated;

	private bool m_fullReconnectCompleteEventHandled;

	private TaskContainerGroup m_recoveryGroup;

	private bool m_isReconnectTypePending;

	private FullReconnectState m_fullReconnectState;

	private bool m_isRestoringTaskExecution;

	public bool IsReconnectTypePending => m_isReconnectTypePending;

	public bool IsFullReconnectPending
	{
		get
		{
			if (m_fullReconnectState != FullReconnectState.None)
			{
				return m_fullReconnectState != FullReconnectState.Completed;
			}
			return false;
		}
	}

	public bool HasFullReconnectFailed => m_fullReconnectState == FullReconnectState.Failed;

	public bool IsTaskRecoveryReady
	{
		get
		{
			if (m_taskListener != null)
			{
				return m_taskListener.IsRecoveryReady;
			}
			return false;
		}
	}

	public bool CanResumeFullReconnect
	{
		get
		{
			if (m_fullReconnectState == FullReconnectState.WaitingForWorld && NetManager.GameConnectStatus == EGameConnectStatus.InGame && AzurWorld.service.inScene)
			{
				return IsTaskRecoveryReady;
			}
			return false;
		}
	}

	public override void OnCreate()
	{
		if (!m_isCreated)
		{
			m_taskManager = AzurWorld.TaskMgr;
			m_taskRecoveryCallback = OnTaskRecoveryTimer;
			m_taskListener = new TaskListener(QueueTaskRecovery, QueueTaskEntityRecovery, QueueTaskStoryEntityRecovery);
			m_isCreated = true;
			m_isReconnectTypePending = false;
			m_fullReconnectState = FullReconnectState.None;
			m_fullReconnectCompleteEventHandled = false;
			m_isRestoringTaskExecution = false;
			m_taskListener.OnCreate();
			m_taskManager.RegisterEvent(ETaskEvent.TaskAllExecuteOver, OnTaskAllExecuteOver);
			NetManager.RegisterGameNetStateEvent(EGameNetEvent.Connecting, IsNetConnected);
			NetManager.RegisterGameNetStateEvent(EGameNetEvent.Recovery, IsNetConnected);
		}
	}

	public override void OnDispose()
	{
		if (m_isCreated)
		{
			m_isCreated = false;
			EndRecoveryInput();
			m_taskManager.UnregisterEvent(ETaskEvent.TaskAllExecuteOver, OnTaskAllExecuteOver);
			CancelTaskRecovery();
			NetManager.UnregisterGameNetStateEvent(EGameNetEvent.Connecting, IsNetConnected);
			NetManager.UnregisterGameNetStateEvent(EGameNetEvent.Recovery, IsNetConnected);
			m_taskListener.Dispose();
			m_isReconnectTypePending = false;
			m_fullReconnectState = FullReconnectState.None;
			m_fullReconnectCompleteEventHandled = false;
			m_taskListener = null;
			m_taskRecoveryCallback = null;
			m_taskManager = null;
		}
	}

	public void RegisterTaskRecovery(TaskContainerGroup group)
	{
		if (m_isCreated && m_recoveryGroup != group)
		{
			m_recoveryGroup?.SetRecoveryNode(null);
			m_recoveryGroup = group;
		}
	}

	public void UnregisterTaskRecovery(TaskContainerGroup group)
	{
		if (m_recoveryGroup == group)
		{
			m_recoveryGroup = null;
			CancelTaskRecovery();
		}
	}

	public override void OnUpdate(float deltaTime)
	{
	}

	public void OnTaskSyncApplied()
	{
		if (m_isCreated && m_fullReconnectState == FullReconnectState.WaitingForData)
		{
			m_fullReconnectState = FullReconnectState.WaitingForWorld;
		}
	}

	public void OnTaskSyncFailed()
	{
		if (m_isCreated && IsFullReconnectPending)
		{
			m_fullReconnectState = FullReconnectState.Failed;
			EndRecoveryInput();
			MJLog.LogError("[TaskRecovery] 9853 apply failed", ELogModule.Task);
		}
	}

	public void NotifyApplicationPause(bool paused)
	{
		if (m_isCreated && m_taskCore != null && !m_taskCore.IsDisposed)
		{
			m_taskListener.NotifyApplicationPause(paused);
			m_taskCore.TryGetBaseHandle<TaskObjectControlHandler>()?.NotifyApplicationPause(paused);
		}
	}

	private void IsNetConnected(EGameNetEvent id, VarList args)
	{
		if (!m_isCreated)
		{
			return;
		}
		switch (NetManager.GameConnectStatus)
		{
		case EGameConnectStatus.Reconnecting:
			m_isReconnectTypePending = true;
			break;
		case EGameConnectStatus.StartSimpleReconnect:
			m_isReconnectTypePending = false;
			break;
		case EGameConnectStatus.StartFullReconnect:
			m_isReconnectTypePending = false;
			BeginFullReconnect();
			break;
		case EGameConnectStatus.FullReconnected:
			if (!m_fullReconnectCompleteEventHandled)
			{
				m_fullReconnectCompleteEventHandled = true;
				if (m_fullReconnectState != FullReconnectState.WaitingForWorld)
				{
					MJLog.LogError("[TaskRecovery] FullReconnected rejected state:{0}", m_fullReconnectState, ELogModule.Task);
					m_fullReconnectState = FullReconnectState.Failed;
					EndRecoveryInput();
				}
				else
				{
					m_taskCore?.TryGetBaseHandle<TaskObjectControlHandler>()?.RequestReconnectTaskObjectReadyRefresh();
				}
			}
			break;
		}
	}

	private void BeginFullReconnect()
	{
		if (m_taskCore == null || m_taskCore.IsDisposed || m_fullReconnectState == FullReconnectState.WaitingForData)
		{
			return;
		}
		m_fullReconnectState = FullReconnectState.WaitingForData;
		m_fullReconnectCompleteEventHandled = false;
		AzurWorld.StoryMgr?.RemoveStoryStateChangedCb(OnRecoveryStoryStateChanged);
		AzurWorld.FreedomDialogMgr?.UnregisterEvent(EFreedomDialogEvent.Start, OnRecoveryFreedomDialogStart);
		EventAdapter<EStoryEvent>.instance.UnregisterEvent(EStoryEvent.StoryStart, OnRecoveryNpcDialogStart);
		m_isRestoringTaskExecution = true;
		ForbidInput(state: true);
		try
		{
			CancelTaskRecovery();
			m_taskManager.ClearTaskExecutionForRecovery();
			m_taskCore.TryGetBaseHandle<TaskExecuteContentHandler>()?.ClearRuntimeForFullReconnect();
			m_taskCore.TryGetBaseHandle<TaskRegisterEventHandler>()?.ClearPendingProcedures();
			m_taskCore.TryGetBaseHandle<TaskCommonControlHandler>()?.ClearRuntimeForFullReconnect();
			m_taskCore.TryGetBaseHandle<TaskDataHandler>()?.ClearRuntimeForFullReconnect();
			m_taskManager.ResetTaskObjectTrackingForRecovery();
			m_taskCore.TryGetBaseHandle<TaskObjectControlHandler>()?.BeginFullReconnect();
			m_taskCore.TryGetBaseHandle<TaskMsgServiceHandler>()?.ClearRuntimeForFullReconnect();
			m_taskStore.ClearForFullReconnect();
		}
		catch (Exception arg)
		{
			m_fullReconnectState = FullReconnectState.Failed;
			EndRecoveryInput();
			MJLog.LogError("[TaskRecovery] Clear task runtime failed:{0}", arg, ELogModule.Task);
			throw;
		}
	}

	public void ResumeFullReconnect()
	{
		if (!m_isCreated || !CanResumeFullReconnect)
		{
			return;
		}
		m_fullReconnectState = FullReconnectState.Completed;
		try
		{
			AzurWorld.StoryMgr.AddStoryStateChangedCb(OnRecoveryStoryStateChanged);
			AzurWorld.FreedomDialogMgr.RegisterEvent(EFreedomDialogEvent.Start, OnRecoveryFreedomDialogStart);
			EventAdapter<EStoryEvent>.instance.RegisterEvent(EStoryEvent.StoryStart, OnRecoveryNpcDialogStart);
			m_taskManager.RefreshTaskPauseForRecovery();
			m_taskManager.RestoreTaskExecutionAfterRecovery();
			if (m_taskManager.IsTaskExecutionIdle)
			{
				EndRecoveryInput();
			}
		}
		catch (Exception arg)
		{
			m_fullReconnectState = FullReconnectState.Failed;
			EndRecoveryInput();
			MJLog.LogError("[TaskRecovery] Task execution rebuild failed:{0}", arg, ELogModule.Task);
			throw;
		}
	}

	private void QueueTaskRecovery()
	{
		if (m_isCreated && !IsFullReconnectPending)
		{
			m_recoveryGroup?.RequestRecovery();
			ScheduleTaskRecovery();
		}
	}

	private void QueueTaskEntityRecovery(TaskEntityBase taskEntity)
	{
		if (m_isCreated && !IsFullReconnectPending)
		{
			m_recoveryGroup?.RequestRecovery(taskEntity);
			ScheduleTaskRecovery();
		}
	}

	private void QueueTaskStoryEntityRecovery(int storyId)
	{
		if (m_isCreated && !IsFullReconnectPending)
		{
			m_recoveryGroup?.RequestRecovery(storyId);
			ScheduleTaskRecovery();
		}
	}

	private void ProcessTaskRecoveryQueue()
	{
		if (!IsFullReconnectPending)
		{
			bool canRecover = m_taskManager.CanRefreshCurrentTaskAction && IsTaskRecoveryReady;
			m_recoveryGroup?.ProcessRecovery(canRecover);
		}
	}

	private void ScheduleTaskRecovery()
	{
		if (m_isCreated && !IsFullReconnectPending && m_recoveryGroup != null && m_recoveryGroup.HasPendingRecovery && m_taskRecoveryTimerId == 0)
		{
			m_taskRecoveryTimerId = TimerMgr.instance.Once(m_taskRecoveryCallback, 0.5f, "TaskRecovery");
		}
	}

	private void OnTaskRecoveryTimer(float deltaTime)
	{
		m_taskRecoveryTimerId = 0;
		if (!m_isCreated || m_taskCore == null || m_taskCore.IsDisposed || IsFullReconnectPending)
		{
			CancelTaskRecovery();
			return;
		}
		ProcessTaskRecoveryQueue();
		ScheduleTaskRecovery();
	}

	private void CancelTaskRecovery()
	{
		if (m_taskRecoveryTimerId != 0)
		{
			TimerMgr.instance.Stop(m_taskRecoveryTimerId);
			m_taskRecoveryTimerId = 0;
		}
		TaskContainerGroup recoveryGroup = m_recoveryGroup;
		m_recoveryGroup = null;
		recoveryGroup?.SetRecoveryNode(null);
	}

	private void OnTaskAllExecuteOver(ETaskEvent id, VarList args)
	{
		if (m_isRestoringTaskExecution && !IsFullReconnectPending && m_taskManager.IsTaskExecutionIdle)
		{
			EndRecoveryInput();
		}
	}

	private void EndRecoveryInput()
	{
		if (m_isRestoringTaskExecution)
		{
			m_isRestoringTaskExecution = false;
			AzurWorld.StoryMgr?.RemoveStoryStateChangedCb(OnRecoveryStoryStateChanged);
			AzurWorld.FreedomDialogMgr?.UnregisterEvent(EFreedomDialogEvent.Start, OnRecoveryFreedomDialogStart);
			EventAdapter<EStoryEvent>.instance.UnregisterEvent(EStoryEvent.StoryStart, OnRecoveryNpcDialogStart);
			ForbidInput(state: false);
		}
	}

	private void OnRecoveryStoryStateChanged(EStoryState state)
	{
		if (m_isRestoringTaskExecution && state == EStoryState.PlaySectionStart)
		{
			EndRecoveryInput();
		}
	}

	private void OnRecoveryFreedomDialogStart(EFreedomDialogEvent id, VarList args)
	{
		if (m_isRestoringTaskExecution && !IsFullReconnectPending)
		{
			EndRecoveryInput();
		}
	}

	private void OnRecoveryNpcDialogStart(EStoryEvent id, VarList args)
	{
		if (m_isRestoringTaskExecution && !IsFullReconnectPending && args != null && args.count > 0)
		{
			NpcDialogManager npcDialogMgr = AzurWorld.NpcDialogMgr;
			if (npcDialogMgr != null && npcDialogMgr.IsPlaying() && npcDialogMgr.storyId == args.GetInt(0))
			{
				EndRecoveryInput();
			}
		}
	}

	private void ForbidInput(bool state)
	{
		InputManager.ForbidInput(state, InputManager.EForbidInputReason.TaskRecovery);
	}
}
