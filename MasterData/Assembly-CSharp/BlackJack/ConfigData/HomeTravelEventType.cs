using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum HomeTravelEventType
{
	[OriginalName("HomeTravelEventType_None")]
	HomeTravelEventType_None,
	[OriginalName("HomeTravelEventType_Normal")]
	HomeTravelEventType_Normal,
	[OriginalName("HomeTravelEventType_yao")]
	HomeTravelEventType_yao,
	[OriginalName("HomeTravelEventType_cansang")]
	HomeTravelEventType_cansang,
	[OriginalName("HomeTravelEventType_hua")]
	HomeTravelEventType_hua,
	[OriginalName("HomeTravelEventType_miaohui")]
	HomeTravelEventType_miaohui,
	[OriginalName("HomeTravelEventType_cha")]
	HomeTravelEventType_cha
}
