using System;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace UnityEngine;

[Serializable]
public class TimeScaleClip : PlayableAsset, ITimelineClipAsset
{
	public AnimationCurve mCurve = new AnimationCurve();

	public ClipCaps clipCaps => ClipCaps.None;

	public override Playable CreatePlayable(PlayableGraph p1, GameObject p2)
	{
		TimeScaleBehaviour timeScaleBehaviour = new TimeScaleBehaviour();
		timeScaleBehaviour.mCurve = mCurve;
		return ScriptPlayable<TimeScaleBehaviour>.Create(p1, timeScaleBehaviour);
	}
}
