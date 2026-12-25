using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum BuddhaAffixType
{
	[OriginalName("BuddhaAffixType_Unknow")]
	BuddhaAffixType_Unknow,
	[OriginalName("BuddhaAffixType_EventTrigger")]
	BuddhaAffixType_EventTrigger,
	[OriginalName("BuddhaAffixType_Buff")]
	BuddhaAffixType_Buff
}
