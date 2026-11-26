using System;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;
using UnityEngine.Playables;

namespace Lens.Gameplay.Story;

[Serializable]
public class StoryTimeScaleBehaviour : PlayableBehaviour
{
	[Serializable]
	public class StoryTimeScaleConfig
	{
		public int trackId = -1;

		public AnimationCurve timeScaleCurve;
	}

	public StoryTimeScaleConfig config = new StoryTimeScaleConfig();

	[NonSerialized]
	private StoryTimeScaleClip m_Clip;

	[NonSerialized]
	private bool m_TimeScaleLifecycleStarted;

	internal void SetClip(StoryTimeScaleClip clip)
	{
		m_Clip = clip;
	}

	internal void SyncConfigFromClip()
	{
		if (!(m_Clip == null))
		{
			config.trackId = m_Clip.trackId;
			config.timeScaleCurve = m_Clip.timeScaleCurve;
		}
	}

	public override void OnGraphStart(Playable playable)
	{
		base.OnGraphStart(playable);
		m_TimeScaleLifecycleStarted = false;
	}

	public override void OnBehaviourPlay(Playable playable, FrameData info)
	{
		base.OnBehaviourPlay(playable, info);
		SyncConfigFromClip();
		if (Application.isPlaying)
		{
			EventAdapter<EStoryEvent>.instance.RegisterEvent(EStoryEvent.InvalidateSpeedTrack, OnInvalidateSpeedTrack);
		}
		m_TimeScaleLifecycleStarted = true;
	}

	public override void ProcessFrame(Playable playable, FrameData info, object playerData)
	{
		base.ProcessFrame(playable, info, playerData);
		SyncConfigFromClip();
		double duration = playable.GetDuration();
		if (duration <= 0.0)
		{
			return;
		}
		StorySection storySection = AzurWorld.StoryMgr?.Section;
		StoryFragment storyFragment = storySection?.CurrentFragment;
		float num = EvaluateScale(playable, duration);
		float speed = num;
		if (storyFragment != null)
		{
			if (Application.isPlaying)
			{
				speed = (StoryTimeScaleManager.WasInvalidated(config.trackId, storyFragment) ? 1f : num);
			}
			storySection.ApplyTimeScaleOverride(speed);
		}
		else
		{
			BattleTimelineSpeedManager.SetSpeed(speed);
		}
	}

	public override void OnBehaviourPause(Playable playable, FrameData info)
	{
		base.OnBehaviourPause(playable, info);
		if (m_TimeScaleLifecycleStarted)
		{
			StorySection storySection = AzurWorld.StoryMgr?.Section;
			bool flag = storySection?.CurrentFragment != null;
			if (Application.isPlaying)
			{
				EventAdapter<EStoryEvent>.instance.UnregisterEvent(EStoryEvent.InvalidateSpeedTrack, OnInvalidateSpeedTrack);
			}
			if (flag)
			{
				storySection.ApplyTimeScaleOverride(1f);
			}
			else
			{
				BattleTimelineSpeedManager.Reset();
			}
		}
	}

	private float EvaluateScale(Playable playable, double duration)
	{
		float time = (float)(playable.GetTime() / duration);
		if (config.timeScaleCurve == null || config.timeScaleCurve.keys.Length == 0)
		{
			return 1f;
		}
		return config.timeScaleCurve.Evaluate(time);
	}

	private void OnInvalidateSpeedTrack(EStoryEvent id, VarList args)
	{
		if (args.count > 0 && args.GetInt(0) == config.trackId)
		{
			StoryTimeScaleManager.RecordInvalidated(config.trackId, AzurWorld.StoryMgr?.Section?.CurrentFragment);
		}
	}
}
