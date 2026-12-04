using System;
using IQIGame.Extension.Transfer;
using IQIGame.Onigao.Framework;
using IQIGame.Rendering;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

[ExecuteAlways]
[RequireComponent(typeof(PlayableDirector))]
public class BehaviorFeatureComp : MonoBehaviour
{
	public TimelineAsset defaultTimelineAsset;

	[SerializeField]
	private string toneShaderTitle = GameRender.ToneShaderTitle;

	private PlayableDirector director;

	private TransferTimeline transfer;

	private Action defaultTimelineFinishedCall;

	private Action<float, float> _onUpdate;

	private bool registedMonoDriverUpdate;

	private PlayableDirector Director
	{
		get
		{
			if (director == null)
			{
				InitDirector();
			}
			return director;
		}
	}

	private TransferTimeline Transfer
	{
		get
		{
			if (transfer == null)
			{
				InitTransferTimeline();
			}
			return transfer;
		}
	}

	private Action<float, float> onUpdate
	{
		get
		{
			if (_onUpdate == null)
			{
				_onUpdate = OnUpdate;
			}
			return _onUpdate;
		}
	}

	public double DirectorDuration => Director?.duration ?? 0.0;

	private void SafeRegisterUpdate()
	{
		if (!registedMonoDriverUpdate && FrameworkEntry.MonoDriver != null)
		{
			FrameworkEntry.MonoDriver.updateEvent += onUpdate;
			registedMonoDriverUpdate = true;
		}
	}

	private void SafeUnRegisterUpdate()
	{
		if (registedMonoDriverUpdate)
		{
			if (FrameworkEntry.MonoDriver != null)
			{
				FrameworkEntry.MonoDriver.updateEvent -= onUpdate;
			}
			registedMonoDriverUpdate = false;
		}
	}

	private void OnEnable()
	{
		SafeRegisterUpdate();
	}

	private void OnDisable()
	{
		SafeUnRegisterUpdate();
	}

	private void InitTransferTimeline()
	{
		transfer = new TransferTimeline(gameObject, toneShaderTitle);
		transfer.Prepare();
		if (defaultTimelineAsset != null)
		{
			transfer.AddTimelineAsset(defaultTimelineAsset);
		}
		SafeRegisterUpdate();
	}

	private void InitDirector()
	{
		director = gameObject.GetComponent<PlayableDirector>();
		if (director != null)
		{
			director.playOnAwake = false;
			if (director.playableAsset == null)
			{
				director.playableAsset = defaultTimelineAsset;
			}
		}
	}

	private void OnDestroy()
	{
		if (transfer != null)
		{
			transfer.Dispose();
			SafeUnRegisterUpdate();
		}
	}

	private void Update()
	{
		if (!registedMonoDriverUpdate)
		{
			OnUpdate(Time.deltaTime, Time.unscaledDeltaTime);
		}
	}

	private void OnUpdate(float deltaTime, float unscaledDeltaTime)
	{
		if (transfer != null)
		{
			transfer.OnUpdate(deltaTime, unscaledDeltaTime);
		}
	}

	public void AddTimelineAsset(TimelineAsset track)
	{
		Transfer.AddTimelineAsset(track);
	}

	public void RemoveTimelineAsset(TimelineAsset track)
	{
		Transfer.RemoveTimelineAsset(track);
	}

	public void ClearTimelineAssets()
	{
		Transfer.ClearTimelineAssets();
	}

	public void ResotreTimeline(TimelineAsset asset)
	{
		transfer?.ResotreTimeline(asset);
	}

	public void ResotreTimeline(TimelineAsset asset, string group)
	{
		transfer?.ResotreTimeline(asset, group);
	}

	public void Play(Action onFinished = null)
	{
		if (defaultTimelineAsset != null)
		{
			PlayTimelineAsset(defaultTimelineAsset, onFinished);
		}
		else
		{
			LogGame.LogError("播放失败，未设置Timeline Asset");
		}
	}

	public void PlayTimelineAsset(TimelineAsset asset, Action onFinished = null)
	{
		if (Director != null)
		{
			Director?.Play(asset);
			Director.stopped += OnDirectorFinished;
			Transfer.PlayTimeline(asset, onFinished);
		}
		else
		{
			Transfer.PlayTimeline(asset, onFinished);
		}
	}

	public void PlayGroup(string group, Action onFinishedCall = null)
	{
		if (defaultTimelineAsset != null)
		{
			PlayTimelineAssetGroup(defaultTimelineAsset, group, onFinishedCall);
		}
		else
		{
			LogGame.LogError("播放失败，未设置Timeline Asset");
		}
	}

	public void PlayTimelineAssetGroup(TimelineAsset asset, string group, Action onFinished = null)
	{
		Transfer.PlayTimeline(asset, group, onFinished);
	}

	public void PlayGroupInAnyAsset(string group, Action onFinishedCall = null)
	{
		PlayTimelineAssetGroup(group, onFinishedCall);
	}

	public void PlayTimelineAssetGroup(string group, Action onFinished = null)
	{
		Transfer.PlayTimeline(group, onFinished);
	}

	private void OnDirectorFinished(PlayableDirector director)
	{
		defaultTimelineFinishedCall?.Invoke();
		Director.stopped -= OnDirectorFinished;
	}

	public void StopAndRestore()
	{
		if (defaultTimelineAsset != null)
		{
			ResotreTimeline(defaultTimelineAsset);
		}
		Director?.Stop();
	}

	public void Pause()
	{
		Director?.Pause();
		Transfer.Pause = true;
	}

	public void PlayContinue()
	{
		Director?.Play();
		Transfer.Pause = false;
	}

	public void SetTime(TimelineAsset asset, double time)
	{
		if (Director != null)
		{
			Director.time = time;
		}
		Transfer.SetTime(asset, (float)time);
	}

	public void SetPlayableAsset(TimelineAsset asset)
	{
		defaultTimelineAsset = asset;
		Transfer.AddTimelineAsset(defaultTimelineAsset);
	}
}
