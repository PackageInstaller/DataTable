using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace GF2.Cutscene;

public class ActorInstantiateEffectsClip : PlayableAsset, ITimelineClipAsset
{
	public int ActorId;

	public List<InstantiateEffectsInfo> Infos;

	public ClipCaps clipCaps => ClipCaps.ClipIn | ClipCaps.SpeedMultiplier;

	public override Playable CreatePlayable(PlayableGraph AGPJGJBJACB, GameObject AGFOOEIJDHF)
	{
		HJJGMBFPNOJ template = new HJJGMBFPNOJ
		{
			NHGCACJKGEC = ActorId,
			GOCDFGIIOJO = Infos
		};
		return ScriptPlayable<HJJGMBFPNOJ>.Create(AGPJGJBJACB, template);
	}

	public ActorInstantiateEffectsClip()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Metadata token must be either a methoddef, memberref or methodspec*/;
	}
}
