using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum AffixEffectType
{
	[OriginalName("AffixEffectType_Unknow")]
	AffixEffectType_Unknow,
	[OriginalName("AffixEffectType_Common")]
	AffixEffectType_Common,
	[OriginalName("AffixEffectType_Property")]
	AffixEffectType_Property
}
