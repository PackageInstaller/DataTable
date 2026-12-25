using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum MajorBattleFieldGridKind
{
	[OriginalName("MajorBattleFieldGridKind_Unknow")]
	MajorBattleFieldGridKind_Unknow,
	[OriginalName("MajorBattleFieldGridKind_HomeBase")]
	MajorBattleFieldGridKind_HomeBase,
	[OriginalName("MajorBattleFieldGridKind_EnemyBase")]
	MajorBattleFieldGridKind_EnemyBase,
	[OriginalName("MajorBattleFieldGridKind_SupplyDepot")]
	MajorBattleFieldGridKind_SupplyDepot,
	[OriginalName("MajorBattleFieldGridKind_Stronghold")]
	MajorBattleFieldGridKind_Stronghold,
	[OriginalName("MajorBattleFieldGridKind_Workshop")]
	MajorBattleFieldGridKind_Workshop,
	[OriginalName("MajorBattleFieldGridKind_Normal")]
	MajorBattleFieldGridKind_Normal,
	[OriginalName("MajorBattleFieldGridKind_Outpost")]
	MajorBattleFieldGridKind_Outpost,
	[OriginalName("MajorBattleFieldGridKind_SupplyDepotSmall")]
	MajorBattleFieldGridKind_SupplyDepotSmall
}
