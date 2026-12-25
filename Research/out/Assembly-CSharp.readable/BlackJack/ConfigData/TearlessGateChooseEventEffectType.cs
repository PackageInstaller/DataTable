using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum TearlessGateChooseEventEffectType
{
	[OriginalName("TearlessGateChooseEventEffectType_None")]
	TearlessGateChooseEventEffectType_None,
	[OriginalName("TearlessGateChooseEventEffectType_DoNothing")]
	TearlessGateChooseEventEffectType_DoNothing,
	[OriginalName("TearlessGateChooseEventEffectType_TriggerEvent")]
	TearlessGateChooseEventEffectType_TriggerEvent,
	[OriginalName("TearlessGateChooseEventEffectType_EnterBattle")]
	TearlessGateChooseEventEffectType_EnterBattle
}
