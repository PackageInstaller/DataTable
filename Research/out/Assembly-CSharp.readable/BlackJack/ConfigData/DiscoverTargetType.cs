using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum DiscoverTargetType
{
	[OriginalName("DiscoverTargetType_Default")]
	DiscoverTargetType_Default,
	[OriginalName("DiscoverTargetType_SelfCardLib")]
	DiscoverTargetType_SelfCardLib,
	[OriginalName("DiscoverTargetType_EnemyCardLib")]
	DiscoverTargetType_EnemyCardLib,
	[OriginalName("DiscoverTargetType_CareerCard")]
	DiscoverTargetType_CareerCard
}
