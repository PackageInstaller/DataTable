using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum StaticActorPoolType
{
	[OriginalName("StaticActorPoolType_Player")]
	StaticActorPoolType_Player = 0,
	[OriginalName("StaticActorPoolType_PresetLevel")]
	StaticActorPoolType_PresetLevel = 1,
	[OriginalName("StaticActorPoolType_Maxed")]
	StaticActorPoolType_Maxed = 2,
	[OriginalName("StaticActorPoolType_YunShan")]
	StaticActorPoolType_YunShan = 4,
	[OriginalName("StaticActorPoolType_CustomizedCharacter")]
	StaticActorPoolType_CustomizedCharacter = 5,
	[OriginalName("StaticActorPoolType_ClimbTower")]
	StaticActorPoolType_ClimbTower = 3,
	[OriginalName("StaticActorPoolType_SelfBuildSect")]
	StaticActorPoolType_SelfBuildSect = 6,
	[OriginalName("StaticActorPoolType_EquipSeparator")]
	StaticActorPoolType_EquipSeparator = 7,
	[OriginalName("StaticActorPoolType_Mercenary")]
	StaticActorPoolType_Mercenary = 8,
	[OriginalName("StaticActorPoolType_Union")]
	StaticActorPoolType_Union = 9,
	[OriginalName("StaticActorPoolType_FengShen")]
	StaticActorPoolType_FengShen = 10,
	[OriginalName("StaticActorPoolType_RiftLevelMercenary")]
	StaticActorPoolType_RiftLevelMercenary = 11,
	[OriginalName("StaticActorPoolType_BotGame")]
	StaticActorPoolType_BotGame = 12,
	[OriginalName("StaticActorPoolType_SwordCompetitionMercenary")]
	StaticActorPoolType_SwordCompetitionMercenary = 13,
	[OriginalName("StaticActorPoolType_SkillEffectMercenary")]
	StaticActorPoolType_SkillEffectMercenary = 14,
	[OriginalName("StaticActorPoolType_BotGameReward")]
	StaticActorPoolType_BotGameReward = 15,
	[OriginalName("StaticActorPoolType_PVP")]
	StaticActorPoolType_PVP = 16,
	[OriginalName("StaticActorPoolType_TianYaoYiGe")]
	StaticActorPoolType_TianYaoYiGe = 17,
	[OriginalName("StaticActorPoolType_MajorBattleField")]
	StaticActorPoolType_MajorBattleField = 18
}
