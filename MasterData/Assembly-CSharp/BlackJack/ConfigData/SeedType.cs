using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum SeedType
{
	[OriginalName("SeedType_None")]
	SeedType_None,
	[OriginalName("SeedType_Vine")]
	SeedType_Vine,
	[OriginalName("SeedType_Root")]
	SeedType_Root,
	[OriginalName("SeedType_Tree")]
	SeedType_Tree
}
