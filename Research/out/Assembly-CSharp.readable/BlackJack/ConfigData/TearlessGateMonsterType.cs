using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum TearlessGateMonsterType
{
	[OriginalName("TearlessGateMonsterType_Invalid")]
	TearlessGateMonsterType_Invalid,
	[OriginalName("TearlessGateMonsterType_Normal")]
	TearlessGateMonsterType_Normal,
	[OriginalName("TearlessGateMonsterType_Elite")]
	TearlessGateMonsterType_Elite,
	[OriginalName("TearlessGateMonsterType_Boss")]
	TearlessGateMonsterType_Boss,
	[OriginalName("TearlessGateMonsterType_Guard")]
	TearlessGateMonsterType_Guard
}
