using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum GuildTaskType
{
	[OriginalName("GuildTaskType_Unknow")]
	GuildTaskType_Unknow,
	[OriginalName("GuildTaskType_Origin")]
	GuildTaskType_Origin,
	[OriginalName("GuildTaskType_Expedition")]
	GuildTaskType_Expedition
}
