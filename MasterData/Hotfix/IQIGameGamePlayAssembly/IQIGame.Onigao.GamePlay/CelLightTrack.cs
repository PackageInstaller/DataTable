using IQIGame.Rendering;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace IQIGame.Onigao.GamePlay;

[TrackColor(0.855f, 0.8623f, 0.87f)]
[TrackBindingType(typeof(CelLight))]
[TrackClipType(typeof(CelLightClip))]
public class CelLightTrack : TrackAsset
{
	public override Playable CreateTrackMixer(PlayableGraph graph, GameObject go, int inputCount)
	{
		return ScriptPlayable<CelLightMixedBehaviour>.Create(graph, inputCount);
	}
}
