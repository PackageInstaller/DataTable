using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum MountainBattleGateType
{
	[OriginalName("MountainBattleGateType_Unknow")]
	MountainBattleGateType_Unknow,
	[OriginalName("MountainBattleGateType_Snow")]
	MountainBattleGateType_Snow,
	[OriginalName("MountainBattleGateType_Desert")]
	MountainBattleGateType_Desert,
	[OriginalName("MountainBattleGateType_Cave")]
	MountainBattleGateType_Cave,
	[OriginalName("MountainBattleGateType_City")]
	MountainBattleGateType_City,
	[OriginalName("MountainBattleGateType_Grass")]
	MountainBattleGateType_Grass
}
