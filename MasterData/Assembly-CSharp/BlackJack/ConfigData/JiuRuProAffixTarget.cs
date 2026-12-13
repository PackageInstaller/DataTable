using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum JiuRuProAffixTarget
{
	[OriginalName("JiuRuProAffixTarget_Unknow")]
	JiuRuProAffixTarget_Unknow,
	[OriginalName("JiuRuProAffixTarget_Side")]
	JiuRuProAffixTarget_Side,
	[OriginalName("JiuRuProAffixTarget_Enemy")]
	JiuRuProAffixTarget_Enemy,
	[OriginalName("JiuRuProAffixTarget_Both")]
	JiuRuProAffixTarget_Both
}
