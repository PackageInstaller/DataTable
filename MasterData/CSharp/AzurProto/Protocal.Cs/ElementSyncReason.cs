using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public enum ElementSyncReason
{
	[ProtoEnum(Name = "ESR_None")]
	ESRNone,
	[ProtoEnum(Name = "ESR_HeroGrade")]
	ESRHeroGrade,
	[ProtoEnum(Name = "ESR_EnterMap")]
	ESREnterMap,
	[ProtoEnum(Name = "ESR_ChangeGroup")]
	ESRChangeGroup
}
