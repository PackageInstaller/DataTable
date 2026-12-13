using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum ItemFunType
{
	[OriginalName("ItemFunType_None")]
	ItemFunType_None = 0,
	[OriginalName("ItemFunType_AddCharacterExp")]
	ItemFunType_AddCharacterExp = 1,
	[OriginalName("ItemFunType_TreasureBox")]
	ItemFunType_TreasureBox = 2,
	[OriginalName("ItemFunType_AddEnergy")]
	ItemFunType_AddEnergy = 3,
	[OriginalName("ItemFunType_AddCharacter")]
	ItemFunType_AddCharacter = 4,
	[OriginalName("ItemFunType_InnerPower")]
	ItemFunType_InnerPower = 5,
	[OriginalName("ItemFunType_AddWeaponExp")]
	ItemFunType_AddWeaponExp = 6,
	[OriginalName("ItemFunType_SelfSelectedBox")]
	ItemFunType_SelfSelectedBox = 7,
	[OriginalName("ItemFunType_AddPlayerExp")]
	ItemFunType_AddPlayerExp = 8,
	[OriginalName("ItemFunType_AddCampPlayerExp")]
	ItemFunType_AddCampPlayerExp = 9,
	[OriginalName("ItemFunType_AddArenaTicket")]
	ItemFunType_AddArenaTicket = 10,
	[OriginalName("ItemFunType_SelfTreasureBox")]
	ItemFunType_SelfTreasureBox = 11,
	[OriginalName("ItemFunType_AddSoulExp")]
	ItemFunType_AddSoulExp = 12,
	[OriginalName("ItemFunType_SoulFragment")]
	ItemFunType_SoulFragment = 13,
	[OriginalName("ItemFunType_InnerPowerPoint")]
	ItemFunType_InnerPowerPoint = 14,
	[OriginalName("ItemFunType_AddPet")]
	ItemFunType_AddPet = 15,
	[OriginalName("ItemFunType_DecDelegateMissionTime")]
	ItemFunType_DecDelegateMissionTime = 16,
	[OriginalName("ItemFunType_AddCharacterSkin")]
	ItemFunType_AddCharacterSkin = 17,
	[OriginalName("ItemFunType_SelfSkinBox")]
	ItemFunType_SelfSkinBox = 18,
	[OriginalName("ItemFunType_AddFrame")]
	ItemFunType_AddFrame = 19,
	[OriginalName("ItemFunType_TriggerDialog")]
	ItemFunType_TriggerDialog = 20,
	[OriginalName("ItemFunType_SoulParticle")]
	ItemFunType_SoulParticle = 21,
	[OriginalName("ItemFunType_AddBuddhaAffixPoint")]
	ItemFunType_AddBuddhaAffixPoint = 22,
	[OriginalName("ItemFunType_AddBattlePassExp")]
	ItemFunType_AddBattlePassExp = 23,
	[OriginalName("ItemFunType_ComposeRecipe")]
	ItemFunType_ComposeRecipe = 24,
	[OriginalName("ItemFunType_AddJiuruTowerLeftTimes")]
	ItemFunType_AddJiuruTowerLeftTimes = 25,
	[OriginalName("ItemFunType_AddFestiveVale")]
	ItemFunType_AddFestiveVale = 26,
	[OriginalName("ItemFunType_AddGuildConveneContribution")]
	ItemFunType_AddGuildConveneContribution = 27,
	[OriginalName("ItemFunType_AddSecretsDailyRewardTimes")]
	ItemFunType_AddSecretsDailyRewardTimes = 28,
	[OriginalName("ItemFunType_UnlockHomeMusicGameSong")]
	ItemFunType_UnlockHomeMusicGameSong = 29,
	[OriginalName("ItemFunType_UnlockHomeBGMSong")]
	ItemFunType_UnlockHomeBGMSong = 30,
	[OriginalName("ItemFunType_UnlockHomeCookingRecipes")]
	ItemFunType_UnlockHomeCookingRecipes = 31,
	[OriginalName("ItemFunType_AddAbysslChallengeSweepNum")]
	ItemFunType_AddAbysslChallengeSweepNum = 32,
	[OriginalName("ItemFunType_AddTitle")]
	ItemFunType_AddTitle = 33,
	[OriginalName("ItemFunType_AddBadge")]
	ItemFunType_AddBadge = 34,
	[OriginalName("ItemFunType_AddPrize")]
	ItemFunType_AddPrize = 35,
	[OriginalName("ItemFunType_UnlockDelegateMission")]
	ItemFunType_UnlockDelegateMission = 36,
	[OriginalName("ItemFunType_AddCliqueChallengeSweep")]
	ItemFunType_AddCliqueChallengeSweep = 37,
	[OriginalName("ItemFunType_AddYunShanGuard")]
	ItemFunType_AddYunShanGuard = 39,
	[OriginalName("ItemFunType_AddCliqueChallengeCollectTimes")]
	ItemFunType_AddCliqueChallengeCollectTimes = 38,
	[OriginalName("ItemFunType_SBSectHomePlaqueUnlock")]
	ItemFunType_SBSectHomePlaqueUnlock = 40,
	[OriginalName("ItemFunType_UnlockCamp")]
	ItemFunType_UnlockCamp = 41,
	[OriginalName("ItemFunType_GenerateHuanShouCrystal")]
	ItemFunType_GenerateHuanShouCrystal = 42,
	[OriginalName("ItemFunType_SouShenGetOrginialCard")]
	ItemFunType_SouShenGetOrginialCard = 43,
	[OriginalName("ItemFunType_InnerPowerExclusiveMaterial")]
	ItemFunType_InnerPowerExclusiveMaterial = 44,
	[OriginalName("ItemFunType_DivineWeaponExclusiveMaterial")]
	ItemFunType_DivineWeaponExclusiveMaterial = 45,
	[OriginalName("ItemFunType_InnerForceExclusiveMaterial")]
	ItemFunType_InnerForceExclusiveMaterial = 46,
	[OriginalName("ItemFunType_ArcaneSkillExclusiveMaterial")]
	ItemFunType_ArcaneSkillExclusiveMaterial = 47,
	[OriginalName("ItemFunType_StarCrystalUpExclusiveMaterial")]
	ItemFunType_StarCrystalUpExclusiveMaterial = 48,
	[OriginalName("ItemFunType_UnlockKillEffectSkin")]
	ItemFunType_UnlockKillEffectSkin = 49,
	[OriginalName("ItemFunType_UnlockHeadIcon")]
	ItemFunType_UnlockHeadIcon = 50,
	[OriginalName("ItemFunType_BPWeekTaskAddExp")]
	ItemFunType_BPWeekTaskAddExp = 51,
	[OriginalName("ItemFunType_AddSkillEffect")]
	ItemFunType_AddSkillEffect = 52,
	[OriginalName("ItemFunType_TianYaoYiGetGetItemPackage")]
	ItemFunType_TianYaoYiGetGetItemPackage = 53,
	[OriginalName("ItemFunType_TianYaoYiGetHeroineStar")]
	ItemFunType_TianYaoYiGetHeroineStar = 54,
	[OriginalName("ItemFunType_TianYaoYiGetHeroineGetEnchantmentScroll")]
	ItemFunType_TianYaoYiGetHeroineGetEnchantmentScroll = 55,
	[OriginalName("ItemFunType_AddArenaExp")]
	ItemFunType_AddArenaExp = 56
}
