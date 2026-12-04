using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIN_MemoryVideo : UIBaseNode
{
	protected class UIB_UIN_MemoryVideo
	{
		public ExImage video_Icon { get; protected set; }

		public ExRawImage videoPlayer { get; protected set; }

		public ExButton button_PlayVideo { get; protected set; }

		public ExButtonBack button_StopVideo { get; protected set; }

		public GameObject videoBG { get; protected set; }

		public ExImage img_PlayVideo { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExImage>("video_Icon", out var value);
			video_Icon = value;
			__binding.TryGetVariableValue<ExRawImage>("videoPlayer", out var value2);
			videoPlayer = value2;
			__binding.TryGetVariableValue<ExButton>("button_PlayVideo", out var value3);
			button_PlayVideo = value3;
			__binding.TryGetVariableValue<ExButtonBack>("button_StopVideo", out var value4);
			button_StopVideo = value4;
			__binding.TryGetVariableValue<GameObject>("videoBG", out var value5);
			videoBG = value5;
			__binding.TryGetVariableValue<ExImage>("img_PlayVideo", out var value6);
			img_PlayVideo = value6;
		}
	}

	private VideoPlayerForUI _videoPlayer;

	private readonly Dictionary<GameObject, UIEntityViewHelper> _modelHelper = new Dictionary<GameObject, UIEntityViewHelper>();

	private string _curVideoPath;

	private bool _isPlayingVideo;

	private bool _isPausedVideo;

	private int _chapterVersion;

	protected UIB_UIN_MemoryVideo ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_MemoryVideo();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
		Stop();
	}

	protected override void AddUGUIListener()
	{
		ui.button_PlayVideo.onClick.AddListener(OnBtnVideoPlay_Clicked);
		ui.button_StopVideo.onClick.AddListener(OnBtnStopVideo_Clicked);
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void OnDispose()
	{
		_chapterVersion++;
		_curVideoPath = null;
		foreach (UIEntityViewHelper value in _modelHelper.Values)
		{
			value.Put2Pool();
		}
		_modelHelper.Clear();
	}

	public async UniTask ShowChapter(UIGirlMemory.ChapterData chapter, bool autoPlay, bool fadeIn = false)
	{
		if (chapter == null || isDisposed)
		{
			return;
		}
		Stop();
		int chapterVersion = _chapterVersion;
		UIGirlMemoryDissolveUtil.ResetThreshold(gameObject);
		Show();
		ShowModel(chapter.cfg.ImageCover_fullPath, ui.video_Icon.gameObject, (UIEntityView _) =>
		{
			if (isActive && !isDisposed && chapterVersion == _chapterVersion)
			{
				UIGirlMemoryDissolveUtil.ResetThreshold(gameObject);
			}
		});
		UIGirlMemoryDissolveUtil.ResetThreshold(gameObject);
		_curVideoPath = chapter.cfg.Movie_fullPath;
		ui.videoBG.SetActive(value: false);
		SetImageSprite(ui.img_PlayVideo, APIUIGirlMemory.GetPlayVideoSpritePath(chapter.cfg.SoulId));
		if (!autoPlay & fadeIn)
		{
			await PlayFadeIn();
			if (!isActive || isDisposed || chapterVersion != _chapterVersion)
			{
				return;
			}
		}
		if (autoPlay && !string.IsNullOrEmpty(_curVideoPath) && !_isPlayingVideo)
		{
			await UniTask.WaitUntil(() => !isActive || isDisposed || chapterVersion != _chapterVersion || !Singleton<PopUpUIModule>.Instance.hasPopUpUI);
			if (isActive && !isDisposed && chapterVersion == _chapterVersion)
			{
				PlayAutoVideo();
			}
		}
	}

	private void PlayAutoVideo()
	{
		if (isActive && !isDisposed && !string.IsNullOrEmpty(_curVideoPath) && !_isPlayingVideo)
		{
			PlayVideo(_curVideoPath).Forget();
		}
	}

	public void Stop()
	{
		_chapterVersion++;
		SetCoverFadeAlpha(1f);
		if (_videoPlayer != null)
		{
			_videoPlayer.StopVideo();
		}
		ManagerCenter.Audio.PauseSource(AudioSourceType.BgmSource, pause: false);
		_isPlayingVideo = false;
		_isPausedVideo = false;
		if (ui?.videoBG != null)
		{
			ui.videoBG.SetActive(value: false);
		}
	}

	private void OnBtnVideoPlay_Clicked()
	{
		if (!string.IsNullOrEmpty(_curVideoPath) && !_isPlayingVideo)
		{
			PlayVideo(_curVideoPath).Forget();
		}
		else if (_videoPlayer != null)
		{
			if (_isPausedVideo)
			{
				_videoPlayer.ResumeVideo();
				_isPausedVideo = false;
			}
			else
			{
				_videoPlayer.PauseVideo();
				_isPausedVideo = true;
			}
		}
	}

	private async UniTaskVoid PlayVideo(string moviePath)
	{
		_videoPlayer = ManagerCenter.Video.GetVideoPlayerForUI(isApplyTargetAlpha: true);
		_curVideoPath = moviePath;
		VideoPlayerForUI rVideoPlayer = _videoPlayer;
		rVideoPlayer.SetVideoTarget(ui.videoPlayer);
		ui.videoBG.SetActive(value: true);
		_isPlayingVideo = true;
		_isPausedVideo = false;
		try
		{
			ManagerCenter.Audio.PauseSource(AudioSourceType.BgmSource, pause: true);
			await rVideoPlayer.Play(_curVideoPath);
			rVideoPlayer.StopVideo();
		}
		catch (OperationCanceledException)
		{
		}
		finally
		{
			ManagerCenter.Audio.PauseSource(AudioSourceType.BgmSource, pause: false);
			if (_videoPlayer == rVideoPlayer)
			{
				_videoPlayer = null;
			}
			_isPlayingVideo = false;
			_isPausedVideo = false;
			if (isActive)
			{
				ui.videoBG.SetActive(value: false);
			}
		}
	}

	private void OnBtnStopVideo_Clicked()
	{
		Stop();
	}

	private void ShowModel(string assetPath, GameObject parent, Action<UIEntityView> onLoaded = null)
	{
		if (!_modelHelper.TryGetValue(parent, out var value))
		{
			value = UIEntityViewHelper.NewFromPool();
			_modelHelper.set_Item(parent, value);
			value.Sync(onLoaded);
		}
		value.ShowModel(assetPath, parent);
	}

	private async UniTask PlayFadeIn()
	{
		Transform transform = ui.video_Icon.transform;
		if (!(transform == null))
		{
			CanvasGroup rCanvasGroup = transform.GetComponent<CanvasGroup>();
			if (rCanvasGroup == null)
			{
				rCanvasGroup = transform.gameObject.AddComponent<CanvasGroup>();
			}
			rCanvasGroup.alpha = 0f;
			float nTime = 0f;
			while (isActive && nTime < 0.5f)
			{
				nTime += Time.unscaledDeltaTime;
				rCanvasGroup.alpha = Mathf.Clamp01(nTime / 0.5f);
				await UniTask.Yield();
			}
			if (rCanvasGroup != null)
			{
				rCanvasGroup.alpha = 1f;
			}
		}
	}

	public async UniTask PlayFadeOut()
	{
		Transform transform = ui.video_Icon.transform;
		if (!(transform == null))
		{
			CanvasGroup rCanvasGroup = transform.GetComponent<CanvasGroup>();
			if (rCanvasGroup == null)
			{
				rCanvasGroup = transform.gameObject.AddComponent<CanvasGroup>();
			}
			rCanvasGroup.alpha = 1f;
			float nTime = 0f;
			while (isActive && nTime < 0.5f)
			{
				nTime += Time.unscaledDeltaTime;
				rCanvasGroup.alpha = 1f - Mathf.Clamp01(nTime / 0.5f);
				await UniTask.Yield();
			}
			if (rCanvasGroup != null)
			{
				rCanvasGroup.alpha = 0f;
			}
		}
	}

	private void SetCoverFadeAlpha(float alpha)
	{
		if (!(ui?.video_Icon == null))
		{
			CanvasGroup component = ui.video_Icon.GetComponent<CanvasGroup>();
			if (component != null)
			{
				component.alpha = alpha;
			}
		}
	}
}
