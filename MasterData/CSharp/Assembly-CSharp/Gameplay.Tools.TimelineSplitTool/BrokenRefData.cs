using System;
using System.Collections.Generic;

namespace Gameplay.Tools.TimelineSplitTool;

[Serializable]
public class BrokenRefData
{
	public List<SkinnedMeshRefRecord> smrRefs;

	public List<FollowTargetRefRecord> followTargetRefs;

	public List<CharacterShadowRefRecord> shadowSetterRefs;

	public List<FollowTargetListRefRecord> followTargetListRefs;
}
