using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

[TrackColor(0.855f, 0.8623f, 0.87f)]
[TrackClipType(typeof(TimeDilationClip))]
public class TimeDilationTrack : TrackAsset
{
	public override Playable CreateTrackMixer(PlayableGraph p1, GameObject p2, int p3)
	{
		return ScriptPlayable<TimeDilationMixerBehaviour>.Create(p1, p3);
	}
}
