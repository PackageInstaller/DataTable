using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace AVG3DSystem;

[TrackBindingType(typeof(Light))]
[MenuCategory("AVG3D")]
[TrackClipType(typeof(AVG3DSpotLightAsset))]
public class AVG3DSpotLightTrack : TrackAsset
{
	public override Playable CreateTrackMixer(PlayableGraph AGPJGJBJACB, GameObject PJIBLJBPEAO, int BGHMDGKALIC)
	{
		return ScriptPlayable<NINKKOGGMAI>.Create(AGPJGJBJACB, BGHMDGKALIC);
	}
}
