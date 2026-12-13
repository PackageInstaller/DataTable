using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum RelicBattleLevelType
{
	[OriginalName("RelicBattleLevelType_Unknow")]
	RelicBattleLevelType_Unknow,
	[OriginalName("RelicBattleLevelType_ShareBattle")]
	RelicBattleLevelType_ShareBattle,
	[OriginalName("RelicBattleLevelType_FreeBattle")]
	RelicBattleLevelType_FreeBattle
}
