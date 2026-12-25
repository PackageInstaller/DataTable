using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum CardPoolUpType
{
	[OriginalName("CardPoolUpType_Normal")]
	CardPoolUpType_Normal,
	[OriginalName("CardPoolUpType_Double")]
	CardPoolUpType_Double,
	[OriginalName("CardPoolUpType_Single")]
	CardPoolUpType_Single,
	[OriginalName("CardPoolUpType_Choiceness")]
	CardPoolUpType_Choiceness,
	[OriginalName("CardPoolUpType_GuaranteeSP")]
	CardPoolUpType_GuaranteeSP
}
