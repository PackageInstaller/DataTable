using System;
using UnityEngine;
using UnityEngine.Playables;

namespace CriTimeline.Lips;

[Serializable]
public class CriLipsAsset : PlayableAsset
{
	public KIBOJPPOEFH template = new KIBOJPPOEFH();

	public int overrideBlendShapeIndex = -1;

	public override Playable CreatePlayable(PlayableGraph AGPJGJBJACB, GameObject AGFOOEIJDHF)
	{
		ScriptPlayable<KIBOJPPOEFH> scriptPlayable = ScriptPlayable<KIBOJPPOEFH>.Create(AGPJGJBJACB, template);
		scriptPlayable.GetBehaviour().GIEACJDPFDG = overrideBlendShapeIndex;
		return scriptPlayable;
	}
}
