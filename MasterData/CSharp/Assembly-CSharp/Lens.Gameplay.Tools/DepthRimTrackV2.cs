using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Rendering.Azur;
using UnityEngine.Timeline;

namespace Lens.Gameplay.Tools;

[TrackBindingType(typeof(VolumeProfile))]
[TrackClipType(typeof(DepthRimClipV2))]
public class DepthRimTrackV2 : TrackAsset
{
	private DepthRimMixerV2 mixer = new DepthRimMixerV2();

	public override bool CanCreateTrackMixer()
	{
		return true;
	}

	public override Playable CreateTrackMixer(PlayableGraph graph, GameObject go, int inputCount)
	{
		VolumeProfile volumeProfile = (VolumeProfile)go.GetComponent<PlayableDirector>().GetGenericBinding(this);
		mixer.SetVolumeProfile(volumeProfile);
		return ScriptPlayable<DepthRimMixerV2>.Create(graph, mixer, inputCount);
	}
}
