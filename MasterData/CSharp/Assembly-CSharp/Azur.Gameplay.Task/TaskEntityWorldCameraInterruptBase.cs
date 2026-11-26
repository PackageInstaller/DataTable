using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Gameplay.Manager.UIManager;
using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.Task;

public abstract class TaskEntityWorldCameraInterruptBase : TaskEntityBase
{
	private bool m_InterruptListenersRegistered;

	private readonly HashSet<string> m_PausePages = new HashSet<string>();

	private readonly HashSet<string> m_SuspendPages = new HashSet<string>();

	protected abstract bool IsWorldCameraFlowActive { get; }

	protected virtual bool ShouldInterruptOnStoryStart => IsWorldCameraFlowActive;

	protected virtual bool ShouldInterruptOnCutScene => IsWorldCameraFlowActive;

	protected virtual bool ShouldInterruptOnPhotograph => IsWorldCameraFlowActive;

	protected virtual bool ShouldInterruptOnFullReconnect => IsWorldCameraFlowActive;

	protected virtual bool ShouldResumeCameraWhenAllPagesClosed => IsWorldCameraFlowActive;

	protected abstract void OnWorldCameraFlowInterrupted();

	protected void RegisterWorldCameraInterruptListeners()
	{
		if (!m_InterruptListenersRegistered)
		{
			EventAdapter<EStoryEvent>.instance.RegisterEvent(EStoryEvent.StoryStart, OnStoryStart);
			EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.OnCutSceneProxy, OnCutSceneProxy);
			EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.OnEnterPhotograph, OnEnterPhotograph);
			UIManager.RegisterEvent(EUIStatus.Opened, OnPageOpened);
			UIManager.RegisterEvent(EUIStatus.Closed, OnPageClosed);
			NetManager.RegisterGameConnectEvent(EGameConnectStatus.StartFullReconnect, OnStartFullReconnect);
			m_InterruptListenersRegistered = true;
		}
	}

	protected void UnregisterWorldCameraInterruptListeners()
	{
		if (m_InterruptListenersRegistered)
		{
			EventAdapter<EStoryEvent>.instance.UnregisterEvent(EStoryEvent.StoryStart, OnStoryStart);
			EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.OnCutSceneProxy, OnCutSceneProxy);
			EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.OnEnterPhotograph, OnEnterPhotograph);
			UIManager.UnregisterEvent(EUIStatus.Opened, OnPageOpened);
			UIManager.UnregisterEvent(EUIStatus.Closed, OnPageClosed);
			NetManager.UnregisterGameConnectEvent(EGameConnectStatus.StartFullReconnect, OnStartFullReconnect);
			m_InterruptListenersRegistered = false;
		}
	}

	protected void CleanupWorldCameraPausePages()
	{
		if (m_SuspendPages.Count > 0)
		{
			AzurWorld.WorldCameraMgr.ResumeTaskCameraGaze();
			m_SuspendPages.Clear();
		}
		if (m_PausePages.Count != 0)
		{
			AzurWorld.WorldCameraMgr.ResumeCamera();
			m_PausePages.Clear();
		}
	}

	protected void CleanupWorldCameraInterruptState()
	{
		UnregisterWorldCameraInterruptListeners();
		CleanupWorldCameraPausePages();
	}

	private void OnStoryStart(EStoryEvent id, VarList args)
	{
		TDStory data = TDBaseTable<TDStoryTable, TDStory, int>.GetData(args.GetInt(0));
		if (!(data == null) && data.storyType != 2 && ShouldInterruptOnStoryStart)
		{
			OnWorldCameraFlowInterrupted();
		}
	}

	private void OnCutSceneProxy(EWorldEvent id, VarList args)
	{
		if (ShouldInterruptOnCutScene)
		{
			OnWorldCameraFlowInterrupted();
		}
	}

	private void OnEnterPhotograph(EWorldEvent id, VarList args)
	{
		if (ShouldInterruptOnPhotograph)
		{
			OnWorldCameraFlowInterrupted();
		}
	}

	private void OnStartFullReconnect(EGameConnectStatus id, VarList args)
	{
		if (ShouldInterruptOnFullReconnect)
		{
			OnWorldCameraFlowInterrupted();
		}
	}

	private static bool ShouldInterruptInsteadOfPause(string pageName)
	{
		if (!(pageName == UIPageName.pagePhoto) && !(pageName == "pagePhotographScene") && !(pageName == "pagePhotographPoint"))
		{
			return pageName == "pagePhotographPlayable";
		}
		return true;
	}

	protected virtual bool ShouldSuspendInsteadOfPause(string pageName)
	{
		return pageName == "pageMainMenu";
	}

	private void OnPageOpened(EUIStatus id, VarList args)
	{
		string text = args.GetString(0);
		if (ShouldInterruptInsteadOfPause(text))
		{
			if (IsWorldCameraFlowActive)
			{
				OnWorldCameraFlowInterrupted();
			}
		}
		else if (ShouldSuspendInsteadOfPause(text))
		{
			if (IsWorldCameraFlowActive)
			{
				AzurWorld.WorldCameraMgr.SuspendTaskCameraGaze();
			}
			m_SuspendPages.Add(text);
		}
		else if (UIManager.GetPageConfig(text).group != EUIGroup.Freedom && IsWorldCameraFlowActive)
		{
			if (m_PausePages.Count == 0)
			{
				AzurWorld.WorldCameraMgr.PauseCamera();
			}
			m_PausePages.Add(text);
		}
	}

	private void OnPageClosed(EUIStatus id, VarList args)
	{
		string text = args.GetString(0);
		if (ShouldSuspendInsteadOfPause(text))
		{
			m_SuspendPages.Remove(text);
			if (IsWorldCameraFlowActive)
			{
				AzurWorld.WorldCameraMgr.ResumeTaskCameraGaze();
			}
		}
		else if (m_PausePages.Remove(text) && ShouldResumeCameraWhenAllPagesClosed && m_PausePages.Count == 0)
		{
			AzurWorld.WorldCameraMgr.ResumeCamera();
		}
	}
}
