using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum BuddhaAffixEffectTarget
{
	[OriginalName("BuddhaAffixEffectTarget_None")]
	BuddhaAffixEffectTarget_None,
	[OriginalName("BuddhaAffixEffectTarget_Side")]
	BuddhaAffixEffectTarget_Side,
	[OriginalName("BuddhaAffixEffectTarget_Enemy")]
	BuddhaAffixEffectTarget_Enemy,
	[OriginalName("BuddhaAffixEffectTarget_Both")]
	BuddhaAffixEffectTarget_Both
}
