using UnityEngine.Playables;

namespace UnityEngine.Timeline;

public class ModelMaterialPlayableAsset : PlayableAsset
{
	public Material material;

	public override Playable CreatePlayable(PlayableGraph AGPJGJBJACB, GameObject PJIBLJBPEAO)
	{
		ScriptPlayable<NKDJKFNDHLO> scriptPlayable = ScriptPlayable<NKDJKFNDHLO>.Create(AGPJGJBJACB);
		scriptPlayable.GetBehaviour().LDODPLIDHMB = this;
		return scriptPlayable;
	}

	public ModelMaterialPlayableAsset()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Metadata token must be either a methoddef, memberref or methodspec*/;
	}
}
