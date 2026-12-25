using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum BuddhaLevelType
{
	[OriginalName("BuddhaLevelType_Unknow")]
	BuddhaLevelType_Unknow,
	[OriginalName("BuddhaLevelType_Daily")]
	BuddhaLevelType_Daily,
	[OriginalName("BuddhaLevelType_Challenge")]
	BuddhaLevelType_Challenge
}
