using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum HomeSeedEventType
{
	[OriginalName("HomeSeedEventType_None")]
	HomeSeedEventType_None,
	[OriginalName("HomeSeedEventType_Water")]
	HomeSeedEventType_Water,
	[OriginalName("HomeSeedEventType_Fertilizer")]
	HomeSeedEventType_Fertilizer,
	[OriginalName("HomeSeedEventType_Disinsection")]
	HomeSeedEventType_Disinsection,
	[OriginalName("HomeSeedEventType_Cut")]
	HomeSeedEventType_Cut
}
