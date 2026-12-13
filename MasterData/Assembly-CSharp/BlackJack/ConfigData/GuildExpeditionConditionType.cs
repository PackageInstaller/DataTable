using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum GuildExpeditionConditionType
{
	[OriginalName("GuildExpeditionConditionType_Unknow")]
	GuildExpeditionConditionType_Unknow,
	[OriginalName("GuildExpeditionConditionType_Sign")]
	GuildExpeditionConditionType_Sign,
	[OriginalName("GuildExpeditionConditionType_Career")]
	GuildExpeditionConditionType_Career,
	[OriginalName("GuildExpeditionConditionType_BattlePower")]
	GuildExpeditionConditionType_BattlePower,
	[OriginalName("GuildExpeditionConditionType_SpecifiedCharacter")]
	GuildExpeditionConditionType_SpecifiedCharacter
}
