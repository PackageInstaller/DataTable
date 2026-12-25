using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum CollectedEffectType
{
	[OriginalName("CollectedEffectType_Unknow")]
	CollectedEffectType_Unknow,
	[OriginalName("CollectedEffectType_Exp")]
	CollectedEffectType_Exp,
	[OriginalName("CollectedEffectType_Buff_A")]
	CollectedEffectType_Buff_A,
	[OriginalName("CollectedEffectType_Buff_B")]
	CollectedEffectType_Buff_B,
	[OriginalName("CollectedEffectType_Buff_C")]
	CollectedEffectType_Buff_C,
	[OriginalName("CollectedEffectType_Buff_D")]
	CollectedEffectType_Buff_D
}
