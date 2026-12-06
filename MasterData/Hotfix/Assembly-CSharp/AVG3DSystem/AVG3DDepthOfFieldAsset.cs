using System.ComponentModel;
using UnityEngine;
using UnityEngine.Playables;

namespace AVG3DSystem;

[DisplayName("AVG3D/DepthOfField")]
public class AVG3DDepthOfFieldAsset : PlayableAsset
{
	[SerializeField]
	private AVG3DDepthOfFieldBehaviour depthOfFieldBehaviour = new AVG3DDepthOfFieldBehaviour();

	public override Playable CreatePlayable(PlayableGraph AGPJGJBJACB, GameObject AGFOOEIJDHF)
	{
		return ScriptPlayable<AVG3DDepthOfFieldBehaviour>.Create(AGPJGJBJACB, depthOfFieldBehaviour);
	}
}
