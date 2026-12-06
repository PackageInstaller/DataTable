using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace GF2.Cutscene;

public class TransformOffsetClip : PlayableAsset, ITimelineClipAsset
{
	public int ActorId;

	public AKLBAFEAKDA.TransformOffsetItem[] nodeOffsets;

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
		AKLBAFEAKDA template = new AKLBAFEAKDA
		{
			NHGCACJKGEC = ActorId,
			OBDJBPOILCK = new List<AKLBAFEAKDA.TransformOffsetItem>(nodeOffsets)
		};
		return ScriptPlayable<AKLBAFEAKDA>.Create(AGPJGJBJACB, template);
	}

	public TransformOffsetClip()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Metadata token must be either a methoddef, memberref or methodspec*/;
	}
}
