using System;
using System.Collections.Generic;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;
using UnityEngine.Playables;

namespace Lens.Gameplay.Story;

public class StoryAnimancerMixer : PlayableBehaviour, IStoryFragmentLifecycle
{
	[NonSerialized]
	public StoryAnimancerControl control;

	private HashSet<ScriptPlayable<StoryAnimancerAsset>> m_PlayingClips = new HashSet<ScriptPlayable<StoryAnimancerAsset>>();

	public override void OnGraphStart(Playable playable)
	{
		AzurWorld.StoryMgr.Section?.CurrentFragment?.RegisterLifecycle(this);
	}

	public override void OnGraphStop(Playable playable)
	{
		base.OnGraphStop(playable);
		m_PlayingClips.Clear();
	}

	void IStoryFragmentLifecycle.OnSetSpeed(float speed)
	{
		if (!(control == null))
		{
			control.SetSpeed(speed);
		}
	}

	public override void ProcessFrame(Playable playable, FrameData info, object playerData)
	{
		if (Application.isPlaying)
		{
			OnRuntimeProcessFrame(playable, info, playerData);
		}
	}

	private void OnRuntimeProcessFrame(Playable playable, FrameData info, object playerData)
	{
		if (control == null || control.animancer == null)
		{
			return;
		}
		double time = playable.GetTime();
		int inputCount = playable.GetInputCount();
		for (int i = 0; i < inputCount; i++)
		{
			if (Mathf.Approximately(playable.GetInputWeight(i), 0f))
			{
				continue;
			}
			ScriptPlayable<StoryAnimancerAsset> item = (ScriptPlayable<StoryAnimancerAsset>)playable.GetInput(i);
			StoryAnimancerAsset behaviour = item.GetBehaviour();
			if (behaviour != null && !(behaviour.clip == null) && !(time >= behaviour.timelineClip.end) && !m_PlayingClips.Contains(item))
			{
				float fadeTime = 0f;
				if (behaviour.IsEnableIdleFadeToAnimation)
				{
					float num = (float)behaviour.timelineClip.mixInDuration;
					fadeTime = (Mathf.Approximately(num, 0f) ? 0.25f : num);
				}
				float startTimeNormalized = (float)behaviour.timelineClip.clipIn / behaviour.DurationWithTimeScale;
				control.Play(behaviour.clip, fadeTime, startTimeNormalized, (float)behaviour.timelineClip.timeScale);
				m_PlayingClips.Add(item);
			}
		}
	}
}
