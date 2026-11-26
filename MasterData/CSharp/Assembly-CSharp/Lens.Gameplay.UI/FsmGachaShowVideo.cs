using System;
using AK.Wwise;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Log;
using Azur.Gameplay.UI;
using CriWare;
using CriWare.CriMana;
using Lens.Framework;
using Lens.Framework.Managers;
using UnityEngine;
using UnityEngine.Playables;

namespace Lens.Gameplay.UI;

public class FsmGachaShowVideo : IStateNode
{
	private StateMachine stateMachine;

	private GachaShowOptions options;

	private bool isPlaying;

	private bool isPaused;

	private bool isWaitingForStop;

	private bool isWaitingForVideoFrame;

	private long videoStartTimeMicroSec;

	private AudioSourceWrap videoSoundWrap;

	private AudioSourceWrap videoBgmSoundWrap;

	private GameObject timelineObj;

	private PlayableDirector playableDirector;

	private CriManaMovieMaterial[] timelineMovieControllers;

	private bool isTimelineType;

	public void OnCreate(StateMachine machine)
	{
		stateMachine = machine;
	}

	public void OnEnter()
	{
		isPlaying = false;
		isPaused = false;
		isWaitingForStop = false;
		isWaitingForVideoFrame = false;
		timelineMovieControllers = null;
		videoStartTimeMicroSec = 0L;
		options = (GachaShowOptions)stateMachine.GetBlackboardValue("GachaShowOptions");
		options.moduleVideoLines.Hide();
		if (options.showSkip != null)
		{
			options.showSkip(options.isObtainMode);
		}
		options.showMask?.Invoke(obj: true);
		isTimelineType = CheckIfTimeline(options.videoPath);
		if (isTimelineType)
		{
			PrepareAndPlayTimeline();
		}
		else if (options.criManaMovieControllerForUI != null && !string.IsNullOrEmpty(options.videoPath))
		{
			if (options.criManaMovieControllerForUI.player.status == Player.Status.StopProcessing)
			{
				isWaitingForStop = true;
			}
			else
			{
				PrepareAndPlay();
			}
		}
		else
		{
			NextState();
		}
	}

	public void OnExit()
	{
		isWaitingForVideoFrame = false;
		timelineMovieControllers = null;
		if (isTimelineType)
		{
			RemoveTimeline();
		}
		else if (options.criManaMovieControllerForUI != null && !string.IsNullOrEmpty(options.videoPath))
		{
			Player player = options.criManaMovieControllerForUI.player;
			player.statusChangeCallback = (Player.StatusChangeCallback)Delegate.Remove(player.statusChangeCallback, new Player.StatusChangeCallback(OnStatusChange));
			options.criManaMovieControllerForUI.Stop();
		}
		options.moduleVideoLines.Hide();
		options.showMask?.Invoke(obj: false);
	}

	public void OnUpdate()
	{
		TryRevealVideo();
		if (isTimelineType)
		{
			return;
		}
		if (isWaitingForStop)
		{
			Player.Status status = options.criManaMovieControllerForUI.player.status;
			if (status == Player.Status.Stop || status == Player.Status.PlayEnd)
			{
				isWaitingForStop = false;
				PrepareAndPlay();
			}
		}
		else if (isPlaying && options.videoLength > 0 && options.criManaMovieControllerForUI.player.GetTime() - videoStartTimeMicroSec >= (long)options.videoLength * 1000L)
		{
			if (options.criManaMovieControllerForUI != null)
			{
				options.criManaMovieControllerForUI.Stop();
			}
			if (!string.IsNullOrEmpty(options.videoSoundPath))
			{
				videoSoundWrap.Stop();
			}
			if (!string.IsNullOrEmpty(options.videoBgmSoundPath))
			{
				videoBgmSoundWrap.Stop();
			}
			NextState();
		}
	}

	private void TryRevealVideo()
	{
		if (!isWaitingForVideoFrame)
		{
			return;
		}
		bool flag = false;
		if (isTimelineType)
		{
			if (timelineMovieControllers != null)
			{
				CriManaMovieMaterial[] array = timelineMovieControllers;
				foreach (CriManaMovieMaterial criManaMovieMaterial in array)
				{
					if (criManaMovieMaterial != null && criManaMovieMaterial.isActiveAndEnabled && criManaMovieMaterial.isMaterialAvailable)
					{
						flag = true;
						break;
					}
				}
			}
		}
		else
		{
			CriManaMovieMaterial criManaMovieControllerForUI = options.criManaMovieControllerForUI;
			flag = criManaMovieControllerForUI != null && criManaMovieControllerForUI.isMaterialAvailable;
		}
		if (flag)
		{
			isWaitingForVideoFrame = false;
			options.showMask?.Invoke(obj: false);
		}
	}

	private void PrepareAndPlay()
	{
		options.criManaMovieControllerForUI.player.SetFile(null, options.videoPath);
		Player player = options.criManaMovieControllerForUI.player;
		player.statusChangeCallback = (Player.StatusChangeCallback)Delegate.Combine(player.statusChangeCallback, new Player.StatusChangeCallback(OnStatusChange));
		options.moduleVideoLines.PlayLines(options.itemId, options.itemType, StartVideo);
		LoadVideo();
	}

	private void LoadVideo()
	{
		if (options.criManaMovieControllerForUI != null && !string.IsNullOrEmpty(options.videoPath))
		{
			options.criManaMovieControllerForUI.Play();
		}
	}

	private void PlaySound()
	{
		if (!string.IsNullOrEmpty(options.videoSoundPath))
		{
			videoSoundWrap = AudioManager.Play(options.videoSoundPath);
			options.runtimeVideoSoundWrap = videoSoundWrap;
		}
		if (!string.IsNullOrEmpty(options.videoBgmSoundPath))
		{
			videoBgmSoundWrap = AudioManager.Play(options.videoBgmSoundPath);
			options.runtimeVideoBgmSoundWrap = videoBgmSoundWrap;
		}
	}

	private void StartVideo()
	{
		isPlaying = true;
		if (isPaused)
		{
			options.moduleVideoLines.Hide();
			isWaitingForVideoFrame = true;
			videoStartTimeMicroSec = options.criManaMovieControllerForUI.player.GetTime();
			options.criManaMovieControllerForUI.Pause(sw: false);
			PlaySound();
		}
	}

	private void OnStatusChange(Player.Status status)
	{
		if (status == Player.Status.Playing)
		{
			if (!isPlaying)
			{
				isPaused = true;
				options.criManaMovieControllerForUI.Pause(sw: true);
			}
			else
			{
				PlaySound();
				isWaitingForVideoFrame = true;
			}
		}
		if (status == Player.Status.PlayEnd)
		{
			NextState();
		}
	}

	private void PrepareAndPlayTimeline()
	{
		options.moduleVideoLines.PlayLines(options.itemId, options.itemType, StartTimeline);
		LoadTimeline();
	}

	private void LoadTimeline()
	{
		if (string.IsNullOrEmpty(options?.videoPath))
		{
			onTimelineFinish();
			return;
		}
		string prefabPath = options.videoPath;
		GameObject gameObject = GameObject.Find("[Game Root]");
		if (gameObject == null)
		{
			MJLog.LogError("gacha timeline [Game Root] not found");
			onTimelineFinish();
			return;
		}
		UIManager.uiLoader.SpawnAsync(prefabPath, (uint instanceId, GameObject loadedObject) =>
		{
			if (loadedObject == null)
			{
				MJLog.LogError("gacha timeline load failed: {0}", prefabPath);
				UIManager.uiLoader.Dispose(prefabPath);
				onTimelineFinish();
			}
			else if (!isTimelineType)
			{
				UIManager.uiLoader.Recycle(loadedObject);
				UIManager.uiLoader.Dispose(prefabPath);
			}
			else
			{
				timelineObj = loadedObject;
				timelineMovieControllers = timelineObj.GetComponentsInChildren<CriManaMovieMaterial>(includeInactive: true);
				SetTimelineCanvasCamera(timelineObj);
				playableDirector = timelineObj.GetComponentInChildren<PlayableDirector>(includeInactive: true);
				if (playableDirector == null)
				{
					MJLog.LogError("gacha timeline PlayableDirector not found: {0}", prefabPath);
					UIManager.uiLoader.Recycle(timelineObj);
					UIManager.uiLoader.Dispose(prefabPath);
					timelineObj = null;
					onTimelineFinish();
				}
				else if (isPlaying)
				{
					StartTimeline();
				}
			}
		}, gameObject.transform);
	}

	private void SetTimelineCanvasCamera(GameObject root)
	{
		if (root == null)
		{
			return;
		}
		Transform transform = root.transform.Find("[UICanvas]");
		if (transform == null)
		{
			MJLog.LogError("gacha timeline [UICanvas] not found");
			return;
		}
		Canvas component = transform.GetComponent<Canvas>();
		if (component == null)
		{
			MJLog.LogError("gacha timeline [UICanvas] Canvas component not found");
		}
		else
		{
			component.worldCamera = CameraManager.uiCamera;
		}
	}

	private void SetTimelineStopEventOnDestroy(PlayableDirector director, bool stopOnDestroy)
	{
		if (director == null)
		{
			return;
		}
		PlayableGraph playableGraph = director.playableGraph;
		if (playableGraph.IsValid())
		{
			int rootPlayableCount = playableGraph.GetRootPlayableCount();
			for (int i = 0; i < rootPlayableCount; i++)
			{
				SetStopEventOnDestroyRecursive(playableGraph.GetRootPlayable(i), stopOnDestroy);
			}
		}
	}

	private void SetStopEventOnDestroyRecursive(Playable playable, bool stopOnDestroy)
	{
		if (!playable.IsValid())
		{
			return;
		}
		if (playable.GetPlayableType() == typeof(AkTimelineEventPlayableBehavior))
		{
			AkTimelineEventPlayableBehavior behaviour = ((ScriptPlayable<AkTimelineEventPlayableBehavior>)playable).GetBehaviour();
			if (behaviour != null)
			{
				behaviour.StopEventOnDestroy = stopOnDestroy;
			}
		}
		int inputCount = playable.GetInputCount();
		for (int i = 0; i < inputCount; i++)
		{
			SetStopEventOnDestroyRecursive(playable.GetInput(i), stopOnDestroy);
		}
	}

	private void RemoveTimeline()
	{
		isTimelineType = false;
		bool stopOnDestroy = isPlaying;
		isPlaying = false;
		PlayableDirector playableDirector = this.playableDirector;
		this.playableDirector = null;
		if (playableDirector != null)
		{
			SetTimelineStopEventOnDestroy(playableDirector, stopOnDestroy);
			playableDirector.Stop();
		}
		string text = null;
		GameObject gameObject = timelineObj;
		timelineObj = null;
		if (gameObject != null)
		{
			PrefabInstance component = gameObject.GetComponent<PrefabInstance>();
			text = ((component != null) ? component.address : null);
			UIManager.uiLoader.Recycle(gameObject);
		}
		if (string.IsNullOrEmpty(text) && !string.IsNullOrEmpty(options?.videoPath))
		{
			text = options.videoPath;
		}
		if (!string.IsNullOrEmpty(text))
		{
			UIManager.uiLoader.Dispose(text);
		}
	}

	private void StartTimeline()
	{
		options.moduleVideoLines.Hide();
		isPlaying = true;
		if (timelineObj == null || this.playableDirector == null)
		{
			return;
		}
		if (this.playableDirector.state == PlayState.Playing)
		{
			WaitForTimelineVideoFrame();
			return;
		}
		PlayableDirector playableDirector = this.playableDirector;
		Action<PlayableDirector> stoppedHandler = null;
		stoppedHandler = (PlayableDirector stoppedDirector) =>
		{
			stoppedDirector.stopped -= stoppedHandler;
			if (!(stoppedDirector != this.playableDirector) && !(timelineObj == null))
			{
				isPlaying = false;
				onTimelineFinish();
			}
		};
		playableDirector.stopped += stoppedHandler;
		playableDirector.time = 0.0;
		playableDirector.Play();
		SetTimelineStopEventOnDestroy(playableDirector, stopOnDestroy: false);
		playableDirector.Evaluate();
		WaitForTimelineVideoFrame();
	}

	private void WaitForTimelineVideoFrame()
	{
		isWaitingForVideoFrame = timelineMovieControllers != null && timelineMovieControllers.Length != 0;
		if (isWaitingForVideoFrame)
		{
			TryRevealVideo();
		}
		else
		{
			options.showMask?.Invoke(obj: false);
		}
	}

	private void onTimelineFinish()
	{
		NextState();
	}

	private bool CheckIfTimeline(string videoPath)
	{
		if (string.IsNullOrEmpty(videoPath))
		{
			return false;
		}
		return AzurAssets.CheckLocationValid(videoPath);
	}

	private void NextState()
	{
		options.showMask?.Invoke(obj: false);
		stateMachine.ChangeState<FsmGachaShowStaticResult>();
	}
}
