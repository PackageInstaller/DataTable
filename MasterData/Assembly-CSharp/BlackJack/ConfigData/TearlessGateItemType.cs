using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum TearlessGateItemType
{
	[OriginalName("TearlessGateItemType_None")]
	TearlessGateItemType_None,
	[OriginalName("TearlessGateItemType_Active")]
	TearlessGateItemType_Active,
	[OriginalName("TearlessGateItemType_Passive")]
	TearlessGateItemType_Passive,
	[OriginalName("TearlessGateItemType_BattleActive")]
	TearlessGateItemType_BattleActive,
	[OriginalName("TearlessGateItemType_BattlePassive")]
	TearlessGateItemType_BattlePassive,
	[OriginalName("TearlessGateItemType_FaBaoActive")]
	TearlessGateItemType_FaBaoActive,
	[OriginalName("TearlessGateItemType_MissionActive")]
	TearlessGateItemType_MissionActive,
	[OriginalName("TearlessGateItemType_MissionBattlePassive")]
	TearlessGateItemType_MissionBattlePassive
}
