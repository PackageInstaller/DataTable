using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum ActivityType
{
	[OriginalName("ActivityType_Unknow")]
	ActivityType_Unknow,
	[OriginalName("ActivityType_Fresh")]
	ActivityType_Fresh,
	[OriginalName("ActivityType_SpringFestivalPrayer")]
	ActivityType_SpringFestivalPrayer,
	[OriginalName("ActivityType_SpringFestivalMakeMoney")]
	ActivityType_SpringFestivalMakeMoney,
	[OriginalName("ActivityType_SpringFestivalLionDance")]
	ActivityType_SpringFestivalLionDance,
	[OriginalName("ActivityType_GuildConvene")]
	ActivityType_GuildConvene,
	[OriginalName("ActivityType_BackFlow")]
	ActivityType_BackFlow,
	[OriginalName("ActivityType_NoviceLevelMission")]
	ActivityType_NoviceLevelMission
}
