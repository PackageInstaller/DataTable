using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum StaticActorPoolFilterType
{
	[OriginalName("StaticActorPoolFilterType_Default")]
	StaticActorPoolFilterType_Default,
	[OriginalName("StaticActorPoolFilterType_IncludeCharIds")]
	StaticActorPoolFilterType_IncludeCharIds,
	[OriginalName("StaticActorPoolFilterType_ExcludeCharIds")]
	StaticActorPoolFilterType_ExcludeCharIds
}
