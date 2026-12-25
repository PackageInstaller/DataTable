using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum CardPoolType
{
	[OriginalName("CardPoolType_Unknow")]
	CardPoolType_Unknow,
	[OriginalName("CardPoolType_Free")]
	CardPoolType_Free,
	[OriginalName("CardPoolType_Crystal")]
	CardPoolType_Crystal,
	[OriginalName("CardPoolType_Activity")]
	CardPoolType_Activity,
	[OriginalName("CardPoolType_Smelt")]
	CardPoolType_Smelt,
	[OriginalName("CardPoolType_Omen")]
	CardPoolType_Omen,
	[OriginalName("CardPoolType_Condition")]
	CardPoolType_Condition,
	[OriginalName("CardPoolType_BackFlow")]
	CardPoolType_BackFlow,
	[OriginalName("CardPoolType_CustomActive")]
	CardPoolType_CustomActive
}
