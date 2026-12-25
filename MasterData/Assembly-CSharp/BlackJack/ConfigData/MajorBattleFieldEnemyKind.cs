using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum MajorBattleFieldEnemyKind
{
	[OriginalName("MajorBattleFieldEnemyKind_Unknow")]
	MajorBattleFieldEnemyKind_Unknow,
	[OriginalName("MajorBattleFieldEnemyKind_Elite")]
	MajorBattleFieldEnemyKind_Elite,
	[OriginalName("MajorBattleFieldEnemyKind_Boss")]
	MajorBattleFieldEnemyKind_Boss
}
