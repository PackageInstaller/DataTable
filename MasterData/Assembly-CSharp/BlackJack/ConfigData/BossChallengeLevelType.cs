using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum BossChallengeLevelType
{
	[OriginalName("BossChallengeLevelType_Easy")]
	BossChallengeLevelType_Easy,
	[OriginalName("BossChallengeLevelType_Normal")]
	BossChallengeLevelType_Normal,
	[OriginalName("BossChallengeLevelType_Hard")]
	BossChallengeLevelType_Hard,
	[OriginalName("BossChallengeLevelType_VeryHard")]
	BossChallengeLevelType_VeryHard
}
