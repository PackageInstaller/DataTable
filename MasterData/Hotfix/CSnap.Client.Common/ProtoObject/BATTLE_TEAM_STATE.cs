using Google.Protobuf.Reflection;

namespace ProtoObject;

public enum BATTLE_TEAM_STATE
{
	[OriginalName("WAITING_MATCH")]
	WaitingMatch,
	[OriginalName("BATTLE_MATCHING")]
	BattleMatching,
	[OriginalName("MATCHED_BATTLE_WAITING_START")]
	MatchedBattleWaitingStart,
	[OriginalName("MATCHED_BATTLE_FIGHTING")]
	MatchedBattleFighting
}
