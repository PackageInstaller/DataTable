using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum JiuruAffixEffectTarget
{
	[OriginalName("JiuruAffixEffectTarget_None")]
	JiuruAffixEffectTarget_None,
	[OriginalName("JiuruAffixEffectTarget_Side")]
	JiuruAffixEffectTarget_Side,
	[OriginalName("JiuruAffixEffectTarget_Enemy")]
	JiuruAffixEffectTarget_Enemy,
	[OriginalName("JiuruAffixEffectTarget_Both")]
	JiuruAffixEffectTarget_Both
}
