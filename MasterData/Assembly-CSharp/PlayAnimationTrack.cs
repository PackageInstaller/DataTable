using UnityEngine;
using UnityEngine.Timeline;

[TrackBindingType(typeof(Animation))]
[TrackClipType(typeof(PlayAnimationClip))]
public class PlayAnimationTrack : TimelineTrackEx
{
	public Animation anim;

	protected override void OnInit()
	{
		anim = m_director.GetGenericBinding(this) as Animation;
	}
}
