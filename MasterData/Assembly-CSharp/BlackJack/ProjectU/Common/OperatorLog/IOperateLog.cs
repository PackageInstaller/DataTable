using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.CommonDefine.CommonDefine;
using ProjectU.LogicComp.Comp.Base.ClimbTower;

namespace BlackJack.ProjectU.Common.OperatorLog;

public interface IOperateLog
{
	void OutPutRechargeOperateLog(string _1, string _1, RechargeType _1, int _1, int _1, string _1 = null);

	void OutputLevelUpOperateLog(int _1, int _1, long _1);

	void OutputMoneyOperateLog(CurrencyType _1, long _1, long _1, GameFunctionType _1, string _1, string _1 = null);

	void OutputMockMoneyOperateLog(MockCurrencyType _1, long _1, long _1, GameFunctionType _1, string _1);

	void OutputAppointOperateLog(int _1, DateTime _1, AppointInfo _1);

	void OutputDistrictPrestigeExpOperateLog(DistrictType _1, long _1, long _1, GameFunctionType _1, string _1);

	void OutputActivityFreshProgressStatusOperateLog(int _1, long _1, long _1, GameFunctionType _1, string _1);

	void OutputItemOperateLog(ItemType _1, int _1, int _1, GameFunctionType _1, string _1, string _1 = null);

	void OutputArenaFightDefenderOperateLog(string _1, bool _1, ulong _1, BattleControlType _1, int _1, int _1, bool _1, BattleRecord _1, BattleStatisticsInfo _1 = null);

	void OutputArenaFightAttackOperateLog(bool _1, ulong _1, BattleControlType _1, int _1, int _1, bool _1, BattleRecord _1, BattleStatisticsInfo _1 = null);

	void OutputFightOperateLog(int _1, BattleType _1, BattleControlType _1, BattleResult _1, BattleRecord _1 = null, BattleStatisticsInfo _1 = null, int? _1 = null, int? _1 = null, string _1 = null, object _1 = null, object _1 = null);

	void OutputShopTradeOperateLog(StoreType _1, int _1, int _1, int _1, IEnumerable<BagItem> _1, CurrencyType _1, int _1);

	void OutputSocontactOperateLog(SocialType _1, string _1, string _1, int _1, string _1 = null);

	void OutputCharLevelUp(int _1, HeroLevelAction _1, GameFunctionType _1, int _1, int _1);

	void OutputCharInnerPower(int _1, int _1, int _1, InnerPowerBranch _1, int _1);

	void OutputActivityOperateLog(ActivityType _1, int _1, ActivityStatusType _1);

	void OutputGetTaskOperateLog(GetTaskType _1, int _1, GetTaskResult _1, string _1 = null);

	void OutputFinishTaskOperateLog(FinishTaskType _1, int _1, FinishTaskResult _1, IEnumerable<int> _1 = null);

	void OutputAchievementOperateLog(AchievementType _1, int _1);

	void OutputCharWeaponLevelUpLog(int _1, int _1, int _1, int _1, int _1, string _1 = null);

	void OutputCharSoulLog(int _1, int _1, int _1, HeroSoulAction _1, int _1, int _1, long _1, int _1, string _1 = null);

	void OutputCharSoulLevelUpLog(int _1, int _1, int _1, int _1, long _1, int _1, int _1, string _1 = null);

	void OutputCharEquipLog(int _1, int _1, int _1, CharacterEquipType _1, int _1, int _1, string _1 = null);

	void OutputCharAchieveLog(int _1, int _1, int _1, CharacterAchievementCompleteType _1, int _1, string _1 = null);

	void OutputCharDestinyLog(int _1, int _1, int _1, int _1, int _1, int _1, string _1 = null);

	void OutputExperienceLog(int _1, int _1, string _1 = null);

	void OutputRoleBuildChangeNameOperateLog();

	void OutputChatOperateLog(ChatChannelType _1, string _1, string _1 = null);

	void OutputReportOperateLog(ReportRoom _1, string _1, int _1, string _1);

	void OutputSanTuChuanBattleOperateLog(int _1, int _1, int _1, int _1, int _1, ItemInfo _1, int _1);

	void OutputSanTuChuanEventOperateLog(int _1, int _1, string _1, string _1, string _1);

	void OutputSanTuChuanSweepOperateLog(int _1);

	void OutputActivityUnrealSea(UnrealSeaSectionType _1, int _1, int _1);

	void OutputActivityStrangeMaze(int _1, int _1, string _1);

	void OutputPeakArenaOperateLog(ulong _1, int _1, int _1, int _1, bool _1, int _1, int _1, int _1, int _1, int _1, int _1, int _1, int _1, int _1, BattleRecord _1, BattleStatisticsInfo _1, List<BanPickInfo> _1, PeakArenaPlayerPlayOffInfo _1);

	void OutputPeakArenaPlayerBoxOperateLog(int _1, List<CharInstanceInfo> _1, List<CharInstanceInfo> _1, PeakArenaPlayerPlayOffInfo _1);

	void OutputPVPLobbyOperateLog(ulong _1, bool _1, int _1, int _1, int _1, int _1, int _1, BattleRecord _1, BattleStatisticsInfo _1, List<BanPickInfo> _1, Dictionary<string, object> _1);

	void OutputScoreChangeOperateLog(string _1, ScoreType _1, string _1, ScoreChangeType _1, int _1, int _1, int _1, int _1, string _1 = null);

	void OutputClimbTowerCompleteEventOperateLog(IClimbTowerGame _1, int _1, int _1, ClimbTowerCompletedWayPointEventResult _1);

	void OutputClimbTowerQuitOperateLog(int _1, int _1, int _1, int _1);

	void OutputClimbTowerReviveCharIdOperateLog(IClimbTowerGame _1, int _1, Dictionary<CurrencyType, int> _1);

	void OutputWebActivityPveBattleInfo(WebActivityEventId _1, bool _1, string _1 = null, bool? _1 = null, int _1 = 0);

	void OutputWebActivityPveBattleInfo(WebActivityEventId _1, int _1, string _1 = null);

	void OutputWebActivityArenaInfo(bool _1);

	void OutputWebActivityShare(WebActivityEventId _1);

	void OutputWebActivityLogin();

	void OutputWebActivityDailyTask(WebActivityEventId _1, string _1 = null);

	void OutputWebActivityLottery(WebActivityEventId _1, string _1 = null, string _1 = null);

	void OutputWebActivityConsumeCurrency(CurrencyType _1, string _1 = null, string _1 = null, string _1 = null);

	void OutputWebActivityConsumeMockCurrency(MockCurrencyType _1, string _1 = null, string _1 = null, string _1 = null);

	void OutputWebActivityGetCurrency(CurrencyType _1, string _1 = null);

	void OutputWebActivityRemoveItem(ItemType _1, int _1, string _1 = null);

	void OutputWebActivityBuyEnergy();

	void OutputWebActivityDevelop(WebActivityEventId _1, int? _1 = null, ItemType? _1 = null, int? _1 = null, int? _1 = null, CurrencyType? _1 = null, int? _1 = null);

	void OutPutWebActivityPlayerLevelUp(int _1);

	void OutputWebActivityRechargeRMB(int _1, string _1, PayWay _1);

	void OutputWebActivityFight(int _1);

	void OutputCharStarCrystalLog(int _1, int _1, CharacterStarCrystalCondenseLog _1, int _1, string _1 = null);

	void OutputWebActivityOperateLog2(string _1, WebActivityEventId _1, Dictionary<object, object> _1 = null);

	void OutputWebActivityOperateLog(string _1, WebActivityEventId _1, Dictionary<string, string> _1 = null);

	void OutputWebActivityCharFragmentDelegateMission(int _1, IEnumerable<BagItem> _1);

	void OutputWebActivityGetStageHideItem(BattleType _1, int _1, List<BagItem> _1);

	void OutputWebActivityTeamBattle(string _1, BattleType _1, int _1, bool _1, BattleRecord _1);

	void OutputSoulRedefineOperateLog(SoulItemInfo _1, SoulItemInfo _1, bool _1, int _1, int _1, string _1 = null);

	void OutputSoulRemakeGenerateStepOperateLog(SoulItemInfo _1, List<SoulItemInfo> _1, int? _1, string _1 = null);

	void OutputSoulRemakeSelectStepOperateLog(SoulItemInfo _1, List<SoulItemInfo> _1, SoulItemInfo _1, string _1 = null);

	void OutputHeroSkinOperateLog(int _1, int _1, int _1, string _1 = null);

	void OutputGuildBattleDefenseLog(ulong _1, int _1, string _1, string _1, List<string> _1 = null, string _1 = null);

	void OutputHomeCookingOperateLog(int _1, int _1, int _1, int _1, int _1, int _1, bool _1, string _1 = null);

	void OutputHomeFlowerPoolOperateLog(int _1, int _1, int _1, int _1, long _1, string _1 = null);

	void OutputHomeSceneOperateLog(HomeSceneCustsomizePosType _1, int _1, HomeSceneCustsomizeObjectType _1, int _1, long? _1, string _1 = null);

	void OutputHomeBuildingUpgradeOperateLog(int _1, int _1, string _1, int _1, int _1);

	void OutputHomeBuildFarmOperateLog(int _1, int _1, int _1, int _1, int _1, string _1);

	void OutputHomeBuildTourOperateLog(int _1, int _1, int _1, List<HomeTravelCharacterInfo> _1, int _1, string _1, int _1, List<int> _1, List<int> _1, string _1, int _1);

	void OutputHomeReputationOperateLog(int _1, int _1, string _1, int _1, int _1, int _1, int _1);

	void OutputOptionalPackageOperateLog(int _1, long _1, List<ItemInfo> _1, bool _1, string _1 = null);

	void OutputTratumrefineOperateLog(int _1, int _1, int _1, int _1, long _1, int _1, int _1, int _1, bool? _1, int _1, int _1, Dictionary<PropertiesId, int> _1);

	void OutputLearnInnerForceArcaneSkillOperateLog(int _1, int _1, int _1, int _1, int _1);

	void OutputCliqueChallengeEventOperateLog(int _1, string _1, List<int> _1, List<CliqueChallengeOperateLogHeroInfo> _1, int _1, string _1 = null);

	void OutputTearlessGateEventOperateLog(int _1, int _1, string _1, int _1, int _1, Dictionary<string, string> _1, int _1, Dictionary<string, string> _1, string _1 = null);

	void OutputTearlessGateBattleOperateLog(int _1, int _1, TearlessGateEventType _1, int _1, int _1, bool _1, Dictionary<string, string> _1, List<int> _1, bool _1, int _1, int _1, Dictionary<string, string> _1, string _1 = null);

	void OutputTearlessGateGameFinishOperateLog(int _1, int _1, string _1 = null);

	void OutputFaBaoJuhuaOperateLog(int _1, int _1, int _1, int _1, List<ItemInfo> _1);

	void OutputFaBaoLianFaOperateLog(int _1, int _1, int _1, int _1, Dictionary<int, int> _1);

	void OutputFaBaoJieqiOperateLog(int _1, int _1, int _1, int _1, int _1, int _1, List<ItemInfo> _1);

	void OutputFaBaoLinbaoOperateLog(int _1, int _1, List<ItemInfo> _1, Dictionary<int, int> _1, int _1);

	void OutputYunShanOperateLog(int? _1, int? _1, YunShanEventTriggerType _1, YunShanLogAction _1, bool _1, int _1, int? _1, List<int> _1, List<YunShanLogSkillInfo> _1, YunShanLogGuardInfo _1);

	void OutputCustomCardPoolOperateLog(int _1, string _1, IEnumerable<int> _1);

	void OutputSBSectHuanShouOperateLog(int _1, int _1, long _1, int _1, int _1, List<int> _1, string _1);

	void OutputSBSectShiTuOperateLog(int _1, List<int> _1, SBSectCustomizedActorInfo _1, List<int> _1, List<int> _1);

	void OutputSBSectOrganOperateLog(int _1, int _1, int _1, int _1, string _1, string _1 = null);

	void OutputSBSectCityInfo(int _1, int _1, int _1, int _1);

	void OutputSBSectSaveCityDefenceInfo(int _1, SBSectCityDefenceInfo _1);

	void OutputSBSectBattleMatchRefusal(int _1, string _1);

	void OutputSBSectBattleMatchTimeout(int _1, string _1);

	void OutputSBSectCityChallengeFinish(int _1, bool _1, string _1, bool _1, SBSectCityDefenceInfo _1, BattleRecord _1, BattleStatisticsInfo _1, int _1, int _1, int _1, int _1, List<BagItem> _1, List<int> _1, Dictionary<int, int> _1, SBSectHuanShouPrefabInstance _1);

	void OutputSBSectCityChallengeQuit(int _1, string _1, bool _1, int _1);

	void OutputSBSectCityChallengeTimeout(int _1, string _1, bool _1, int _1);

	void OutputSouShenLuanKong(SouShenDayPeriod _1, int _1, int _1, List<int> _1, List<int> _1, List<int> _1, int _1, int _1);

	void OutputSouShenFuZu(int _1, SouShenCardGroupInfo _1);

	void OutputSouShenDiTuFight(int _1, BattleType _1, int _1, int _1, int _1, BattleRecord _1, BattleStatisticsInfo _1, string _1 = null);

	void OutputSouShenHunFu(int _1, int _1, int _1, int _1, int _1, int? _1 = null);

	void OutputSouShenHunFu(List<BagItem> _1, int _1, int? _1 = null);

	void OutputSouShenDitu(int _1, SouShenDituStatus _1, bool? _1 = null);

	void OutputSouShenPVPFight(int _1, ulong _1, int _1, int _1, BattleRecord _1, BattleStatisticsInfo _1, int _1);

	void OutputXiyouLingYang(XiyouGameInfo _1, int _1, List<int> _1 = null, int _1 = 0, int _1 = 0);

	void OutputXiyouBenYuan(ConfigDataXiyouFacultyInfo _1);

	void OutputFengShenOperateLog(FengShenRoundInfo _1, FengShenLogAction? _1 = null, string _1 = null, bool? _1 = null);

	void OutputGDTribulationOperateLog(int _1, int _1, int _1, int _1, Dictionary<string, object> _1);

	void OutputBotGameOperateLog(int _1, int _1, BotGameDisplayInfo _1, BotGameBottedInfo _1);
}
