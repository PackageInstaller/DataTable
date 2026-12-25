using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum GuildTalentTreeEffectType
{
	[OriginalName("GuildTalentTreeEffectType_Unknow")]
	GuildTalentTreeEffectType_Unknow,
	[OriginalName("GuildTalentTreeEffectType_MaxTeamMember")]
	GuildTalentTreeEffectType_MaxTeamMember,
	[OriginalName("GuildTalentTreeEffectType_MaxTeam")]
	GuildTalentTreeEffectType_MaxTeam,
	[OriginalName("GuildTalentTreeEffectType_MaxDefenseTeam")]
	GuildTalentTreeEffectType_MaxDefenseTeam,
	[OriginalName("GuildTalentTreeEffectType_GuildBattleGainPercentage")]
	GuildTalentTreeEffectType_GuildBattleGainPercentage,
	[OriginalName("GuildTalentTreeEffectType_BossWipe")]
	GuildTalentTreeEffectType_BossWipe,
	[OriginalName("GuildTalentTreeEffectType_BuffEffect")]
	GuildTalentTreeEffectType_BuffEffect,
	[OriginalName("GuildTalentTreeEffectType_EventTrigger4PVE")]
	GuildTalentTreeEffectType_EventTrigger4PVE,
	[OriginalName("GuildTalentTreeEffectType_EventTrigger4AttackFormationDefender")]
	GuildTalentTreeEffectType_EventTrigger4AttackFormationDefender,
	[OriginalName("GuildTalentTreeEffectType_EventTrigger4AttackFormationAttacker")]
	GuildTalentTreeEffectType_EventTrigger4AttackFormationAttacker,
	[OriginalName("GuildTalentTreeEffectType_ShopUnlockItem")]
	GuildTalentTreeEffectType_ShopUnlockItem,
	[OriginalName("GuildTalentTreeEffectType_ShopDiscount")]
	GuildTalentTreeEffectType_ShopDiscount,
	[OriginalName("GuildTalentTreeEffectType_ExtraDrop")]
	GuildTalentTreeEffectType_ExtraDrop
}
