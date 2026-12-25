using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum SouShenCardType
{
	[OriginalName("SouShenCardType_None")]
	SouShenCardType_None,
	[OriginalName("SouShenCardType_Character")]
	SouShenCardType_Character,
	[OriginalName("SouShenCardType_Monster")]
	SouShenCardType_Monster,
	[OriginalName("SouShenCardType_Spell")]
	SouShenCardType_Spell
}
