using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Lens.Gameplay.Tools;

[TrackColor(0.95f, 0.75f, 0.25f)]
[TrackBindingType(typeof(TimelineLightGroupBridge))]
[TrackClipType(typeof(TimelineLightGroupClip))]
public class TimelineLightGroupTrack : TrackAsset
{
	public override Playable CreateTrackMixer(PlayableGraph graph, GameObject go, int inputCount)
	{
		return ScriptPlayable<TimelineLightGroupMixerBehaviour>.Create(graph, inputCount);
	}
}
