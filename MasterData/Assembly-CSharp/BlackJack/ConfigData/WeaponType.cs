using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum WeaponType
{
	[OriginalName("WeaponType_None")]
	WeaponType_None,
	[OriginalName("WeaponType_BroadSword")]
	WeaponType_BroadSword,
	[OriginalName("WeaponType_Claw")]
	WeaponType_Claw,
	[OriginalName("WeaponType_Dagger")]
	WeaponType_Dagger,
	[OriginalName("WeaponType_Punch")]
	WeaponType_Punch,
	[OriginalName("WeaponType_Spear")]
	WeaponType_Spear,
	[OriginalName("WeaponType_Kick")]
	WeaponType_Kick,
	[OriginalName("WeaponType_Mag")]
	WeaponType_Mag,
	[OriginalName("WeaponType_Bell")]
	WeaponType_Bell,
	[OriginalName("WeaponType_Arrow")]
	WeaponType_Arrow,
	[OriginalName("WeaponType_Hammer")]
	WeaponType_Hammer
}
