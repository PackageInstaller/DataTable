using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum GuildMessageId
{
	[OriginalName("GuildMessageId_Unknow")]
	GuildMessageId_Unknow,
	[OriginalName("GuildMessageId_JoinGuild")]
	GuildMessageId_JoinGuild,
	[OriginalName("GuildMessageId_QuitGuild")]
	GuildMessageId_QuitGuild,
	[OriginalName("GuildMessageId_GuildAppoint")]
	GuildMessageId_GuildAppoint,
	[OriginalName("GuildMessageId_GuildImpeach")]
	GuildMessageId_GuildImpeach,
	[OriginalName("GuildMessageId_ChairmanTransfer")]
	GuildMessageId_ChairmanTransfer,
	[OriginalName("GuildMessageId_ExpeditionBossFightStart")]
	GuildMessageId_ExpeditionBossFightStart,
	[OriginalName("GuildMessageId_ExpeditionBossRewardStart")]
	GuildMessageId_ExpeditionBossRewardStart,
	[OriginalName("GuildMessageId_GuildDisappoint")]
	GuildMessageId_GuildDisappoint
}
