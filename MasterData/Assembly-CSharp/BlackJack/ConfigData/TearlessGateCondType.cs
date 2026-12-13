using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum TearlessGateCondType
{
	[OriginalName("TearlessGateCondType_None")]
	TearlessGateCondType_None,
	[OriginalName("TearlessGateCondType_MonsterDead")]
	TearlessGateCondType_MonsterDead,
	[OriginalName("TearlessGateCondType_MonsterHpPercentCompare")]
	TearlessGateCondType_MonsterHpPercentCompare,
	[OriginalName("TearlessGateCondType_MonsterSignCompare")]
	TearlessGateCondType_MonsterSignCompare,
	[OriginalName("TearlessGateCondType_ItemGroup")]
	TearlessGateCondType_ItemGroup,
	[OriginalName("TearlessGateCondType_MonsterDeadCountCompare")]
	TearlessGateCondType_MonsterDeadCountCompare,
	[OriginalName("TearlessGateCondType_MonsterCountCompare")]
	TearlessGateCondType_MonsterCountCompare,
	[OriginalName("TearlessGateCondType_DamageSign")]
	TearlessGateCondType_DamageSign,
	[OriginalName("TearlessGateCondType_DamageFlag")]
	TearlessGateCondType_DamageFlag,
	[OriginalName("TearlessGateCondType_ItemType")]
	TearlessGateCondType_ItemType,
	[OriginalName("TearlessGateCondType_ExistSignRestrained")]
	TearlessGateCondType_ExistSignRestrained,
	[OriginalName("TearlessGateCondType_FaBaoId")]
	TearlessGateCondType_FaBaoId,
	[OriginalName("TearlessGateCondType_MonsterType")]
	TearlessGateCondType_MonsterType,
	[OriginalName("TearlessGateCondType_FishCoinCount")]
	TearlessGateCondType_FishCoinCount
}
