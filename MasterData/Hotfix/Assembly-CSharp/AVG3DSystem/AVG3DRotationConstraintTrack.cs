using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace AVG3DSystem;

[TrackBindingType(typeof(RotationConstraint))]
[MenuCategory("AVG3D")]
[TrackClipType(typeof(AVG3DRotationConstraintAsset))]
public class AVG3DRotationConstraintTrack : TrackAsset
{
	public override Playable CreateTrackMixer(PlayableGraph AGPJGJBJACB, GameObject PJIBLJBPEAO, int BGHMDGKALIC)
	{
		return ScriptPlayable<AIBKLHLFNDJ>.Create(AGPJGJBJACB, BGHMDGKALIC);
	}
}
