using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Rendering;
using UnityEngine.Timeline;

namespace AVG3DSystem;

[MenuCategory("AVG3D")]
[TrackBindingType(typeof(Volume))]
[TrackClipType(typeof(AVG3DDepthOfFieldAsset))]
public class AVG3DDepthOfFieldTrack : TrackAsset
{
	public override Playable CreateTrackMixer(PlayableGraph AGPJGJBJACB, GameObject PJIBLJBPEAO, int BGHMDGKALIC)
	{
		return ScriptPlayable<EDCADNDBJIE>.Create(AGPJGJBJACB, BGHMDGKALIC);
	}
}
