using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum HomeTravelEventPoolType
{
	[OriginalName("HomeTravelEventPoolType_None")]
	HomeTravelEventPoolType_None,
	[OriginalName("HomeTravelEventPoolType_Start")]
	HomeTravelEventPoolType_Start,
	[OriginalName("HomeTravelEventPoolType_Arrive")]
	HomeTravelEventPoolType_Arrive,
	[OriginalName("HomeTravelEventPoolType_Play")]
	HomeTravelEventPoolType_Play,
	[OriginalName("HomeTravelEventPoolType_End")]
	HomeTravelEventPoolType_End
}
