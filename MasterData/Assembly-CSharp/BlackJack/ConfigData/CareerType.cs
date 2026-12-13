using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum CareerType
{
	[OriginalName("CareerType_Swordsman")]
	CareerType_Swordsman = 0,
	[OriginalName("CareerType_Rogue")]
	CareerType_Rogue = 1,
	[OriginalName("CareerType_Guard")]
	CareerType_Guard = 2,
	[OriginalName("CareerType_Warlock")]
	CareerType_Warlock = 3,
	[OriginalName("CareerType_Physician")]
	CareerType_Physician = 4,
	[OriginalName("CareerType_Assassin")]
	CareerType_Assassin = 5,
	[OriginalName("CareerType_Boss")]
	CareerType_Boss = 6,
	[OriginalName("CareerType_Melee")]
	CareerType_Melee = 7,
	[OriginalName("CareerType_Yulingshi")]
	CareerType_Yulingshi = 8,
	[OriginalName("CareerType_Rider")]
	CareerType_Rider = 9,
	[OriginalName("CareerType_All")]
	CareerType_All = 100
}
