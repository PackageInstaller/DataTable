using UnityEngine;
using UnityEngine.Playables;

namespace DarkSpace;

public abstract class DzPlayableAssetBase : PlayableAsset
{
	[HideInInspector]
	public float StartTime;

	[HideInInspector]
	public float Duration;

	public float UpdateInterval;

	public abstract BFBFFFEOIMP UpdateType { get; }

	public abstract string ClipName { get; }

	public override Playable CreatePlayable(PlayableGraph AGPJGJBJACB, GameObject AGFOOEIJDHF)
	{
		//IL_0004: Invalid comparison between Unknown and I4
		_ = 3;
		/*Error near IL_0001: stloc 3 (out-of-bounds)*/;
		if ((int)/*Error near IL_0005: Stack underflow*/ > 48)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0005: Read out of bounds.*/;
	}

	public abstract JIIDFEPFEID LNBCJHKBOEF();

	protected DzPlayableAssetBase()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Metadata token must be either a methoddef, memberref or methodspec*/;
	}
}
