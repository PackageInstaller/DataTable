using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum SouShenCardCustomConfigDataType
{
	[OriginalName("SouShenCardCustomConfigDataType_None")]
	SouShenCardCustomConfigDataType_None,
	[OriginalName("SouShenCardCustomConfigDataType_InitCost")]
	SouShenCardCustomConfigDataType_InitCost,
	[OriginalName("SouShenCardCustomConfigDataType_DrawCardCount")]
	SouShenCardCustomConfigDataType_DrawCardCount
}
