using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum JiuruAffixType
{
	[OriginalName("JiuruAffixType_Unknow")]
	JiuruAffixType_Unknow,
	[OriginalName("JiuruAffixType_EventTrigger")]
	JiuruAffixType_EventTrigger,
	[OriginalName("JiuruAffixType_Buff")]
	JiuruAffixType_Buff
}
