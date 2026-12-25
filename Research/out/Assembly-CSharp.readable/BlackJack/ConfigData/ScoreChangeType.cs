using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum ScoreChangeType
{
	[OriginalName("ScoreChangeType_None")]
	ScoreChangeType_None,
	[OriginalName("ScoreChangeType_Attack")]
	ScoreChangeType_Attack,
	[OriginalName("ScoreChangeType_Defence")]
	ScoreChangeType_Defence,
	[OriginalName("ScoreChangeType_WeekRefresh")]
	ScoreChangeType_WeekRefresh,
	[OriginalName("ScoreChangeType_SeaonRefresh")]
	ScoreChangeType_SeaonRefresh,
	[OriginalName("ScoreChangeType_GMCommand")]
	ScoreChangeType_GMCommand,
	[OriginalName("ScoreChangeType_BossChallengeBattleFinish")]
	ScoreChangeType_BossChallengeBattleFinish,
	[OriginalName("ScoreChangeType_BossChallengeNodeReset")]
	ScoreChangeType_BossChallengeNodeReset,
	[OriginalName("ScoreChangeType_WordsAuspiciousConfirmWord")]
	ScoreChangeType_WordsAuspiciousConfirmWord,
	[OriginalName("ScoreChangeType_WordsAuspiciousGiveWord")]
	ScoreChangeType_WordsAuspiciousGiveWord,
	[OriginalName("ScoreChangeType_WordsAuspiciousFillCouplets")]
	ScoreChangeType_WordsAuspiciousFillCouplets
}
