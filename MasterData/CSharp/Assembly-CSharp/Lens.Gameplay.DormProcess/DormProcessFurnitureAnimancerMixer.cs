using System;
using System.Collections.Generic;
using Lens.Framework.Animancer;
using UnityEngine;
using UnityEngine.Playables;

namespace Lens.Gameplay.DormProcess;

public class DormProcessFurnitureAnimancerMixer : PlayableBehaviour
{
	[NonSerialized]
	public DormProcessFurnitureAnimancerControl control;

	private HashSet<ScriptPlayable<DormProcessFurnitureAnimancerAsset>> m_PlayingClips = new HashSet<ScriptPlayable<DormProcessFurnitureAnimancerAsset>>();

	private Dictionary<AnimationClip, float> m_ActiveAnimSpeeds = new Dictionary<AnimationClip, float>();

	public override void OnGraphStart(Playable playable)
	{
	}

	public override void OnGraphStop(Playable playable)
	{
		base.OnGraphStop(playable);
		if (control != null && control.PlayableAnimancer != null)
		{
			foreach (KeyValuePair<AnimationClip, float> activeAnimSpeed in m_ActiveAnimSpeeds)
			{
				if (control.PlayableAnimancer.States.TryGet(activeAnimSpeed.Key, out var state))
				{
					state.Speed = activeAnimSpeed.Value;
				}
			}
		}
		m_ActiveAnimSpeeds.Clear();
		m_PlayingClips.Clear();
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
		if (control == null || control.PlayableAnimancer == null)
		{
			return;
		}
		double time = playable.GetTime();
		int inputCount = playable.GetInputCount();
		AnimancerComponent playableAnimancer = control.PlayableAnimancer;
		for (int i = 0; i < inputCount; i++)
		{
			if (Mathf.Approximately(playable.GetInputWeight(i), 0f))
			{
				continue;
			}
			ScriptPlayable<DormProcessFurnitureAnimancerAsset> item = (ScriptPlayable<DormProcessFurnitureAnimancerAsset>)playable.GetInput(i);
			DormProcessFurnitureAnimancerAsset behaviour = item.GetBehaviour();
			if (behaviour == null || behaviour.clip == null || time >= behaviour.timelineClip.end)
			{
				continue;
			}
			if (!m_PlayingClips.Contains(item))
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
				m_ActiveAnimSpeeds.set_Item(behaviour.clip, (float)behaviour.timelineClip.timeScale);
			}
			if (playableAnimancer.States.TryGet(behaviour.clip, out var state))
			{
				float num2 = (float)(time - behaviour.timelineClip.start + behaviour.timelineClip.clipIn);
				state.Time = num2 * (float)behaviour.timelineClip.timeScale;
				state.Speed = 0f;
			}
		}
	}
}
