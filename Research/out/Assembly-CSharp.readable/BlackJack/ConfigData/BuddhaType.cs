using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum BuddhaType
{
	[OriginalName("BuddhaType_Unknow")]
	BuddhaType_Unknow,
	[OriginalName("BuddhaType_Activity")]
	BuddhaType_Activity,
	[OriginalName("BuddhaType_Normal")]
	BuddhaType_Normal
}
