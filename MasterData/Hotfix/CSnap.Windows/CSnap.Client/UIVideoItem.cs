using System;
using CSnap.Core;
using CSnap.Performance;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;

namespace CSnap.Client;

public class UIVideoItem : UIComponentBase
{
	[SerializeField]
	private VideoPlayer _videoPlayer;

	[SerializeField]
	private RawImage _rawImage;

	[SerializeField]
	private int _videoId;

	[SerializeField]
	private EVideoScaleMode _scaleMode;

	[SerializeField]
	private bool _hideBgm;

	[SerializeField]
	private bool resizeOnStart;

	private Action ErrCallBack;

	private Action EndCallBack;

	private Action OnStartPlayCallback;

	private RenderTexture _texture;

	private bool _isInit;

	private bool _isPlaying;

	private bool _isGarbage;

	public override void Init()
	{
		base.Init();
		if (!_isInit)
		{
			_isInit = true;
			_isGarbage = MonoSingleton<QualityManager>.Instance.CurDeviceLevel <= DeviceLevel.Garbage;
			if (_videoPlayer == null)
			{
				_videoPlayer = GetComponent<VideoPlayer>();
				_videoPlayer.playOnAwake = false;
				_rawImage = GetComponent<RawImage>();
				_rawImage.enabled = false;
			}
			_videoPlayer.errorReceived += OnVideoError;
			_videoPlayer.prepareCompleted += OnPreCompleted;
			_videoPlayer.loopPointReached += OnEndReached;
			if (_isGarbage && _videoPlayer != null)
			{
				_videoPlayer.enabled = false;
			}
			if (!resizeOnStart)
			{
				CaculateScale();
			}
		}
	}

	public override void OnOpen()
	{
		base.OnOpen();
	}

	public override void OnClose()
	{
		base.OnClose();
		if (_videoPlayer.isPlaying)
		{
			_videoPlayer.Stop();
		}
		EndReachedInternal();
	}

	private void CaculateScale()
	{
		if (_videoPlayer.renderMode == VideoRenderMode.RenderTexture && _scaleMode != EVideoScaleMode.None)
		{
			Vector2 vector = new Vector2((float)Screen.width / MonoSingleton<UIViewManager>.Instance.GetScaleFactor(), (float)Screen.height / MonoSingleton<UIViewManager>.Instance.GetScaleFactor());
			RectTransform rectTransform = transform as RectTransform;
			float num = _scaleMode switch
			{
				EVideoScaleMode.Expand => Mathf.Max(vector.x / (float)_videoPlayer.width, vector.y / (float)_videoPlayer.height), 
				EVideoScaleMode.Shrink => Mathf.Min(vector.x / (float)_videoPlayer.width, vector.y / (float)_videoPlayer.height), 
				_ => 1f, 
			};
			rectTransform.sizeDelta = new Vector2((float)_videoPlayer.width * num, (float)_videoPlayer.height * num);
		}
	}

	private void OnVideoError(VideoPlayer source, string message)
	{
		ErrCallBack?.Invoke();
		EndReachedInternal();
	}

	private void OnPreCompleted(VideoPlayer vp)
	{
		if (_isPlaying)
		{
			_videoPlayer.Play();
			_rawImage.texture = _videoPlayer.targetTexture;
			_rawImage.enabled = true;
			if (resizeOnStart)
			{
				CaculateScale();
			}
			OnStartPlayCallback?.Invoke();
			if (_hideBgm)
			{
				BgmManager.Instance.PauseBGM();
			}
		}
	}

	private void OnEndReached(VideoPlayer vp)
	{
		if (!_videoPlayer.isPlaying)
		{
			_isPlaying = false;
			EndCallBack?.Invoke();
			EndReachedInternal();
		}
	}

	private void EndReachedInternal()
	{
		_isPlaying = false;
		if (_hideBgm)
		{
			BgmManager.Instance.ResumeBGM();
		}
		ErrCallBack = null;
		EndCallBack = null;
		OnStartPlayCallback = null;
		RenderTexture.ReleaseTemporary(_texture);
		_videoPlayer.targetTexture = null;
	}

	public void SetVideoClip(VideoClip clip)
	{
		Init();
		if (_videoPlayer != null)
		{
			_videoPlayer.clip = clip;
			_videoPlayer.Prepare();
		}
	}

	[ContextMenu("PlayVideo")]
	private void PlayVideo()
	{
		PlayVideo(isLoop: false);
	}

	[ContextMenu("PlayVideoLoop")]
	private void PlayVideoLoop()
	{
		PlayVideo(isLoop: true);
	}

	public void PlayVideo(bool isLoop, bool hideBgm = false, Action callback = null, Action errCallback = null, Action onStartPlayCallback = null)
	{
		Init();
		if (_isGarbage)
		{
			errCallback?.Invoke();
		}
		else
		{
			if (_videoPlayer == null)
			{
				return;
			}
			if (_videoPlayer.targetTexture == null)
			{
				_texture = RenderTexture.GetTemporary((int)_videoPlayer.width, (int)_videoPlayer.height);
				_videoPlayer.targetTexture = _texture;
			}
			_videoPlayer.isLooping = isLoop;
			_hideBgm = hideBgm;
			if (_videoPlayer.clip != null)
			{
				EndCallBack = callback;
				ErrCallBack = errCallback;
				OnStartPlayCallback = onStartPlayCallback;
				_isPlaying = true;
				if (!_videoPlayer.isPrepared)
				{
					_videoPlayer.Prepare();
					return;
				}
				_videoPlayer.Play();
				if (resizeOnStart)
				{
					CaculateScale();
				}
				onStartPlayCallback?.Invoke();
				_rawImage.texture = _videoPlayer.targetTexture;
			}
			else
			{
				errCallback?.Invoke();
			}
		}
	}

	[ContextMenu("ResumeVideo")]
	public void ResumeVideo()
	{
		_isPlaying = true;
		if (!_videoPlayer.isPlaying)
		{
			_videoPlayer.Play();
			_rawImage.texture = _videoPlayer.targetTexture;
		}
	}

	[ContextMenu("PauseVideo")]
	public void PauseVideo()
	{
		_isPlaying = false;
		_videoPlayer.Pause();
	}

	[ContextMenu("StopVideo")]
	public void StopVideo()
	{
		_isPlaying = false;
		if (_videoPlayer.isPlaying)
		{
			_videoPlayer.Stop();
		}
		EndReachedInternal();
	}

	public double GetVideoTime()
	{
		return _videoPlayer.time;
	}

	public double GetVideoLength()
	{
		return _videoPlayer.length;
	}
}
