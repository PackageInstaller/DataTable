using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public enum SkillCastMask
{
	[ProtoEnum(Name = "SkillCastMask_None")]
	SkillCastMaskNone,
	[ProtoEnum(Name = "SkillCastMask_BreakCombine")]
	SkillCastMaskBreakCombine
}
