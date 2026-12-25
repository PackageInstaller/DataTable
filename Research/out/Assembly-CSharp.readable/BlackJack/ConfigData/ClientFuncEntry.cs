using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum ClientFuncEntry
{
	[OriginalName("ClientFuncEntry_Unknow")]
	ClientFuncEntry_Unknow = 0,
	[OriginalName("ClientFuncEntry_Guild")]
	ClientFuncEntry_Guild = 1,
	[OriginalName("ClientFuncEntry_Friend")]
	ClientFuncEntry_Friend = 2,
	[OriginalName("ClientFuncEntry_Arena")]
	ClientFuncEntry_Arena = 3,
	[OriginalName("ClientFuncEntry_Team")]
	ClientFuncEntry_Team = 4,
	[OriginalName("ClientFuncEntry_Shop")]
	ClientFuncEntry_Shop = 5,
	[OriginalName("ClientFuncEntry_Shrine")]
	ClientFuncEntry_Shrine = 6,
	[OriginalName("ClientFuncEntry_MountainRiver")]
	ClientFuncEntry_MountainRiver = 7,
	[OriginalName("ClientFuncEntry_CliqueManual")]
	ClientFuncEntry_CliqueManual = 8,
	[OriginalName("ClientFuncEntry_Memory")]
	ClientFuncEntry_Memory = 9,
	[OriginalName("ClientFuncEntry_LifeRecord")]
	ClientFuncEntry_LifeRecord = 10,
	[OriginalName("ClientFuncEntry_Mail")]
	ClientFuncEntry_Mail = 11,
	[OriginalName("ClientFuncEntry_BuyEnergy")]
	ClientFuncEntry_BuyEnergy = 12,
	[OriginalName("ClientFuncEntry_SmeltSelectCard")]
	ClientFuncEntry_SmeltSelectCard = 13,
	[OriginalName("ClientFuncEntry_SmeltCompose")]
	ClientFuncEntry_SmeltCompose = 14,
	[OriginalName("ClientFuncEntry_SmeltDeCompose")]
	ClientFuncEntry_SmeltDeCompose = 15,
	[OriginalName("ClientFuncEntry_Chasm")]
	ClientFuncEntry_Chasm = 16,
	[OriginalName("ClientFuncEntry_OldRegion")]
	ClientFuncEntry_OldRegion = 17,
	[OriginalName("ClientFuncEntry_OldRegionSingle")]
	ClientFuncEntry_OldRegionSingle = 18,
	[OriginalName("ClientFuncEntry_OldRegionTeam")]
	ClientFuncEntry_OldRegionTeam = 19,
	[OriginalName("ClientFuncEntry_FriendPVP")]
	ClientFuncEntry_FriendPVP = 20,
	[OriginalName("ClientFuncEntry_SoulDecompose")]
	ClientFuncEntry_SoulDecompose = 21,
	[OriginalName("ClientFuncEntry_CharacterAddExpLevelUP")]
	ClientFuncEntry_CharacterAddExpLevelUP = 22,
	[OriginalName("ClientFuncEntry_CharacterEvaluate")]
	ClientFuncEntry_CharacterEvaluate = 23,
	[OriginalName("ClientFuncEntry_Buddha")]
	ClientFuncEntry_Buddha = 24,
	[OriginalName("ClientFuncEntry_BuddhaDailyBattle")]
	ClientFuncEntry_BuddhaDailyBattle = 25,
	[OriginalName("ClientFuncEntry_BuddhaChallengeBattle")]
	ClientFuncEntry_BuddhaChallengeBattle = 26,
	[OriginalName("ClientFuncEntry_PeakArena")]
	ClientFuncEntry_PeakArena = 27,
	[OriginalName("ClientFuncEntry_PeakArenaMatch")]
	ClientFuncEntry_PeakArenaMatch = 28,
	[OriginalName("ClientFuncEntry_PeakArenaGetDanRwd")]
	ClientFuncEntry_PeakArenaGetDanRwd = 29,
	[OriginalName("ClientFuncEntry_PeakArenaGetFirstRwd")]
	ClientFuncEntry_PeakArenaGetFirstRwd = 30,
	[OriginalName("ClientFuncEntry_PeakArenaMatchLeisure")]
	ClientFuncEntry_PeakArenaMatchLeisure = 31,
	[OriginalName("ClientFuncEntry_SoulSetChange")]
	ClientFuncEntry_SoulSetChange = 32,
	[OriginalName("ClientFuncEntry_GuildInvite")]
	ClientFuncEntry_GuildInvite = 33,
	[OriginalName("ClientFuncEntry_Collection")]
	ClientFuncEntry_Collection = 34,
	[OriginalName("ClientFuncEntry_BattlePass")]
	ClientFuncEntry_BattlePass = 35,
	[OriginalName("ClientFuncEntry_BossChallenge")]
	ClientFuncEntry_BossChallenge = 36,
	[OriginalName("ClientFuncEntry_XianJianReview")]
	ClientFuncEntry_XianJianReview = 37,
	[OriginalName("ClientFuncEntry_CatDiceTable")]
	ClientFuncEntry_CatDiceTable = 38,
	[OriginalName("ClientFuncEntry_ShiLiPoGame")]
	ClientFuncEntry_ShiLiPoGame = 39,
	[OriginalName("ClientFuncEntry_ClimbTower")]
	ClientFuncEntry_ClimbTower = 40,
	[OriginalName("ClientFuncEntry_SoulMerge")]
	ClientFuncEntry_SoulMerge = 41,
	[OriginalName("ClientFuncEntry_JiuruTower")]
	ClientFuncEntry_JiuruTower = 42,
	[OriginalName("ClientFuncEntry_DivineWeapon")]
	ClientFuncEntry_DivineWeapon = 43,
	[OriginalName("ClientFuncEntry_StarCrystal")]
	ClientFuncEntry_StarCrystal = 44,
	[OriginalName("ClientFuncEntry_SoulPropRefine")]
	ClientFuncEntry_SoulPropRefine = 45,
	[OriginalName("ClientFuncEntry_SprintFestival")]
	ClientFuncEntry_SprintFestival = 46,
	[OriginalName("ClientFuncEntry_SpringLionDance")]
	ClientFuncEntry_SpringLionDance = 47,
	[OriginalName("ClientFuncEntry_BattleReport")]
	ClientFuncEntry_BattleReport = 48,
	[OriginalName("ClientFuncEntry_GuildTalentDonate")]
	ClientFuncEntry_GuildTalentDonate = 49,
	[OriginalName("ClientFuncEntry_GuildBattle")]
	ClientFuncEntry_GuildBattle = 50,
	[OriginalName("ClientFuncEntry_Home")]
	ClientFuncEntry_Home = 51,
	[OriginalName("ClientFuncEntry_FlowerPool")]
	ClientFuncEntry_FlowerPool = 52,
	[OriginalName("ClientFuncEntry_HomePlant")]
	ClientFuncEntry_HomePlant = 53,
	[OriginalName("ClientFuncEntry_Travel")]
	ClientFuncEntry_Travel = 54,
	[OriginalName("ClientFuncEntry_HomeMusicGame")]
	ClientFuncEntry_HomeMusicGame = 55,
	[OriginalName("ClientFuncEntry_HomeCookingGame")]
	ClientFuncEntry_HomeCookingGame = 56,
	[OriginalName("ClientFuncEntry_XuanYuanSwordTalentTree")]
	ClientFuncEntry_XuanYuanSwordTalentTree = 57,
	[OriginalName("ClientFuncEntry_WorldMapTime")]
	ClientFuncEntry_WorldMapTime = 58,
	[OriginalName("ClientFuncEntry_HomeReputation")]
	ClientFuncEntry_HomeReputation = 59,
	[OriginalName("ClientFuncEntry_RecoverItemReq")]
	ClientFuncEntry_RecoverItemReq = 60,
	[OriginalName("ClientFuncEntry_ReceiveHomeDailyMissionRewardReq")]
	ClientFuncEntry_ReceiveHomeDailyMissionRewardReq = 61,
	[OriginalName("ClientFuncEntry_BaoQingTianClueNote")]
	ClientFuncEntry_BaoQingTianClueNote = 62,
	[OriginalName("ClientFuncEntry_BaoQingTianNote")]
	ClientFuncEntry_BaoQingTianNote = 63,
	[OriginalName("ClientFuncEntry_BaoQingTian")]
	ClientFuncEntry_BaoQingTian = 64,
	[OriginalName("ClientFuncEntry_BossChallengeEx")]
	ClientFuncEntry_BossChallengeEx = 65,
	[OriginalName("ClientFuncEntry_JianghuPractice")]
	ClientFuncEntry_JianghuPractice = 66,
	[OriginalName("ClientFuncEntry_OneCharUpGrade")]
	ClientFuncEntry_OneCharUpGrade = 67,
	[OriginalName("ClientFuncEntry_AbysslChallenge")]
	ClientFuncEntry_AbysslChallenge = 68,
	[OriginalName("ClientFuncEntry_YiJianLu")]
	ClientFuncEntry_YiJianLu = 69,
	[OriginalName("ClientFuncEntry_PreBattleQuickChange")]
	ClientFuncEntry_PreBattleQuickChange = 70,
	[OriginalName("ClientFuncEntry_TianDiZhanJi")]
	ClientFuncEntry_TianDiZhanJi = 71,
	[OriginalName("ClientFuncEntry_DiyMap")]
	ClientFuncEntry_DiyMap = 72,
	[OriginalName("ClientFuncEntry_NoviceLevelMission")]
	ClientFuncEntry_NoviceLevelMission = 73,
	[OriginalName("ClientFuncEntry_FriendAssist")]
	ClientFuncEntry_FriendAssist = 74,
	[OriginalName("ClientFuncEntry_TiandiJourney")]
	ClientFuncEntry_TiandiJourney = 75,
	[OriginalName("ClientFuncEntry_TearlessGate")]
	ClientFuncEntry_TearlessGate = 76,
	[OriginalName("ClientFuncEntry_QuShuiLiuShang")]
	ClientFuncEntry_QuShuiLiuShang = 77,
	[OriginalName("ClientFuncEntry_FeiHuaLing")]
	ClientFuncEntry_FeiHuaLing = 78,
	[OriginalName("ClientFuncEntry_Atlas")]
	ClientFuncEntry_Atlas = 79,
	[OriginalName("ClientFuncEntry_SoulArrange")]
	ClientFuncEntry_SoulArrange = 80,
	[OriginalName("ClientFuncEntry_FaBao")]
	ClientFuncEntry_FaBao = 81,
	[OriginalName("ClientFuncEntry_YunShan")]
	ClientFuncEntry_YunShan = 82,
	[OriginalName("ClientFuncEntry_CustomizedCharacter")]
	ClientFuncEntry_CustomizedCharacter = 84,
	[OriginalName("ClientFuncEntry_TearlessGateTalent2")]
	ClientFuncEntry_TearlessGateTalent2 = 83,
	[OriginalName("ClientFuncEntry_SelfBuildSect")]
	ClientFuncEntry_SelfBuildSect = 85,
	[OriginalName("ClientFuncEntry_SBSectMechanism")]
	ClientFuncEntry_SBSectMechanism = 86,
	[OriginalName("ClientFuncEntry_HuanShouHangUp")]
	ClientFuncEntry_HuanShouHangUp = 87,
	[OriginalName("ClientFuncEntry_HuanShouWish")]
	ClientFuncEntry_HuanShouWish = 88,
	[OriginalName("ClientFuncEntry_FuYunZhaoLu")]
	ClientFuncEntry_FuYunZhaoLu = 89,
	[OriginalName("ClientFuncEntry_SouShen")]
	ClientFuncEntry_SouShen = 90,
	[OriginalName("ClientFuncEntry_SouShenPvpFast")]
	ClientFuncEntry_SouShenPvpFast = 91,
	[OriginalName("ClientFuncEntry_XiyouRogue")]
	ClientFuncEntry_XiyouRogue = 92,
	[OriginalName("ClientFuncEntry_SouShenActiveTask")]
	ClientFuncEntry_SouShenActiveTask = 93,
	[OriginalName("ClientFuncEntry_JiuRuCompanion")]
	ClientFuncEntry_JiuRuCompanion = 94,
	[OriginalName("ClientFuncEntry_ULRSound")]
	ClientFuncEntry_ULRSound = 95,
	[OriginalName("ClientFuncEntry_ULRCharacter")]
	ClientFuncEntry_ULRCharacter = 96,
	[OriginalName("ClientFuncEntry_TianDiCollect")]
	ClientFuncEntry_TianDiCollect = 97,
	[OriginalName("ClientFuncEntry_XunTianJiEnter")]
	ClientFuncEntry_XunTianJiEnter = 98,
	[OriginalName("ClientFuncEntry_Crossword")]
	ClientFuncEntry_Crossword = 99,
	[OriginalName("ClientFuncEntry_SelectWishJewelry")]
	ClientFuncEntry_SelectWishJewelry = 100,
	[OriginalName("ClientFuncEntry_GDTribulation")]
	ClientFuncEntry_GDTribulation = 101,
	[OriginalName("ClientFuncEntry_RelicBattle")]
	ClientFuncEntry_RelicBattle = 102,
	[OriginalName("ClientFuncEntry_GDTribulationBossBattle")]
	ClientFuncEntry_GDTribulationBossBattle = 103,
	[OriginalName("ClientFuncEntry_BotGameAssist")]
	ClientFuncEntry_BotGameAssist = 104
}
