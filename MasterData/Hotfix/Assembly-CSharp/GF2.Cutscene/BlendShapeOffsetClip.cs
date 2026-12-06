using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace GF2.Cutscene;

public class BlendShapeOffsetClip : PlayableAsset, ITimelineClipAsset
{
	public int ActorId;

	[Tooltip("脸部SkinnedMeshRenderer所在的节点名（如不填则回退到MorphController.face）")]
	public string faceNodeName;

	public MJAMMBPLKMC.BlendShapeOffsetItem[] blendShapeOffsets;

	public ClipCaps clipCaps
	{
		get
		{
			/*Error: Stack underflow*/;
			_ = 8;
			/*Error: End of method reached without returning.*/;
		}
	}

	public override Playable CreatePlayable(PlayableGraph AGPJGJBJACB, GameObject AGFOOEIJDHF)
	{
		MJAMMBPLKMC template = new MJAMMBPLKMC
		{
			NHGCACJKGEC = ActorId,
			CGPLJBIHKDB = faceNodeName,
			BCBLLMMLEOG = new List<MJAMMBPLKMC.BlendShapeOffsetItem>(blendShapeOffsets)
		};
		return ScriptPlayable<MJAMMBPLKMC>.Create(AGPJGJBJACB, template);
	}

	public BlendShapeOffsetClip()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Metadata token must be either a methoddef, memberref or methodspec*/;
	}
}
