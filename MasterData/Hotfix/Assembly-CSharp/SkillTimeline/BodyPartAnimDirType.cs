using System;

namespace SkillTimeline;

[Serializable]
public struct BodyPartAnimDirType
{
	public uint BodyPartid;

	public CJCAPLFODIM AnimDirType;

	public bool IsIk;
}
