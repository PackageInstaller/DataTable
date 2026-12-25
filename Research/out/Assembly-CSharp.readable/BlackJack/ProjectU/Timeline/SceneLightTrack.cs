using UnityEngine.Timeline;

namespace BlackJack.ProjectU.Timeline;

[TrackClipType(typeof(SceneLightClip))]
[TrackBindingType(typeof(SceneLightBehaviour))]
public class SceneLightTrack : PlayableTrack
{
}
