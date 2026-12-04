using Google.Protobuf.Reflection;

namespace ProtoObject;

public enum USER_MATCH_STATE
{
	[OriginalName("MATCH_NONE")]
	MatchNone,
	[OriginalName("MATCH_PREPARE")]
	MatchPrepare,
	[OriginalName("USER_MATCHING")]
	UserMatching,
	[OriginalName("MATCHED_BATTLE_USER_FIGHTING")]
	MatchedBattleUserFighting
}
