using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum BattleStatCondType
{
	[OriginalName("BattleStatCondType_None")]
	BattleStatCondType_None,
	[OriginalName("BattleStatCondType_PlayerActorReachPosition")]
	BattleStatCondType_PlayerActorReachPosition,
	[OriginalName("BattleStatCondType_TeamActorDead")]
	BattleStatCondType_TeamActorDead,
	[OriginalName("BattleStatCondType_FacilitieTrigger")]
	BattleStatCondType_FacilitieTrigger
}
