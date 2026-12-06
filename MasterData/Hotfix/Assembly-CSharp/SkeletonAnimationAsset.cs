using UnityEngine;
using UnityEngine.Playables;

public class SkeletonAnimationAsset : PlayableAsset
{
	public string animationName;

	public override Playable CreatePlayable(PlayableGraph AGPJGJBJACB, GameObject AGFOOEIJDHF)
	{
		ScriptPlayable<FGIKFOPDJDI> scriptPlayable = ScriptPlayable<FGIKFOPDJDI>.Create(AGPJGJBJACB);
		scriptPlayable.GetBehaviour().LFGOCJJOAIB = animationName;
		return scriptPlayable;
	}

	public SkeletonAnimationAsset()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Metadata token must be either a methoddef, memberref or methodspec*/;
	}
}
