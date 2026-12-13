using UnityEngine.Timeline;

namespace UnityEngine;

[TrackBindingType(typeof(Transform))]
[TrackClipType(typeof(TimeScaleClip))]
public class TimeScaleTrack : PlayableTrack
{
}
