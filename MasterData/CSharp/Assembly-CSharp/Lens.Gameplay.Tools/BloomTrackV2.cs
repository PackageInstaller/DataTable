using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Rendering.Azur;
using UnityEngine.Timeline;

namespace Lens.Gameplay.Tools;

[TrackBindingType(typeof(VolumeProfile))]
[TrackClipType(typeof(BloomClipV2))]
public class BloomTrackV2 : TrackAsset
{
	private BloomMixerV2 mixer = new BloomMixerV2();

	public override Playable CreateTrackMixer(PlayableGraph graph, GameObject go, int inputCount)
	{
		VolumeProfile volumeProfile = (VolumeProfile)go.GetComponent<PlayableDirector>().GetGenericBinding(this);
		mixer.SetVolumeProfile(volumeProfile);
		return ScriptPlayable<BloomMixerV2>.Create(graph, mixer, inputCount);
	}
}
