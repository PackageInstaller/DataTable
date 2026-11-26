using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public enum OrnamentEquipType
{
	[ProtoEnum(Name = "OET_SUIT")]
	OetSuit,
	[ProtoEnum(Name = "OET_WEAPON")]
	OetWeapon,
	[ProtoEnum(Name = "OET_CHEST")]
	OetChest,
	[ProtoEnum(Name = "OET_LEG")]
	OetLeg,
	[ProtoEnum(Name = "OET_EARRINGS")]
	OetEarrings,
	[ProtoEnum(Name = "OET_RING")]
	OetRing
}
