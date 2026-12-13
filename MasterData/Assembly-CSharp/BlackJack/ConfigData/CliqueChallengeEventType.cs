using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum CliqueChallengeEventType
{
	[OriginalName("CliqueChallengeEventType_Unknow")]
	CliqueChallengeEventType_Unknow,
	[OriginalName("CliqueChallengeEventType_Buff")]
	CliqueChallengeEventType_Buff,
	[OriginalName("CliqueChallengeEventType_Debuff")]
	CliqueChallengeEventType_Debuff,
	[OriginalName("CliqueChallengeEventType_Special")]
	CliqueChallengeEventType_Special
}
