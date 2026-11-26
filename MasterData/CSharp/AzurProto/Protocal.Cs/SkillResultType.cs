using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public enum SkillResultType
{
	[ProtoEnum(Name = "SRT_DAMAGE")]
	SrtDamage = 1,
	[ProtoEnum(Name = "SRT_HEAL")]
	SrtHeal,
	[ProtoEnum(Name = "SRT_BUFF")]
	SrtBuff
}
