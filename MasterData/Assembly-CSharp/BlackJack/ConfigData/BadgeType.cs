using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum BadgeType
{
	[OriginalName("BadgeType_None")]
	BadgeType_None,
	[OriginalName("BadgeType_GrowUp")]
	BadgeType_GrowUp,
	[OriginalName("BadgeType_Campaign")]
	BadgeType_Campaign,
	[OriginalName("BadgeType_Arena")]
	BadgeType_Arena,
	[OriginalName("BadgeType_Collection")]
	BadgeType_Collection,
	[OriginalName("BadgeType_Activity")]
	BadgeType_Activity
}
