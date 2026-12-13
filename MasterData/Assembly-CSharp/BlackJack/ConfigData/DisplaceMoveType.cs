using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum DisplaceMoveType
{
	[OriginalName("DisplaceMoveType_None")]
	DisplaceMoveType_None,
	[OriginalName("DisplaceMoveType_Teleport")]
	DisplaceMoveType_Teleport,
	[OriginalName("DisplaceMoveType_Exchange")]
	DisplaceMoveType_Exchange,
	[OriginalName("DisplaceMoveType_Jump")]
	DisplaceMoveType_Jump
}
