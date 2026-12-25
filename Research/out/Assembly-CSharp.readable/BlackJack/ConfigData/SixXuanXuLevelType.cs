using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum SixXuanXuLevelType
{
	[OriginalName("SixXuanXuLevelType_Unknow")]
	SixXuanXuLevelType_Unknow,
	[OriginalName("SixXuanXuLevelType_Small")]
	SixXuanXuLevelType_Small,
	[OriginalName("SixXuanXuLevelType_Big")]
	SixXuanXuLevelType_Big,
	[OriginalName("SixXuanXuLevelType_ChallengeSingle")]
	SixXuanXuLevelType_ChallengeSingle,
	[OriginalName("SixXuanXuLevelType_ChallengeAOE")]
	SixXuanXuLevelType_ChallengeAOE
}
