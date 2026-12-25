using UnityEngine.Timeline;

namespace BlackJack.ProjectU.Test;

[TrackBindingType(typeof(CameraShakeBehaviour))]
[TrackClipType(typeof(CameraShakeClip))]
public class CameraShakeTrack : PlayableTrack
{
}
