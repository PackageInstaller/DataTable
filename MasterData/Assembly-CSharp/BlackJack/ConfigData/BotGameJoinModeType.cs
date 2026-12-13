using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum BotGameJoinModeType
{
	[OriginalName("BotGameJoinModeType_Unknow")]
	BotGameJoinModeType_Unknow,
	[OriginalName("BotGameJoinModeType_AbysslChallenge")]
	BotGameJoinModeType_AbysslChallenge,
	[OriginalName("BotGameJoinModeType_CliqueChallenge")]
	BotGameJoinModeType_CliqueChallenge,
	[OriginalName("BotGameJoinModeType_PeakArena")]
	BotGameJoinModeType_PeakArena,
	[OriginalName("BotGameJoinModeType_GDTribulation")]
	BotGameJoinModeType_GDTribulation,
	[OriginalName("BotGameJoinModeType_BossChallenge")]
	BotGameJoinModeType_BossChallenge,
	[OriginalName("BotGameJoinModeType_BossChallengeEx")]
	BotGameJoinModeType_BossChallengeEx,
	[OriginalName("BotGameJoinModeType_BotGame")]
	BotGameJoinModeType_BotGame,
	[OriginalName("BotGameJoinModeType_AbysslChallengeNew")]
	BotGameJoinModeType_AbysslChallengeNew
}
