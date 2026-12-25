using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum MajorBattleFieldEventEffectType
{
	[OriginalName("MajorBattleFieldEventEffectType_Unknow")]
	MajorBattleFieldEventEffectType_Unknow = 0,
	[OriginalName("MajorBattleFieldEventEffectType_RouteChange")]
	MajorBattleFieldEventEffectType_RouteChange = 1,
	[OriginalName("MajorBattleFieldEventEffectType_EnemySpawn")]
	MajorBattleFieldEventEffectType_EnemySpawn = 2,
	[OriginalName("MajorBattleFieldEventEffectType_EnemyMove")]
	MajorBattleFieldEventEffectType_EnemyMove = 3,
	[OriginalName("MajorBattleFieldEventEffectType_GridEffectChange")]
	MajorBattleFieldEventEffectType_GridEffectChange = 4,
	[OriginalName("MajorBattleFieldEventEffectType_Dialog")]
	MajorBattleFieldEventEffectType_Dialog = 5,
	[OriginalName("MajorBattleFieldEventEffectType_SupplyChange")]
	MajorBattleFieldEventEffectType_SupplyChange = 6,
	[OriginalName("MajorBattleFieldEventEffectType_RouteModify")]
	MajorBattleFieldEventEffectType_RouteModify = 8,
	[OriginalName("MajorBattleFieldEventEffectType_GridOwnerChange")]
	MajorBattleFieldEventEffectType_GridOwnerChange = 9,
	[OriginalName("MajorBattleFieldEventEffectType_EnemyRemove")]
	MajorBattleFieldEventEffectType_EnemyRemove = 10
}
