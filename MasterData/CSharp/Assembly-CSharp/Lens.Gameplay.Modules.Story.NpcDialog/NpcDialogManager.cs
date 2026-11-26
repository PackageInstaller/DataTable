using System;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Table;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Story;
using UnityEngine;

namespace Lens.Gameplay.Modules.Story.NpcDialog;

public class NpcDialogManager : BasePlay
{
	private NpcDialogController _controller;

	private bool _waitTaskDialogAfterFullReconnect;

	private bool _isTaskDialogRecoveringFromFullReconnect;

	private int _clearTaskDialogAfterFullReconnectFrame = -1;

	public int storyId => _controller?.storyId ?? 0;

	protected override void OnCreate()
	{
		NetManager.RegisterGameConnectEvent(EGameConnectStatus.StartFullReconnect, OnStartFullReconnect);
		NetManager.RegisterGameConnectEvent(EGameConnectStatus.FullReconnected, OnGameReconnected);
	}

	protected override void OnInit()
	{
		EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.OnCutSceneProxy, OnCutSceneProxy);
		EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.OnSceneLoaded, OnSceneLoaded);
	}

	protected override void OnDispose()
	{
		NetManager.UnregisterGameConnectEvent(EGameConnectStatus.StartFullReconnect, OnStartFullReconnect);
		NetManager.UnregisterGameConnectEvent(EGameConnectStatus.FullReconnected, OnGameReconnected);
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.OnCutSceneProxy, OnCutSceneProxy);
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.OnSceneLoaded, OnSceneLoaded);
		_waitTaskDialogAfterFullReconnect = false;
		_isTaskDialogRecoveringFromFullReconnect = false;
		_clearTaskDialogAfterFullReconnectFrame = -1;
		_controller?.ForceDispose();
	}

	private void OnStartFullReconnect(EGameConnectStatus id, VarList args)
	{
		_waitTaskDialogAfterFullReconnect = false;
		_isTaskDialogRecoveringFromFullReconnect = false;
		_clearTaskDialogAfterFullReconnectFrame = -1;
		if (_controller != null && _controller.IsTaskStory)
		{
			_controller.ForceDispose();
		}
	}

	private void OnGameReconnected(EGameConnectStatus id, VarList args)
	{
		_waitTaskDialogAfterFullReconnect = true;
		_clearTaskDialogAfterFullReconnectFrame = -1;
		if (_controller != null)
		{
			if (_controller.IsTaskStory && _isTaskDialogRecoveringFromFullReconnect)
			{
				_waitTaskDialogAfterFullReconnect = false;
			}
			else
			{
				_controller.ForceDispose();
			}
		}
	}

	private void OnSceneLoaded(EWorldEvent id, VarList args)
	{
		if (_waitTaskDialogAfterFullReconnect)
		{
			_clearTaskDialogAfterFullReconnectFrame = Time.frameCount + 1;
		}
	}

	private void OnCutSceneProxy(EWorldEvent id, VarList args)
	{
		if (_controller != null && (!_controller.IsTaskStory || !_isTaskDialogRecoveringFromFullReconnect))
		{
			_controller.ForceDispose();
		}
	}

	public bool TryPlayNpcDialog(int storyId, StoryType storyType, Action<bool, StoryRealEndCallbackParam> storyRealEndCallback = null, Action<StoryReturnParam> sectionBeginCb = null, Action<StoryReturnParam> sectionEndCb = null, StoryCallPlayParam param = null, bool isContinuous = false)
	{
		if (storyType != StoryType.NpcDialog)
		{
			return false;
		}
		if (!TDStoryConvenientTable.HasStoryId(storyId))
		{
			return false;
		}
		if (param != null && param.isTaskStory && _waitTaskDialogAfterFullReconnect)
		{
			_isTaskDialogRecoveringFromFullReconnect = true;
			_waitTaskDialogAfterFullReconnect = false;
			_clearTaskDialogAfterFullReconnectFrame = -1;
		}
		else if (param == null || !param.isTaskStory)
		{
			_isTaskDialogRecoveringFromFullReconnect = false;
		}
		if (_controller != null)
		{
			StopNpcDialog();
		}
		_controller = ClassManager.Get<NpcDialogController>();
		_controller.Play(storyId, storyRealEndCallback, sectionBeginCb, sectionEndCb, param, isContinuous);
		return true;
	}

	protected override void OnUpdate(float deltaTime)
	{
		_controller?.OnUpdate(deltaTime);
		if (_clearTaskDialogAfterFullReconnectFrame >= 0 && Time.frameCount >= _clearTaskDialogAfterFullReconnectFrame)
		{
			_waitTaskDialogAfterFullReconnect = false;
			_clearTaskDialogAfterFullReconnectFrame = -1;
		}
	}

	public bool IsPlaying()
	{
		return _controller != null;
	}

	public void PlayNextDialog()
	{
		_controller?.PlayNextDialog();
	}

	public void TryPlayNextDialog()
	{
		_controller?.TryPlayNextDialog();
	}

	public void JumpToDialog(int dialogId)
	{
		_controller?.JumpToDialog(dialogId);
	}

	public void OnNpcDialogEnd(NpcDialogController controller)
	{
		if (controller != null && _controller == controller)
		{
			if (controller.IsTaskStory)
			{
				_isTaskDialogRecoveringFromFullReconnect = false;
			}
			FreeController();
			AzurWorld.StoryMgr?.CheckPlayCacheStory();
		}
	}

	public void SkipNpcDialog()
	{
		_controller?.SkipNpcDialog();
	}

	public void PauseOnReview(bool isPause)
	{
		_controller?.PauseOnReview(isPause);
	}

	public void StopNpcDialog()
	{
		if (_controller != null)
		{
			_controller.Stop();
		}
	}

	public void ForceDispose()
	{
		if (_controller != null)
		{
			_controller.ForceDispose();
		}
	}

	private void FreeController()
	{
		if (_controller != null)
		{
			ClassManager.Free(_controller);
			_controller = null;
			if (Application.isPlaying)
			{
				EventAdapter<EStoryEvent>.instance.DispatchEvent(EStoryEvent.StoryFree);
			}
		}
	}
}
