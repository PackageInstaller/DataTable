using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum WebActivityEventId
{
	[OriginalName("WebActivityEventId_Unknow")]
	WebActivityEventId_Unknow = 0,
	[OriginalName("WebActivityEventId_FinishCreateLife")]
	WebActivityEventId_FinishCreateLife = 1,
	[OriginalName("WebActivityEventId_FinishSpiritLight")]
	WebActivityEventId_FinishSpiritLight = 2,
	[OriginalName("WebActivityEventId_FinishArrestWarrant")]
	WebActivityEventId_FinishArrestWarrant = 3,
	[OriginalName("WebActivityEventId_FinishMountain")]
	WebActivityEventId_FinishMountain = 4,
	[OriginalName("WebActivityEventId_FinishRift")]
	WebActivityEventId_FinishRift = 5,
	[OriginalName("WebActivityEventId_FinishScenario")]
	WebActivityEventId_FinishScenario = 6,
	[OriginalName("WebActivityEventId_FinishHalloween")]
	WebActivityEventId_FinishHalloween = 7,
	[OriginalName("WebActivityEventId_FinishFortuitous")]
	WebActivityEventId_FinishFortuitous = 8,
	[OriginalName("WebActivityEventId_FinishDelegateMission")]
	WebActivityEventId_FinishDelegateMission = 9,
	[OriginalName("WebActivityEventId_FinishExpedit")]
	WebActivityEventId_FinishExpedit = 10,
	[OriginalName("WebActivityEventId_JoinArena")]
	WebActivityEventId_JoinArena = 11,
	[OriginalName("WebActivityEventId_ShareCharacterSelect")]
	WebActivityEventId_ShareCharacterSelect = 15,
	[OriginalName("WebActivityEventId_SharePictureAlbum")]
	WebActivityEventId_SharePictureAlbum = 16,
	[OriginalName("WebActivityEventId_ShareLoginActivityPanel")]
	WebActivityEventId_ShareLoginActivityPanel = 17,
	[OriginalName("WebActivityEventId_ShareCharacterStarGroup")]
	WebActivityEventId_ShareCharacterStarGroup = 18,
	[OriginalName("WebActivityEventId_PlayerLogin")]
	WebActivityEventId_PlayerLogin = 20,
	[OriginalName("WebActivityEventId_FinishAllDailyMission")]
	WebActivityEventId_FinishAllDailyMission = 21,
	[OriginalName("WebActivityEventId_EnergyDailyMission")]
	WebActivityEventId_EnergyDailyMission = 22,
	[OriginalName("WebActivityEventId_CharacterSelect")]
	WebActivityEventId_CharacterSelect = 23,
	[OriginalName("WebActivityEventId_SoulStoneSelect")]
	WebActivityEventId_SoulStoneSelect = 24,
	[OriginalName("WebActivityEventId_ConsumeCrystal")]
	WebActivityEventId_ConsumeCrystal = 25,
	[OriginalName("WebActivityEventId_ConsumeGold")]
	WebActivityEventId_ConsumeGold = 26,
	[OriginalName("WebActivityEventId_ConsumeHeavenDust")]
	WebActivityEventId_ConsumeHeavenDust = 27,
	[OriginalName("WebActivityEventId_ConsumeEnergy")]
	WebActivityEventId_ConsumeEnergy = 28,
	[OriginalName("WebActivityEventId_ConsumeWakan")]
	WebActivityEventId_ConsumeWakan = 29,
	[OriginalName("WebActivityEventId_ConsumeReputation")]
	WebActivityEventId_ConsumeReputation = 30,
	[OriginalName("WebActivityEventId_ConsumeHonor")]
	WebActivityEventId_ConsumeHonor = 31,
	[OriginalName("WebActivityEventId_BuyEnergy")]
	WebActivityEventId_BuyEnergy = 32,
	[OriginalName("WebActivityEventId_SoulLevelUp")]
	WebActivityEventId_SoulLevelUp = 33,
	[OriginalName("WebActivityEventId_WeaponEnhance")]
	WebActivityEventId_WeaponEnhance = 34,
	[OriginalName("WebActivityEventId_EquipEnhantment")]
	WebActivityEventId_EquipEnhantment = 35,
	[OriginalName("WebActivityEventId_EquipEnhance")]
	WebActivityEventId_EquipEnhance = 36,
	[OriginalName("WebActivityEventId_StargazingStepLevelUp")]
	WebActivityEventId_StargazingStepLevelUp = 37,
	[OriginalName("WebActivityEventId_ItemCompose")]
	WebActivityEventId_ItemCompose = 38,
	[OriginalName("WebActivityEventId_BuyItemFromBlackMarket")]
	WebActivityEventId_BuyItemFromBlackMarket = 39,
	[OriginalName("WebActivityEventId_BuyItemFromGuild")]
	WebActivityEventId_BuyItemFromGuild = 40,
	[OriginalName("WebActivityEventId_BuyItemFromMixed")]
	WebActivityEventId_BuyItemFromMixed = 41,
	[OriginalName("WebActivityEventId_PlayerLevelUp")]
	WebActivityEventId_PlayerLevelUp = 42,
	[OriginalName("WebActivityEventId_Recharge")]
	WebActivityEventId_Recharge = 43,
	[OriginalName("WebActivityEventId_FinishExpInstance")]
	WebActivityEventId_FinishExpInstance = 44,
	[OriginalName("WebActivityEventId_FinishUnrealSea")]
	WebActivityEventId_FinishUnrealSea = 45,
	[OriginalName("WebActivityEventId_UseItemEnergyFish")]
	WebActivityEventId_UseItemEnergyFish = 46,
	[OriginalName("WebActivityEventId_SendFriendInvite")]
	WebActivityEventId_SendFriendInvite = 47,
	[OriginalName("WebActivityEventId_ShrineTribute")]
	WebActivityEventId_ShrineTribute = 48,
	[OriginalName("WebActivityEventId_FinishCharFragmentDelegateMission")]
	WebActivityEventId_FinishCharFragmentDelegateMission = 49,
	[OriginalName("WebActivityEventId_GetStageHideItem")]
	WebActivityEventId_GetStageHideItem = 50,
	[OriginalName("WebActivityEventId_FinishJiuruTower")]
	WebActivityEventId_FinishJiuruTower = 51,
	[OriginalName("WebActivityEventId_GuildAssist")]
	WebActivityEventId_GuildAssist = 52,
	[OriginalName("WebActivityEventId_GuildAssistCooperate")]
	WebActivityEventId_GuildAssistCooperate = 53,
	[OriginalName("WebActivityEventId_GuildGetMissionReward")]
	WebActivityEventId_GuildGetMissionReward = 57,
	[OriginalName("WebActivityEventId_TeamBattle")]
	WebActivityEventId_TeamBattle = 58,
	[OriginalName("WebActivityEventId_ArenaBattle")]
	WebActivityEventId_ArenaBattle = 59,
	[OriginalName("WebActivityEventId_FriendGiveReputation")]
	WebActivityEventId_FriendGiveReputation = 60,
	[OriginalName("WebActivityEventId_FriendReceiveEnergy")]
	WebActivityEventId_FriendReceiveEnergy = 61,
	[OriginalName("WebActivityEventId_HomeFarm")]
	WebActivityEventId_HomeFarm = 62,
	[OriginalName("WebActivityEventId_HomeCooking")]
	WebActivityEventId_HomeCooking = 63,
	[OriginalName("WebActivityEventId_HomeTour")]
	WebActivityEventId_HomeTour = 64,
	[OriginalName("WebActivityEventId_HomeBuildingUpgrade")]
	WebActivityEventId_HomeBuildingUpgrade = 65,
	[OriginalName("WebActivityEventId_HomeMusicGame")]
	WebActivityEventId_HomeMusicGame = 66,
	[OriginalName("WebActivityEventId_ConsumeHomeCoin")]
	WebActivityEventId_ConsumeHomeCoin = 67,
	[OriginalName("WebActivityEventId_ConsumeJourneyCoin")]
	WebActivityEventId_ConsumeJourneyCoin = 68,
	[OriginalName("WebActivityEventId_HomeStore")]
	WebActivityEventId_HomeStore = 69,
	[OriginalName("WebActivityEventId_GuildBattleGetScore")]
	WebActivityEventId_GuildBattleGetScore = 70,
	[OriginalName("WebActivityEventId_GuildBattleReputation")]
	WebActivityEventId_GuildBattleReputation = 71,
	[OriginalName("WebActivityEventId_GuildBattlePve")]
	WebActivityEventId_GuildBattlePve = 72,
	[OriginalName("WebActivityEventId_GuildBattleAttackFormation")]
	WebActivityEventId_GuildBattleAttackFormation = 73,
	[OriginalName("WebActivityEventId_BaoQingTian")]
	WebActivityEventId_BaoQingTian = 74,
	[OriginalName("WebActivityEventId_FinishBattleWithFriendAid")]
	WebActivityEventId_FinishBattleWithFriendAid = 75,
	[OriginalName("WebActivityEventId_GetReputationWithFriendAid")]
	WebActivityEventId_GetReputationWithFriendAid = 76,
	[OriginalName("WebActivityEventId_SetFriendAidCharacter")]
	WebActivityEventId_SetFriendAidCharacter = 77,
	[OriginalName("WebActivityEventId_DunHuangMuralShare")]
	WebActivityEventId_DunHuangMuralShare = 78,
	[OriginalName("WebActivityEventId_TearlessGateConsumeFishCoin")]
	WebActivityEventId_TearlessGateConsumeFishCoin = 79,
	[OriginalName("WebActivityEventId_TearlessGateGetCoin")]
	WebActivityEventId_TearlessGateGetCoin = 80,
	[OriginalName("WebActivityEventId_TearlessGateGetTalentCoin")]
	WebActivityEventId_TearlessGateGetTalentCoin = 81,
	[OriginalName("WebActivityEventId_TearlessGateKillMonster")]
	WebActivityEventId_TearlessGateKillMonster = 82,
	[OriginalName("WebActivityEventId_TearlessGateFinishGame")]
	WebActivityEventId_TearlessGateFinishGame = 83,
	[OriginalName("WebActivityEventId_TianDiZhanJiHistoryMaxScore")]
	WebActivityEventId_TianDiZhanJiHistoryMaxScore = 84,
	[OriginalName("WebActivityEventId_CompleteRiftAchievement")]
	WebActivityEventId_CompleteRiftAchievement = 85,
	[OriginalName("WebActivityEventId_FinishRiftSection")]
	WebActivityEventId_FinishRiftSection = 86,
	[OriginalName("WebActivityEventId_GetDailyMissionScore")]
	WebActivityEventId_GetDailyMissionScore = 87,
	[OriginalName("WebActivityEventId_DailyMissionScoreReachHundred")]
	WebActivityEventId_DailyMissionScoreReachHundred = 88,
	[OriginalName("WebActivityEventId_FinishRiftReview")]
	WebActivityEventId_FinishRiftReview = 89,
	[OriginalName("WebActivityEventId_CompleteRiftReviewAchievement")]
	WebActivityEventId_CompleteRiftReviewAchievement = 90,
	[OriginalName("WebActivityEventId_ConsumeOldWorldCoin2")]
	WebActivityEventId_ConsumeOldWorldCoin2 = 91,
	[OriginalName("WebActivityEventId_GetOldWorldCoin2WithFriendAid")]
	WebActivityEventId_GetOldWorldCoin2WithFriendAid = 92
}
