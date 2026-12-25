using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum MountainBattleNodeType
{
	[OriginalName("MountainBattleNodeType_Unknow")]
	MountainBattleNodeType_Unknow,
	[OriginalName("MountainBattleNodeType_Normal")]
	MountainBattleNodeType_Normal,
	[OriginalName("MountainBattleNodeType_Boss")]
	MountainBattleNodeType_Boss
}
