using System;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Lens.Gameplay.DormProcess;

[Serializable]
public class DormProcessCameraAnimancerAsset : PlayableBehaviour
{
	public AnimationClip clip;

	public AnimationClip nextClip;

	[NonSerialized]
	public TimelineClip timelineClip;

	[NonSerialized]
	public DormProcessCameraAnimancerControl control;

	public bool IsEnableIdleFadeToAnimation = true;

	public float Duration
	{
		get
		{
			if (clip == null)
			{
				return 2f;
			}
			return clip.length;
		}
	}

	public float DurationWithTimeScale
	{
		get
		{
			if (timelineClip == null)
			{
				return Duration;
			}
			return Duration / (float)timelineClip.timeScale;
		}
	}
}
