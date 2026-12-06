using System.ComponentModel;
using UnityEngine;
using UnityEngine.Playables;

namespace AVG3DSystem;

[DisplayName("AVG3D/MainLight")]
public class AVG3DMainLightAsset : PlayableAsset
{
	[SerializeField]
	public AVG3DMainLightBehaviour mainLightBehaviour = new AVG3DMainLightBehaviour();

	public override Playable CreatePlayable(PlayableGraph AGPJGJBJACB, GameObject AGFOOEIJDHF)
	{
		return ScriptPlayable<AVG3DMainLightBehaviour>.Create(AGPJGJBJACB, mainLightBehaviour);
	}
}
