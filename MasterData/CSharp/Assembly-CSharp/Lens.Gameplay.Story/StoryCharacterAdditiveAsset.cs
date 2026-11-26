using System;
using System.Collections.Generic;
using Lens.Framework.Animancer;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Lens.Gameplay.Story;

[Serializable]
public class StoryCharacterAdditiveAsset : PlayableBehaviour
{
	[NonSerialized]
	public TimelineClip clip;

	[NonSerialized]
	public StoryCharacterAnimationControl control;

	public bool closeAdditive;

	public bool isPersistent;

	public int additiveLayerIndex = 1;

	private string m_Key;

	private readonly List<AnimationClip> m_TempClips = new List<AnimationClip>(1);

	public AnimationClip GetCurvesClip()
	{
		return clip?.curves;
	}

	public override void OnBehaviourPlay(Playable playable, FrameData info)
	{
		if (control == null || control.PlayableAnimancer == null)
		{
			return;
		}
		if (closeAdditive)
		{
			control.PlayLayerFadeOut(additiveLayerIndex);
			return;
		}
		AnimationClip curvesClip = GetCurvesClip();
		if (!(curvesClip == null) && !curvesClip.legacy)
		{
			m_TempClips.Clear();
			m_TempClips.Add(curvesClip);
			m_Key = StoryMultiClipTransition.GetKey(m_TempClips);
			float startTimeNormalized = Mathf.Clamp01((float)clip.clipIn / curvesClip.length);
			if (curvesClip.length == 0f)
			{
				startTimeNormalized = 0f;
			}
			control.PlayFade(m_TempClips, 0f, startTimeNormalized, 1f, 0, 1f, additiveLayerIndex, isAdditive: true);
		}
	}

	public override void OnBehaviourPause(Playable playable, FrameData info)
	{
		if (closeAdditive || control == null || control.PlayableAnimancer == null || string.IsNullOrEmpty(m_Key))
		{
			return;
		}
		AnimancerComponent playableAnimancer = control.PlayableAnimancer;
		if (isPersistent)
		{
			if (playableAnimancer.States.TryGet(m_Key, out var state))
			{
				state.Speed = 1f;
			}
		}
		else
		{
			control.PlayLayerFadeOut(additiveLayerIndex);
		}
		m_Key = null;
	}

	public override void PrepareFrame(Playable playable, FrameData info)
	{
		if (closeAdditive || control == null || control.PlayableAnimancer == null || string.IsNullOrEmpty(m_Key))
		{
			return;
		}
		AnimationClip curvesClip = GetCurvesClip();
		if (!(curvesClip == null))
		{
			AnimancerComponent playableAnimancer = control.PlayableAnimancer;
			float time = Mathf.Clamp((float)(playable.GetTime() * clip.timeScale), 0f, curvesClip.length);
			if (playableAnimancer.States.TryGet(m_Key, out var state))
			{
				state.Time = time;
				state.Speed = 0f;
			}
		}
	}
}
