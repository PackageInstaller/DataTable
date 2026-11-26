using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Lens.Gameplay.Tools;

[TrackClipType(typeof(AttachEffectClip))]
[TrackColor(0.2f, 0.7f, 0.8f)]
public class AttachEffectTrack : TrackAsset, ILayerable
{
	public Playable CreateLayerMixer(PlayableGraph graph, GameObject go, int inputCount)
	{
		return Playable.Null;
	}
}
