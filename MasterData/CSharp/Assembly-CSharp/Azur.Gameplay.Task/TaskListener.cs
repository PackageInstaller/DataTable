using System;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Flows;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.WorldElapse;
using Lens.Gameplay.Managers.WorldScene;
using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.Task;

public sealed class TaskListener
{
	[Flags]
	private enum EBlockReason
	{
		None = 0,
		Background = 1,
		Scene = 2,
		MultiPlayerCity = 4
	}

	private readonly Action m_onRecoveryRequested;

	private readonly Action<TaskEntityBase> m_onRecoveryActionRequested;

	private readonly Action<int> m_onRecoveryStoryRequested;

	private EBlockReason m_blockReasons;

	private bool m_isCreated;

	public bool IsRecoveryReady
	{
		get
		{
			if (m_blockReasons == EBlockReason.None && !GameFlow.inLoading && !AzurWorld.WorldElapseMgr.IsPaused(ETimePauseFlag.TaskLogic))
			{
				return WorldSceneManager.IsLoadingComplete(null);
			}
			return false;
		}
	}

	public TaskListener(Action onRecoveryRequested, Action<TaskEntityBase> onRecoveryActionRequested, Action<int> onRecoveryStoryRequested)
	{
		m_onRecoveryRequested = onRecoveryRequested;
		m_onRecoveryActionRequested = onRecoveryActionRequested;
		m_onRecoveryStoryRequested = onRecoveryStoryRequested;
	}

	public void OnCreate()
	{
		if (!m_isCreated)
		{
			m_isCreated = true;
			m_blockReasons = EBlockReason.None;
			GameFlow.flowEvent.RegisterEvent(EGameFlowEvent.CutWorldStart, OnFlowLifecycleEvent);
			GameFlow.flowEvent.RegisterEvent(EGameFlowEvent.CutWorldEnd, OnFlowLifecycleEvent);
			GameFlow.flowEvent.RegisterEvent(EGameFlowEvent.TransferSceneEnd, OnFlowLifecycleEvent);
			GameFlow.flowEvent.RegisterEvent(EGameFlowEvent.MultiPlayerCityChangeFlowEnd, OnFlowLifecycleEvent);
			EventAdapter<EWorldEvent>.instance.RegisterEvent(EWorldEvent.MultiPlayerCityReqStateChange, OnMultiPlayerCityReqStateChange);
			AzurWorld.TaskMgr.RegisterEvent(ETaskEvent.TaskRecoveryRegister, OnTaskRecoveryRegister);
			EventAdapter<EStoryEvent>.instance.RegisterEvent(EStoryEvent.StoryRealEnd, OnStoryRealEnd);
			if (GameFlow.inLoading)
			{
				m_blockReasons |= EBlockReason.Scene;
			}
		}
	}

	public void Dispose()
	{
		if (m_isCreated)
		{
			m_isCreated = false;
			GameFlow.flowEvent.UnregisterEvent(EGameFlowEvent.CutWorldStart, OnFlowLifecycleEvent);
			GameFlow.flowEvent.UnregisterEvent(EGameFlowEvent.CutWorldEnd, OnFlowLifecycleEvent);
			GameFlow.flowEvent.UnregisterEvent(EGameFlowEvent.TransferSceneEnd, OnFlowLifecycleEvent);
			GameFlow.flowEvent.UnregisterEvent(EGameFlowEvent.MultiPlayerCityChangeFlowEnd, OnFlowLifecycleEvent);
			if (EventAdapter<EWorldEvent>.instance != null)
			{
				EventAdapter<EWorldEvent>.instance.UnregisterEvent(EWorldEvent.MultiPlayerCityReqStateChange, OnMultiPlayerCityReqStateChange);
			}
			AzurWorld.TaskMgr.UnregisterEvent(ETaskEvent.TaskRecoveryRegister, OnTaskRecoveryRegister);
			EventAdapter<EStoryEvent>.instance.UnregisterEvent(EStoryEvent.StoryRealEnd, OnStoryRealEnd);
			m_blockReasons = EBlockReason.None;
		}
	}

	private void OnTaskRecoveryRegister(ETaskEvent type, VarList args)
	{
		if (m_isCreated && args != null && args.count > 0)
		{
			TaskEntityBase obj = args.GetObject(0) as TaskEntityBase;
			m_onRecoveryActionRequested?.Invoke(obj);
		}
	}

	private void OnStoryRealEnd(EStoryEvent id, VarList args)
	{
		if (m_isCreated && args != null && args.count > 0)
		{
			int obj = args.GetInt(0);
			m_onRecoveryStoryRequested?.Invoke(obj);
		}
	}

	public void NotifyApplicationPause(bool paused)
	{
		if (paused)
		{
			BeginBlock(EBlockReason.Background);
		}
		else
		{
			EndBlock(EBlockReason.Background);
		}
	}

	private void OnFlowLifecycleEvent(EGameFlowEvent id, VarList args)
	{
		switch (id)
		{
		case EGameFlowEvent.CutWorldStart:
			BeginBlock(EBlockReason.Scene);
			return;
		case EGameFlowEvent.TransferSceneEnd:
			if ((m_blockReasons & EBlockReason.Scene) == 0)
			{
				RequestRecovery();
				return;
			}
			break;
		}
		switch (id)
		{
		case EGameFlowEvent.CutWorldEnd:
		case EGameFlowEvent.TransferSceneEnd:
			EndBlock(EBlockReason.Scene);
			break;
		case EGameFlowEvent.MultiPlayerCityChangeFlowEnd:
			EndBlock(EBlockReason.MultiPlayerCity);
			break;
		}
	}

	private void OnMultiPlayerCityReqStateChange(EWorldEvent id, VarList args)
	{
		if (args != null && args.count > 0)
		{
			if (args.GetBool(0))
			{
				BeginBlock(EBlockReason.MultiPlayerCity);
			}
			else
			{
				EndBlock(EBlockReason.MultiPlayerCity);
			}
		}
	}

	private void BeginBlock(EBlockReason reson)
	{
		m_blockReasons |= reson;
	}

	private void EndBlock(EBlockReason reason)
	{
		if ((m_blockReasons & reason) != EBlockReason.None)
		{
			m_blockReasons &= ~reason;
			RequestRecovery();
		}
	}

	private void RequestRecovery()
	{
		if (m_isCreated)
		{
			m_onRecoveryRequested?.Invoke();
		}
	}
}
