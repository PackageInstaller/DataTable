using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace GF2.Timeline;

public class MultiMeshMaterialSwitchClip : PlayableAsset, ITimelineClipAsset
{
	public MultiMeshMaterialSwitcher.AMIAAFKDOOL StateMode;

	public ClipCaps clipCaps => ClipCaps.ClipIn | ClipCaps.SpeedMultiplier;

	public override Playable CreatePlayable(PlayableGraph AGPJGJBJACB, GameObject AGFOOEIJDHF)
	{
		ScriptPlayable<MultiMeshMaterialSwitchBehaviour> scriptPlayable = ScriptPlayable<MultiMeshMaterialSwitchBehaviour>.Create(AGPJGJBJACB);
		scriptPlayable.GetBehaviour().StateMode = StateMode;
		return scriptPlayable;
	}

	public MultiMeshMaterialSwitchClip()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Metadata token must be either a methoddef, memberref or methodspec*/;
	}
}
