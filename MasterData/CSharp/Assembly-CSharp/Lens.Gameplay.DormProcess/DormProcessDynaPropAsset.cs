using System;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Lens.Gameplay.DormProcess;

[Serializable]
public class DormProcessDynaPropAsset : PlayableBehaviour
{
	public DormProcessDynaPropApplyData applyData = new DormProcessDynaPropApplyData();

	[NonSerialized]
	public TimelineClip timelineClip;

	[NonSerialized]
	public DormProcessDynaPropControl ItemControl;

	public float Duration
	{
		get
		{
			if (applyData.AnimClip == null)
			{
				return 2f;
			}
			return applyData.AnimClip.length;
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
