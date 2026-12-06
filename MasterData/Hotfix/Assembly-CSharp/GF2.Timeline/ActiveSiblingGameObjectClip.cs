using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace GF2.Timeline;

public class ActiveSiblingGameObjectClip : PlayableAsset, ITimelineClipAsset
{
	public List<ActivePathData> ActivePathDataList;

	public ClipCaps clipCaps => ClipCaps.ClipIn | ClipCaps.SpeedMultiplier;

	public override Playable CreatePlayable(PlayableGraph AGPJGJBJACB, GameObject AGFOOEIJDHF)
	{
		ActiveSiblingGameObjectBehaviour template = new ActiveSiblingGameObjectBehaviour
		{
			ActivePathDataList = ActivePathDataList
		};
		return ScriptPlayable<ActiveSiblingGameObjectBehaviour>.Create(AGPJGJBJACB, template);
	}

	public ActiveSiblingGameObjectClip()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Metadata token must be either a methoddef, memberref or methodspec*/;
	}
}
