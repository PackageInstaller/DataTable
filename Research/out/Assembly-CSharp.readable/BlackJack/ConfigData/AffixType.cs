using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum AffixType
{
	[OriginalName("AffixType_None")]
	AffixType_None,
	[OriginalName("AffixType_EventTrigger")]
	AffixType_EventTrigger,
	[OriginalName("AffixType_Buff")]
	AffixType_Buff
}
