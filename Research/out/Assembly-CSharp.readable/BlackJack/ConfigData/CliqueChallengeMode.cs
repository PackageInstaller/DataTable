using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum CliqueChallengeMode
{
	[OriginalName("CliqueChallengeMode_Unknow")]
	CliqueChallengeMode_Unknow,
	[OriginalName("CliqueChallengeMode_Normal")]
	CliqueChallengeMode_Normal,
	[OriginalName("CliqueChallengeMode_Challenge")]
	CliqueChallengeMode_Challenge,
	[OriginalName("CliqueChallengeMode_Infinity")]
	CliqueChallengeMode_Infinity
}
