using System;
using System.Collections.Generic;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;
using UnityEngine.Playables;

namespace Lens.Gameplay.DormProcess;

public class DormProcessCameraAnimancerMixer : PlayableBehaviour, IDormProcessFragmentLifeCycle
{
	private bool m_isExitAllClip;

	[NonSerialized]
	public DormProcessCameraAnimancerControl control;

	private HashSet<ScriptPlayable<DormProcessCameraAnimancerAsset>> m_PlayingClips = new HashSet<ScriptPlayable<DormProcessCameraAnimancerAsset>>();

	public override void OnGraphStart(Playable playable)
	{
		AzurWorld.DormProcessMgr.Section?.CurrentFragment?.RegisterLifecycle(this);
		if (!Application.isPlaying)
		{
			control.OnChangeCameraActive(active: true);
		}
	}

	public override void OnGraphStop(Playable playable)
	{
		base.OnGraphStop(playable);
		m_PlayingClips.Clear();
		OnExitAllClip();
	}

	void IDormProcessFragmentLifeCycle.OnSetSpeed(float speed)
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
		if (control == null || control.PlayableAnimancer == null)
		{
			return;
		}
		double time = playable.GetTime();
		int inputCount = playable.GetInputCount();
		for (int i = 0; i < inputCount; i++)
		{
			float inputWeight = playable.GetInputWeight(i);
			ScriptPlayable<DormProcessCameraAnimancerAsset> item = (ScriptPlayable<DormProcessCameraAnimancerAsset>)playable.GetInput(i);
			DormProcessCameraAnimancerAsset behaviour = item.GetBehaviour();
			if (behaviour == null || behaviour.clip == null || time >= behaviour.timelineClip.end || (Mathf.Approximately(inputWeight, 0f) && time < behaviour.timelineClip.start))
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
				control.Play(behaviour.clip, fadeTime, startTimeNormalized, 0f);
				m_PlayingClips.Add(item);
			}
			float time2 = (float)(time - behaviour.timelineClip.start + behaviour.timelineClip.clipIn) * (float)behaviour.timelineClip.timeScale;
			control.PlayableAnimancer.States.GetOrCreate(behaviour.clip).Speed = 0f;
			control.PlayableAnimancer.States.GetOrCreate(behaviour.clip).Time = time2;
		}
		if (inputCount == 0)
		{
			OnExitAllClip();
		}
		else
		{
			m_isExitAllClip = false;
		}
	}

	private void OnExitAllClip()
	{
		if (!m_isExitAllClip)
		{
			m_isExitAllClip = true;
			control.Stop();
		}
	}
}
