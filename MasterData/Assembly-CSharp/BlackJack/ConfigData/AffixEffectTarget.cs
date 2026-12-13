using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum AffixEffectTarget
{
	[OriginalName("AffixEffectTarget_None")]
	AffixEffectTarget_None,
	[OriginalName("AffixEffectTarget_Side")]
	AffixEffectTarget_Side,
	[OriginalName("AffixEffectTarget_Enemy")]
	AffixEffectTarget_Enemy,
	[OriginalName("AffixEffectTarget_Both")]
	AffixEffectTarget_Both
}
