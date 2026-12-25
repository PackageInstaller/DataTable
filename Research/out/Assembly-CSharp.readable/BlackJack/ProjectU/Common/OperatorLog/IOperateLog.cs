using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.CommonDefine.CommonDefine;
using ProjectU.LogicComp.Comp.Base.ClimbTower;

namespace BlackJack.ProjectU.Common.OperatorLog;

public interface IOperateLog
{
	void OutPutRechargeOperateLog(string p1, string p2, RechargeType p3, int p4, int p5, string p6 = null);

	void OutputLevelUpOperateLog(int p1, int p2, long p3);

	void OutputMoneyOperateLog(CurrencyType p1, long p2, long p3, GameFunctionType p4, string p5, string p6 = null);

	void OutputMockMoneyOperateLog(MockCurrencyType p1, long p2, long p3, GameFunctionType p4, string p5);

	void OutputAppointOperateLog(int p1, DateTime p2, AppointInfo p3);

	void OutputDistrictPrestigeExpOperateLog(DistrictType p1, long p2, long p3, GameFunctionType p4, string p5);

	void OutputActivityFreshProgressStatusOperateLog(int p1, long p2, long p3, GameFunctionType p4, string p5);

	void OutputItemOperateLog(ItemType p1, int p2, int p3, GameFunctionType p4, string p5, string p6 = null);

	void OutputArenaFightDefenderOperateLog(string p1, bool p2, ulong p3, BattleControlType p4, int p5, int p6, bool p7, BattleRecord p8, BattleStatisticsInfo p9 = null);

	void OutputArenaFightAttackOperateLog(bool p1, ulong p2, BattleControlType p3, int p4, int p5, bool p6, BattleRecord p7, BattleStatisticsInfo p8 = null);

	void OutputFightOperateLog(int p1, BattleType p2, BattleControlType p3, BattleResult p4, BattleRecord p5 = null, BattleStatisticsInfo p6 = null, int? p7 = null, int? p8 = null, string p9 = null, object p10 = null, object p11 = null);

	void OutputShopTradeOperateLog(StoreType p1, int p2, int p3, int p4, IEnumerable<BagItem> p5, CurrencyType p6, int p7);

	void OutputSocontactOperateLog(SocialType p1, string p2, string p3, int p4, string p5 = null);

	void OutputCharLevelUp(int p1, HeroLevelAction p2, GameFunctionType p3, int p4, int p5);

	void OutputCharInnerPower(int p1, int p2, int p3, InnerPowerBranch p4, int p5);

	void OutputActivityOperateLog(ActivityType p1, int p2, ActivityStatusType p3);

	void OutputGetTaskOperateLog(GetTaskType p1, int p2, GetTaskResult p3, string p4 = null);

	void OutputFinishTaskOperateLog(FinishTaskType p1, int p2, FinishTaskResult p3, IEnumerable<int> p4 = null);

	void OutputAchievementOperateLog(AchievementType p1, int p2);

	void OutputCharWeaponLevelUpLog(int p1, int p2, int p3, int p4, int p5, string p6 = null);

	void OutputCharSoulLog(int p1, int p2, int p3, HeroSoulAction p4, int p5, int p6, long p7, int p8, string p9 = null);

	void OutputCharSoulLevelUpLog(int p1, int p2, int p3, int p4, long p5, int p6, int p7, string p8 = null);

	void OutputCharEquipLog(int p1, int p2, int p3, CharacterEquipType p4, int p5, int p6, string p7 = null);

	void OutputCharAchieveLog(int p1, int p2, int p3, CharacterAchievementCompleteType p4, int p5, string p6 = null);

	void OutputCharDestinyLog(int p1, int p2, int p3, int p4, int p5, int p6, string p7 = null);

	void OutputExperienceLog(int p1, int p2, string p3 = null);

	void OutputRoleBuildChangeNameOperateLog();

	void OutputChatOperateLog(ChatChannelType p1, string p2, string p3 = null);

	void OutputReportOperateLog(ReportRoom p1, string p2, int p3, string p4);

	void OutputSanTuChuanBattleOperateLog(int p1, int p2, int p3, int p4, int p5, ItemInfo p6, int p7);

	void OutputSanTuChuanEventOperateLog(int p1, int p2, string p3, string p4, string p5);

	void OutputSanTuChuanSweepOperateLog(int p1);

	void OutputActivityUnrealSea(UnrealSeaSectionType p1, int p2, int p3);

	void OutputActivityStrangeMaze(int p1, int p2, string p3);

	void OutputPeakArenaOperateLog(ulong p1, int p2, int p3, int p4, bool p5, int p6, int p7, int p8, int p9, int p10, int p11, int p12, int p13, int p14, BattleRecord p15, BattleStatisticsInfo p16, List<BanPickInfo> p17, PeakArenaPlayerPlayOffInfo p18);

	void OutputPeakArenaPlayerBoxOperateLog(int p1, List<CharInstanceInfo> p2, List<CharInstanceInfo> p3, PeakArenaPlayerPlayOffInfo p4);

	void OutputPVPLobbyOperateLog(ulong p1, bool p2, int p3, int p4, int p5, int p6, int p7, BattleRecord p8, BattleStatisticsInfo p9, List<BanPickInfo> p10, Dictionary<string, object> p11);

	void OutputScoreChangeOperateLog(string p1, ScoreType p2, string p3, ScoreChangeType p4, int p5, int p6, int p7, int p8, string p9 = null);

	void OutputClimbTowerCompleteEventOperateLog(IClimbTowerGame p1, int p2, int p3, ClimbTowerCompletedWayPointEventResult p4);

	void OutputClimbTowerQuitOperateLog(int p1, int p2, int p3, int p4);

	void OutputClimbTowerReviveCharIdOperateLog(IClimbTowerGame p1, int p2, Dictionary<CurrencyType, int> p3);

	void OutputWebActivityPveBattleInfo(WebActivityEventId p1, bool p2, string p3 = null, bool? p4 = null, int p5 = 0);

	void OutputWebActivityPveBattleInfo(WebActivityEventId p1, int p2, string p3 = null);

	void OutputWebActivityArenaInfo(bool p1);

	void OutputWebActivityShare(WebActivityEventId p1);

	void OutputWebActivityLogin();

	void OutputWebActivityDailyTask(WebActivityEventId p1, string p2 = null);

	void OutputWebActivityLottery(WebActivityEventId p1, string p2 = null, string p3 = null);

	void OutputWebActivityConsumeCurrency(CurrencyType p1, string p2 = null, string p3 = null, string p4 = null);

	void OutputWebActivityConsumeMockCurrency(MockCurrencyType p1, string p2 = null, string p3 = null, string p4 = null);

	void OutputWebActivityGetCurrency(CurrencyType p1, string p2 = null);

	void OutputWebActivityRemoveItem(ItemType p1, int p2, string p3 = null);

	void OutputWebActivityBuyEnergy();

	void OutputWebActivityDevelop(WebActivityEventId p1, int? p2 = null, ItemType? p3 = null, int? p4 = null, int? p5 = null, CurrencyType? p6 = null, int? p7 = null);

	void OutPutWebActivityPlayerLevelUp(int p1);

	void OutputWebActivityRechargeRMB(int p1, string p2, PayWay p3);

	void OutputWebActivityFight(int p1);

	void OutputCharStarCrystalLog(int p1, int p2, CharacterStarCrystalCondenseLog p3, int p4, string p5 = null);

	void OutputWebActivityOperateLog2(string p1, WebActivityEventId p2, Dictionary<object, object> p3 = null);

	void OutputWebActivityOperateLog(string p1, WebActivityEventId p2, Dictionary<string, string> p3 = null);

	void OutputWebActivityCharFragmentDelegateMission(int p1, IEnumerable<BagItem> p2);

	void OutputWebActivityGetStageHideItem(BattleType p1, int p2, List<BagItem> p3);

	void OutputWebActivityTeamBattle(string p1, BattleType p2, int p3, bool p4, BattleRecord p5);

	void OutputSoulRedefineOperateLog(SoulItemInfo p1, SoulItemInfo p2, bool p3, int p4, int p5, string p6 = null);

	void OutputSoulRemakeGenerateStepOperateLog(SoulItemInfo p1, List<SoulItemInfo> p2, int? p3, string p4 = null);

	void OutputSoulRemakeSelectStepOperateLog(SoulItemInfo p1, List<SoulItemInfo> p2, SoulItemInfo p3, string p4 = null);

	void OutputHeroSkinOperateLog(int p1, int p2, int p3, string p4 = null);

	void OutputGuildBattleDefenseLog(ulong p1, int p2, string p3, string p4, List<string> p5 = null, string p6 = null);

	void OutputHomeCookingOperateLog(int p1, int p2, int p3, int p4, int p5, int p6, bool p7, string p8 = null);

	void OutputHomeFlowerPoolOperateLog(int p1, int p2, int p3, int p4, long p5, string p6 = null);

	void OutputHomeSceneOperateLog(HomeSceneCustsomizePosType p1, int p2, HomeSceneCustsomizeObjectType p3, int p4, long? p5, string p6 = null);

	void OutputHomeBuildingUpgradeOperateLog(int p1, int p2, string p3, int p4, int p5);

	void OutputHomeBuildFarmOperateLog(int p1, int p2, int p3, int p4, int p5, string p6);

	void OutputHomeBuildTourOperateLog(int p1, int p2, int p3, List<HomeTravelCharacterInfo> p4, int p5, string p6, int p7, List<int> p8, List<int> p9, string p10, int p11);

	void OutputHomeReputationOperateLog(int p1, int p2, string p3, int p4, int p5, int p6, int p7);

	void OutputOptionalPackageOperateLog(int p1, long p2, List<ItemInfo> p3, bool p4, string p5 = null);

	void OutputTratumrefineOperateLog(int p1, int p2, int p3, int p4, long p5, int p6, int p7, int p8, bool? p9, int p10, int p11, Dictionary<PropertiesId, int> p12);

	void OutputLearnInnerForceArcaneSkillOperateLog(int p1, int p2, int p3, int p4, int p5);

	void OutputCliqueChallengeEventOperateLog(int p1, string p2, List<int> p3, List<CliqueChallengeOperateLogHeroInfo> p4, int p5, string p6 = null);

	void OutputTearlessGateEventOperateLog(int p1, int p2, string p3, int p4, int p5, Dictionary<string, string> p6, int p7, Dictionary<string, string> p8, string p9 = null);

	void OutputTearlessGateBattleOperateLog(int p1, int p2, TearlessGateEventType p3, int p4, int p5, bool p6, Dictionary<string, string> p7, List<int> p8, bool p9, int p10, int p11, Dictionary<string, string> p12, string p13 = null);

	void OutputTearlessGateGameFinishOperateLog(int p1, int p2, string p3 = null);

	void OutputFaBaoJuhuaOperateLog(int p1, int p2, int p3, int p4, List<ItemInfo> p5);

	void OutputFaBaoLianFaOperateLog(int p1, int p2, int p3, int p4, Dictionary<int, int> p5);

	void OutputFaBaoJieqiOperateLog(int p1, int p2, int p3, int p4, int p5, int p6, List<ItemInfo> p7);

	void OutputFaBaoLinbaoOperateLog(int p1, int p2, List<ItemInfo> p3, Dictionary<int, int> p4, int p5);

	void OutputYunShanOperateLog(int? p1, int? p2, YunShanEventTriggerType p3, YunShanLogAction p4, bool p5, int p6, int? p7, List<int> p8, List<YunShanLogSkillInfo> p9, YunShanLogGuardInfo p10);

	void OutputCustomCardPoolOperateLog(int p1, string p2, IEnumerable<int> p3);

	void OutputSBSectHuanShouOperateLog(int p1, int p2, long p3, int p4, int p5, List<int> p6, string p7);

	void OutputSBSectShiTuOperateLog(int p1, List<int> p2, SBSectCustomizedActorInfo p3, List<int> p4, List<int> p5);

	void OutputSBSectOrganOperateLog(int p1, int p2, int p3, int p4, string p5, string p6 = null);

	void OutputSBSectCityInfo(int p1, int p2, int p3, int p4);

	void OutputSBSectSaveCityDefenceInfo(int p1, SBSectCityDefenceInfo p2);

	void OutputSBSectBattleMatchRefusal(int p1, string p2);

	void OutputSBSectBattleMatchTimeout(int p1, string p2);

	void OutputSBSectCityChallengeFinish(int p1, bool p2, string p3, bool p4, SBSectCityDefenceInfo p5, BattleRecord p6, BattleStatisticsInfo p7, int p8, int p9, int p10, int p11, List<BagItem> p12, List<int> p13, Dictionary<int, int> p14, SBSectHuanShouPrefabInstance p15);

	void OutputSBSectCityChallengeQuit(int p1, string p2, bool p3, int p4);

	void OutputSBSectCityChallengeTimeout(int p1, string p2, bool p3, int p4);

	void OutputSouShenLuanKong(SouShenDayPeriod p1, int p2, int p3, List<int> p4, List<int> p5, List<int> p6, int p7, int p8);

	void OutputSouShenFuZu(int p1, SouShenCardGroupInfo p2);

	void OutputSouShenDiTuFight(int p1, BattleType p2, int p3, int p4, int p5, BattleRecord p6, BattleStatisticsInfo p7, string p8 = null);

	void OutputSouShenHunFu(int p1, int p2, int p3, int p4, int p5, int? p6 = null);

	void OutputSouShenHunFu(List<BagItem> p1, int p2, int? p3 = null);

	void OutputSouShenDitu(int p1, SouShenDituStatus p2, bool? p3 = null);

	void OutputSouShenPVPFight(int p1, ulong p2, int p3, int p4, BattleRecord p5, BattleStatisticsInfo p6, int p7);

	void OutputXiyouLingYang(XiyouGameInfo p1, int p2, List<int> p3 = null, int p4 = 0, int p5 = 0);

	void OutputXiyouBenYuan(ConfigDataXiyouFacultyInfo p1);

	void OutputFengShenOperateLog(FengShenRoundInfo p1, FengShenLogAction? p2 = null, string p3 = null, bool? p4 = null);

	void OutputGDTribulationOperateLog(int p1, int p2, int p3, int p4, Dictionary<string, object> p5);

	void OutputBotGameOperateLog(int p1, int p2, BotGameDisplayInfo p3, BotGameBottedInfo p4);
}
