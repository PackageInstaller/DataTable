using System.ComponentModel;
using UnityEngine;
using UnityEngine.Playables;

namespace AVG3DSystem;

[DisplayName("AVG3D/SpotLight")]
public class AVG3DSpotLightAsset : PlayableAsset
{
	[SerializeField]
	public AVG3DSpotLightBehaviour spotLightBehaviour = new AVG3DSpotLightBehaviour();

	public override Playable CreatePlayable(PlayableGraph AGPJGJBJACB, GameObject AGFOOEIJDHF)
	{
		return ScriptPlayable<AVG3DSpotLightBehaviour>.Create(AGPJGJBJACB, spotLightBehaviour);
	}
}
