using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum CliqueChallengeLevelType
{
	[OriginalName("CliqueChallengeLevelType_Unknow")]
	CliqueChallengeLevelType_Unknow,
	[OriginalName("CliqueChallengeLevelType_NormalEvent")]
	CliqueChallengeLevelType_NormalEvent,
	[OriginalName("CliqueChallengeLevelType_NormalBattle")]
	CliqueChallengeLevelType_NormalBattle,
	[OriginalName("CliqueChallengeLevelType_ChallengeBattle")]
	CliqueChallengeLevelType_ChallengeBattle
}
