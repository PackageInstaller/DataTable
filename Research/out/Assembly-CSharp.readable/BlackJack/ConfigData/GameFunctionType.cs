using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum GameFunctionType
{
	[OriginalName("GameFunctionType_None")]
	GameFunctionType_None = 0,
	[OriginalName("GameFunctionType_Achievement")]
	GameFunctionType_Achievement = 1,
	[OriginalName("GameFunctionType_BattleAchievement")]
	GameFunctionType_BattleAchievement = 2,
	[OriginalName("GameFunctionType_Sign")]
	GameFunctionType_Sign = 3,
	[OriginalName("GameFunctionType_Rift")]
	GameFunctionType_Rift = 4,
	[OriginalName("GameFunctionType_RiftChapter")]
	GameFunctionType_RiftChapter = 5,
	[OriginalName("GameFunctionType_RiftChaterStarReward")]
	GameFunctionType_RiftChaterStarReward = 6,
	[OriginalName("GameFunctionType_RiftRaid")]
	GameFunctionType_RiftRaid = 7,
	[OriginalName("GameFunctionType_WorldMapEvent")]
	GameFunctionType_WorldMapEvent = 8,
	[OriginalName("GameFunctionType_WorldMapChapter")]
	GameFunctionType_WorldMapChapter = 9,
	[OriginalName("GameFunctionType_FixedStore")]
	GameFunctionType_FixedStore = 10,
	[OriginalName("GameFunctionType_RandomStore")]
	GameFunctionType_RandomStore = 11,
	[OriginalName("GameFunctionType_RechargeStore")]
	GameFunctionType_RechargeStore = 12,
	[OriginalName("GameFunctionType_EquipmentEnhance")]
	GameFunctionType_EquipmentEnhance = 13,
	[OriginalName("GameFunctionType_EquipmentUpgrade")]
	GameFunctionType_EquipmentUpgrade = 14,
	[OriginalName("GameFunctionType_CharacterStarUp")]
	GameFunctionType_CharacterStarUp = 15,
	[OriginalName("GameFunctionType_CharacterLevelUp")]
	GameFunctionType_CharacterLevelUp = 16,
	[OriginalName("GameFunctionType_CharacterStargazing")]
	GameFunctionType_CharacterStargazing = 17,
	[OriginalName("GameFunctionType_ChangeName")]
	GameFunctionType_ChangeName = 18,
	[OriginalName("GameFunctionType_UseItem")]
	GameFunctionType_UseItem = 19,
	[OriginalName("GameFunctionType_GM")]
	GameFunctionType_GM = 20,
	[OriginalName("GameFunctionType_BuyEnergy")]
	GameFunctionType_BuyEnergy = 21,
	[OriginalName("GameFunctionType_NewPlayerInitialItem")]
	GameFunctionType_NewPlayerInitialItem = 22,
	[OriginalName("GameFunctionType_Survey")]
	GameFunctionType_Survey = 23,
	[OriginalName("GameFunctionType_ExchangeGiftCDKey")]
	GameFunctionType_ExchangeGiftCDKey = 24,
	[OriginalName("GameFunctionType_SystemGiveArenaTicket")]
	GameFunctionType_SystemGiveArenaTicket = 25,
	[OriginalName("GameFunctionType_TreasureMap")]
	GameFunctionType_TreasureMap = 26,
	[OriginalName("GameFunctionType_PlayerLevelUp")]
	GameFunctionType_PlayerLevelUp = 27,
	[OriginalName("GameFunctionType_SystemRecoveyEnergy")]
	GameFunctionType_SystemRecoveyEnergy = 28,
	[OriginalName("GameFunctionType_CharacterStargazingLevelUp")]
	GameFunctionType_CharacterStargazingLevelUp = 29,
	[OriginalName("GameFunctionType_CharacterStargazingUnlock")]
	GameFunctionType_CharacterStargazingUnlock = 30,
	[OriginalName("GameFunctionType_DecomposeBagItems")]
	GameFunctionType_DecomposeBagItems = 31,
	[OriginalName("GameFunctionType_Friend")]
	GameFunctionType_Friend = 32,
	[OriginalName("GameFunctionType_CharacterEquipmentUI")]
	GameFunctionType_CharacterEquipmentUI = 33,
	[OriginalName("GameFunctionType_CharacterStargazingUI")]
	GameFunctionType_CharacterStargazingUI = 34,
	[OriginalName("GameFunctionType_RMBGift")]
	GameFunctionType_RMBGift = 35,
	[OriginalName("GameFunctionType_Regret")]
	GameFunctionType_Regret = 36,
	[OriginalName("GameFunctionType_Raffle")]
	GameFunctionType_Raffle = 37,
	[OriginalName("GameFunctionType_RMBGiftRewards")]
	GameFunctionType_RMBGiftRewards = 38,
	[OriginalName("GameFunctionType_MonthCard")]
	GameFunctionType_MonthCard = 39,
	[OriginalName("GameFunctionType_RealTimePVP")]
	GameFunctionType_RealTimePVP = 40,
	[OriginalName("GameFunctionType_CheatBuyingGiftStoreGoodsCompensation")]
	GameFunctionType_CheatBuyingGiftStoreGoodsCompensation = 41,
	[OriginalName("GameFunctionType_RealTimePVPBattle")]
	GameFunctionType_RealTimePVPBattle = 42,
	[OriginalName("GameFunctionType_RealTimePVPPoint")]
	GameFunctionType_RealTimePVPPoint = 43,
	[OriginalName("GameFunctionType_RealTimePVPDan")]
	GameFunctionType_RealTimePVPDan = 44,
	[OriginalName("GameFunctionType_RealTimePVPRanking")]
	GameFunctionType_RealTimePVPRanking = 45,
	[OriginalName("GameFunctionType_MonthCardMission")]
	GameFunctionType_MonthCardMission = 46,
	[OriginalName("GameFunctionType_ExchangeCharacterFragment")]
	GameFunctionType_ExchangeCharacterFragment = 47,
	[OriginalName("GameFunctionType_BattlePractice")]
	GameFunctionType_BattlePractice = 48,
	[OriginalName("GameFunctionType_GuildChangeName")]
	GameFunctionType_GuildChangeName = 49,
	[OriginalName("GameFunctionType_Guild")]
	GameFunctionType_Guild = 50,
	[OriginalName("GameFunctionType_CharacterCompose")]
	GameFunctionType_CharacterCompose = 51,
	[OriginalName("GameFunctionType_Chat")]
	GameFunctionType_Chat = 52,
	[OriginalName("GameFunctionType_CharComment")]
	GameFunctionType_CharComment = 53,
	[OriginalName("GameFunctionType_RankList")]
	GameFunctionType_RankList = 54,
	[OriginalName("GameFunctionType_Redeem")]
	GameFunctionType_Redeem = 55,
	[OriginalName("GameFunctionType_RefreshStoreByCrystal")]
	GameFunctionType_RefreshStoreByCrystal = 56,
	[OriginalName("GameFunctionType_SummonBroadCast")]
	GameFunctionType_SummonBroadCast = 57,
	[OriginalName("GameFunctionType_SendDanmaku")]
	GameFunctionType_SendDanmaku = 58,
	[OriginalName("GameFunctionType_GetDanmaku")]
	GameFunctionType_GetDanmaku = 59,
	[OriginalName("GameFunctionType_PBTCBTFansRewards")]
	GameFunctionType_PBTCBTFansRewards = 60,
	[OriginalName("GameFunctionType_GuildPersonStore")]
	GameFunctionType_GuildPersonStore = 61,
	[OriginalName("GameFunctionType_ComposeBagItems")]
	GameFunctionType_ComposeBagItems = 62,
	[OriginalName("GameFunctionType_SelectCardExtraReward")]
	GameFunctionType_SelectCardExtraReward = 63,
	[OriginalName("GameFunctionType_DialogReward")]
	GameFunctionType_DialogReward = 64,
	[OriginalName("GameFunctionType_CardPoolExchange")]
	GameFunctionType_CardPoolExchange = 65,
	[OriginalName("GameFunctionType_TimeSlotClock")]
	GameFunctionType_TimeSlotClock = 66,
	[OriginalName("GameFunctionType_ShareActivity")]
	GameFunctionType_ShareActivity = 67,
	[OriginalName("GameFunctionType_InnerPower")]
	GameFunctionType_InnerPower = 68,
	[OriginalName("GameFunctionType_SpiritLight")]
	GameFunctionType_SpiritLight = 69,
	[OriginalName("GameFunctionType_ArrestWarrant")]
	GameFunctionType_ArrestWarrant = 70,
	[OriginalName("GameFunctionType_CreateLife")]
	GameFunctionType_CreateLife = 71,
	[OriginalName("GameFunctionType_ItemDecompose")]
	GameFunctionType_ItemDecompose = 72,
	[OriginalName("GameFunctionType_ItemCompose")]
	GameFunctionType_ItemCompose = 73,
	[OriginalName("GameFunctionType_SoulStoneSelect")]
	GameFunctionType_SoulStoneSelect = 74,
	[OriginalName("GameFunctionType_WeaponEnhance")]
	GameFunctionType_WeaponEnhance = 75,
	[OriginalName("GameFunctionType_WeaponOpenSlot")]
	GameFunctionType_WeaponOpenSlot = 76,
	[OriginalName("GameFunctionType_WeaponInlaySoul")]
	GameFunctionType_WeaponInlaySoul = 77,
	[OriginalName("GameFunctionType_CharacterSelect")]
	GameFunctionType_CharacterSelect = 78,
	[OriginalName("GameFunctionType_EquipEnhance")]
	GameFunctionType_EquipEnhance = 79,
	[OriginalName("GameFunctionType_EquipEnhantment")]
	GameFunctionType_EquipEnhantment = 80,
	[OriginalName("GameFunctionType_Arena")]
	GameFunctionType_Arena = 81,
	[OriginalName("GameFunctionType_ArenaBattle")]
	GameFunctionType_ArenaBattle = 82,
	[OriginalName("GameFunctionType_ArenaPointReward")]
	GameFunctionType_ArenaPointReward = 83,
	[OriginalName("GameFunctionType_ArenaLevel")]
	GameFunctionType_ArenaLevel = 84,
	[OriginalName("GameFunctionType_ArenaRanking")]
	GameFunctionType_ArenaRanking = 85,
	[OriginalName("GameFunctionType_ArenaDefendAchievement")]
	GameFunctionType_ArenaDefendAchievement = 86,
	[OriginalName("GameFunctionType_ArenaDefendMap")]
	GameFunctionType_ArenaDefendMap = 87,
	[OriginalName("GameFunctionType_ArenaBattleReport")]
	GameFunctionType_ArenaBattleReport = 88,
	[OriginalName("GameFunctionType_ArenaStartAttack")]
	GameFunctionType_ArenaStartAttack = 89,
	[OriginalName("GameFunctionType_BuyArenaTicket")]
	GameFunctionType_BuyArenaTicket = 90,
	[OriginalName("GameFunctionType_DelegateMission")]
	GameFunctionType_DelegateMission = 91,
	[OriginalName("GameFunctionType_MissionStage")]
	GameFunctionType_MissionStage = 92,
	[OriginalName("GameFunctionType_TreasureBox")]
	GameFunctionType_TreasureBox = 93,
	[OriginalName("GameFunctionType_SoulStarUp")]
	GameFunctionType_SoulStarUp = 94,
	[OriginalName("GameFunctionType_SoulMeltDown")]
	GameFunctionType_SoulMeltDown = 95,
	[OriginalName("GameFunctionType_ResetSkill")]
	GameFunctionType_ResetSkill = 96,
	[OriginalName("GameFunctionType_SnowPrestigeShop")]
	GameFunctionType_SnowPrestigeShop = 97,
	[OriginalName("GameFunctionType_PlainPrestigeShop")]
	GameFunctionType_PlainPrestigeShop = 98,
	[OriginalName("GameFunctionType_BorderPrestigeShop")]
	GameFunctionType_BorderPrestigeShop = 99,
	[OriginalName("GameFunctionType_CampLevel")]
	GameFunctionType_CampLevel = 100,
	[OriginalName("GameFunctionType_CampToWorldMap")]
	GameFunctionType_CampToWorldMap = 101,
	[OriginalName("GameFunctionType_WorldMapFortuitous")]
	GameFunctionType_WorldMapFortuitous = 102,
	[OriginalName("GameFunctionType_Diary")]
	GameFunctionType_Diary = 103,
	[OriginalName("GameFunctionType_Memory")]
	GameFunctionType_Memory = 104,
	[OriginalName("GameFunctionType_DailyMission")]
	GameFunctionType_DailyMission = 105,
	[OriginalName("GameFunctionType_SubTask")]
	GameFunctionType_SubTask = 106,
	[OriginalName("GameFunctionType_TwoTimesSpeed")]
	GameFunctionType_TwoTimesSpeed = 107,
	[OriginalName("GameFunctionType_SkipAnimation")]
	GameFunctionType_SkipAnimation = 108,
	[OriginalName("GameFunctionType_FightAuto")]
	GameFunctionType_FightAuto = 109,
	[OriginalName("GameFunctionType_ChangeSkillInUI")]
	GameFunctionType_ChangeSkillInUI = 110,
	[OriginalName("GameFunctionType_SevenActivity")]
	GameFunctionType_SevenActivity = 111,
	[OriginalName("GameFunctionType_CampProduce")]
	GameFunctionType_CampProduce = 112,
	[OriginalName("GameFunctionType_WeaponGradeUp")]
	GameFunctionType_WeaponGradeUp = 113,
	[OriginalName("GameFunctionType_BattleButtonHide")]
	GameFunctionType_BattleButtonHide = 114,
	[OriginalName("GameFunctionType_WorldMapChange")]
	GameFunctionType_WorldMapChange = 115,
	[OriginalName("GameFunctionType_CliqueManual")]
	GameFunctionType_CliqueManual = 116,
	[OriginalName("GameFunctionType_CampGroup")]
	GameFunctionType_CampGroup = 117,
	[OriginalName("GameFunctionType_CampDialog")]
	GameFunctionType_CampDialog = 118,
	[OriginalName("GameFunctionType_Story")]
	GameFunctionType_Story = 119,
	[OriginalName("GameFunctionType_BambooRoom")]
	GameFunctionType_BambooRoom = 120,
	[OriginalName("GameFunctionType_Mountain")]
	GameFunctionType_Mountain = 121,
	[OriginalName("GameFunctionType_MountainShop")]
	GameFunctionType_MountainShop = 122,
	[OriginalName("GameFunctionType_MountainPray")]
	GameFunctionType_MountainPray = 123,
	[OriginalName("GameFunctionType_MountainLottery")]
	GameFunctionType_MountainLottery = 124,
	[OriginalName("GameFunctionType_MountainDialog")]
	GameFunctionType_MountainDialog = 125,
	[OriginalName("GameFunctionType_MountainBattle")]
	GameFunctionType_MountainBattle = 126,
	[OriginalName("GameFunctionType_Shrine")]
	GameFunctionType_Shrine = 127,
	[OriginalName("GameFunctionType_Halloween")]
	GameFunctionType_Halloween = 128,
	[OriginalName("GameFunctionType_HalloweenLevel")]
	GameFunctionType_HalloweenLevel = 129,
	[OriginalName("GameFunctionType_HalloweenGroup")]
	GameFunctionType_HalloweenGroup = 130,
	[OriginalName("GameFunctionType_ShareBook")]
	GameFunctionType_ShareBook = 131,
	[OriginalName("GameFunctionType_OperationalActivity")]
	GameFunctionType_OperationalActivity = 132,
	[OriginalName("GameFunctionType_CharacterLifeText")]
	GameFunctionType_CharacterLifeText = 133,
	[OriginalName("GameFunctionType_CharacterLifeVoice")]
	GameFunctionType_CharacterLifeVoice = 134,
	[OriginalName("GameFunctionType_SoulCompose")]
	GameFunctionType_SoulCompose = 135,
	[OriginalName("GameFunctionType_WeaponAtlas")]
	GameFunctionType_WeaponAtlas = 136,
	[OriginalName("GameFunctionType_GuildExpedition")]
	GameFunctionType_GuildExpedition = 137,
	[OriginalName("GameFunctionType_CharacterStarGroup")]
	GameFunctionType_CharacterStarGroup = 138,
	[OriginalName("GameFunctionType_GuildEvent")]
	GameFunctionType_GuildEvent = 139,
	[OriginalName("GameFunctionType_GuildMissionList")]
	GameFunctionType_GuildMissionList = 140,
	[OriginalName("GameFunctionType_GuildShop")]
	GameFunctionType_GuildShop = 141,
	[OriginalName("GameFunctionType_GuildShopItem")]
	GameFunctionType_GuildShopItem = 142,
	[OriginalName("GameFunctionType_MountainPlay")]
	GameFunctionType_MountainPlay = 143,
	[OriginalName("GameFunctionType_SoulFilter")]
	GameFunctionType_SoulFilter = 144,
	[OriginalName("GameFunctionType_QuitBattle")]
	GameFunctionType_QuitBattle = 145,
	[OriginalName("GameFunctionType_ItemComposeSoul")]
	GameFunctionType_ItemComposeSoul = 146,
	[OriginalName("GameFunctionType_ItemComposeEnchantment")]
	GameFunctionType_ItemComposeEnchantment = 147,
	[OriginalName("GameFunctionType_ItemComposeWeaponAtlas")]
	GameFunctionType_ItemComposeWeaponAtlas = 148,
	[OriginalName("GameFunctionType_ItemComposeSpecial")]
	GameFunctionType_ItemComposeSpecial = 149,
	[OriginalName("GameFunctionType_GrilledFish")]
	GameFunctionType_GrilledFish = 150,
	[OriginalName("GameFunctionType_PrestigeShop")]
	GameFunctionType_PrestigeShop = 151,
	[OriginalName("GameFunctionType_FriendshipShop")]
	GameFunctionType_FriendshipShop = 152,
	[OriginalName("GameFunctionType_HonorShop")]
	GameFunctionType_HonorShop = 153,
	[OriginalName("GameFunctionType_Pet")]
	GameFunctionType_Pet = 154,
	[OriginalName("GameFunctionType_ReportPlayerButton")]
	GameFunctionType_ReportPlayerButton = 155,
	[OriginalName("GameFunctionType_ExpInstance")]
	GameFunctionType_ExpInstance = 156,
	[OriginalName("GameFunctionType_SecretsDailySweep")]
	GameFunctionType_SecretsDailySweep = 157,
	[OriginalName("GameFunctionType_UnrealSea")]
	GameFunctionType_UnrealSea = 158,
	[OriginalName("GameFunctionType_UnrealSeaBattle")]
	GameFunctionType_UnrealSeaBattle = 159,
	[OriginalName("GameFunctionType_UnrealSeaDialog")]
	GameFunctionType_UnrealSeaDialog = 160,
	[OriginalName("GameFunctionType_UnrealSeaStarReward")]
	GameFunctionType_UnrealSeaStarReward = 161,
	[OriginalName("GameFunctionType_RecycleCharacterFragments")]
	GameFunctionType_RecycleCharacterFragments = 162,
	[OriginalName("GameFunctionType_CharacterAchievement")]
	GameFunctionType_CharacterAchievement = 163,
	[OriginalName("GameFunctionType_NewYear")]
	GameFunctionType_NewYear = 164,
	[OriginalName("GameFunctionType_Push")]
	GameFunctionType_Push = 165,
	[OriginalName("GameFunctionType_DewShop")]
	GameFunctionType_DewShop = 166,
	[OriginalName("GameFunctionType_BillingDeliver")]
	GameFunctionType_BillingDeliver = 167,
	[OriginalName("GameFunctionType_ItemDecomposeEnchantment")]
	GameFunctionType_ItemDecomposeEnchantment = 168,
	[OriginalName("GameFunctionType_FightView")]
	GameFunctionType_FightView = 169,
	[OriginalName("GameFunctionType_Mozi")]
	GameFunctionType_Mozi = 170,
	[OriginalName("GameFunctionType_MoziScenario")]
	GameFunctionType_MoziScenario = 171,
	[OriginalName("GameFunctionType_MoziBoss")]
	GameFunctionType_MoziBoss = 172,
	[OriginalName("GameFunctionType_MoziBossScore")]
	GameFunctionType_MoziBossScore = 173,
	[OriginalName("GameFunctionType_MoziAchievement")]
	GameFunctionType_MoziAchievement = 174,
	[OriginalName("GameFunctionType_BackFlowActivity")]
	GameFunctionType_BackFlowActivity = 175,
	[OriginalName("GameFunctionType_CharacterGrowSetUp")]
	GameFunctionType_CharacterGrowSetUp = 176,
	[OriginalName("GameFunctionType_MoziMissionScore")]
	GameFunctionType_MoziMissionScore = 177,
	[OriginalName("GameFunctionType_ArenaDailyRefresh")]
	GameFunctionType_ArenaDailyRefresh = 178,
	[OriginalName("GameFunctionType_Chasm")]
	GameFunctionType_Chasm = 179,
	[OriginalName("GameFunctionType_ArenaSeason")]
	GameFunctionType_ArenaSeason = 180,
	[OriginalName("GameFunctionType_ExchangeStore")]
	GameFunctionType_ExchangeStore = 181,
	[OriginalName("GameFunctionType_InformationCenter")]
	GameFunctionType_InformationCenter = 182,
	[OriginalName("GameFunctionType_ExchangeStoreRecycle")]
	GameFunctionType_ExchangeStoreRecycle = 183,
	[OriginalName("GameFunctionType_OldRegionBattle")]
	GameFunctionType_OldRegionBattle = 184,
	[OriginalName("GameFunctionType_SoulDecompose")]
	GameFunctionType_SoulDecompose = 185,
	[OriginalName("GameFunctionType_OldRegionTeamBattle")]
	GameFunctionType_OldRegionTeamBattle = 186,
	[OriginalName("GameFunctionType_CharacterAddExpLevelUP")]
	GameFunctionType_CharacterAddExpLevelUP = 187,
	[OriginalName("GameFunctionType_CharacterAddExpLevelUPMax")]
	GameFunctionType_CharacterAddExpLevelUPMax = 188,
	[OriginalName("GameFunctionType_Buddha")]
	GameFunctionType_Buddha = 189,
	[OriginalName("GameFunctionType_BuddhaBuyAffix")]
	GameFunctionType_BuddhaBuyAffix = 190,
	[OriginalName("GameFunctionType_BuddhaDailyBattle")]
	GameFunctionType_BuddhaDailyBattle = 191,
	[OriginalName("GameFunctionType_BuddhaChallengeBattle")]
	GameFunctionType_BuddhaChallengeBattle = 192,
	[OriginalName("GameFunctionType_BuddhaDifficultyScoreReward")]
	GameFunctionType_BuddhaDifficultyScoreReward = 193,
	[OriginalName("GameFunctionType_PeakArena")]
	GameFunctionType_PeakArena = 194,
	[OriginalName("GameFunctionType_CharacterEvaluate")]
	GameFunctionType_CharacterEvaluate = 195,
	[OriginalName("GameFunctionType_PeakArenaMatch")]
	GameFunctionType_PeakArenaMatch = 196,
	[OriginalName("GameFunctionType_PeakArenaWeekFirstWin")]
	GameFunctionType_PeakArenaWeekFirstWin = 200,
	[OriginalName("GameFunctionType_PeakArenaGradeFirstReach")]
	GameFunctionType_PeakArenaGradeFirstReach = 201,
	[OriginalName("GameFunctionType_PeakArenaHot")]
	GameFunctionType_PeakArenaHot = 202,
	[OriginalName("GameFunctionType_PeakArenaMatchLeisure")]
	GameFunctionType_PeakArenaMatchLeisure = 203,
	[OriginalName("GameFunctionType_SoulSetChange")]
	GameFunctionType_SoulSetChange = 204,
	[OriginalName("GameFunctionType_SoulSetEdit")]
	GameFunctionType_SoulSetEdit = 205,
	[OriginalName("GameFunctionType_VideoPlay")]
	GameFunctionType_VideoPlay = 206,
	[OriginalName("GameFunctionType_BuddhaNormal")]
	GameFunctionType_BuddhaNormal = 207,
	[OriginalName("GameFunctionType_ActivityCampOperation")]
	GameFunctionType_ActivityCampOperation = 208,
	[OriginalName("GameFunctionType_ActivityCampLevelUp")]
	GameFunctionType_ActivityCampLevelUp = 209,
	[OriginalName("GameFunctionType_CollectionItem")]
	GameFunctionType_CollectionItem = 210,
	[OriginalName("GameFunctionType_ShilipoMiniGame")]
	GameFunctionType_ShilipoMiniGame = 211,
	[OriginalName("GameFunctionType_BossChallengeBattle")]
	GameFunctionType_BossChallengeBattle = 212,
	[OriginalName("GameFunctionType_BossChallengeScoreReward")]
	GameFunctionType_BossChallengeScoreReward = 213,
	[OriginalName("GameFunctionType_ActivityCampCollectionReward")]
	GameFunctionType_ActivityCampCollectionReward = 214,
	[OriginalName("GameFunctionType_CatDiceTable")]
	GameFunctionType_CatDiceTable = 215,
	[OriginalName("GameFunctionType_XianJian")]
	GameFunctionType_XianJian = 216,
	[OriginalName("GameFunctionType_BattlePassLevel")]
	GameFunctionType_BattlePassLevel = 217,
	[OriginalName("GameFunctionType_BattlePassReward")]
	GameFunctionType_BattlePassReward = 218,
	[OriginalName("GameFunctionType_BattlePass")]
	GameFunctionType_BattlePass = 219,
	[OriginalName("GameFunctionType_BattlePassGift")]
	GameFunctionType_BattlePassGift = 220,
	[OriginalName("GameFunctionType_ClimbTower")]
	GameFunctionType_ClimbTower = 221,
	[OriginalName("GameFunctionType_NoviceSpeed")]
	GameFunctionType_NoviceSpeed = 222,
	[OriginalName("GameFunctionType_ClimbTowerHeadbook")]
	GameFunctionType_ClimbTowerHeadbook = 223,
	[OriginalName("GameFunctionType_ClimbTowerTeam")]
	GameFunctionType_ClimbTowerTeam = 224,
	[OriginalName("GameFunctionType_SoulRemake")]
	GameFunctionType_SoulRemake = 225,
	[OriginalName("GameFunctionType_JiuruTower")]
	GameFunctionType_JiuruTower = 226,
	[OriginalName("GameFunctionType_DivineWeapon")]
	GameFunctionType_DivineWeapon = 227,
	[OriginalName("GameFunctionType_StarCrystal")]
	GameFunctionType_StarCrystal = 228,
	[OriginalName("GameFunctionType_PeakArenaWeekGradeReward")]
	GameFunctionType_PeakArenaWeekGradeReward = 229,
	[OriginalName("GameFunctionType_StarCrystalUp")]
	GameFunctionType_StarCrystalUp = 230,
	[OriginalName("GameFunctionType_StarCrystalUpShine")]
	GameFunctionType_StarCrystalUpShine = 231,
	[OriginalName("GameFunctionType_PeakArenaMercenaryReward")]
	GameFunctionType_PeakArenaMercenaryReward = 232,
	[OriginalName("GameFunctionType_JiuruTowerSweep")]
	GameFunctionType_JiuruTowerSweep = 233,
	[OriginalName("GameFunctionType_FriendshipGiving")]
	GameFunctionType_FriendshipGiving = 234,
	[OriginalName("GameFunctionType_SoulPropRefine")]
	GameFunctionType_SoulPropRefine = 235,
	[OriginalName("GameFunctionType_SpringFestival")]
	GameFunctionType_SpringFestival = 236,
	[OriginalName("GameFunctionType_SpringFestivalLionDance")]
	GameFunctionType_SpringFestivalLionDance = 237,
	[OriginalName("GameFunctionType_WordsAuspicious")]
	GameFunctionType_WordsAuspicious = 238,
	[OriginalName("GameFunctionType_SpringFestivalMission")]
	GameFunctionType_SpringFestivalMission = 239,
	[OriginalName("GameFunctionType_SpringFestivallMakeMoney")]
	GameFunctionType_SpringFestivallMakeMoney = 240,
	[OriginalName("GameFunctionType_QianNv")]
	GameFunctionType_QianNv = 241,
	[OriginalName("GameFunctionType_BattleReportWall")]
	GameFunctionType_BattleReportWall = 242,
	[OriginalName("GameFunctionType_Fund")]
	GameFunctionType_Fund = 243,
	[OriginalName("GameFunctionType_PeakArenaPlayOffReward")]
	GameFunctionType_PeakArenaPlayOffReward = 244,
	[OriginalName("GameFunctionType_SoulRemakeFunc")]
	GameFunctionType_SoulRemakeFunc = 245,
	[OriginalName("GameFunctionType_PeakArenaLive")]
	GameFunctionType_PeakArenaLive = 246,
	[OriginalName("GameFunctionType_WorldMapFold")]
	GameFunctionType_WorldMapFold = 247,
	[OriginalName("GameFunctionType_EnchantmentScrollSelect")]
	GameFunctionType_EnchantmentScrollSelect = 248,
	[OriginalName("GameFunctionType_GuildConvene")]
	GameFunctionType_GuildConvene = 249,
	[OriginalName("GameFunctionType_GuildTalentDonate")]
	GameFunctionType_GuildTalentDonate = 250,
	[OriginalName("GameFunctionType_GuildBattle")]
	GameFunctionType_GuildBattle = 251,
	[OriginalName("GameFunctionType_GuildBattlePve")]
	GameFunctionType_GuildBattlePve = 252,
	[OriginalName("GameFunctionType_GuildBattleRank")]
	GameFunctionType_GuildBattleRank = 253,
	[OriginalName("GameFunctionType_PeakArenaTeam")]
	GameFunctionType_PeakArenaTeam = 254,
	[OriginalName("GameFunctionType_GuildBattleApply")]
	GameFunctionType_GuildBattleApply = 255,
	[OriginalName("GameFunctionType_GuildAssistOneClick")]
	GameFunctionType_GuildAssistOneClick = 256,
	[OriginalName("GameFunctionType_HomeBuildingUpgrade")]
	GameFunctionType_HomeBuildingUpgrade = 257,
	[OriginalName("GameFunctionType_HomeCooking")]
	GameFunctionType_HomeCooking = 258,
	[OriginalName("GameFunctionType_HomeFlowerPool")]
	GameFunctionType_HomeFlowerPool = 259,
	[OriginalName("GameFunctionType_HomePlant")]
	GameFunctionType_HomePlant = 260,
	[OriginalName("GameFunctionType_HomeStore")]
	GameFunctionType_HomeStore = 261,
	[OriginalName("GameFunctionType_Home")]
	GameFunctionType_Home = 262,
	[OriginalName("GameFunctionType_HomeSceneCustomizeObject")]
	GameFunctionType_HomeSceneCustomizeObject = 263,
	[OriginalName("GameFunctionType_HomeMusicGame")]
	GameFunctionType_HomeMusicGame = 264,
	[OriginalName("GameFunctionType_HomeTravel")]
	GameFunctionType_HomeTravel = 265,
	[OriginalName("GameFunctionType_OmnipotentExchangeStore")]
	GameFunctionType_OmnipotentExchangeStore = 266,
	[OriginalName("GameFunctionType_ClimbTowerTalent")]
	GameFunctionType_ClimbTowerTalent = 267,
	[OriginalName("GameFunctionType_WorldmapTime")]
	GameFunctionType_WorldmapTime = 268,
	[OriginalName("GameFunctionType_HomeReputation")]
	GameFunctionType_HomeReputation = 269,
	[OriginalName("GameFunctionType_HomeGift")]
	GameFunctionType_HomeGift = 270,
	[OriginalName("GameFunctionType_BaoQingTian")]
	GameFunctionType_BaoQingTian = 271,
	[OriginalName("GameFunctionType_BaoQingTianMap")]
	GameFunctionType_BaoQingTianMap = 272,
	[OriginalName("GameFunctionType_FetterBigStar")]
	GameFunctionType_FetterBigStar = 273,
	[OriginalName("GameFunctionType_MidAutumn")]
	GameFunctionType_MidAutumn = 274,
	[OriginalName("GameFunctionType_TopArenaCard")]
	GameFunctionType_TopArenaCard = 275,
	[OriginalName("GameFunctionType_BossChallengeExBattle")]
	GameFunctionType_BossChallengeExBattle = 276,
	[OriginalName("GameFunctionType_BossChallengeExScoreReward")]
	GameFunctionType_BossChallengeExScoreReward = 277,
	[OriginalName("GameFunctionType_CustomGift")]
	GameFunctionType_CustomGift = 278,
	[OriginalName("GameFunctionType_WebActivityJump")]
	GameFunctionType_WebActivityJump = 279,
	[OriginalName("GameFunctionType_CharacterEquipEnhanceOneClick")]
	GameFunctionType_CharacterEquipEnhanceOneClick = 280,
	[OriginalName("GameFunctionType_CharacterInnerPowerOneClickUpgrade")]
	GameFunctionType_CharacterInnerPowerOneClickUpgrade = 281,
	[OriginalName("GameFunctionType_CliqueChallengeHard")]
	GameFunctionType_CliqueChallengeHard = 282,
	[OriginalName("GameFunctionType_PreviousActivity")]
	GameFunctionType_PreviousActivity = 283,
	[OriginalName("GameFunctionType_CliqueChallenge")]
	GameFunctionType_CliqueChallenge = 284,
	[OriginalName("GameFunctionType_InnerForce")]
	GameFunctionType_InnerForce = 285,
	[OriginalName("GameFunctionType_OneClickEnhance")]
	GameFunctionType_OneClickEnhance = 286,
	[OriginalName("GameFunctionType_GreenSnake")]
	GameFunctionType_GreenSnake = 287,
	[OriginalName("GameFunctionType_AbysslChallenge")]
	GameFunctionType_AbysslChallenge = 288,
	[OriginalName("GameFunctionType_YiJianLu")]
	GameFunctionType_YiJianLu = 289,
	[OriginalName("GameFunctionType_BossChallengeExSweep")]
	GameFunctionType_BossChallengeExSweep = 290,
	[OriginalName("GameFunctionType_SpringFestivallevel")]
	GameFunctionType_SpringFestivallevel = 291,
	[OriginalName("GameFunctionType_PinBallMachine")]
	GameFunctionType_PinBallMachine = 292,
	[OriginalName("GameFunctionType_JewelryPlanSet")]
	GameFunctionType_JewelryPlanSet = 293,
	[OriginalName("GameFunctionType_TianDiZhanJi")]
	GameFunctionType_TianDiZhanJi = 294,
	[OriginalName("GameFunctionType_DiyMap")]
	GameFunctionType_DiyMap = 295,
	[OriginalName("GameFunctionType_TianDiZhanJiBattle")]
	GameFunctionType_TianDiZhanJiBattle = 296,
	[OriginalName("GameFunctionType_TianDiZhanJiSweep")]
	GameFunctionType_TianDiZhanJiSweep = 297,
	[OriginalName("GameFunctionType_ArenaSweep")]
	GameFunctionType_ArenaSweep = 298,
	[OriginalName("GameFunctionType_UnrealSeaTreasureBox")]
	GameFunctionType_UnrealSeaTreasureBox = 299,
	[OriginalName("GameFunctionType_TianDiZhanJiScoreReward")]
	GameFunctionType_TianDiZhanJiScoreReward = 300,
	[OriginalName("GameFunctionType_PlayerSettingGlobalSpeedUp")]
	GameFunctionType_PlayerSettingGlobalSpeedUp = 301,
	[OriginalName("GameFunctionType_LevelGift")]
	GameFunctionType_LevelGift = 302,
	[OriginalName("GameFunctionType_NoviceLevelMission")]
	GameFunctionType_NoviceLevelMission = 303,
	[OriginalName("GameFunctionType_Shenlinjindan")]
	GameFunctionType_Shenlinjindan = 304,
	[OriginalName("GameFunctionType_FriendAssistance")]
	GameFunctionType_FriendAssistance = 305,
	[OriginalName("GameFunctionType_SweepFortuitousWayPoint")]
	GameFunctionType_SweepFortuitousWayPoint = 306,
	[OriginalName("GameFunctionType_TiandiJourneyMilestone")]
	GameFunctionType_TiandiJourneyMilestone = 307,
	[OriginalName("GameFunctionType_TiandiJourneyTitle")]
	GameFunctionType_TiandiJourneyTitle = 308,
	[OriginalName("GameFunctionType_BussinessCardSecondPage")]
	GameFunctionType_BussinessCardSecondPage = 309,
	[OriginalName("GameFunctionType_OldRegionSweep")]
	GameFunctionType_OldRegionSweep = 310,
	[OriginalName("GameFunctionType_BuddhaQuickChallenge")]
	GameFunctionType_BuddhaQuickChallenge = 311,
	[OriginalName("GameFunctionType_TearlessGate")]
	GameFunctionType_TearlessGate = 312,
	[OriginalName("GameFunctionType_QuShuiLiuShang")]
	GameFunctionType_QuShuiLiuShang = 313,
	[OriginalName("GameFunctionType_FeiHuaLing")]
	GameFunctionType_FeiHuaLing = 314,
	[OriginalName("GameFunctionType_TearlessGateTalentTree")]
	GameFunctionType_TearlessGateTalentTree = 315,
	[OriginalName("GameFunctionType_TearlessGateContent")]
	GameFunctionType_TearlessGateContent = 316,
	[OriginalName("GameFunctionType_LostRewardRetrieval")]
	GameFunctionType_LostRewardRetrieval = 317,
	[OriginalName("GameFunctionType_DunHuang")]
	GameFunctionType_DunHuang = 318,
	[OriginalName("GameFunctionType_GrazingLevelUpOneClick")]
	GameFunctionType_GrazingLevelUpOneClick = 319,
	[OriginalName("GameFunctionType_GateShop")]
	GameFunctionType_GateShop = 320,
	[OriginalName("GameFunctionType_RecycleCharacterFootprint")]
	GameFunctionType_RecycleCharacterFootprint = 321,
	[OriginalName("GameFunctionType_Atlas")]
	GameFunctionType_Atlas = 322,
	[OriginalName("GameFunctionType_AtlasEquip")]
	GameFunctionType_AtlasEquip = 323,
	[OriginalName("GameFunctionType_SoulArrage")]
	GameFunctionType_SoulArrage = 324,
	[OriginalName("GameFunctionType_GateRandomShop")]
	GameFunctionType_GateRandomShop = 325,
	[OriginalName("GameFunctionType_FaBaoEquipPanel")]
	GameFunctionType_FaBaoEquipPanel = 326,
	[OriginalName("GameFunctionType_FaBao")]
	GameFunctionType_FaBao = 327,
	[OriginalName("GameFunctionType_CliqueChallengeFaBao")]
	GameFunctionType_CliqueChallengeFaBao = 328,
	[OriginalName("GameFunctionType_YunShan")]
	GameFunctionType_YunShan = 329,
	[OriginalName("GameFunctionType_YunShanRefineDemon")]
	GameFunctionType_YunShanRefineDemon = 330,
	[OriginalName("GameFunctionType_PassLevelRecord")]
	GameFunctionType_PassLevelRecord = 331,
	[OriginalName("GameFunctionType_FuSangShu")]
	GameFunctionType_FuSangShu = 332,
	[OriginalName("GameFunctionType_LongTimeBackFlowActivity")]
	GameFunctionType_LongTimeBackFlowActivity = 333,
	[OriginalName("GameFunctionType_Uncharted")]
	GameFunctionType_Uncharted = 334,
	[OriginalName("GameFunctionType_ArcaneSkill")]
	GameFunctionType_ArcaneSkill = 335,
	[OriginalName("GameFunctionType_CharacterList")]
	GameFunctionType_CharacterList = 336,
	[OriginalName("GameFunctionType_Fish")]
	GameFunctionType_Fish = 337,
	[OriginalName("GameFunctionType_TearlessGateTalent2")]
	GameFunctionType_TearlessGateTalent2 = 338,
	[OriginalName("GameFunctionType_CharacterSkinShop")]
	GameFunctionType_CharacterSkinShop = 339,
	[OriginalName("GameFunctionType_CustomizedCharacter")]
	GameFunctionType_CustomizedCharacter = 340,
	[OriginalName("GameFunctionType_TearlessGateContent2")]
	GameFunctionType_TearlessGateContent2 = 341,
	[OriginalName("GameFunctionType_TearlessGate2")]
	GameFunctionType_TearlessGate2 = 342,
	[OriginalName("GameFunctionType_SelfBuildSect")]
	GameFunctionType_SelfBuildSect = 343,
	[OriginalName("GameFunctionType_SelfBuildSectOrgan")]
	GameFunctionType_SelfBuildSectOrgan = 344,
	[OriginalName("GameFunctionType_SelfBuildSectSeasonMission")]
	GameFunctionType_SelfBuildSectSeasonMission = 345,
	[OriginalName("GameFunctionType_SelfBuildSectHuanShou")]
	GameFunctionType_SelfBuildSectHuanShou = 346,
	[OriginalName("GameFunctionType_OperationalActivitySmallBanner")]
	GameFunctionType_OperationalActivitySmallBanner = 347,
	[OriginalName("GameFunctionType_FuYunZhaoLu")]
	GameFunctionType_FuYunZhaoLu = 348,
	[OriginalName("GameFunctionType_SelfBuildSectHuanShouCry")]
	GameFunctionType_SelfBuildSectHuanShouCry = 349,
	[OriginalName("GameFunctionType_CliqueChallengeJiangHu")]
	GameFunctionType_CliqueChallengeJiangHu = 350,
	[OriginalName("GameFunctionType_FaBaoLinBao")]
	GameFunctionType_FaBaoLinBao = 351,
	[OriginalName("GameFunctionType_FaBaoEnchant")]
	GameFunctionType_FaBaoEnchant = 352,
	[OriginalName("GameFunctionType_SelfBuildSectMemberList")]
	GameFunctionType_SelfBuildSectMemberList = 353,
	[OriginalName("GameFunctionType_TianQueWanLiHan")]
	GameFunctionType_TianQueWanLiHan = 354,
	[OriginalName("GameFunctionType_SelfBuildPlaque")]
	GameFunctionType_SelfBuildPlaque = 355,
	[OriginalName("GameFunctionType_SelfBuildSectHuanShouSave")]
	GameFunctionType_SelfBuildSectHuanShouSave = 356,
	[OriginalName("GameFunctionType_SelfBuildSectHuanShouHangUp")]
	GameFunctionType_SelfBuildSectHuanShouHangUp = 357,
	[OriginalName("GameFunctionType_SelfBuildSectHuanShouPrefab")]
	GameFunctionType_SelfBuildSectHuanShouPrefab = 358,
	[OriginalName("GameFunctionType_SelfBuildSectHuanShouLevelUp")]
	GameFunctionType_SelfBuildSectHuanShouLevelUp = 359,
	[OriginalName("GameFunctionType_SelfBuildSectDefense")]
	GameFunctionType_SelfBuildSectDefense = 360,
	[OriginalName("GameFunctionType_SelfBuildSectAttack")]
	GameFunctionType_SelfBuildSectAttack = 361,
	[OriginalName("GameFunctionType_FuSangShuChu")]
	GameFunctionType_FuSangShuChu = 362,
	[OriginalName("GameFunctionType_PreviewLevel")]
	GameFunctionType_PreviewLevel = 363,
	[OriginalName("GameFunctionType_SouShen")]
	GameFunctionType_SouShen = 364,
	[OriginalName("GameFunctionType_SouShenRest")]
	GameFunctionType_SouShenRest = 365,
	[OriginalName("GameFunctionType_SouShenRoll")]
	GameFunctionType_SouShenRoll = 366,
	[OriginalName("GameFunctionType_SouShenCardGroup")]
	GameFunctionType_SouShenCardGroup = 367,
	[OriginalName("GameFunctionType_SouShenGuildHall")]
	GameFunctionType_SouShenGuildHall = 368,
	[OriginalName("GameFunctionType_SelfBuildShiTu")]
	GameFunctionType_SelfBuildShiTu = 369,
	[OriginalName("GameFunctionType_TimeLimitItem")]
	GameFunctionType_TimeLimitItem = 370,
	[OriginalName("GameFunctionType_FaBaoEnchant2")]
	GameFunctionType_FaBaoEnchant2 = 371,
	[OriginalName("GameFunctionType_FaBaoLinBao2")]
	GameFunctionType_FaBaoLinBao2 = 372,
	[OriginalName("GameFunctionType_CliqueChallengeJiangHuNew")]
	GameFunctionType_CliqueChallengeJiangHuNew = 373,
	[OriginalName("GameFunctionType_SelfBuildSectInstructions")]
	GameFunctionType_SelfBuildSectInstructions = 374,
	[OriginalName("GameFunctionType_SouShenMentorVolume")]
	GameFunctionType_SouShenMentorVolume = 375,
	[OriginalName("GameFunctionType_SouShenAchievement")]
	GameFunctionType_SouShenAchievement = 376,
	[OriginalName("GameFunctionType_SouShenGuildHallBoss")]
	GameFunctionType_SouShenGuildHallBoss = 377,
	[OriginalName("GameFunctionType_SouShenPVPFast")]
	GameFunctionType_SouShenPVPFast = 378,
	[OriginalName("GameFunctionType_SouShenReveiw")]
	GameFunctionType_SouShenReveiw = 379,
	[OriginalName("GameFunctionType_Appoint")]
	GameFunctionType_Appoint = 380,
	[OriginalName("GameFunctionType_AppointHero")]
	GameFunctionType_AppointHero = 381,
	[OriginalName("GameFunctionType_AppointDailyReward")]
	GameFunctionType_AppointDailyReward = 382,
	[OriginalName("GameFunctionType_AppointCancel")]
	GameFunctionType_AppointCancel = 383,
	[OriginalName("GameFunctionType_Xiyou")]
	GameFunctionType_Xiyou = 384,
	[OriginalName("GameFunctionType_SoulArrageAutoMask")]
	GameFunctionType_SoulArrageAutoMask = 385,
	[OriginalName("GameFunctionType_XiYouBossChallenge")]
	GameFunctionType_XiYouBossChallenge = 386,
	[OriginalName("GameFunctionType_XiYouRogueStoreEvent")]
	GameFunctionType_XiYouRogueStoreEvent = 387,
	[OriginalName("GameFunctionType_NewPlayerLimitGift")]
	GameFunctionType_NewPlayerLimitGift = 388,
	[OriginalName("GameFunctionType_ShenQueGift")]
	GameFunctionType_ShenQueGift = 389,
	[OriginalName("GameFunctionType_XiYouTalent")]
	GameFunctionType_XiYouTalent = 390,
	[OriginalName("GameFunctionType_NewPlayerLimitGiftFree")]
	GameFunctionType_NewPlayerLimitGiftFree = 391,
	[OriginalName("GameFunctionType_SouShenActiveTask")]
	GameFunctionType_SouShenActiveTask = 392,
	[OriginalName("GameFunctionType_SouShenSelectCard")]
	GameFunctionType_SouShenSelectCard = 393,
	[OriginalName("GameFunctionType_XiYouRogue")]
	GameFunctionType_XiYouRogue = 394,
	[OriginalName("GameFunctionType_HomeAuto")]
	GameFunctionType_HomeAuto = 395,
	[OriginalName("GameFunctionType_SouShenEntry")]
	GameFunctionType_SouShenEntry = 396,
	[OriginalName("GameFunctionType_SouShenTravelMission")]
	GameFunctionType_SouShenTravelMission = 397,
	[OriginalName("GameFunctionType_SouShenComposeCard")]
	GameFunctionType_SouShenComposeCard = 398,
	[OriginalName("GameFunctionType_RecycleReconanceMaterial")]
	GameFunctionType_RecycleReconanceMaterial = 399,
	[OriginalName("GameFunctionType_StarShift")]
	GameFunctionType_StarShift = 400,
	[OriginalName("GameFunctionType_EquipSeparator")]
	GameFunctionType_EquipSeparator = 401,
	[OriginalName("GameFunctionType_SpecificMaterial")]
	GameFunctionType_SpecificMaterial = 402,
	[OriginalName("GameFunctionType_RegretSelect")]
	GameFunctionType_RegretSelect = 403,
	[OriginalName("GameFunctionType_RiftReview")]
	GameFunctionType_RiftReview = 404,
	[OriginalName("GameFunctionType_CharacterExclusiveMaterialExchange")]
	GameFunctionType_CharacterExclusiveMaterialExchange = 405,
	[OriginalName("GameFunctionType_JiuruCompanion")]
	GameFunctionType_JiuruCompanion = 406,
	[OriginalName("GameFunctionType_ULRBox")]
	GameFunctionType_ULRBox = 407,
	[OriginalName("GameFunctionType_EquipSeparatorShiTu")]
	GameFunctionType_EquipSeparatorShiTu = 408,
	[OriginalName("GameFunctionType_KillEffectSkin")]
	GameFunctionType_KillEffectSkin = 409,
	[OriginalName("GameFunctionType_FaBaoChallenge")]
	GameFunctionType_FaBaoChallenge = 410,
	[OriginalName("GameFunctionType_ULRCollectCharacter")]
	GameFunctionType_ULRCollectCharacter = 411,
	[OriginalName("GameFunctionType_ULRCollectSound")]
	GameFunctionType_ULRCollectSound = 412,
	[OriginalName("GameFunctionType_EightDiagram")]
	GameFunctionType_EightDiagram = 413,
	[OriginalName("GameFunctionType_TianDiCollect")]
	GameFunctionType_TianDiCollect = 414,
	[OriginalName("GameFunctionType_CCBeiShanLvZou")]
	GameFunctionType_CCBeiShanLvZou = 415,
	[OriginalName("GameFunctionType_DoubleRechargeEntry")]
	GameFunctionType_DoubleRechargeEntry = 416,
	[OriginalName("GameFunctionType_AbyssReappear")]
	GameFunctionType_AbyssReappear = 417,
	[OriginalName("GameFunctionType_TreasureBoxAutoDecompose")]
	GameFunctionType_TreasureBoxAutoDecompose = 418,
	[OriginalName("GameFunctionType_FaBaoLinbaoFragmentExchange")]
	GameFunctionType_FaBaoLinbaoFragmentExchange = 419,
	[OriginalName("GameFunctionType_FengShen")]
	GameFunctionType_FengShen = 420,
	[OriginalName("GameFunctionType_CloudGallery")]
	GameFunctionType_CloudGallery = 421,
	[OriginalName("GameFunctionType_AppointGetItem")]
	GameFunctionType_AppointGetItem = 422,
	[OriginalName("GameFunctionType_PeakArenaPlus")]
	GameFunctionType_PeakArenaPlus = 423,
	[OriginalName("GameFunctionType_FengShenTrain")]
	GameFunctionType_FengShenTrain = 424,
	[OriginalName("GameFunctionType_FengShenBattlePreview")]
	GameFunctionType_FengShenBattlePreview = 425,
	[OriginalName("GameFunctionType_Crossword")]
	GameFunctionType_Crossword = 426,
	[OriginalName("GameFunctionType_HotSpring")]
	GameFunctionType_HotSpring = 427,
	[OriginalName("GameFunctionType_AccumulateSelectCard")]
	GameFunctionType_AccumulateSelectCard = 428,
	[OriginalName("GameFunctionType_AbysslChallengeNewHard")]
	GameFunctionType_AbysslChallengeNewHard = 429,
	[OriginalName("GameFunctionType_Suhun")]
	GameFunctionType_Suhun = 430,
	[OriginalName("GameFunctionType_StrangeMaze2")]
	GameFunctionType_StrangeMaze2 = 431,
	[OriginalName("GameFunctionType_DivineWeaponRefine")]
	GameFunctionType_DivineWeaponRefine = 432,
	[OriginalName("GameFunctionType_AbysslChallengeNewHardFormationDesc")]
	GameFunctionType_AbysslChallengeNewHardFormationDesc = 433,
	[OriginalName("GameFunctionType_SelectWishJewelry")]
	GameFunctionType_SelectWishJewelry = 434,
	[OriginalName("GameFunctionType_GodDemonSlotEdit")]
	GameFunctionType_GodDemonSlotEdit = 435,
	[OriginalName("GameFunctionType_GDTribulation")]
	GameFunctionType_GDTribulation = 436,
	[OriginalName("GameFunctionType_GDTribulationSPChar")]
	GameFunctionType_GDTribulationSPChar = 437,
	[OriginalName("GameFunctionType_GDTribulationTreasure")]
	GameFunctionType_GDTribulationTreasure = 438,
	[OriginalName("GameFunctionType_GDTribulationFaBao")]
	GameFunctionType_GDTribulationFaBao = 439,
	[OriginalName("GameFunctionType_RelicBattle")]
	GameFunctionType_RelicBattle = 440,
	[OriginalName("GameFunctionType_OneClickWin")]
	GameFunctionType_OneClickWin = 441,
	[OriginalName("GameFunctionType_ClientTriggerGift")]
	GameFunctionType_ClientTriggerGift = 442,
	[OriginalName("GameFunctionType_GDTribulationSPCharSkill")]
	GameFunctionType_GDTribulationSPCharSkill = 443,
	[OriginalName("GameFunctionType_CTriditionalStyle")]
	GameFunctionType_CTriditionalStyle = 444,
	[OriginalName("GameFunctionType_GDTribulationBossBattle")]
	GameFunctionType_GDTribulationBossBattle = 445,
	[OriginalName("GameFunctionType_CTriditionalStyleBufBag")]
	GameFunctionType_CTriditionalStyleBufBag = 446,
	[OriginalName("GameFunctionType_RiftUnrealSea")]
	GameFunctionType_RiftUnrealSea = 447,
	[OriginalName("GameFunctionType_BotGame")]
	GameFunctionType_BotGame = 448,
	[OriginalName("GameFunctionType_GDTribulationChallenge")]
	GameFunctionType_GDTribulationChallenge = 450,
	[OriginalName("GameFunctionType_BotGameSetFormation")]
	GameFunctionType_BotGameSetFormation = 451,
	[OriginalName("GameFunctionType_BotGameShowFormation")]
	GameFunctionType_BotGameShowFormation = 452,
	[OriginalName("GameFunctionType_BotGameRecordFormation")]
	GameFunctionType_BotGameRecordFormation = 453,
	[OriginalName("GameFunctionType_BotGameBetList")]
	GameFunctionType_BotGameBetList = 454,
	[OriginalName("GameFunctionType_Vote")]
	GameFunctionType_Vote = 455,
	[OriginalName("GameFunctionType_TianDiCollect_XunTianJi")]
	GameFunctionType_TianDiCollect_XunTianJi = 456,
	[OriginalName("GameFunctionType_TianDiCollect_GodDemonStory")]
	GameFunctionType_TianDiCollect_GodDemonStory = 457,
	[OriginalName("GameFunctionType_DustOfTimeShop")]
	GameFunctionType_DustOfTimeShop = 458,
	[OriginalName("GameFunctionType_BotGame_PrepareStage")]
	GameFunctionType_BotGame_PrepareStage = 459,
	[OriginalName("GameFunctionType_BotGame_BattleStage")]
	GameFunctionType_BotGame_BattleStage = 460,
	[OriginalName("GameFunctionType_BotGame_ReviewStage")]
	GameFunctionType_BotGame_ReviewStage = 461,
	[OriginalName("GameFunctionType_BotGame_LevelChallenge")]
	GameFunctionType_BotGame_LevelChallenge = 462,
	[OriginalName("GameFunctionType_BotGame_LevelChallengeSummary")]
	GameFunctionType_BotGame_LevelChallengeSummary = 463,
	[OriginalName("GameFunctionType_PeakArenaDataShow")]
	GameFunctionType_PeakArenaDataShow = 464,
	[OriginalName("GameFunctionType_BotGame_PrizePool")]
	GameFunctionType_BotGame_PrizePool = 465,
	[OriginalName("GameFunctionType_JiuRuPro")]
	GameFunctionType_JiuRuPro = 466,
	[OriginalName("GameFunctionType_CelebrityStory")]
	GameFunctionType_CelebrityStory = 467,
	[OriginalName("GameFunctionType_PVPLobby")]
	GameFunctionType_PVPLobby = 468,
	[OriginalName("GameFunctionType_LibaiStory")]
	GameFunctionType_LibaiStory = 469,
	[OriginalName("GameFunctionType_BotGameAssistance")]
	GameFunctionType_BotGameAssistance = 470,
	[OriginalName("GameFunctionType_ReInforceSystem")]
	GameFunctionType_ReInforceSystem = 471,
	[OriginalName("GameFunctionType_StorySummaryEntrance")]
	GameFunctionType_StorySummaryEntrance = 472,
	[OriginalName("GameFunctionType_UnrealSeaAnniversary")]
	GameFunctionType_UnrealSeaAnniversary = 473,
	[OriginalName("GameFunctionType_OldWorldClassic")]
	GameFunctionType_OldWorldClassic = 474,
	[OriginalName("GameFunctionType_CharacterFastUpgrage")]
	GameFunctionType_CharacterFastUpgrage = 475,
	[OriginalName("GameFunctionType_SimulationGame")]
	GameFunctionType_SimulationGame = 476,
	[OriginalName("GameFunctionType_GuildAssistShared")]
	GameFunctionType_GuildAssistShared = 477,
	[OriginalName("GameFunctionType_OldWorldClassicShop")]
	GameFunctionType_OldWorldClassicShop = 478,
	[OriginalName("GameFunctionType_OldWorldClassicTruly")]
	GameFunctionType_OldWorldClassicTruly = 479,
	[OriginalName("GameFunctionType_UnrealSeaSanGuo")]
	GameFunctionType_UnrealSeaSanGuo = 480,
	[OriginalName("GameFunctionType_WuDaoCup")]
	GameFunctionType_WuDaoCup = 491,
	[OriginalName("GameFunctionType_PeakArenaOldWorld")]
	GameFunctionType_PeakArenaOldWorld = 492,
	[OriginalName("GameFunctionType_BotGameOldWorld")]
	GameFunctionType_BotGameOldWorld = 493,
	[OriginalName("GameFunctionType_GDTribulationLeader")]
	GameFunctionType_GDTribulationLeader = 494,
	[OriginalName("GameFunctionType_TianYaoYiGe")]
	GameFunctionType_TianYaoYiGe = 495,
	[OriginalName("GameFunctionType_SixXuanXu")]
	GameFunctionType_SixXuanXu = 496,
	[OriginalName("GameFunctionType_TaiWuXiShuai")]
	GameFunctionType_TaiWuXiShuai = 497,
	[OriginalName("GameFunctionType_TaiWuStory")]
	GameFunctionType_TaiWuStory = 498,
	[OriginalName("GameFunctionType_MajorBattleField")]
	GameFunctionType_MajorBattleField = 499
}
