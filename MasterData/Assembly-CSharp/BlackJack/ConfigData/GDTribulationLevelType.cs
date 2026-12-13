using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum GDTribulationLevelType
{
	[OriginalName("GDTribulationLevelType_Unknow")]
	GDTribulationLevelType_Unknow,
	[OriginalName("GDTribulationLevelType_Dialog")]
	GDTribulationLevelType_Dialog,
	[OriginalName("GDTribulationLevelType_NormalBattle")]
	GDTribulationLevelType_NormalBattle,
	[OriginalName("GDTribulationLevelType_ChallengeBattle")]
	GDTribulationLevelType_ChallengeBattle,
	[OriginalName("GDTribulationLevelType_BossBattle")]
	GDTribulationLevelType_BossBattle
}
