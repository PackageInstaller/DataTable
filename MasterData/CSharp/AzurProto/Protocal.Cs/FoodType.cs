using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public enum FoodType
{
	[ProtoEnum(Name = "FT_HP")]
	FtHp = 1,
	[ProtoEnum(Name = "FT_REVIVE")]
	FtRevive,
	[ProtoEnum(Name = "FT_DEFEND")]
	FtDefend,
	[ProtoEnum(Name = "FT_ATTACK")]
	FtAttack,
	[ProtoEnum(Name = "FT_STAMINA")]
	FtStamina
}
