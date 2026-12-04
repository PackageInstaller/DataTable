using System;
using CriWare;
using CriWare.CriMana;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace IQIGame.Onigao.Game;

public abstract class VideoPlayerBase : IDisposable
{
	protected CriManaMovieMaterial _rawVideoPlayer;

	protected AutoResetUniTaskCompletionSource _playVideoTaskSource;

	private bool m_loopSeekEnable;

	private uint m_loopSeekStartFrame;

	private uint m_loopSeekEndFrame;

	public CriManaMovieMaterial rawVideoPlayer => _rawVideoPlayer;

	public bool ApplyTargetAlpha { get; private set; }

	public bool AdditiveMode { get; private set; }

	public bool IsPlayerEnd
	{
		get
		{
			Player.Status status = _rawVideoPlayer.player.status;
			if (status == Player.Status.Stop || status == Player.Status.PlayEnd)
			{
				return true;
			}
			return false;
		}
	}

	public bool IsPlaying => !IsPlayerEnd;

	public virtual bool needReturnPool { get; private set; }

	public void InitPlayer(Transform root, bool isApplyTargetAlpha, bool isAdditiveMode)
	{
		if (_rawVideoPlayer == null)
		{
			_rawVideoPlayer = CreateRawPlayer(root, isApplyTargetAlpha, isAdditiveMode);
			ApplyTargetAlpha = _rawVideoPlayer.applyTargetAlpha;
			AdditiveMode = _rawVideoPlayer.additiveMode;
		}
		SetAudioVolume((ManagerCenter.Audio != null) ? ManagerCenter.Audio.GetVolume(AudioVolumeType.Bgm) : 1f);
	}

	public void SetAudioVolume(float volume)
	{
		if (!(_rawVideoPlayer == null))
		{
			volume = Mathf.Clamp01(volume);
			_rawVideoPlayer.player.SetVolume(volume);
			_rawVideoPlayer.player.SetSubAudioVolume(volume);
			_rawVideoPlayer.player.SetExtraAudioVolume(volume);
		}
	}

	protected abstract CriManaMovieMaterial CreateRawPlayer(Transform root, bool applyTargetAlpha, bool additiveMode);

	protected abstract bool CheckVideoTarget();

	public CriManaMovieMaterial GetRawPlayer()
	{
		return _rawVideoPlayer;
	}

	public UniTask Play(string videoPath, bool loop = false, float speed = 1f)
	{
		if (!CheckVideoTarget())
		{
			Debug.LogWarning("VideoPlayerBase.target is null, please call SetVideoTarget first.");
			return UniTask.CompletedTask;
		}
		string videoFilePath = FrameworkPath.GetVideoFilePath(videoPath);
		_rawVideoPlayer.player.Stop();
		_rawVideoPlayer.player.SetFile(null, videoFilePath);
		if (!IsPlayerEnd)
		{
			return UniTask.CompletedTask;
		}
		if (_playVideoTaskSource != null)
		{
			AutoResetUniTaskCompletionSource playVideoTaskSource = _playVideoTaskSource;
			_playVideoTaskSource = null;
			playVideoTaskSource.TrySetCanceled();
		}
		_playVideoTaskSource = AutoResetUniTaskCompletionSource.Create();
		_rawVideoPlayer.player.Loop(loop);
		_rawVideoPlayer.player.SetSpeed(speed);
		_rawVideoPlayer.Play();
		return _playVideoTaskSource.Task;
	}

	public void SetLoopSeek(uint startFrame, uint endFrame, bool immediateSeekStart)
	{
		if (startFrame >= endFrame)
		{
			Debug.LogWarning($"[MovieManager] startFrame({startFrame}) is no less than endFrame({endFrame}).");
			return;
		}
		if (_rawVideoPlayer.player.movieInfo != null)
		{
			uint totalFrames = _rawVideoPlayer.player.movieInfo.totalFrames;
			if (startFrame > totalFrames)
			{
				Debug.LogWarning($"[MovieManager] startFrame({startFrame}) is greater than totalFrames({totalFrames}).");
				return;
			}
			if (endFrame > totalFrames)
			{
				Debug.LogWarning($"[MovieManager] endFrame({endFrame}) is greater than totalFrames({totalFrames}).");
				return;
			}
		}
		m_loopSeekEnable = true;
		m_loopSeekStartFrame = startFrame;
		m_loopSeekEndFrame = endFrame;
		if (immediateSeekStart)
		{
			_rawVideoPlayer.player.SetSeekPosition((int)startFrame);
			_rawVideoPlayer.player.Start();
		}
	}

	public virtual void OnUpdate(float deltaTime)
	{
		if (_rawVideoPlayer.player.status == Player.Status.Error && _playVideoTaskSource != null)
		{
			Debug.LogError("视频播放失败，停止播放并结束等待。");
			StopVideo(taskComplete: true, releasePlayer: false);
			return;
		}
		if (_rawVideoPlayer.player.frameInfo != null && m_loopSeekEnable)
		{
			Player.Status status = _rawVideoPlayer.player.status;
			if ((status == Player.Status.Playing || status == Player.Status.PlayEnd) && _rawVideoPlayer.player.frameInfo.frameNo >= m_loopSeekEndFrame)
			{
				_rawVideoPlayer.player.SetSeekPosition((int)m_loopSeekStartFrame);
				_rawVideoPlayer.player.Start();
			}
		}
		if (IsPlayerEnd && _playVideoTaskSource != null)
		{
			AutoResetUniTaskCompletionSource playVideoTaskSource = _playVideoTaskSource;
			_playVideoTaskSource = null;
			playVideoTaskSource.TrySetResult();
		}
	}

	public void CancelLoopSeek()
	{
		m_loopSeekEnable = false;
	}

	public void PauseVideo()
	{
		if (!IsPlayerEnd)
		{
			_rawVideoPlayer.player.Pause(sw: true);
		}
	}

	public void ResumeVideo()
	{
		if (!IsPlayerEnd)
		{
			_rawVideoPlayer.player.Pause(sw: false);
		}
	}

	public void StopVideo(bool taskComplete = false, bool releasePlayer = true)
	{
		_rawVideoPlayer.player.Stop();
		if (_playVideoTaskSource != null)
		{
			AutoResetUniTaskCompletionSource playVideoTaskSource = _playVideoTaskSource;
			_playVideoTaskSource = null;
			if (taskComplete)
			{
				playVideoTaskSource.TrySetResult();
			}
			else
			{
				playVideoTaskSource.TrySetCanceled();
			}
		}
		if (releasePlayer)
		{
			needReturnPool = true;
		}
	}

	public float GetTime()
	{
		Player player = _rawVideoPlayer.player;
		if (player.frameInfo == null)
		{
			return 0f;
		}
		return (float)player.frameInfo.frameNo * (float)player.frameInfo.framerateD / (float)player.frameInfo.framerateN * 1000000f;
	}

	public float GetTotalTime()
	{
		Player player = _rawVideoPlayer.player;
		if (player.movieInfo == null)
		{
			return 0f;
		}
		uint totalFrames = player.movieInfo.totalFrames;
		float num = (float)player.movieInfo.framerateN / (float)player.movieInfo.framerateD;
		return (float)totalFrames * 1000f / num;
	}

	public virtual void OnReset()
	{
		if (_rawVideoPlayer != null)
		{
			_rawVideoPlayer.enabled = false;
		}
		if (_playVideoTaskSource != null)
		{
			AutoResetUniTaskCompletionSource playVideoTaskSource = _playVideoTaskSource;
			_playVideoTaskSource = null;
			playVideoTaskSource.TrySetCanceled();
		}
		needReturnPool = false;
		m_loopSeekEnable = false;
	}

	private void ResetFadeInOut()
	{
	}

	public virtual void Dispose()
	{
		if (_playVideoTaskSource != null)
		{
			AutoResetUniTaskCompletionSource playVideoTaskSource = _playVideoTaskSource;
			_playVideoTaskSource = null;
			playVideoTaskSource.TrySetCanceled();
		}
		if (_rawVideoPlayer != null)
		{
			_rawVideoPlayer.PlayerManualFinalize();
			UnityEngine.Object.Destroy(_rawVideoPlayer.gameObject);
			_rawVideoPlayer = null;
		}
	}
}
