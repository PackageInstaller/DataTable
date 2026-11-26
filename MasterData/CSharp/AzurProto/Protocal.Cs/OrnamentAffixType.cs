using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public enum OrnamentAffixType
{
	[ProtoEnum(Name = "OAT_NONE")]
	OatNone,
	[ProtoEnum(Name = "OAT_GOLDEN_SIDE")]
	OatGoldenSide
}
