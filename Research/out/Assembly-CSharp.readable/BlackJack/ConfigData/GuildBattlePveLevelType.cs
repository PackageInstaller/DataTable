using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum GuildBattlePveLevelType
{
	[OriginalName("GuildBattlePveLevelType_Unknow")]
	GuildBattlePveLevelType_Unknow,
	[OriginalName("GuildBattlePveLevelType_Monster")]
	GuildBattlePveLevelType_Monster,
	[OriginalName("GuildBattlePveLevelType_Hero")]
	GuildBattlePveLevelType_Hero
}
