using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum MajorBattleFieldInitialOwner
{
	[OriginalName("MajorBattleFieldInitialOwner_Unknow")]
	MajorBattleFieldInitialOwner_Unknow,
	[OriginalName("MajorBattleFieldInitialOwner_Neutral")]
	MajorBattleFieldInitialOwner_Neutral,
	[OriginalName("MajorBattleFieldInitialOwner_Enemy")]
	MajorBattleFieldInitialOwner_Enemy,
	[OriginalName("MajorBattleFieldInitialOwner_Player")]
	MajorBattleFieldInitialOwner_Player
}
