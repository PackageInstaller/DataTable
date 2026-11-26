using System;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Lens.Gameplay.DormProcess;

[Serializable]
public class DormProcessDynaItemAsset : PlayableBehaviour
{
	public DormProcessDynaItemApplyData applyData = new DormProcessDynaItemApplyData();

	[NonSerialized]
	public TimelineClip timelineClip;

	[NonSerialized]
	public DormProcessDynaItemControl ItemControl;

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
