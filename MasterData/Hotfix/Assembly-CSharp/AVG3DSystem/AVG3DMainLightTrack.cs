using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace AVG3DSystem;

[TrackClipType(typeof(AVG3DMainLightAsset))]
[MenuCategory("AVG3D")]
[TrackBindingType(typeof(Light))]
public class AVG3DMainLightTrack : TrackAsset
{
	public override Playable CreateTrackMixer(PlayableGraph AGPJGJBJACB, GameObject PJIBLJBPEAO, int BGHMDGKALIC)
	{
		return ScriptPlayable<NBNADLHABMJ>.Create(AGPJGJBJACB, BGHMDGKALIC);
	}
}
