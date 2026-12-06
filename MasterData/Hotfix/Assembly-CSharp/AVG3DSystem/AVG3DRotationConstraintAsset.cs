using System.ComponentModel;
using UnityEngine;
using UnityEngine.Playables;

namespace AVG3DSystem;

[DisplayName("AVG3D/RotationConstraint")]
public class AVG3DRotationConstraintAsset : PlayableAsset
{
	[SerializeField]
	public AVG3DRotationConstraintBehaviour rotationConstraintBehaviour = new AVG3DRotationConstraintBehaviour();

	public override Playable CreatePlayable(PlayableGraph AGPJGJBJACB, GameObject AGFOOEIJDHF)
	{
		return ScriptPlayable<AVG3DRotationConstraintBehaviour>.Create(AGPJGJBJACB, rotationConstraintBehaviour);
	}
}
