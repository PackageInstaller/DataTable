using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

[TrackClipType(typeof(TLC_wwiseClip))]
public class TLC_wwiseTrack : TrackAsset
{
	public override Playable CreateTrackMixer(PlayableGraph graph, GameObject go, int inputCount)
	{
		return ScriptPlayable<TLC_wwiseMixer>.Create(graph, inputCount);
	}
}
