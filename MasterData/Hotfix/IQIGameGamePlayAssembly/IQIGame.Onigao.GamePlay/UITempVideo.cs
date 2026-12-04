using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CriWare;
using CriWare.CriMana;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UITempVideo : UIInteractTaskWindow<int>
{
	protected class UIB_UITempVideo
	{
		public CriManaMovieControllerForUI videoCanvas { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<CriManaMovieControllerForUI>("videoCanvas", out var value);
			videoCanvas = value;
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CWaitForStop_003Ed__25 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public UITempVideo _003C_003E4__this;

		public int version;

		private CriManaMovieControllerForUI _003Cvideo_003E5__2;

		private float _003Celapsed_003E5__3;

		private Cysharp.Threading.Tasks.YieldAwaitable.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			UITempVideo uITempVideo = _003C_003E4__this;
			bool result;
			try
			{
				if (num != 0)
				{
					_003Cvideo_003E5__2 = uITempVideo.ui?.videoCanvas;
					_003Celapsed_003E5__3 = 0f;
					goto IL_00c4;
				}
				Cysharp.Threading.Tasks.YieldAwaitable.Awaiter awaiter = _003C_003Eu__1;
				_003C_003Eu__1 = default;
				num = (_003C_003E1__state = -1);
				goto IL_00bd;
				IL_00c4:
				if (version == uITempVideo._playVersion && _003Cvideo_003E5__2 != null && _003Cvideo_003E5__2.player != null && _003Cvideo_003E5__2.player.status == Player.Status.StopProcessing && _003Celapsed_003E5__3 < 1f)
				{
					if (!uITempVideo.isActive)
					{
						_003Cvideo_003E5__2.player.Update();
					}
					_003Celapsed_003E5__3 += Time.unscaledDeltaTime;
					awaiter = UniTask.Yield().GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
					goto IL_00bd;
				}
				result = version == uITempVideo._playVersion && _003Cvideo_003E5__2 != null && _003Cvideo_003E5__2.player != null && _003Cvideo_003E5__2.player.status == Player.Status.Stop;
				goto end_IL_000e;
				IL_00bd:
				awaiter.GetResult();
				goto IL_00c4;
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cvideo_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cvideo_003E5__2 = null;
			_003C_003Et__builder.SetResult(result);
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	private static UICreateConfig _createConfig = new UICreateConfig
	{
		prefabName = "UITempVideo",
		layer = EUILayer.Pop
	};

	private const float TimeoutDuration = 30f;

	private uint _timeoutTimer;

	private int _playVersion;

	public override IUICreateConfig createConfig => _createConfig;

	protected UIB_UITempVideo ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UITempVideo();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
	}

	protected override void OnShow(UIBaseData data)
	{
		UD_TempVideo uD_TempVideo = data as UD_TempVideo;
		int version = StopPlayback();
		StartVideo(uD_TempVideo.path, version).Forget();
	}

	protected override void OnHide()
	{
		StopPlayback();
	}

	protected override void AddUGUIListener()
	{
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void OnDispose()
	{
		StopPlayback();
	}

	private bool IsCurrentPlayback(int version)
	{
		if (version == _playVersion && isActive)
		{
			return !isDisposed;
		}
		return false;
	}

	private async UniTaskVoid StartVideo(string path, int version)
	{
		try
		{
			await UniTask.Yield();
			if (!IsCurrentPlayback(version))
			{
				return;
			}
			bool flag = await WaitForStop(version);
			if (!IsCurrentPlayback(version))
			{
				return;
			}
			if (!flag)
			{
				LogGame.LogError("临时视频停止超时，取消本轮播放。");
				CompletePlayback(version, success: false);
				return;
			}
			ui.videoCanvas.player.SetFile(null, FrameworkPath.GetVideoFilePath(path));
			ui.videoCanvas.player.statusChangeCallback = (Player.Status status) =>
			{
				OnVideoStatusChanged(version, status);
			};
			ui.videoCanvas.Play();
			if (IsCurrentPlayback(version))
			{
				StartTimeoutTimer(version).Forget();
			}
		}
		catch (Exception e)
		{
			LogGame.LogException(e);
			CompletePlayback(version, success: false);
		}
	}

	private void OnVideoStatusChanged(int version, Player.Status status)
	{
		if (IsCurrentPlayback(version) && (status == Player.Status.PlayEnd || status == Player.Status.Error))
		{
			CompletePlayback(version, status == Player.Status.PlayEnd);
		}
	}

	private void CompletePlayback(int version, bool success)
	{
		if (IsCurrentPlayback(version))
		{
			StopPlayback();
			CallTaskComplete(success, 0);
		}
	}

	private int StopPlayback()
	{
		int num = ++_playVersion;
		StopTimerout();
		CriManaMovieControllerForUI criManaMovieControllerForUI = ui?.videoCanvas;
		if (criManaMovieControllerForUI != null && criManaMovieControllerForUI.player != null)
		{
			criManaMovieControllerForUI.player.statusChangeCallback = null;
			if (criManaMovieControllerForUI.player.status != Player.Status.Stop && criManaMovieControllerForUI.player.status != Player.Status.StopProcessing)
			{
				criManaMovieControllerForUI.Stop();
			}
			WaitForStop(num).Forget();
		}
		return num;
	}

	[AsyncStateMachine(typeof(_003CWaitForStop_003Ed__25))]
	private UniTask<bool> WaitForStop(int version)
	{
		_003CWaitForStop_003Ed__25 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine.version = version;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	private async UniTaskVoid StartTimeoutTimer(int version)
	{
		try
		{
			uint timer = (_timeoutTimer = ManagerCenter.Timer.StartOneTimer(30f));
			await timer.AwaitTimer();
			if (IsCurrentPlayback(version) && _timeoutTimer == timer)
			{
				LogGame.LogError($"视频播放超时，当前超时常量值为：{30f}，若视频长度超过该值，请通知程序修改。");
				_timeoutTimer = 0u;
				CompletePlayback(version, success: false);
			}
		}
		catch (OperationCanceledException)
		{
		}
		catch (Exception e)
		{
			LogGame.LogException(e);
		}
	}

	private void StopTimerout()
	{
		if (_timeoutTimer != 0)
		{
			uint timeoutTimer = _timeoutTimer;
			_timeoutTimer = 0u;
			timeoutTimer.StopTimer();
		}
	}
}
