using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Tantawowa.TimelineEvents;

[TrackColor(0.4448276f, 0f, 1f)]
[TrackClipType(typeof(TimelineEventClip))]
[TrackBindingType(typeof(GameObject))]
public class TimelineEventTrack : TrackAsset
{
	public override Playable CreateTrackMixer(PlayableGraph _1, GameObject _1, int _1)
	{
		GameObject gameObject = _1.GetComponent<PlayableDirector>().GetGenericBinding(this) as GameObject;
		foreach (TimelineClip clip in GetClips())
		{
			TimelineEventClip timelineEventClip = clip.asset as TimelineEventClip;
			if ((bool)timelineEventClip && (bool)gameObject)
			{
				timelineEventClip.TrackTargetObject = gameObject;
			}
		}
		return ScriptPlayable<TimelineEventMixerBehaviour>.Create(_1, _1);
	}
}
