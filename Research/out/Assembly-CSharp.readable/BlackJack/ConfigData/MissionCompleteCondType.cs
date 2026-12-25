using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum MissionCompleteCondType
{
	[OriginalName("MissionCompleteCondType_Unknow")]
	MissionCompleteCondType_Unknow = 0,
	[OriginalName("MissionCompleteCondType_TimeOut")]
	MissionCompleteCondType_TimeOut = 1,
	[OriginalName("MissionCompleteCondType_CompleteRiftSection")]
	MissionCompleteCondType_CompleteRiftSection = 2,
	[OriginalName("MissionCompleteCondType_RiftWinTimes")]
	MissionCompleteCondType_RiftWinTimes = 3,
	[OriginalName("MissionCompleteCondType_AccRiftWinTimes")]
	MissionCompleteCondType_AccRiftWinTimes = 4,
	[OriginalName("MissionCompleteCondType_RiftChapterStarNums")]
	MissionCompleteCondType_RiftChapterStarNums = 5,
	[OriginalName("MissionCompleteCondType_CompleteRiftChapter")]
	MissionCompleteCondType_CompleteRiftChapter = 6,
	[OriginalName("MissionCompleteCondType_SelectCard")]
	MissionCompleteCondType_SelectCard = 7,
	[OriginalName("MissionCompleteCondType_AccSelectCard")]
	MissionCompleteCondType_AccSelectCard = 8,
	[OriginalName("MissionCompleteCondType_AccSelectCardRatiyCharacter")]
	MissionCompleteCondType_AccSelectCardRatiyCharacter = 9,
	[OriginalName("MissionCompleteCondType_PlayerLevel")]
	MissionCompleteCondType_PlayerLevel = 10,
	[OriginalName("MissionCompleteCondType_AccPlayerLoginDays")]
	MissionCompleteCondType_AccPlayerLoginDays = 11,
	[OriginalName("MissionCompleteCondType_ConsumeCrystal")]
	MissionCompleteCondType_ConsumeCrystal = 12,
	[OriginalName("MissionCompleteCondType_ConsumeGold")]
	MissionCompleteCondType_ConsumeGold = 13,
	[OriginalName("MissionCompleteCondType_ConsumeEnergy")]
	MissionCompleteCondType_ConsumeEnergy = 14,
	[OriginalName("MissionCompleteCondType_CrystalBuyEngeryTimes")]
	MissionCompleteCondType_CrystalBuyEngeryTimes = 15,
	[OriginalName("MissionCompleteCondType_AccConsumeCrystal")]
	MissionCompleteCondType_AccConsumeCrystal = 16,
	[OriginalName("MissionCompleteCondType_AccConsumeGold")]
	MissionCompleteCondType_AccConsumeGold = 17,
	[OriginalName("MissionCompleteCondType_AccConsumeEnergy")]
	MissionCompleteCondType_AccConsumeEnergy = 18,
	[OriginalName("MissionCompleteCondType_AccCrystalBuyEngeryTimes")]
	MissionCompleteCondType_AccCrystalBuyEngeryTimes = 19,
	[OriginalName("MissionCompleteCondType_CharacterLearnSkill")]
	MissionCompleteCondType_CharacterLearnSkill = 20,
	[OriginalName("MissionCompleteCondType_CharacterLevelNums")]
	MissionCompleteCondType_CharacterLevelNums = 21,
	[OriginalName("MissionCompleteCondType_CharacterLevel")]
	MissionCompleteCondType_CharacterLevel = 22,
	[OriginalName("MissionCompleteCondType_CharacterStarNums")]
	MissionCompleteCondType_CharacterStarNums = 23,
	[OriginalName("MissionCompleteCondType_CharacterNums")]
	MissionCompleteCondType_CharacterNums = 24,
	[OriginalName("MissionCompleteCondType_CharacterRatiyNums")]
	MissionCompleteCondType_CharacterRatiyNums = 25,
	[OriginalName("MissionCompleteCondType_CharacterRatiyCareerNums")]
	MissionCompleteCondType_CharacterRatiyCareerNums = 26,
	[OriginalName("MissionCompleteCondType_CharacterEquipEnchantmentTimes")]
	MissionCompleteCondType_CharacterEquipEnchantmentTimes = 27,
	[OriginalName("MissionCompleteCondType_CharacterEquipSectionNums")]
	MissionCompleteCondType_CharacterEquipSectionNums = 28,
	[OriginalName("MissionCompleteCondType_CharacterInnerMaxGradeNums")]
	MissionCompleteCondType_CharacterInnerMaxGradeNums = 29,
	[OriginalName("MissionCompleteCondType_CharacterStargazingNums")]
	MissionCompleteCondType_CharacterStargazingNums = 30,
	[OriginalName("MissionCompleteCondType_CharacterStargazingLevelUpTimes")]
	MissionCompleteCondType_CharacterStargazingLevelUpTimes = 31,
	[OriginalName("MissionCompleteCondType_CharacterStargazingTotalLevelNums")]
	MissionCompleteCondType_CharacterStargazingTotalLevelNums = 32,
	[OriginalName("MissionCompleteCondType_AccCharacterJoinBattle")]
	MissionCompleteCondType_AccCharacterJoinBattle = 33,
	[OriginalName("MissionCompleteCondType_CharacterUseAddExpItem")]
	MissionCompleteCondType_CharacterUseAddExpItem = 34,
	[OriginalName("MissionCompleteCondType_AccCharacterUseAddExpItem")]
	MissionCompleteCondType_AccCharacterUseAddExpItem = 35,
	[OriginalName("MissionCompleteCondType_FriendInviteNums")]
	MissionCompleteCondType_FriendInviteNums = 36,
	[OriginalName("MissionCompleteCondType_AccFriendInviteNums")]
	MissionCompleteCondType_AccFriendInviteNums = 37,
	[OriginalName("MissionCompleteCondType_FriendNums")]
	MissionCompleteCondType_FriendNums = 38,
	[OriginalName("MissionCompleteCondType_ArenaWinTimes")]
	MissionCompleteCondType_ArenaWinTimes = 39,
	[OriginalName("MissionCompleteCondType_AccArenaWinTimes")]
	MissionCompleteCondType_AccArenaWinTimes = 40,
	[OriginalName("MissionCompleteCondType_SeasonAccArenaWinTimes")]
	MissionCompleteCondType_SeasonAccArenaWinTimes = 41,
	[OriginalName("MissionCompleteCondType_AccArenaConsecutiveWin")]
	MissionCompleteCondType_AccArenaConsecutiveWin = 42,
	[OriginalName("MissionCompleteCondType_ArenaConsecutiveWin")]
	MissionCompleteCondType_ArenaConsecutiveWin = 43,
	[OriginalName("MissionCompleteCondType_CompleteAllDailyMission")]
	MissionCompleteCondType_CompleteAllDailyMission = 44,
	[OriginalName("MissionCompleteCondType_DistrictPrestigeLevelNums")]
	MissionCompleteCondType_DistrictPrestigeLevelNums = 45,
	[OriginalName("MissionCompleteCondType_BattleAchievement")]
	MissionCompleteCondType_BattleAchievement = 46,
	[OriginalName("MissionCompleteCondType_AccBattleAchievementNums")]
	MissionCompleteCondType_AccBattleAchievementNums = 47,
	[OriginalName("MissionCompleteCondType_HaveItem")]
	MissionCompleteCondType_HaveItem = 48,
	[OriginalName("MissionCompleteCondType_CompleteDelegateMission")]
	MissionCompleteCondType_CompleteDelegateMission = 49,
	[OriginalName("MissionCompleteCondType_CompleteMission")]
	MissionCompleteCondType_CompleteMission = 50,
	[OriginalName("MissionCompleteCondType_CompleteSecretsSection")]
	MissionCompleteCondType_CompleteSecretsSection = 51,
	[OriginalName("MissionCompleteCondType_CompleteCreateLifeLvSections")]
	MissionCompleteCondType_CompleteCreateLifeLvSections = 52,
	[OriginalName("MissionCompleteCondType_CompleteSpiritLvSections")]
	MissionCompleteCondType_CompleteSpiritLvSections = 53,
	[OriginalName("MissionCompleteCondType_AccArrestWarrantDefeatNums")]
	MissionCompleteCondType_AccArrestWarrantDefeatNums = 54,
	[OriginalName("MissionCompleteCondType_SecretsVictoryTimes")]
	MissionCompleteCondType_SecretsVictoryTimes = 55,
	[OriginalName("MissionCompleteCondType_WayPointEventFortuitousTimes")]
	MissionCompleteCondType_WayPointEventFortuitousTimes = 56,
	[OriginalName("MissionCompleteCondType_AccWayPointEventFortuitousTimes")]
	MissionCompleteCondType_AccWayPointEventFortuitousTimes = 57,
	[OriginalName("MissionCompleteCondType_SpecialWayPointEventFortuitousTimes")]
	MissionCompleteCondType_SpecialWayPointEventFortuitousTimes = 58,
	[OriginalName("MissionCompleteCondType_CharacterInnerGradeNums")]
	MissionCompleteCondType_CharacterInnerGradeNums = 59,
	[OriginalName("MissionCompleteCondType_CharacterInnerGrade")]
	MissionCompleteCondType_CharacterInnerGrade = 60,
	[OriginalName("MissionCompleteCondType_CharacterInnerLevelTimes")]
	MissionCompleteCondType_CharacterInnerLevelTimes = 61,
	[OriginalName("MissionCompleteCondType_CompleteDelegateMissionNums")]
	MissionCompleteCondType_CompleteDelegateMissionNums = 62,
	[OriginalName("MissionCompleteCondType_AccCompleteDelegateMissionNums")]
	MissionCompleteCondType_AccCompleteDelegateMissionNums = 63,
	[OriginalName("MissionCompleteCondType_CompleteQualityDelegateMissionNums")]
	MissionCompleteCondType_CompleteQualityDelegateMissionNums = 64,
	[OriginalName("MissionCompleteCondType_AccCompleteQualityDelegateMissionNums")]
	MissionCompleteCondType_AccCompleteQualityDelegateMissionNums = 65,
	[OriginalName("MissionCompleteCondType_DistrictPrestigeLevel")]
	MissionCompleteCondType_DistrictPrestigeLevel = 66,
	[OriginalName("MissionCompleteCondType_ArenaTimes")]
	MissionCompleteCondType_ArenaTimes = 67,
	[OriginalName("MissionCompleteCondType_AccArenaTimes")]
	MissionCompleteCondType_AccArenaTimes = 68,
	[OriginalName("MissionCompleteCondType_SeasonAccArenaTimes")]
	MissionCompleteCondType_SeasonAccArenaTimes = 69,
	[OriginalName("MissionCompleteCondType_ArenaChallengeMysteryNums")]
	MissionCompleteCondType_ArenaChallengeMysteryNums = 70,
	[OriginalName("MissionCompleteCondType_ArenaPoints")]
	MissionCompleteCondType_ArenaPoints = 71,
	[OriginalName("MissionCompleteCondType_CharacterWeaponGrade")]
	MissionCompleteCondType_CharacterWeaponGrade = 72,
	[OriginalName("MissionCompleteCondType_CharacterWeaponLevelNums")]
	MissionCompleteCondType_CharacterWeaponLevelNums = 73,
	[OriginalName("MissionCompleteCondType_CharacterWeaponGradeNums")]
	MissionCompleteCondType_CharacterWeaponGradeNums = 74,
	[OriginalName("MissionCompleteCondType_SoulStoneUpTimes")]
	MissionCompleteCondType_SoulStoneUpTimes = 75,
	[OriginalName("MissionCompleteCondType_AccSoulStoneUpTimes")]
	MissionCompleteCondType_AccSoulStoneUpTimes = 76,
	[OriginalName("MissionCompleteCondType_HaveSoulStone")]
	MissionCompleteCondType_HaveSoulStone = 77,
	[OriginalName("MissionCompleteCondType_CharacterEquipEnhanceTimes")]
	MissionCompleteCondType_CharacterEquipEnhanceTimes = 78,
	[OriginalName("MissionCompleteCondType_CharacterEquipEnchantment")]
	MissionCompleteCondType_CharacterEquipEnchantment = 79,
	[OriginalName("MissionCompleteCondType_SelectRecipeNums")]
	MissionCompleteCondType_SelectRecipeNums = 80,
	[OriginalName("MissionCompleteCondType_ComposeItemNums")]
	MissionCompleteCondType_ComposeItemNums = 81,
	[OriginalName("MissionCompleteCondType_AccSelectRecipeNums")]
	MissionCompleteCondType_AccSelectRecipeNums = 82,
	[OriginalName("MissionCompleteCondType_AccComposeItemNums")]
	MissionCompleteCondType_AccComposeItemNums = 83,
	[OriginalName("MissionCompleteCondType_AccDecomposeItemHeavenDustCount")]
	MissionCompleteCondType_AccDecomposeItemHeavenDustCount = 84,
	[OriginalName("MissionCompleteCondType_ResetSkillNums")]
	MissionCompleteCondType_ResetSkillNums = 85,
	[OriginalName("MissionCompleteCondType_CharacterAchievementPointsNums")]
	MissionCompleteCondType_CharacterAchievementPointsNums = 86,
	[OriginalName("MissionCompleteCondType_CompleteWayPointEvent")]
	MissionCompleteCondType_CompleteWayPointEvent = 87,
	[OriginalName("MissionCompleteCondType_ArenaWinTimesWithoutCareer")]
	MissionCompleteCondType_ArenaWinTimesWithoutCareer = 88,
	[OriginalName("MissionCompleteCondType_ArenaWinTimesOnlyRarity")]
	MissionCompleteCondType_ArenaWinTimesOnlyRarity = 89,
	[OriginalName("MissionCompleteCondType_ArenaWinTimesWithoutRarity")]
	MissionCompleteCondType_ArenaWinTimesWithoutRarity = 90,
	[OriginalName("MissionCompleteCondType_BattleWinWithinTurn")]
	MissionCompleteCondType_BattleWinWithinTurn = 91,
	[OriginalName("MissionCompleteCondType_JoinGuild")]
	MissionCompleteCondType_JoinGuild = 92,
	[OriginalName("MissionCompleteCondType_JoinGuildExpeditionNums")]
	MissionCompleteCondType_JoinGuildExpeditionNums = 93,
	[OriginalName("MissionCompleteCondType_GuildSharedAssistNums")]
	MissionCompleteCondType_GuildSharedAssistNums = 94,
	[OriginalName("MissionCompleteCondType_AccJoinGuildExpeditionNums")]
	MissionCompleteCondType_AccJoinGuildExpeditionNums = 95,
	[OriginalName("MissionCompleteCondType_AccGuildSharedAssistNums")]
	MissionCompleteCondType_AccGuildSharedAssistNums = 96,
	[OriginalName("MissionCompleteCondType_CompleteMountainChapterTimes")]
	MissionCompleteCondType_CompleteMountainChapterTimes = 97,
	[OriginalName("MissionCompleteCondType_CompleteCliqueMission")]
	MissionCompleteCondType_CompleteCliqueMission = 98,
	[OriginalName("MissionCompleteCondType_ComposeSeal")]
	MissionCompleteCondType_ComposeSeal = 99,
	[OriginalName("MissionCompleteCondType_HaveSeal")]
	MissionCompleteCondType_HaveSeal = 100,
	[OriginalName("MissionCompleteCondType_CompletedHalloweenNums")]
	MissionCompleteCondType_CompletedHalloweenNums = 101,
	[OriginalName("MissionCompleteCondType_CompletedHalloweenGroupNums")]
	MissionCompleteCondType_CompletedHalloweenGroupNums = 102,
	[OriginalName("MissionCompleteCondType_CharacterStarRirityNums")]
	MissionCompleteCondType_CharacterStarRirityNums = 103,
	[OriginalName("MissionCompleteCondType_TimeSection")]
	MissionCompleteCondType_TimeSection = 104,
	[OriginalName("MissionCompleteCondType_CompleteWayPointTimes")]
	MissionCompleteCondType_CompleteWayPointTimes = 105,
	[OriginalName("MissionCompleteCondType_CompleteWayPoint")]
	MissionCompleteCondType_CompleteWayPoint = 106,
	[OriginalName("MissionCompleteCondType_MoziBattleScene")]
	MissionCompleteCondType_MoziBattleScene = 107,
	[OriginalName("MissionCompleteCondType_MoziBattleGroup")]
	MissionCompleteCondType_MoziBattleGroup = 108,
	[OriginalName("MissionCompleteCondType_MoziBattleAchievement")]
	MissionCompleteCondType_MoziBattleAchievement = 109,
	[OriginalName("MissionCompleteCondType_MoziRoundTurn")]
	MissionCompleteCondType_MoziRoundTurn = 110,
	[OriginalName("MissionCompleteCondType_ArenaWinTimesWithoutActorSign")]
	MissionCompleteCondType_ArenaWinTimesWithoutActorSign = 111,
	[OriginalName("MissionCompleteCondType_AccCompleteDelegateMissionById")]
	MissionCompleteCondType_AccCompleteDelegateMissionById = 112,
	[OriginalName("MissionCompleteCondType_CompleteMissionSet")]
	MissionCompleteCondType_CompleteMissionSet = 113,
	[OriginalName("MissionCompleteCondType_CompleteOldRegionTimes")]
	MissionCompleteCondType_CompleteOldRegionTimes = 114,
	[OriginalName("MissionCompleteCondType_AccCompleteOldRegionTimes")]
	MissionCompleteCondType_AccCompleteOldRegionTimes = 115,
	[OriginalName("MissionCompleteCondType_CompletedBuddhaWithBattleTurn")]
	MissionCompleteCondType_CompletedBuddhaWithBattleTurn = 116,
	[OriginalName("MissionCompleteCondType_CompletedBuddhaWithAliveCount")]
	MissionCompleteCondType_CompletedBuddhaWithAliveCount = 117,
	[OriginalName("MissionCompleteCondType_CompletedBuddhaWithSupportAffixCount")]
	MissionCompleteCondType_CompletedBuddhaWithSupportAffixCount = 118,
	[OriginalName("MissionCompleteCondType_CompletedBuddhaWithSpecialAffix")]
	MissionCompleteCondType_CompletedBuddhaWithSpecialAffix = 119,
	[OriginalName("MissionCompleteCondType_CompletedBuddhaWithoutSpecialAffix")]
	MissionCompleteCondType_CompletedBuddhaWithoutSpecialAffix = 120,
	[OriginalName("MissionCompleteCondType_CompletedBuddhaTwoWaySpecialAffix")]
	MissionCompleteCondType_CompletedBuddhaTwoWaySpecialAffix = 121,
	[OriginalName("MissionCompleteCondType_PlayerLoginDays")]
	MissionCompleteCondType_PlayerLoginDays = 122,
	[OriginalName("MissionCompleteCondType_CharacterWeaponEnhanceNum")]
	MissionCompleteCondType_CharacterWeaponEnhanceNum = 123,
	[OriginalName("MissionCompleteCondType_CompletedDangerFortuitousNum")]
	MissionCompleteCondType_CompletedDangerFortuitousNum = 124,
	[OriginalName("MissionCompleteCondType_TributeShrineNum")]
	MissionCompleteCondType_TributeShrineNum = 125,
	[OriginalName("MissionCompleteCondType_CompleteAllDailyMissionNum")]
	MissionCompleteCondType_CompleteAllDailyMissionNum = 126,
	[OriginalName("MissionCompleteCondType_Recharge")]
	MissionCompleteCondType_Recharge = 127,
	[OriginalName("MissionCompleteCondType_BuyItemFromFixedStore")]
	MissionCompleteCondType_BuyItemFromFixedStore = 128,
	[OriginalName("MissionCompleteCondType_BattleWithTeamNum")]
	MissionCompleteCondType_BattleWithTeamNum = 129,
	[OriginalName("MissionCompleteCondType_ShareNum")]
	MissionCompleteCondType_ShareNum = 130,
	[OriginalName("MissionCompleteCondType_GetFootprint")]
	MissionCompleteCondType_GetFootprint = 131,
	[OriginalName("MissionCompleteCondType_InMonthCardValid")]
	MissionCompleteCondType_InMonthCardValid = 132,
	[OriginalName("MissionCompleteCondType_ShilipoGameLevel")]
	MissionCompleteCondType_ShilipoGameLevel = 133,
	[OriginalName("MissionCompleteCondType_SingleCharacterStar")]
	MissionCompleteCondType_SingleCharacterStar = 134,
	[OriginalName("MissionCompleteCondType_CompletePeakArenaBattle")]
	MissionCompleteCondType_CompletePeakArenaBattle = 135,
	[OriginalName("MissionCompleteCondType_KillShilipoGameMonster")]
	MissionCompleteCondType_KillShilipoGameMonster = 136,
	[OriginalName("MissionCompleteCondType_KillShilipoGameBuffMonster")]
	MissionCompleteCondType_KillShilipoGameBuffMonster = 137,
	[OriginalName("MissionCompleteCondType_ShilipoGameHighestKillNum")]
	MissionCompleteCondType_ShilipoGameHighestKillNum = 138,
	[OriginalName("MissionCompleteCondType_ShilipoGameCompletedNum")]
	MissionCompleteCondType_ShilipoGameCompletedNum = 139,
	[OriginalName("MissionCompleteCondType_CompleteMountainSeason")]
	MissionCompleteCondType_CompleteMountainSeason = 140,
	[OriginalName("MissionCompleteCondType_CompleteClimbTowerEvent")]
	MissionCompleteCondType_CompleteClimbTowerEvent = 141,
	[OriginalName("MissionCompleteCondType_FinishClimbTower")]
	MissionCompleteCondType_FinishClimbTower = 142,
	[OriginalName("MissionCompleteCondType_CompleteJiuruTowerNum")]
	MissionCompleteCondType_CompleteJiuruTowerNum = 143,
	[OriginalName("MissionCompleteCondType_CondenseStarCrystal")]
	MissionCompleteCondType_CondenseStarCrystal = 144,
	[OriginalName("MissionCompleteCondType_CompleteJiuruTowerLevel")]
	MissionCompleteCondType_CompleteJiuruTowerLevel = 145,
	[OriginalName("MissionCompleteCondType_MakeMoneyGameHighestScore")]
	MissionCompleteCondType_MakeMoneyGameHighestScore = 146,
	[OriginalName("MissionCompleteCondType_MakeMoneyGameLevel")]
	MissionCompleteCondType_MakeMoneyGameLevel = 147,
	[OriginalName("MissionCompleteCondType_MakeMoneyGameCompletedCount")]
	MissionCompleteCondType_MakeMoneyGameCompletedCount = 148,
	[OriginalName("MissionCompleteCondType_KillMakeMoneyGameMonsterSignalGame")]
	MissionCompleteCondType_KillMakeMoneyGameMonsterSignalGame = 149,
	[OriginalName("MissionCompleteCondType_KillMakeMoneyGameMonsterAllGame")]
	MissionCompleteCondType_KillMakeMoneyGameMonsterAllGame = 150,
	[OriginalName("MissionCompleteCondType_NotKillMakeMoneyGameMonster")]
	MissionCompleteCondType_NotKillMakeMoneyGameMonster = 151,
	[OriginalName("MissionCompleteCondType_CompletedLionDanceSong")]
	MissionCompleteCondType_CompletedLionDanceSong = 152,
	[OriginalName("MissionCompleteCondType_CompletedLionDanceCount")]
	MissionCompleteCondType_CompletedLionDanceCount = 153,
	[OriginalName("MissionCompleteCondType_CompletedLionDanceAllSongAllMode")]
	MissionCompleteCondType_CompletedLionDanceAllSongAllMode = 154,
	[OriginalName("MissionCompleteCondType_CompletedLionDanceSongMoreThanBatterCount")]
	MissionCompleteCondType_CompletedLionDanceSongMoreThanBatterCount = 155,
	[OriginalName("MissionCompleteCondType_CompletedLionDanceSongMoreThanBlowCount")]
	MissionCompleteCondType_CompletedLionDanceSongMoreThanBlowCount = 156,
	[OriginalName("MissionCompleteCondType_HasSkin")]
	MissionCompleteCondType_HasSkin = 157,
	[OriginalName("MissionCompleteCondType_PeakArenaGrade")]
	MissionCompleteCondType_PeakArenaGrade = 158,
	[OriginalName("MissionCompleteCondType_ConsumeCurrency")]
	MissionCompleteCondType_ConsumeCurrency = 159,
	[OriginalName("MissionCompleteCondType_CompletedHomeMusicGameSong")]
	MissionCompleteCondType_CompletedHomeMusicGameSong = 160,
	[OriginalName("MissionCompleteCondType_HomeCookingUnlockSpecialFood")]
	MissionCompleteCondType_HomeCookingUnlockSpecialFood = 161,
	[OriginalName("MissionCompleteCondType_AccHomeCookingFoodCompletedCount")]
	MissionCompleteCondType_AccHomeCookingFoodCompletedCount = 162,
	[OriginalName("MissionCompleteCondType_AccHomeCookingAllEnergyCount")]
	MissionCompleteCondType_AccHomeCookingAllEnergyCount = 163,
	[OriginalName("MissionCompleteCondType_AccHomeCookingUnlockAutoFoodCount")]
	MissionCompleteCondType_AccHomeCookingUnlockAutoFoodCount = 164,
	[OriginalName("MissionCompleteCondType_AccHomeCookingUnlockSpecialFoodCount")]
	MissionCompleteCondType_AccHomeCookingUnlockSpecialFoodCount = 165,
	[OriginalName("MissionCompleteCondType_FinishBossChallengeExNum")]
	MissionCompleteCondType_FinishBossChallengeExNum = 166,
	[OriginalName("MissionCompleteCondType_CompleteCliqueChallengeSweepNum")]
	MissionCompleteCondType_CompleteCliqueChallengeSweepNum = 167,
	[OriginalName("MissionCompleteCondType_CompleteUnrealSeaSection")]
	MissionCompleteCondType_CompleteUnrealSeaSection = 168,
	[OriginalName("MissionCompleteCondType_BattleAssistCount")]
	MissionCompleteCondType_BattleAssistCount = 169,
	[OriginalName("MissionCompleteCondType_BuyItemFromFixedStoreNums")]
	MissionCompleteCondType_BuyItemFromFixedStoreNums = 170,
	[OriginalName("MissionCompleteCondType_CharacterHomeAchievementCompletedCount")]
	MissionCompleteCondType_CharacterHomeAchievementCompletedCount = 171,
	[OriginalName("MissionCompleteCondType_HomeCharacterLevelNums")]
	MissionCompleteCondType_HomeCharacterLevelNums = 172,
	[OriginalName("MissionCompleteCondType_CharacterStargazingLevelWithBigStarNums")]
	MissionCompleteCondType_CharacterStargazingLevelWithBigStarNums = 173,
	[OriginalName("MissionCompleteCondType_GuildWarJoinCount")]
	MissionCompleteCondType_GuildWarJoinCount = 174,
	[OriginalName("MissionCompleteCondType_SoulRemakeCount")]
	MissionCompleteCondType_SoulRemakeCount = 175,
	[OriginalName("MissionCompleteCondType_SoulRedefineCount")]
	MissionCompleteCondType_SoulRedefineCount = 176,
	[OriginalName("MissionCompleteCondType_CharacterDivineWeaponLevelNums")]
	MissionCompleteCondType_CharacterDivineWeaponLevelNums = 177,
	[OriginalName("MissionCompleteCondType_CharacterDivineWeaponUnitTypeIndexNums")]
	MissionCompleteCondType_CharacterDivineWeaponUnitTypeIndexNums = 178,
	[OriginalName("MissionCompleteCondType_CharacterTotalBigStarNums")]
	MissionCompleteCondType_CharacterTotalBigStarNums = 179,
	[OriginalName("MissionCompleteCondType_StarAndRarityCharacterNum")]
	MissionCompleteCondType_StarAndRarityCharacterNum = 180,
	[OriginalName("MissionCompleteCondType_OwnEnhancedShenBingNum")]
	MissionCompleteCondType_OwnEnhancedShenBingNum = 181,
	[OriginalName("MissionCompleteCondType_TypeAndRarityEnchantmentScrollNum")]
	MissionCompleteCondType_TypeAndRarityEnchantmentScrollNum = 182,
	[OriginalName("MissionCompleteCondType_CompletedMainChapterNumb")]
	MissionCompleteCondType_CompletedMainChapterNumb = 183,
	[OriginalName("MissionCompleteCondType_TypeAndCompletdRiftChapterNumb")]
	MissionCompleteCondType_TypeAndCompletdRiftChapterNumb = 184,
	[OriginalName("MissionCompleteCondType_CompletedRiftTypeStarNumb")]
	MissionCompleteCondType_CompletedRiftTypeStarNumb = 185,
	[OriginalName("MissionCompleteCondType_CompletedRiftBattleAchieveNumb")]
	MissionCompleteCondType_CompletedRiftBattleAchieveNumb = 186,
	[OriginalName("MissionCompleteCondType_CompletedSwordCompetitionChapterNumb")]
	MissionCompleteCondType_CompletedSwordCompetitionChapterNumb = 187,
	[OriginalName("MissionCompleteCondType_TypeAndCompletedCliqueChallengeLevelNumb")]
	MissionCompleteCondType_TypeAndCompletedCliqueChallengeLevelNumb = 188,
	[OriginalName("MissionCompleteCondType_HistoryPeakArenaGrade")]
	MissionCompleteCondType_HistoryPeakArenaGrade = 189,
	[OriginalName("MissionCompleteCondType_CharacterOwnSkinNumb")]
	MissionCompleteCondType_CharacterOwnSkinNumb = 190,
	[OriginalName("MissionCompleteCondType_OwnHeadIconNumb")]
	MissionCompleteCondType_OwnHeadIconNumb = 191,
	[OriginalName("MissionCompleteCondType_OwnPetNumb")]
	MissionCompleteCondType_OwnPetNumb = 192,
	[OriginalName("MissionCompleteCondType_TypeAndCompletedAndWaitConfirmMissionNumb")]
	MissionCompleteCondType_TypeAndCompletedAndWaitConfirmMissionNumb = 193,
	[OriginalName("MissionCompleteCondType_JoinActivityNumb")]
	MissionCompleteCondType_JoinActivityNumb = 194,
	[OriginalName("MissionCompleteCondType_ActivityActiveValue")]
	MissionCompleteCondType_ActivityActiveValue = 195,
	[OriginalName("MissionCompleteCondType_PinBallMachineNum")]
	MissionCompleteCondType_PinBallMachineNum = 196,
	[OriginalName("MissionCompleteCondType_CharacterDelegateMissionNum")]
	MissionCompleteCondType_CharacterDelegateMissionNum = 197,
	[OriginalName("MissionCompleteCondType_CompleteTearlessGateEvent")]
	MissionCompleteCondType_CompleteTearlessGateEvent = 198,
	[OriginalName("MissionCompleteCondType_CompleteTearlessGateLevel")]
	MissionCompleteCondType_CompleteTearlessGateLevel = 199,
	[OriginalName("MissionCompleteCondType_CompleteTearlessGateEventTimes")]
	MissionCompleteCondType_CompleteTearlessGateEventTimes = 200,
	[OriginalName("MissionCompleteCondType_CompleteTearlessGateEventTimesSpecificType")]
	MissionCompleteCondType_CompleteTearlessGateEventTimesSpecificType = 201,
	[OriginalName("MissionCompleteCondType_CompleteTearlessGateBattleEventTimes")]
	MissionCompleteCondType_CompleteTearlessGateBattleEventTimes = 202,
	[OriginalName("MissionCompleteCondType_CompleteTearlessGateLevelTimes")]
	MissionCompleteCondType_CompleteTearlessGateLevelTimes = 203,
	[OriginalName("MissionCompleteCondType_UseTearlessGateItemTimesSpecificType")]
	MissionCompleteCondType_UseTearlessGateItemTimesSpecificType = 204,
	[OriginalName("MissionCompleteCondType_AccCatchFishCountWithType")]
	MissionCompleteCondType_AccCatchFishCountWithType = 210,
	[OriginalName("MissionCompleteCondType_FishLevelCompleteScore")]
	MissionCompleteCondType_FishLevelCompleteScore = 211,
	[OriginalName("MissionCompleteCondType_AccRefineDemonCompleteBonusOrder")]
	MissionCompleteCondType_AccRefineDemonCompleteBonusOrder = 212,
	[OriginalName("MissionCompleteCondType_RefineDemonSingleGameCompleteOrder")]
	MissionCompleteCondType_RefineDemonSingleGameCompleteOrder = 213,
	[OriginalName("MissionCompleteCondType_RefineDemonSingleGameCompleteBonusOrder")]
	MissionCompleteCondType_RefineDemonSingleGameCompleteBonusOrder = 214,
	[OriginalName("MissionCompleteCondType_RefineDemonUnlockAllMaterial")]
	MissionCompleteCondType_RefineDemonUnlockAllMaterial = 215,
	[OriginalName("MissionCompleteCondType_RefineDemonUnlockMaterial")]
	MissionCompleteCondType_RefineDemonUnlockMaterial = 216,
	[OriginalName("MissionCompleteCondType_RefineDemonCompleteCertainOrder")]
	MissionCompleteCondType_RefineDemonCompleteCertainOrder = 217,
	[OriginalName("MissionCompleteCondType_RefineDemonFinishTimes")]
	MissionCompleteCondType_RefineDemonFinishTimes = 218,
	[OriginalName("MissionCompleteCondType_CostTearlessGateItemTimes")]
	MissionCompleteCondType_CostTearlessGateItemTimes = 205,
	[OriginalName("MissionCompleteCondType_CompleteFishLevel")]
	MissionCompleteCondType_CompleteFishLevel = 206,
	[OriginalName("MissionCompleteCondType_FishTotalScore")]
	MissionCompleteCondType_FishTotalScore = 207,
	[OriginalName("MissionCompleteCondType_JoinFishLevel")]
	MissionCompleteCondType_JoinFishLevel = 208,
	[OriginalName("MissionCompleteCondType_AccCatchFishCount")]
	MissionCompleteCondType_AccCatchFishCount = 209,
	[OriginalName("MissionCompleteCondType_TearlessGateGameUsedFaBaoId")]
	MissionCompleteCondType_TearlessGateGameUsedFaBaoId = 220,
	[OriginalName("MissionCompleteCondType_RefineDemonSingleGameReachScore")]
	MissionCompleteCondType_RefineDemonSingleGameReachScore = 221,
	[OriginalName("MissionCompleteCondType_AccRefineDemonCompleteOrder")]
	MissionCompleteCondType_AccRefineDemonCompleteOrder = 222,
	[OriginalName("MissionCompleteCondType_CompleteTearlessGateLevelTimesWithFabao")]
	MissionCompleteCondType_CompleteTearlessGateLevelTimesWithFabao = 223,
	[OriginalName("MissionCompleteCondType_TearlessGateFaBaoFacultyUseItemCount")]
	MissionCompleteCondType_TearlessGateFaBaoFacultyUseItemCount = 224,
	[OriginalName("MissionCompleteCondType_TearlessGateFaBaoFacultyUseFaBaoCount")]
	MissionCompleteCondType_TearlessGateFaBaoFacultyUseFaBaoCount = 225,
	[OriginalName("MissionCompleteCondType_TearlessGateFaBaoFacultyThroughLayer")]
	MissionCompleteCondType_TearlessGateFaBaoFacultyThroughLayer = 226,
	[OriginalName("MissionCompleteCondType_TearlessGateFaBaoFacultyCompleteEvent")]
	MissionCompleteCondType_TearlessGateFaBaoFacultyCompleteEvent = 227,
	[OriginalName("MissionCompleteCondType_FriendAidUseComplete")]
	MissionCompleteCondType_FriendAidUseComplete = 228,
	[OriginalName("MissionCompleteCondType_SBSectHuanShouEnhance")]
	MissionCompleteCondType_SBSectHuanShouEnhance = 229,
	[OriginalName("MissionCompleteCondType_SBSectChallengeCount")]
	MissionCompleteCondType_SBSectChallengeCount = 230,
	[OriginalName("MissionCompleteCondType_SBSectDefendCount")]
	MissionCompleteCondType_SBSectDefendCount = 231,
	[OriginalName("MissionCompleteCondType_SBSectOrganUpgradeCount")]
	MissionCompleteCondType_SBSectOrganUpgradeCount = 232,
	[OriginalName("MissionCompleteCondType_SBSectOrganSurgeryStudy")]
	MissionCompleteCondType_SBSectOrganSurgeryStudy = 233,
	[OriginalName("MissionCompleteCondType_SBSectHasOrganCount")]
	MissionCompleteCondType_SBSectHasOrganCount = 234,
	[OriginalName("MissionCompleteCondType_CompleteHomeTravelTimes")]
	MissionCompleteCondType_CompleteHomeTravelTimes = 235,
	[OriginalName("MissionCompleteCondType_CompleteAbyssChallengeBattleTimes")]
	MissionCompleteCondType_CompleteAbyssChallengeBattleTimes = 236,
	[OriginalName("MissionCompleteCondType_SBSectHuanShouCrystalLevel")]
	MissionCompleteCondType_SBSectHuanShouCrystalLevel = 237,
	[OriginalName("MissionCompleteCondType_SBSectHasHuanShouCrystalCount")]
	MissionCompleteCondType_SBSectHasHuanShouCrystalCount = 238,
	[OriginalName("MissionCompleteCondType_SBSectChallengeSuccessCount")]
	MissionCompleteCondType_SBSectChallengeSuccessCount = 239,
	[OriginalName("MissionCompleteCondType_SBSectEmbattleTotalUseOrganCount")]
	MissionCompleteCondType_SBSectEmbattleTotalUseOrganCount = 240,
	[OriginalName("MissionCompleteCondType_SBSectSetShiFuCount")]
	MissionCompleteCondType_SBSectSetShiFuCount = 241,
	[OriginalName("MissionCompleteCondType_SBSectSetTuDiCount")]
	MissionCompleteCondType_SBSectSetTuDiCount = 242,
	[OriginalName("MissionCompleteCondType_SBSectForceHighestScore")]
	MissionCompleteCondType_SBSectForceHighestScore = 243,
	[OriginalName("MissionCompleteCondType_SBSectKillOrganAccumCount")]
	MissionCompleteCondType_SBSectKillOrganAccumCount = 244,
	[OriginalName("MissionCompleteCondType_SBSectKillCharAccumCount")]
	MissionCompleteCondType_SBSectKillCharAccumCount = 245,
	[OriginalName("MissionCompleteCondType_SBSectKillSpecialOrganCount")]
	MissionCompleteCondType_SBSectKillSpecialOrganCount = 246,
	[OriginalName("MissionCompleteCondType_SBSectBattleSuccessCount")]
	MissionCompleteCondType_SBSectBattleSuccessCount = 247,
	[OriginalName("MissionCompleteCondType_SBSectEmbattleCount")]
	MissionCompleteCondType_SBSectEmbattleCount = 248,
	[OriginalName("MissionCompleteCondType_SBSectEmbattleSingleUseOrganCount")]
	MissionCompleteCondType_SBSectEmbattleSingleUseOrganCount = 249,
	[OriginalName("MissionCompleteCondType_SBSectDefendOnlyElemCount")]
	MissionCompleteCondType_SBSectDefendOnlyElemCount = 250,
	[OriginalName("MissionCompleteCondType_SBSectDefendNoCarearCount")]
	MissionCompleteCondType_SBSectDefendNoCarearCount = 251,
	[OriginalName("MissionCompleteCondType_SBSectKillCharByOrganCount")]
	MissionCompleteCondType_SBSectKillCharByOrganCount = 252,
	[OriginalName("MissionCompleteCondType_SBSectKillBuildingCount")]
	MissionCompleteCondType_SBSectKillBuildingCount = 253,
	[OriginalName("MissionCompleteCondType_SBSectKillTrapCount")]
	MissionCompleteCondType_SBSectKillTrapCount = 254,
	[OriginalName("MissionCompleteCondType_SBSectWinWithEnemyAlive")]
	MissionCompleteCondType_SBSectWinWithEnemyAlive = 255,
	[OriginalName("MissionCompleteCondType_SBSectKillAllAndMainCity3Star")]
	MissionCompleteCondType_SBSectKillAllAndMainCity3Star = 256,
	[OriginalName("MissionCompleteCondType_SBSectKillAllAndWinLittleCity")]
	MissionCompleteCondType_SBSectKillAllAndWinLittleCity = 257,
	[OriginalName("MissionCompleteCondType_SBSectOnlyWinMainCityAnd3Star")]
	MissionCompleteCondType_SBSectOnlyWinMainCityAnd3Star = 258,
	[OriginalName("MissionCompleteCondType_SBSectOnlyWinLittleCityAnd3Star")]
	MissionCompleteCondType_SBSectOnlyWinLittleCityAnd3Star = 259,
	[OriginalName("MissionCompleteCondType_SBSectWinWithoutHuanShou")]
	MissionCompleteCondType_SBSectWinWithoutHuanShou = 260,
	[OriginalName("MissionCompleteCondType_SBSectWinAndAllCharacterAlive")]
	MissionCompleteCondType_SBSectWinAndAllCharacterAlive = 261,
	[OriginalName("MissionCompleteCondType_SBSectHuanShouCrystalEvolveTimes")]
	MissionCompleteCondType_SBSectHuanShouCrystalEvolveTimes = 262,
	[OriginalName("MissionCompleteCondType_SBSectHuanShouCrystalReforgeTimes")]
	MissionCompleteCondType_SBSectHuanShouCrystalReforgeTimes = 263,
	[OriginalName("MissionCompleteCondType_SouShenFinishExploreEvent")]
	MissionCompleteCondType_SouShenFinishExploreEvent = 264,
	[OriginalName("MissionCompleteCondType_SouShenFinishEventCount")]
	MissionCompleteCondType_SouShenFinishEventCount = 265,
	[OriginalName("MissionCompleteCondType_SoushenFinishBattleCount")]
	MissionCompleteCondType_SoushenFinishBattleCount = 266,
	[OriginalName("MissionCompleteCondType_SoushenOwnRefinerCount")]
	MissionCompleteCondType_SoushenOwnRefinerCount = 267,
	[OriginalName("MissionCompleteCondType_SoushenOwnCardGroupCount")]
	MissionCompleteCondType_SoushenOwnCardGroupCount = 268,
	[OriginalName("MissionCompleteCondType_SoushenAnyCardGroupWithCardCount")]
	MissionCompleteCondType_SoushenAnyCardGroupWithCardCount = 269,
	[OriginalName("MissionCompleteCondType_SoushenGainCardCount")]
	MissionCompleteCondType_SoushenGainCardCount = 270,
	[OriginalName("MissionCompleteCondType_SouShenFengYaoUnlockCount")]
	MissionCompleteCondType_SouShenFengYaoUnlockCount = 271,
	[OriginalName("MissionCompleteCondType_SouShenRefinerCampUnlockCount")]
	MissionCompleteCondType_SouShenRefinerCampUnlockCount = 272,
	[OriginalName("MissionCompleteCondType_SouShenGainItemCount")]
	MissionCompleteCondType_SouShenGainItemCount = 273,
	[OriginalName("MissionCompleteCondType_SoushenGainCardCount2")]
	MissionCompleteCondType_SoushenGainCardCount2 = 274,
	[OriginalName("MissionCompleteCondType_SouShenFinishExploreEvent2")]
	MissionCompleteCondType_SouShenFinishExploreEvent2 = 275,
	[OriginalName("MissionCompleteCondType_SoushenBattleKillCardAcc")]
	MissionCompleteCondType_SoushenBattleKillCardAcc = 280,
	[OriginalName("MissionCompleteCondType_SoushenBattleUseCardCountCheck")]
	MissionCompleteCondType_SoushenBattleUseCardCountCheck = 281,
	[OriginalName("MissionCompleteCondType_SoushenBattleRefinerTakeDamageCheck")]
	MissionCompleteCondType_SoushenBattleRefinerTakeDamageCheck = 282,
	[OriginalName("MissionCompleteCondType_SoushenBattleLibCardRemainCheck")]
	MissionCompleteCondType_SoushenBattleLibCardRemainCheck = 283,
	[OriginalName("MissionCompleteCondType_SoushenBattleSummonerSameTime")]
	MissionCompleteCondType_SoushenBattleSummonerSameTime = 284,
	[OriginalName("MissionCompleteCondType_SoushenBattleTeamAccBuffLevel")]
	MissionCompleteCondType_SoushenBattleTeamAccBuffLevel = 285,
	[OriginalName("MissionCompleteCondType_SoushenBattleCauseDamageTotal")]
	MissionCompleteCondType_SoushenBattleCauseDamageTotal = 286,
	[OriginalName("MissionCompleteCondType_SoushenBattleRefinerLeftHpPercentCheck")]
	MissionCompleteCondType_SoushenBattleRefinerLeftHpPercentCheck = 287,
	[OriginalName("MissionCompleteCondType_SoushenBattleRefinerKilledBy")]
	MissionCompleteCondType_SoushenBattleRefinerKilledBy = 288,
	[OriginalName("MissionCompleteCondType_SoushenBattleAbsoluteDamageCause")]
	MissionCompleteCondType_SoushenBattleAbsoluteDamageCause = 289,
	[OriginalName("MissionCompleteCondType_SoushenBattleHealCause")]
	MissionCompleteCondType_SoushenBattleHealCause = 290,
	[OriginalName("MissionCompleteCondType_SoushenBattleGuardTriggerNum")]
	MissionCompleteCondType_SoushenBattleGuardTriggerNum = 291,
	[OriginalName("MissionCompleteCondType_SoushenBattleCoDefendTriggerNum")]
	MissionCompleteCondType_SoushenBattleCoDefendTriggerNum = 292,
	[OriginalName("MissionCompleteCondType_SoushenBattleSpreadTriggerNum")]
	MissionCompleteCondType_SoushenBattleSpreadTriggerNum = 293,
	[OriginalName("MissionCompleteCondType_SoushenBattleUseSpellTimes")]
	MissionCompleteCondType_SoushenBattleUseSpellTimes = 294,
	[OriginalName("MissionCompleteCondType_SoushenBattlePlaceFacilityCount")]
	MissionCompleteCondType_SoushenBattlePlaceFacilityCount = 295,
	[OriginalName("MissionCompleteCondType_SoushenBattleBuffMaxLevel")]
	MissionCompleteCondType_SoushenBattleBuffMaxLevel = 296,
	[OriginalName("MissionCompleteCondType_SoushenBattleKillCardTotal")]
	MissionCompleteCondType_SoushenBattleKillCardTotal = 297,
	[OriginalName("MissionCompleteCondType_SoushenBattleKillCardOneTurn")]
	MissionCompleteCondType_SoushenBattleKillCardOneTurn = 298,
	[OriginalName("MissionCompleteCondType_SoushenBattleCopyCardNum")]
	MissionCompleteCondType_SoushenBattleCopyCardNum = 299,
	[OriginalName("MissionCompleteCondType_SoushenBattleRobCardNum")]
	MissionCompleteCondType_SoushenBattleRobCardNum = 300,
	[OriginalName("MissionCompleteCondType_SoushenBattleWithCardGroup")]
	MissionCompleteCondType_SoushenBattleWithCardGroup = 301,
	[OriginalName("MissionCompleteCondType_CompleteCliqueChallengeTimes")]
	MissionCompleteCondType_CompleteCliqueChallengeTimes = 302,
	[OriginalName("MissionCompleteCondType_CompleteAppointTimes")]
	MissionCompleteCondType_CompleteAppointTimes = 303,
	[OriginalName("MissionCompleteCondType_CompleteSwordCompetitionPointTimes")]
	MissionCompleteCondType_CompleteSwordCompetitionPointTimes = 304,
	[OriginalName("MissionCompleteCondType_SoushenBattleUseCardCountAcc")]
	MissionCompleteCondType_SoushenBattleUseCardCountAcc = 305,
	[OriginalName("MissionCompleteCondType_GainDailyMissionScore")]
	MissionCompleteCondType_GainDailyMissionScore = 306,
	[OriginalName("MissionCompleteCondType_CompleteMissionNumWhenWaitConfirm")]
	MissionCompleteCondType_CompleteMissionNumWhenWaitConfirm = 307,
	[OriginalName("MissionCompleteCondType_CompleteXiyouEvent")]
	MissionCompleteCondType_CompleteXiyouEvent = 308,
	[OriginalName("MissionCompleteCondType_FinishXiyouGame")]
	MissionCompleteCondType_FinishXiyouGame = 309,
	[OriginalName("MissionCompleteCondType_FinishXiyouGameWithRelic")]
	MissionCompleteCondType_FinishXiyouGameWithRelic = 310,
	[OriginalName("MissionCompleteCondType_StudyXiyouFaculty")]
	MissionCompleteCondType_StudyXiyouFaculty = 311,
	[OriginalName("MissionCompleteCondType_OpenXiyouCardPack")]
	MissionCompleteCondType_OpenXiyouCardPack = 312,
	[OriginalName("MissionCompleteCondType_UseXiyouGold")]
	MissionCompleteCondType_UseXiyouGold = 313,
	[OriginalName("MissionCompleteCondType_FinishXiyouGameLimitWayPointType")]
	MissionCompleteCondType_FinishXiyouGameLimitWayPointType = 314,
	[OriginalName("MissionCompleteCondType_FinishXiyouBattleLimitTurnCount")]
	MissionCompleteCondType_FinishXiyouBattleLimitTurnCount = 315,
	[OriginalName("MissionCompleteCondType_FinishXiyouGameLimitCardCount")]
	MissionCompleteCondType_FinishXiyouGameLimitCardCount = 316,
	[OriginalName("MissionCompleteCondType_FinishXiyouGameLimitRelicCount")]
	MissionCompleteCondType_FinishXiyouGameLimitRelicCount = 317,
	[OriginalName("MissionCompleteCondType_CompleteXiyouEvent2")]
	MissionCompleteCondType_CompleteXiyouEvent2 = 318,
	[OriginalName("MissionCompleteCondType_FinishXiyouGame2")]
	MissionCompleteCondType_FinishXiyouGame2 = 319,
	[OriginalName("MissionCompleteCondType_SouShenGuildBattle")]
	MissionCompleteCondType_SouShenGuildBattle = 320,
	[OriginalName("MissionCompleteCondType_SouShenBossBattle")]
	MissionCompleteCondType_SouShenBossBattle = 321,
	[OriginalName("MissionCompleteCondType_SouShenPVPBattle")]
	MissionCompleteCondType_SouShenPVPBattle = 322,
	[OriginalName("MissionCompleteCondType_XiyouBossBattle")]
	MissionCompleteCondType_XiyouBossBattle = 323,
	[OriginalName("MissionCompleteCondType_XiyouBattleUseCardTimes")]
	MissionCompleteCondType_XiyouBattleUseCardTimes = 324,
	[OriginalName("MissionCompleteCondType_XiyouBattleMillingCount")]
	MissionCompleteCondType_XiyouBattleMillingCount = 325,
	[OriginalName("MissionCompleteCondType_XiyouBattleUseCardInTurn")]
	MissionCompleteCondType_XiyouBattleUseCardInTurn = 326,
	[OriginalName("MissionCompleteCondType_OpenXiyouCardPack2")]
	MissionCompleteCondType_OpenXiyouCardPack2 = 327,
	[OriginalName("MissionCompleteCondType_CompleteCreateLifeSpecialLv")]
	MissionCompleteCondType_CompleteCreateLifeSpecialLv = 328,
	[OriginalName("MissionCompleteCondType_CompleteJiuruTowerSpecialLv")]
	MissionCompleteCondType_CompleteJiuruTowerSpecialLv = 329,
	[OriginalName("MissionCompleteCondType_FaBaoChallengeStarNums")]
	MissionCompleteCondType_FaBaoChallengeStarNums = 330,
	[OriginalName("MissionCompleteCondType_CompleteSpecificWorldWayPointTimes")]
	MissionCompleteCondType_CompleteSpecificWorldWayPointTimes = 331,
	[OriginalName("MissionCompleteCondType_FengShenTrainingPropReachAt")]
	MissionCompleteCondType_FengShenTrainingPropReachAt = 332,
	[OriginalName("MissionCompleteCondType_FengShenDoInstructionTimes")]
	MissionCompleteCondType_FengShenDoInstructionTimes = 333,
	[OriginalName("MissionCompleteCondType_FengShenPracticeNodeNum")]
	MissionCompleteCondType_FengShenPracticeNodeNum = 334,
	[OriginalName("MissionCompleteCondType_FengShenTrainingInstructionAt")]
	MissionCompleteCondType_FengShenTrainingInstructionAt = 335,
	[OriginalName("MissionCompleteCondType_FengShenCompleteMapEvent")]
	MissionCompleteCondType_FengShenCompleteMapEvent = 336,
	[OriginalName("MissionCompleteCondType_FengShenDynamicInstructionTimes")]
	MissionCompleteCondType_FengShenDynamicInstructionTimes = 337,
	[OriginalName("MissionCompleteCondType_PeakArenaPlusWinTimes")]
	MissionCompleteCondType_PeakArenaPlusWinTimes = 338,
	[OriginalName("MissionCompleteCondType_FengShenBattleFinish")]
	MissionCompleteCondType_FengShenBattleFinish = 339,
	[OriginalName("MissionCompleteCondType_CharacterDivineWeaponEnhance")]
	MissionCompleteCondType_CharacterDivineWeaponEnhance = 340,
	[OriginalName("MissionCompleteCondType_CharacterWeaponGradeTimes")]
	MissionCompleteCondType_CharacterWeaponGradeTimes = 341,
	[OriginalName("MissionCompleteCondType_CharacterInnerForceRefineLightNum")]
	MissionCompleteCondType_CharacterInnerForceRefineLightNum = 342,
	[OriginalName("MissionCompleteCondType_HotSpringStartGame")]
	MissionCompleteCondType_HotSpringStartGame = 343,
	[OriginalName("MissionCompleteCondType_HotSpringFinishGame")]
	MissionCompleteCondType_HotSpringFinishGame = 344,
	[OriginalName("MissionCompleteCondType_HotSpringFinishSpecifiedLevelAndScore")]
	MissionCompleteCondType_HotSpringFinishSpecifiedLevelAndScore = 345,
	[OriginalName("MissionCompleteCondType_HotSpringFinishSpecifiedLevelAndWishCount")]
	MissionCompleteCondType_HotSpringFinishSpecifiedLevelAndWishCount = 346,
	[OriginalName("MissionCompleteCondType_HotSpringTotalCollectFeeling")]
	MissionCompleteCondType_HotSpringTotalCollectFeeling = 347,
	[OriginalName("MissionCompleteCondType_HotSpringGetFeelingRoleNums")]
	MissionCompleteCondType_HotSpringGetFeelingRoleNums = 348,
	[OriginalName("MissionCompleteCondType_HotSpringGetFeelingSpecifiedRole")]
	MissionCompleteCondType_HotSpringGetFeelingSpecifiedRole = 349,
	[OriginalName("MissionCompleteCondType_HotSpringTotalFinishWishCount")]
	MissionCompleteCondType_HotSpringTotalFinishWishCount = 350,
	[OriginalName("MissionCompleteCondType_AbysslChallengeNewSweepFinish")]
	MissionCompleteCondType_AbysslChallengeNewSweepFinish = 351,
	[OriginalName("MissionCompleteCondType_ConsumeItem")]
	MissionCompleteCondType_ConsumeItem = 352,
	[OriginalName("MissionCompleteCondType_SuhunTimes")]
	MissionCompleteCondType_SuhunTimes = 353,
	[OriginalName("MissionCompleteCondType_PeakArenaPlusCompleteTimes")]
	MissionCompleteCondType_PeakArenaPlusCompleteTimes = 354,
	[OriginalName("MissionCompleteCondType_RelicBattleComplete")]
	MissionCompleteCondType_RelicBattleComplete = 355,
	[OriginalName("MissionCompleteCondType_CTriditionalStyleStatisticData")]
	MissionCompleteCondType_CTriditionalStyleStatisticData = 356,
	[OriginalName("MissionCompleteCondType_CTriditionalStyleLevelFinish")]
	MissionCompleteCondType_CTriditionalStyleLevelFinish = 357,
	[OriginalName("MissionCompleteCondType_CTriditionalStyleStatisticData2")]
	MissionCompleteCondType_CTriditionalStyleStatisticData2 = 358,
	[OriginalName("MissionCompleteCondType_PKAchieveEffectSingle")]
	MissionCompleteCondType_PKAchieveEffectSingle = 359,
	[OriginalName("MissionCompleteCondType_PKAchieveKillOrDieTotal")]
	MissionCompleteCondType_PKAchieveKillOrDieTotal = 360,
	[OriginalName("MissionCompleteCondType_PKAchieveWinTotal")]
	MissionCompleteCondType_PKAchieveWinTotal = 361,
	[OriginalName("MissionCompleteCondType_PKAchieveKillNumOneRound")]
	MissionCompleteCondType_PKAchieveKillNumOneRound = 362,
	[OriginalName("MissionCompleteCondType_PKAchieveRoundSingle")]
	MissionCompleteCondType_PKAchieveRoundSingle = 363,
	[OriginalName("MissionCompleteCondType_PKAchieveWinWhenLeftChars")]
	MissionCompleteCondType_PKAchieveWinWhenLeftChars = 364,
	[OriginalName("MissionCompleteCondType_PKAchieveWinStreak")]
	MissionCompleteCondType_PKAchieveWinStreak = 365,
	[OriginalName("MissionCompleteCondType_JiuRuProBattleFinish")]
	MissionCompleteCondType_JiuRuProBattleFinish = 366,
	[OriginalName("MissionCompleteCondType_CelebrityStoryEndingTimes")]
	MissionCompleteCondType_CelebrityStoryEndingTimes = 367,
	[OriginalName("MissionCompleteCondType_CelebrityStoryFinishEnding")]
	MissionCompleteCondType_CelebrityStoryFinishEnding = 368,
	[OriginalName("MissionCompleteCondType_CelebrityStoryLongLive")]
	MissionCompleteCondType_CelebrityStoryLongLive = 369,
	[OriginalName("MissionCompleteCondType_CelebrityStoryFinishEvent")]
	MissionCompleteCondType_CelebrityStoryFinishEvent = 370,
	[OriginalName("MissionCompleteCondType_OldWorldClassisWeeklyCurrencyGet")]
	MissionCompleteCondType_OldWorldClassisWeeklyCurrencyGet = 371,
	[OriginalName("MissionCompleteCondType_FriendGiveReputation")]
	MissionCompleteCondType_FriendGiveReputation = 372,
	[OriginalName("MissionCompleteCondType_DelegateGuidAssist")]
	MissionCompleteCondType_DelegateGuidAssist = 373,
	[OriginalName("MissionCompleteCondType_OldWorldClassisTreasureBoxGet")]
	MissionCompleteCondType_OldWorldClassisTreasureBoxGet = 374,
	[OriginalName("MissionCompleteCondType_SimulationGameDays")]
	MissionCompleteCondType_SimulationGameDays = 375,
	[OriginalName("MissionCompleteCondType_SimulationGameGetInComes")]
	MissionCompleteCondType_SimulationGameGetInComes = 376,
	[OriginalName("MissionCompleteCondType_SimulationGameFamePoints")]
	MissionCompleteCondType_SimulationGameFamePoints = 377,
	[OriginalName("MissionCompleteCondType_SimulationGameRecuitActors")]
	MissionCompleteCondType_SimulationGameRecuitActors = 378,
	[OriginalName("MissionCompleteCondType_SimulationGameShowTunes")]
	MissionCompleteCondType_SimulationGameShowTunes = 379,
	[OriginalName("MissionCompleteCondType_PeakArenaOldWorldWinTimes")]
	MissionCompleteCondType_PeakArenaOldWorldWinTimes = 380,
	[OriginalName("MissionCompleteCondType_PeakArenaOldWorldCompleteTimes")]
	MissionCompleteCondType_PeakArenaOldWorldCompleteTimes = 381,
	[OriginalName("MissionCompleteCondType_SixXuanXuEquipTalismans")]
	MissionCompleteCondType_SixXuanXuEquipTalismans = 382,
	[OriginalName("MissionCompleteCondType_SixXuanXuLevelPass")]
	MissionCompleteCondType_SixXuanXuLevelPass = 383,
	[OriginalName("MissionCompleteCondType_SixXuanXuBattleRate")]
	MissionCompleteCondType_SixXuanXuBattleRate = 384,
	[OriginalName("MissionCompleteCondType_SixXuanXuChallengeLevelTotalDamge")]
	MissionCompleteCondType_SixXuanXuChallengeLevelTotalDamge = 385,
	[OriginalName("MissionCompleteCondType_SixXuanXuBigLevelBattleAchievements")]
	MissionCompleteCondType_SixXuanXuBigLevelBattleAchievements = 386,
	[OriginalName("MissionCompleteCondType_TaiWuXiShuaiGetHandbook")]
	MissionCompleteCondType_TaiWuXiShuaiGetHandbook = 387,
	[OriginalName("MissionCompleteCondType_TaiWuXiShuaiMasterWin")]
	MissionCompleteCondType_TaiWuXiShuaiMasterWin = 388,
	[OriginalName("MissionCompleteCondType_MajorBattleFieldOccupyGrid")]
	MissionCompleteCondType_MajorBattleFieldOccupyGrid = 389,
	[OriginalName("MissionCompleteCondType_MajorBattleFieldOccupiedGridCount")]
	MissionCompleteCondType_MajorBattleFieldOccupiedGridCount = 390,
	[OriginalName("MissionCompleteCondType_MajorBattleFieldDefeatEnemy")]
	MissionCompleteCondType_MajorBattleFieldDefeatEnemy = 391,
	[OriginalName("MissionCompleteCondType_MajorBattleFieldCompleteRun")]
	MissionCompleteCondType_MajorBattleFieldCompleteRun = 392
}
