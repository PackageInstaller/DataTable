using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

[TrackColor(0.855f, 0.8623f, 0.87f)]
[TrackClipType(typeof(TimeDilationClip))]
public class TimeDilationTrack : TrackAsset
{
	public override Playable CreateTrackMixer(PlayableGraph _1, GameObject _1, int _1)
	{
		return ScriptPlayable<TimeDilationMixerBehaviour>.Create(_1, _1);
	}
}
