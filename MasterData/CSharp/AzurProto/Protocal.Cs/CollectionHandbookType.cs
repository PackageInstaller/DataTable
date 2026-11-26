using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public enum CollectionHandbookType
{
	[ProtoEnum(Name = "CHT_NONE")]
	ChtNone,
	[ProtoEnum(Name = "CHT_HERO")]
	ChtHero,
	[ProtoEnum(Name = "CHT_MOUNT")]
	ChtMount,
	[ProtoEnum(Name = "CHT_VEHICLE")]
	ChtVehicle,
	[ProtoEnum(Name = "CHT_SOUL_ESSENCE")]
	ChtSoulEssence,
	[ProtoEnum(Name = "CHT_EQUIPMENT")]
	ChtEquipment,
	[ProtoEnum(Name = "CHT_ENEMY")]
	ChtEnemy
}
