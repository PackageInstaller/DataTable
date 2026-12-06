using UnityEngine;
using UnityEngine.Playables;

public class GlobalSceneColorClip : PlayableAsset
{
	public Gradient colorLifetime = new Gradient();

	public bool dontRevertWhenClipEnd;

	private JOJPJOMEDLJ _behaviour = new JOJPJOMEDLJ();

	public override Playable CreatePlayable(PlayableGraph AGPJGJBJACB, GameObject AGFOOEIJDHF)
	{
		_behaviour.LPGLJLFKGKP = this;
		return ScriptPlayable<JOJPJOMEDLJ>.Create(AGPJGJBJACB, _behaviour);
	}
}
