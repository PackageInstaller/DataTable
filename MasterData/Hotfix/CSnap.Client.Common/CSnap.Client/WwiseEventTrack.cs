using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace CSnap.Client;

[TrackColor(0.32f, 0.66f, 0.9f)]
[TrackClipType(typeof(WwiseEventAsset))]
[TrackBindingType(typeof(GameObject))]
public class WwiseEventTrack : TrackAsset
{
	public override Playable CreateTrackMixer(PlayableGraph graph, GameObject go, int inputCount)
	{
		return Playable.Create(graph, inputCount);
	}
}
