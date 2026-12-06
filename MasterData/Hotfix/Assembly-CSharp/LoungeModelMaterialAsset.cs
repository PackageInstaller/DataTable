using UnityEngine;
using UnityEngine.Playables;

public class LoungeModelMaterialAsset : PlayableAsset
{
	[SerializeField]
	public float adjustmentValue;

	[SerializeField]
	public float originValue;

	public override Playable CreatePlayable(PlayableGraph AGPJGJBJACB, GameObject PJIBLJBPEAO)
	{
		ScriptPlayable<HJEICBMOGPD> scriptPlayable = ScriptPlayable<HJEICBMOGPD>.Create(AGPJGJBJACB);
		scriptPlayable.GetBehaviour().OKNBAOEBDKL = this;
		return scriptPlayable;
	}

	public LoungeModelMaterialAsset()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Metadata token must be either a methoddef, memberref or methodspec*/;
	}
}
