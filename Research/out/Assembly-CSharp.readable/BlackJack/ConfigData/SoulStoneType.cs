using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum SoulStoneType
{
	[OriginalName("SoulStoneType_None")]
	SoulStoneType_None,
	[OriginalName("SoulStoneType_Heaven")]
	SoulStoneType_Heaven,
	[OriginalName("SoulStoneType_Earth")]
	SoulStoneType_Earth,
	[OriginalName("SoulStoneType_Desolate")]
	SoulStoneType_Desolate,
	[OriginalName("SoulStoneType_Random")]
	SoulStoneType_Random
}
