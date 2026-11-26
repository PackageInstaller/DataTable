using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public enum RogueNodeType
{
	[ProtoEnum(Name = "RGT_SHOP")]
	RgtShop,
	[ProtoEnum(Name = "RGT_BATTLE")]
	RgtBattle,
	[ProtoEnum(Name = "RGT_RELEX")]
	RgtRelex,
	[ProtoEnum(Name = "RGT_CONDITION")]
	RgtCondition,
	[ProtoEnum(Name = "RGT_RANDOM")]
	RgtRandom,
	[ProtoEnum(Name = "RGT_NODEGROUP")]
	RgtNodegroup,
	[ProtoEnum(Name = "RGT_COUNT")]
	RgtCount
}
