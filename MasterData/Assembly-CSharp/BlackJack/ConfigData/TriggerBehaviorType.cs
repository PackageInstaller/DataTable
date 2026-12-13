using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum TriggerBehaviorType
{
	[OriginalName("TriggerBehaviorType_Talent")]
	TriggerBehaviorType_Talent,
	[OriginalName("TriggerBehaviorType_Skill")]
	TriggerBehaviorType_Skill,
	[OriginalName("TriggerBehaviorType_Soul")]
	TriggerBehaviorType_Soul,
	[OriginalName("TriggerBehaviorType_Trinket")]
	TriggerBehaviorType_Trinket,
	[OriginalName("TriggerBehaviorType_None")]
	TriggerBehaviorType_None,
	[OriginalName("TriggerBehaviorType_DivineWeapon")]
	TriggerBehaviorType_DivineWeapon
}
