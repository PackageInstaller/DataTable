using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class CommonVideoPlayManager : Singleton<CommonVideoPlayManager>
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCreatePlayer_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<VideoPlayerForUI> _003C_003Et__builder;

		public CommonVideoPlayManager _003C_003E4__this;

		private UniTask<bool>.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			CommonVideoPlayManager commonVideoPlayManager = _003C_003E4__this;
			VideoPlayerForUI result;
			try
			{
				UIVideoPlayer entityUI;
				UniTask<bool>.Awaiter awaiter;
				if (num != 0)
				{
					entityUI = ManagerCenter.UI.GetEntityUI<UIVideoPlayer>();
					if (entityUI != null && entityUI.isActive)
					{
						goto IL_00a3;
					}
					awaiter = ManagerCenter.UI.ShowWindowAsync<UIVideoPlayer>().GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
				}
				else
				{
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				if (awaiter.GetResult())
				{
					entityUI = ManagerCenter.UI.GetEntityUI<UIVideoPlayer>();
					goto IL_00a3;
				}
				result = null;
				goto end_IL_000e;
				IL_00a3:
				if (entityUI == null || !entityUI.isActive)
				{
					result = null;
				}
				else
				{
					if (commonVideoPlayManager._videoPlayer == null)
					{
						commonVideoPlayManager._videoPlayer = ManagerCenter.Video.GetVideoPlayerForUI(isApplyTargetAlpha: true, additiveMode: true);
					}
					entityUI.panel.enabled = true;
					commonVideoPlayManager._videoPlayer.SetVideoTarget(entityUI.panel);
					commonVideoPlayManager.rawAlpha = entityUI.alphaCtrl;
					commonVideoPlayManager.rawAlpha.alpha = 1f;
					entityUI.SetSkipActive(active: false);
					result = commonVideoPlayManager._videoPlayer;
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CGetOrCreatePlayer_003Ed__13 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<VideoPlayerForUI> _003C_003Et__builder;

		public CommonVideoPlayManager _003C_003E4__this;

		private UniTask<VideoPlayerForUI>.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			CommonVideoPlayManager commonVideoPlayManager = _003C_003E4__this;
			VideoPlayerForUI result;
			try
			{
				UniTask<VideoPlayerForUI>.Awaiter awaiter;
				if (num == 0)
				{
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_006e;
				}
				if (commonVideoPlayManager._videoPlayer == null)
				{
					awaiter = commonVideoPlayManager.CreatePlayer().GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
					goto IL_006e;
				}
				result = commonVideoPlayManager._videoPlayer;
				goto end_IL_000e;
				IL_006e:
				result = awaiter.GetResult();
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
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

	private VideoPlayerForUI _videoPlayer;

	private int _stopVersion;

	private int _playVersion;

	public CanvasGroup rawAlpha { get; private set; }

	private bool playing => _videoPlayer != null;

	private CommonVideoPlayManager()
	{
	}

	public void Initialize()
	{
	}

	protected void Dispose()
	{
		if (playing)
		{
			StopVideo();
			ManagerCenter.UI.CloseWindow<UIVideoPlayer>();
		}
	}

	[AsyncStateMachine(typeof(_003CCreatePlayer_003Ed__12))]
	private UniTask<VideoPlayerForUI> CreatePlayer()
	{
		_003CCreatePlayer_003Ed__12 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<VideoPlayerForUI>.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CGetOrCreatePlayer_003Ed__13))]
	public UniTask<VideoPlayerForUI> GetOrCreatePlayer()
	{
		_003CGetOrCreatePlayer_003Ed__13 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<VideoPlayerForUI>.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	public async UniTask PlayVideo(string path, float skipTime = -1f)
	{
		int playVersion = ++_playVersion;
		SetSkipActive(active: false);
		int stopVersion = _stopVersion;
		VideoPlayerForUI videoPlayerForUI = await CreatePlayer();
		if (stopVersion != _stopVersion)
		{
			if (videoPlayerForUI != null && !videoPlayerForUI.IsPlaying)
			{
				_videoPlayer = null;
				rawAlpha = null;
				videoPlayerForUI.StopVideo();
			}
			throw new OperationCanceledException();
		}
		if (videoPlayerForUI == null)
		{
			return;
		}
		UniTask uniTask = videoPlayerForUI.Play(path);
		ShowSkipAfterDelay(skipTime, playVersion, videoPlayerForUI).Forget();
		try
		{
			await uniTask;
		}
		finally
		{
			if (playVersion == _playVersion)
			{
				SetSkipActive(active: false);
			}
		}
	}

	private async UniTask ShowSkipAfterDelay(float skipTime, int playVersion, VideoPlayerForUI player)
	{
		if (skipTime < 0f)
		{
			return;
		}
		float nEndTime = Time.realtimeSinceStartup + skipTime;
		int nLastSeconds = -1;
		while (playVersion == _playVersion && player == _videoPlayer && player.IsPlaying)
		{
			float num = nEndTime - Time.realtimeSinceStartup;
			if (num <= 0f)
			{
				SetSkipActive(active: true);
				break;
			}
			int num2 = Mathf.CeilToInt(num);
			if (num2 != nLastSeconds)
			{
				nLastSeconds = num2;
				SetSkipCountdown(num2);
			}
			await UniTask.Yield();
		}
	}

	private void SetSkipActive(bool active)
	{
		UIManager uI = ManagerCenter.UI;
		if (!(uI == null))
		{
			UIVideoPlayer entityUI = uI.GetEntityUI<UIVideoPlayer>();
			if (entityUI != null && entityUI.isActive)
			{
				entityUI.SetSkipActive(active);
			}
		}
	}

	private void SetSkipCountdown(int seconds)
	{
		UIManager uI = ManagerCenter.UI;
		if (!(uI == null))
		{
			UIVideoPlayer entityUI = uI.GetEntityUI<UIVideoPlayer>();
			if (entityUI != null && entityUI.isActive)
			{
				entityUI.SetSkipCountdown(seconds);
			}
		}
	}

	internal void SkipVideo()
	{
		StopVideo(taskComplete: true);
	}

	public void PauseVideo()
	{
		if (_videoPlayer != null)
		{
			_videoPlayer.PauseVideo();
		}
	}

	public void StopVideo()
	{
		StopVideo(taskComplete: false);
	}

	private void StopVideo(bool taskComplete)
	{
		_stopVersion++;
		_playVersion++;
		SetSkipActive(active: false);
		VideoPlayerForUI videoPlayer = _videoPlayer;
		_videoPlayer = null;
		rawAlpha = null;
		UIVideoPlayer entityUI = ManagerCenter.UI.GetEntityUI<UIVideoPlayer>();
		if (entityUI != null && entityUI.isActive)
		{
			entityUI.panel.enabled = false;
		}
		videoPlayer?.StopVideo(taskComplete);
	}
}
