using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum MissionType
{
	[OriginalName("MissionType_None")]
	MissionType_None = 0,
	[OriginalName("MissionType_DailyMission")]
	MissionType_DailyMission = 1,
	[OriginalName("MissionType_Challenge")]
	MissionType_Challenge = 2,
	[OriginalName("MissionType_Achievements")]
	MissionType_Achievements = 3,
	[OriginalName("MissionType_Novice")]
	MissionType_Novice = 4,
	[OriginalName("MissionType_Hide")]
	MissionType_Hide = 5,
	[OriginalName("MissionType_Camp")]
	MissionType_Camp = 6,
	[OriginalName("MissionType_CliqueManual")]
	MissionType_CliqueManual = 7,
	[OriginalName("MissionType_ArenaChallenge")]
	MissionType_ArenaChallenge = 8,
	[OriginalName("MissionType_StrangeMazeDaily")]
	MissionType_StrangeMazeDaily = 9,
	[OriginalName("MissionType_StrangeMazeChallenge")]
	MissionType_StrangeMazeChallenge = 10,
	[OriginalName("MissionType_Mozi")]
	MissionType_Mozi = 11,
	[OriginalName("MissionType_MoziDaily")]
	MissionType_MoziDaily = 12,
	[OriginalName("MissionType_Buddha")]
	MissionType_Buddha = 13,
	[OriginalName("MissionType_BuddhaDaily")]
	MissionType_BuddhaDaily = 14,
	[OriginalName("MissionType_BackFlow")]
	MissionType_BackFlow = 15,
	[OriginalName("MissionType_ShilipoGame")]
	MissionType_ShilipoGame = 16,
	[OriginalName("MissionType_BattlePassDaily")]
	MissionType_BattlePassDaily = 17,
	[OriginalName("MissionType_BattlePassWeekly")]
	MissionType_BattlePassWeekly = 18,
	[OriginalName("MissionType_BattlePass")]
	MissionType_BattlePass = 19,
	[OriginalName("MissionType_ClimbTower")]
	MissionType_ClimbTower = 20,
	[OriginalName("MissionType_SpringFestivalPrayer")]
	MissionType_SpringFestivalPrayer = 21,
	[OriginalName("MissionType_SpringFestivalLionDance")]
	MissionType_SpringFestivalLionDance = 22,
	[OriginalName("MissionType_SpringFestivalMakeMoneyInfo")]
	MissionType_SpringFestivalMakeMoneyInfo = 23,
	[OriginalName("MissionType_SpringFestivalWordsAuspicious")]
	MissionType_SpringFestivalWordsAuspicious = 24,
	[OriginalName("MissionType_CharacterSkin")]
	MissionType_CharacterSkin = 25,
	[OriginalName("MissionType_GuildConvene")]
	MissionType_GuildConvene = 26,
	[OriginalName("MissionType_HomeTravel")]
	MissionType_HomeTravel = 27,
	[OriginalName("MissionType_HomeMusicGame")]
	MissionType_HomeMusicGame = 28,
	[OriginalName("MissionType_HomeCooking")]
	MissionType_HomeCooking = 29,
	[OriginalName("MissionType_GlobalBossChallengeEx")]
	MissionType_GlobalBossChallengeEx = 30,
	[OriginalName("MissionType_CliqueChallengeDaily")]
	MissionType_CliqueChallengeDaily = 31,
	[OriginalName("MissionType_YiJianLu")]
	MissionType_YiJianLu = 32,
	[OriginalName("MissionType_TianDiZhanJi")]
	MissionType_TianDiZhanJi = 33,
	[OriginalName("MissionType_NoviceLevelMission")]
	MissionType_NoviceLevelMission = 34,
	[OriginalName("MissionType_Grow")]
	MissionType_Grow = 35,
	[OriginalName("MissionType_Campaign")]
	MissionType_Campaign = 36,
	[OriginalName("MissionType_Arena")]
	MissionType_Arena = 37,
	[OriginalName("MissionType_Collection")]
	MissionType_Collection = 38,
	[OriginalName("MissionType_Activity")]
	MissionType_Activity = 39,
	[OriginalName("MissionType_GrowOverview")]
	MissionType_GrowOverview = 40,
	[OriginalName("MissionType_CampaignOverview")]
	MissionType_CampaignOverview = 41,
	[OriginalName("MissionType_ArenaOverview")]
	MissionType_ArenaOverview = 42,
	[OriginalName("MissionType_CollectionOverview")]
	MissionType_CollectionOverview = 43,
	[OriginalName("MissionType_ActivityOverview")]
	MissionType_ActivityOverview = 44,
	[OriginalName("MissionType_ActivityDaily")]
	MissionType_ActivityDaily = 45,
	[OriginalName("MissionType_TearlessGate")]
	MissionType_TearlessGate = 46,
	[OriginalName("MissionType_QuShuiLiuShang")]
	MissionType_QuShuiLiuShang = 47,
	[OriginalName("MissionType_TearlessGateWeekly")]
	MissionType_TearlessGateWeekly = 48,
	[OriginalName("MissionType_Fish")]
	MissionType_Fish = 49,
	[OriginalName("MissionType_FishDaily")]
	MissionType_FishDaily = 50,
	[OriginalName("MissionType_TearlessGateFaBao")]
	MissionType_TearlessGateFaBao = 52,
	[OriginalName("MissionType_RefineDemonInfo")]
	MissionType_RefineDemonInfo = 53,
	[OriginalName("MissionType_RefineDemonChallenge")]
	MissionType_RefineDemonChallenge = 54,
	[OriginalName("MissionType_SBSectReputationSeason")]
	MissionType_SBSectReputationSeason = 55,
	[OriginalName("MissionType_SBSectReputationWeekly")]
	MissionType_SBSectReputationWeekly = 56,
	[OriginalName("MissionType_SouShen")]
	MissionType_SouShen = 57,
	[OriginalName("MissionType_HiddenDaily")]
	MissionType_HiddenDaily = 58,
	[OriginalName("MissionType_Xiyou")]
	MissionType_Xiyou = 59,
	[OriginalName("MissionType_SouShenActiveTask")]
	MissionType_SouShenActiveTask = 60,
	[OriginalName("MissionType_RiftReview")]
	MissionType_RiftReview = 61,
	[OriginalName("MissionType_ShenLinJinDan")]
	MissionType_ShenLinJinDan = 62,
	[OriginalName("MissionType_FaBaoChallenge")]
	MissionType_FaBaoChallenge = 63,
	[OriginalName("MissionType_CliqueChallengeSMatchRacing")]
	MissionType_CliqueChallengeSMatchRacing = 64,
	[OriginalName("MissionType_Fengshen")]
	MissionType_Fengshen = 65,
	[OriginalName("MissionType_PeakArenaPlus")]
	MissionType_PeakArenaPlus = 66,
	[OriginalName("MissionType_HotSpring")]
	MissionType_HotSpring = 67,
	[OriginalName("MissionType_HotSpringDaily")]
	MissionType_HotSpringDaily = 68,
	[OriginalName("MissionType_RelicBattle")]
	MissionType_RelicBattle = 69,
	[OriginalName("MissionType_CTriditionalStyle")]
	MissionType_CTriditionalStyle = 70,
	[OriginalName("MissionType_PeakArenaAchieveTask")]
	MissionType_PeakArenaAchieveTask = 71,
	[OriginalName("MissionType_JiuRuPro")]
	MissionType_JiuRuPro = 72,
	[OriginalName("MissionType_CelebrityStory")]
	MissionType_CelebrityStory = 73,
	[OriginalName("MissionType_SpringStory")]
	MissionType_SpringStory = 74,
	[OriginalName("MissionType_SimulationGame")]
	MissionType_SimulationGame = 75,
	[OriginalName("MissionType_PeakArenaOldWorld")]
	MissionType_PeakArenaOldWorld = 76,
	[OriginalName("MissionType_SixXueXu")]
	MissionType_SixXueXu = 77,
	[OriginalName("MissionType_TaiWuXiShuai")]
	MissionType_TaiWuXiShuai = 78,
	[OriginalName("MissionType_ArenaCopreation")]
	MissionType_ArenaCopreation = 79,
	[OriginalName("MissionType_MajorBattleField")]
	MissionType_MajorBattleField = 80
}
