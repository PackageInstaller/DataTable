using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum TearlessGateItemEffectType
{
	[OriginalName("TearlessGateItemEffectType_None")]
	TearlessGateItemEffectType_None,
	[OriginalName("TearlessGateItemEffectType_Damage")]
	TearlessGateItemEffectType_Damage,
	[OriginalName("TearlessGateItemEffectType_Event")]
	TearlessGateItemEffectType_Event,
	[OriginalName("TearlessGateItemEffectType_Buf")]
	TearlessGateItemEffectType_Buf,
	[OriginalName("TearlessGateItemEffectType_Assist")]
	TearlessGateItemEffectType_Assist,
	[OriginalName("TearlessGateItemEffectType_AssistGroup")]
	TearlessGateItemEffectType_AssistGroup,
	[OriginalName("TearlessGateItemEffectType_RandomDamage")]
	TearlessGateItemEffectType_RandomDamage
}
