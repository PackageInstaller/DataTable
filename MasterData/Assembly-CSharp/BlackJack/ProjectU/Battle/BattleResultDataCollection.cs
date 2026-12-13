using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.PlayerContext;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Protocol;
using BlackJack.ProjectU.UI;
using BlackJack.ProjectU.Utility;
using BlackJack.ProjectU.WorldMap;
using UnityEngine;

namespace BlackJack.ProjectU.Battle;

public class BattleResultDataCollection
{
	public struct ActorResultInfo
	{
		public int id;

		public int preExp;

		public int preLevel;
	}

	public struct EnemyResultInfo
	{
		public int charId;

		public int count;

		public int perMoney;
	}

	public struct PeakArenaResultFeatureData
	{
		public bool isPeakArenaBo3;

		public bool isFinalPeakArenaBo3;

		public DateTime peakArenaBo3ContinueStartTime;

		public int prePeakArenaGrade;

		public int prePeakArenaStar;

		public int prePeakArenaScore;

		public int prePeakArenaHotExp;

		public int curPeakArenaGrade;

		public int curPeakArenaStar;

		public int curPeakArenaScore;

		public int curPeakArenaHotExp;

		public int curPeakArenaRank;

		public int peakArenaWinGrade;

		public int peakArenaWinStar;

		public int deltaPeakArenaHotExp;

		public bool peakArenaHotExpLevelUp;

		public PeakArenaMvpInfo peakArenaMvpInfo;

		public List<PeakArenaTeamCharInfo> peakArenaTeamDisplayActors;

		public List<PeakArenaSideDetailInfo> peakArenaSideDetailInfos;

		public static PeakArenaResultFeatureData CreateDefault()
		{
			return default;
		}
	}

	public BattleType battleType;

	public int battleMode;

	public int battleConfigId;

	public bool needAppraise;

	public bool isWin;

	public bool isDraw;

	public List<string> starStrList = new List<string>();

	public List<bool> starFlagList = new List<bool>();

	public int starCount;

	public int preReputationValue;

	public int reputationValue;

	public int preWinPointValue;

	public int winPointValue;

	public bool isAuto;

	public bool isWinBefore;

	public int result;

	public bool isGiveUp;

	public EReturnTarget returnTarget;

	public bool needShowRetry;

	public int gainTreasureCount;

	public int curTreasureCount;

	public int maxTreasureCount;

	public int moziBossInfoId;

	public int preFinalScore;

	public int preTearlessEnergy;

	public int tearlessEnergyCost;

	public int finalScore;

	public int abyssLevelId;

	public int preTotalBossDamage;

	public int continueWinCount;

	public bool needShowOldRegionResult;

	public bool needShowTianDiZhanJiResult;

	public bool needSkipExceptWinLose;

	public bool needShowArenaSweep;

	public PeakArenaResultFeatureData peakArenaResultFeatureData = PeakArenaResultFeatureData.CreateDefault();

	public BotGameBattleResultContext botGameBattleResultContext;

	public List<BattleResultPlayerInfo> playerInfoList = new List<BattleResultPlayerInfo>();

	public ArenaBattleReport arenaReport;

	public PeakArenaBattleReport peakArenaReport;

	public BattleReportSharedCommonInfo commonReport;

	public PVPLobbyBattleReportInfo pvpLobbyReport;

	public TianDiZhanJiChallengeLevelInfo tianDiZhanJiLevelInfo;

	public BattleRecord record;

	public ProFriendAidRewardInfo friendAidRewardInfo;

	public List<int> achivementIdList = new List<int>();

	public List<BagItem> normalRewardList = new List<BagItem>();

	public List<BagItem> dailyRewardList = new List<BagItem>();

	public List<BagItem> achieveRewardList = new List<BagItem>();

	public List<BagItem> teamRewardList = new List<BagItem>();

	public List<BagItem> treasureRewardList = new List<BagItem>();

	public List<BagItem> buddhaHighRewardList = new List<BagItem>();

	public List<BagItem> newbeeRewardList = new List<BagItem>();

	public List<BagItem> blessRewardList = new List<BagItem>();

	public List<ActorResultInfo> actorInfoList = new List<ActorResultInfo>();

	public List<EnemyResultInfo> bossInfoList = new List<EnemyResultInfo>();

	public List<EnemyResultInfo> enemyInfoList = new List<EnemyResultInfo>();

	public SecretsDailyCopyFinishedInterfaceInfo secretInfo;

	public BattleResultStatInfo statInfo;

	public SBSectAttackCityBattleResult m_sbSectAttackCityBattleResult;

	public List<int> m_SBSectAttackCityReputationInfos;

	public int beforeBattleRefinnerHp;

	public CloudGalleryBattleFinishAck m_cloudGalleryBattleFinishAck;

	public int prePlayerExp;

	public int prePlayerLevel;

	public int preBuddhaLevel;

	public int curBuddhaLevel;

	public long preMoneyCount;

	public int preArenaLevel;

	public int preArenaExp;

	public int preVictoryPoint;

	public int curJiuRuTowerSubLevelId;

	public bool needSkipWinProcess;

	private Dictionary<string, int> m_intParamDicts = new Dictionary<string, int>();

	public bool needShowBattleResultWin
	{
		get
		{
			ConfigDataBattleSceneInfo configDataBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(battleConfigId);
			if (configDataBattleSceneInfo != null)
			{
				return !configDataBattleSceneInfo.SkipSettlement;
			}
			return true;
		}
	}

	public bool needShowBattleResultReward
	{
		get
		{
			if (normalRewardList.Count <= 0)
			{
				return dailyRewardList.Count > 0;
			}
			return true;
		}
	}

	public bool needShowReward
	{
		get
		{
			if (battleType == BattleType.BattleType_Mountain)
			{
				return false;
			}
			if (battleType == BattleType.BattleType_JiuruTower && ConfigDataLoader.Instance.GetConfigDataJiuruSubLevelInfo(curJiuRuTowerSubLevelId) != null)
			{
				return false;
			}
			return true;
		}
	}

	public int showTreasureBoxCount
	{
		get
		{
			ConfigDataWayPointEventInfo configDataWayPointEventInfo = BattleHelper._0024HUb(battleType, battleConfigId);
			if (configDataWayPointEventInfo != null && configDataWayPointEventInfo.EventType == WayPointEventType.WayPointEventType_Fortuitous)
			{
				return gainTreasureCount;
			}
			return curTreasureCount;
		}
	}

	public void Init()
	{
		starStrList.Clear();
		starFlagList.Clear();
		achivementIdList.Clear();
		normalRewardList.Clear();
		dailyRewardList.Clear();
		achieveRewardList.Clear();
		teamRewardList.Clear();
		treasureRewardList.Clear();
		buddhaHighRewardList.Clear();
		newbeeRewardList.Clear();
		blessRewardList.Clear();
		actorInfoList.Clear();
		bossInfoList.Clear();
		enemyInfoList.Clear();
		peakArenaResultFeatureData.peakArenaMvpInfo = null;
		peakArenaResultFeatureData.peakArenaTeamDisplayActors = null;
		botGameBattleResultContext = null;
		if (m_intParamDicts != null)
		{
			m_intParamDicts.Clear();
		}
	}

	public void CollectFromGamePlayer()
	{
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		prePlayerExp = projectUPlayerContext.GamePlayer._0024viD();
		prePlayerLevel = projectUPlayerContext.GamePlayer._0024uiD();
		preMoneyCount = projectUPlayerContext.GamePlayer._0024ajD(CurrencyType.CurrencyType_Gold);
		preArenaLevel = projectUPlayerContext.GamePlayer._0024ktd();
		preArenaExp = projectUPlayerContext.GamePlayer._0024jtd();
		preVictoryPoint = projectUPlayerContext.GamePlayer._0024itd();
		abyssLevelId = projectUPlayerContext.GamePlayer._0024jJd()[0];
		SoulAbyssGroupInfo soulAbyssGroupInfo = Singleton<UnchartedManager>.Instance.GetGroupList(GameFunctionType.GameFunctionType_AbysslChallenge).Cast<SoulAbyssGroupInfo>().ToList()
			.Find((SoulAbyssGroupInfo soulAbyssGroupInfo2) => soulAbyssGroupInfo2.LevelConfig.ID == abyssLevelId && soulAbyssGroupInfo2.isOpened);
		if (soulAbyssGroupInfo != null)
		{
			preTotalBossDamage = soulAbyssGroupInfo.AbyssChangeLevel._0024bmE();
		}
		if (battleType == BattleType.BattleType_AbysslChallengeNewHard && projectUPlayerContext.GamePlayer._0024CgD() != null)
		{
			preTotalBossDamage = projectUPlayerContext.GamePlayer._0024CgD().SecondTopDamage;
		}
		TearlessGateGameInfo tearlessGateGameInfo = GameStaticVar.gamePlayer._0024pCD();
		if (tearlessGateGameInfo != null)
		{
			preTearlessEnergy = tearlessGateGameInfo.FatigueValue;
		}
		PeakArenaPlayerInfo peakArenaPlayerInfo = projectUPlayerContext.GamePlayer._0024AFD();
		if (peakArenaPlayerInfo != null)
		{
			peakArenaResultFeatureData.prePeakArenaGrade = peakArenaPlayerInfo.Grade;
			peakArenaResultFeatureData.prePeakArenaStar = peakArenaPlayerInfo.Star;
			peakArenaResultFeatureData.prePeakArenaScore = peakArenaPlayerInfo.Score;
			peakArenaResultFeatureData.prePeakArenaHotExp = peakArenaPlayerInfo.Hot;
			Debug.Log($"PreGrade:{peakArenaResultFeatureData.prePeakArenaGrade},PreStar:{peakArenaResultFeatureData.prePeakArenaStar},PreScore:{peakArenaResultFeatureData.prePeakArenaScore},PreHot:{peakArenaResultFeatureData.prePeakArenaHotExp}");
		}
		else
		{
			Debug.LogError("[Result]GetPeakArenaPlayerInfo is Null");
		}
		ArenaPlayerInfo arenaPlayerInfo = projectUPlayerContext.GamePlayer._0024jGD();
		if (arenaPlayerInfo != null)
		{
			preReputationValue = arenaPlayerInfo.Points;
			preWinPointValue = arenaPlayerInfo.VictoryPoints;
			isAuto = projectUPlayerContext.GamePlayer._0024qGD()?.IsAutoBattle ?? false;
		}
	}

	public void CollectFromRecord(BattleRecord _1)
	{
		record = _1;
		if (_1 == null)
		{
			return;
		}
		needAppraise = false;
		battleConfigId = _1.m_battleSceneId;
		statInfo = Singleton<BattleManager>.Instance.mainBattle._0024gCd();
		isGiveUp = _1.m_isGiveUp;
		isWin = TeamUtility.IsFriendTeamType(_1.m_winTeam.GetValueOrDefault());
		isDraw = _1.m_isAllAlive;
		ConfigDataBattleSceneInfo configDataBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(_1.m_battleSceneId);
		if (configDataBattleSceneInfo != null)
		{
			starStrList.Add(ConfigDataUtils._0024nGb(StringTableId.StringTableId_BattleWinText));
			starStrList.Add(string.Format(ConfigDataUtils._0024nGb(StringTableId.StringTableId_StarTurnMax), configDataBattleSceneInfo.StarTurnMax));
			starStrList.Add(string.Format(ConfigDataUtils._0024nGb(StringTableId.StringTableId_StarDeadMax), configDataBattleSceneInfo.StarDeadMax));
			needAppraise = configDataBattleSceneInfo.StarDeadMax > 0 || configDataBattleSceneInfo.StarTurnMax > 0;
		}
		ProjectUGameStateMachine.E_GAMESTATE e_GAMESTATE = Singleton<ProjectUGameStateMachine>.Instance._0024hOb();
		returnTarget = ((e_GAMESTATE == ProjectUGameStateMachine.E_GAMESTATE.E_CAMP) ? EReturnTarget.Camp : EReturnTarget.WorldMap);
		if (battleType == BattleType.BattleType_Halloween || battleType == BattleType.BattleType_DivineWeapon || battleType == BattleType.BattleType_YiJianLu || battleType == BattleType.BattleType_SouShenNormal || battleType == BattleType.BattleType_SouShenMonsterRefiner || battleType == BattleType.BattleType_SouShenBoss || battleType == BattleType.BattleType_SouShenPVPFast || battleType == BattleType.BattleType_FengShen)
		{
			returnTarget = EReturnTarget.Camp;
		}
		else if (battleType == BattleType.BattleType_UnrealSea)
		{
			returnTarget = GetUnrealSeaReturnTarget(returnTarget);
		}
		else if (battleType == BattleType.BattleType_WayPointEvent || battleType == BattleType.BattleType_WayPointRandomEvent)
		{
			returnTarget = GetWayPointReturnTarget();
		}
		else if (battleType == BattleType.BattleType_EightDiagram)
		{
			returnTarget = EReturnTarget.Camp;
		}
		else if (battleType == BattleType.BattleType_Crossword && GameStaticVar.gamePlayer._0024jJd()[1] != 0)
		{
			returnTarget = EReturnTarget.SpringFestival;
		}
		ILBOperationalActivityBase iLBOperationalActivityBase = GameStaticVar.gamePlayer._0024TYD(OperationalActivityType.OperationalActivityType_ActivityIntegrationEntry).LastOrDefault();
		if (iLBOperationalActivityBase != null)
		{
			int p = iLBOperationalActivityBase._0024QIe().OperationalActivityParms.get_Item(0).P2;
			ConfigDataIntegrationActivityJump configDataIntegrationActivityJump = ConfigDataLoader.Instance.GetConfigDataIntegrationActivityJump(p);
			if (configDataIntegrationActivityJump != null && configDataIntegrationActivityJump.BattleTypeList.Contains(battleType))
			{
				returnTarget = EReturnTarget.WorldMap;
			}
		}
	}

	private EReturnTarget GetUnrealSeaReturnTarget(EReturnTarget _1)
	{
		EReturnTarget eReturnTarget = _1;
		ConfigDataUnrealSeaLevelInfo configDataUnrealSeaLevelInfo = BattleHelper._0024iUb(battleType, battleConfigId);
		if (configDataUnrealSeaLevelInfo != null && configDataUnrealSeaLevelInfo.UI == UnrealSeaUI.UnrealSeaUI_SpringLevel)
		{
			eReturnTarget = EReturnTarget.SpringFestival;
		}
		if (configDataUnrealSeaLevelInfo != null && configDataUnrealSeaLevelInfo.UI == UnrealSeaUI.UnrealSeaUI_DianCang)
		{
			eReturnTarget = EReturnTarget.Camp;
		}
		return eReturnTarget;
	}

	private EReturnTarget GetWayPointReturnTarget()
	{
		EReturnTarget eReturnTarget = EReturnTarget.WorldMap;
		ConfigDataWayPointEventInfo configDataWayPointEventInfo = BattleHelper._0024HUb(battleType, battleConfigId);
		if (configDataWayPointEventInfo != null)
		{
			ConfigDataWorldMapInfo worldMapInfoByEvent = WorldMapUtil.GetWorldMapInfoByEvent(configDataWayPointEventInfo);
			if (configDataWayPointEventInfo.EventType == WayPointEventType.WayPointEventType_Fortuitous)
			{
				isWinBefore = true;
				eReturnTarget = EReturnTarget.WorldMap;
			}
			else if (configDataWayPointEventInfo.CompleteBackToWorld)
			{
				eReturnTarget = EReturnTarget.WorldMap;
			}
			else if (isWinBefore)
			{
				eReturnTarget = EReturnTarget.Camp;
			}
			else if (isWin)
			{
				eReturnTarget = (configDataWayPointEventInfo.ToCamp ? EReturnTarget.Camp : EReturnTarget.WorldMap);
			}
			Debug.LogError("WorldMapUtil.GetCurMapInfo().Type " + WorldMapUtil.GetCurMapInfo().Type);
			if (configDataWayPointEventInfo.ID == WorldMapUtil.GetFirstXianJianEventId())
			{
				eReturnTarget = ((!isWin) ? EReturnTarget.Camp : EReturnTarget.ActivityCamp);
			}
			else if (WorldMapUtil.GetCurMapInfo().Type == WorldMapType.WorldMapType_XianJian || (worldMapInfoByEvent != null && worldMapInfoByEvent.Type == WorldMapType.WorldMapType_XianJian))
			{
				eReturnTarget = ((eReturnTarget != EReturnTarget.WorldMap) ? EReturnTarget.ActivityCamp : EReturnTarget.XianJianMap);
			}
			else if (WorldMapUtil.GetCurMapInfo().Type == WorldMapType.WorldMapType_StrangeMaze || (worldMapInfoByEvent != null && worldMapInfoByEvent.Type == WorldMapType.WorldMapType_StrangeMaze))
			{
				eReturnTarget = EReturnTarget.StrangeMaze;
			}
			else if (worldMapInfoByEvent != null && worldMapInfoByEvent.Type == WorldMapType.WorldMapType_BaoQingTian)
			{
				eReturnTarget = ((eReturnTarget == EReturnTarget.Camp) ? EReturnTarget.Camp : EReturnTarget.BaoQTMap);
			}
		}
		return eReturnTarget;
	}

	public void CollectFromBattle()
	{
		starCount = 0;
		if (!Singleton<BattleManager>.HasInstance || Singleton<BattleManager>.Instance.mainBattle == null)
		{
			return;
		}
		int num = Singleton<BattleManager>.Instance.mainBattle._0024JzC();
		bool useWorldRiftTicket = Singleton<BattleManager>.Instance.UseWorldRiftTicket;
		bool flag = ((num & 1) > 0) | useWorldRiftTicket;
		bool flag2 = ((num & 2) > 0) | useWorldRiftTicket;
		bool flag3 = ((num & 4) > 0) | useWorldRiftTicket;
		starFlagList.Clear();
		starFlagList.Add(flag);
		starFlagList.Add(flag2);
		starFlagList.Add(flag3);
		if (flag)
		{
			starCount++;
		}
		if (flag2)
		{
			starCount++;
		}
		if (flag3)
		{
			starCount++;
		}
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		if (statInfo == null)
		{
			return;
		}
		string key = projectUPlayerContext.GamePlayer._0024ojD();
		List<int> value = null;
		if (!statInfo.m_userId2FormationCharIds.TryGetValue(key, out value))
		{
			return;
		}
		foreach (int item2 in value)
		{
			IStaticActor staticActor = projectUPlayerContext.GamePlayer._0024qmD(item2);
			if (staticActor != null)
			{
				ActorResultInfo item = new ActorResultInfo
				{
					id = staticActor._0024MIC(),
					preExp = staticActor._0024Dld(),
					preLevel = staticActor._0024bFC()
				};
				actorInfoList.Add(item);
			}
		}
	}

	public void CollectFromTaskAfterReceive(Task _1)
	{
		if (!(_1 is SweepSecretsDailyCopyNetTask sweepSecretsDailyCopyNetTask))
		{
			if (!(_1 is RiftBattleSectionRaidNetTask riftBattleSectionRaidNetTask))
			{
				if (!(_1 is ArenaBattleCancelNetTask arenaBattleCancelNetTask))
				{
					if (!(_1 is WayPointEventSweepNetTask wayPointEventSweepNetTask))
					{
						if (!(_1 is JiuRuTowerSweepNetTask jiuRuTowerSweepNetTask))
						{
							if (!(_1 is NewBossChallengeSweepNetTask newBossChallengeSweepNetTask))
							{
								if (!(_1 is ArenaBattleSweepReqNetTask arenaBattleSweepReqNetTask))
								{
									if (!(_1 is TianDiZhanJiChallengeBattleFinishNetTask tianDiZhanJiChallengeBattleFinishNetTask))
									{
										if (!(_1 is UnRealSeaBattleSweepReqNetTask unRealSeaBattleSweepReqNetTask))
										{
											if (!(_1 is StoreSweepNetTask storeSweepNetTask))
											{
												if (!(_1 is AbyssChallengeNewHardSweepNetTask abyssChallengeNewHardSweepNetTask))
												{
													if (!(_1 is SoulAbyssSweepNetTask soulAbyssSweepNetTask))
													{
														if (!(_1 is SweepSpiritLightNetTask sweepSpiritLightNetTask))
														{
															if (_1 is JianghuSweepNetTask jianghuSweepNetTask)
															{
																CollectFromTaskAfterReceive(jianghuSweepNetTask);
															}
															else
															{
																ProcessBattleType(_1);
															}
														}
														else
														{
															CollectFromTaskAfterReceive(sweepSpiritLightNetTask);
														}
													}
													else
													{
														CollectFromTaskAfterReceive(soulAbyssSweepNetTask);
													}
												}
												else
												{
													CollectFromTaskAfterReceive(abyssChallengeNewHardSweepNetTask);
												}
											}
											else
											{
												CollectFromTaskAfterReceive(storeSweepNetTask);
											}
										}
										else
										{
											CollectFromTaskAfterReceive(unRealSeaBattleSweepReqNetTask);
										}
									}
									else
									{
										CollectFromTaskAfterReceive(tianDiZhanJiChallengeBattleFinishNetTask);
									}
								}
								else
								{
									CollectFromTaskAfterReceive(arenaBattleSweepReqNetTask);
								}
							}
							else
							{
								CollectFromTaskAfterReceive(newBossChallengeSweepNetTask);
							}
						}
						else
						{
							CollectFromTaskAfterReceive(jiuRuTowerSweepNetTask);
						}
					}
					else
					{
						CollectFromTaskAfterReceive(wayPointEventSweepNetTask);
					}
				}
				else
				{
					CollectFromTaskAfterReceive(arenaBattleCancelNetTask);
				}
			}
			else
			{
				CollectFromTaskAfterReceive(riftBattleSectionRaidNetTask);
			}
		}
		else
		{
			CollectFromTaskAfterReceive(sweepSecretsDailyCopyNetTask);
		}
	}

	private void ProcessBattleType(Task _1)
	{
		switch (battleType)
		{
		case BattleType.BattleType_WayPointEvent:
		case BattleType.BattleType_WayPointRandomEvent:
			CollectFromTaskAfterReceive(_1 as WayPointEventBattleFinishedNetTask);
			break;
		case BattleType.BattleType_Rift:
			CollectFromTaskAfterReceive(_1 as RiftBattleSectionFinishedNetTask);
			break;
		case BattleType.BattleType_RiftReview:
			CollectFromTaskAfterReceive(_1 as RiftReviewBattleSectionFinishedNetTask);
			break;
		case BattleType.BattleType_EightDiagram:
			CollectFromTaskAfterReceive(_1 as EightDiagramFinishBattleNetTask);
			break;
		case BattleType.BattleType_ArenaAttack:
			CollectFromTaskAfterReceive(_1 as ArenaBattleFinishedNetTask);
			break;
		case BattleType.BattleType_SecretsCreateLife:
		case BattleType.BattleType_SecretsSpiritLight:
		case BattleType.BattleType_SecretsArrestWarrant:
		case BattleType.BattleType_ExpInstance:
			CollectFromTaskAfterReceive(_1 as FinishSecretsDailyCopyNetTask);
			break;
		case BattleType.BattleType_Halloween:
			CollectFromTaskAfterReceive(_1 as DreamSealBattleNetTask);
			break;
		case BattleType.BattleType_Mountain:
			CollectFromTaskAfterReceive(_1 as MountainBattleFinishNetTask);
			break;
		case BattleType.BattleType_UnrealSea:
			CollectFromTaskAfterReceive(_1 as UnRealSeaBattleNetTask);
			break;
		case BattleType.BattleType_MoziScenario:
			CollectFromTaskAfterReceive(_1 as MoziRoadStoryBattleFinishNetTask);
			break;
		case BattleType.BattleType_MoziBoss:
			CollectFromTaskAfterReceive(_1 as MoziRoadBossBattleFinishNetTask);
			break;
		case BattleType.BattleType_OldRegion:
			CollectFromTaskAfterReceive(_1 as OldRegionBattleFinishNetTask);
			break;
		case BattleType.BattleType_BuddhaDaily:
		case BattleType.BattleType_BuddhaChallenge:
			CollectFromTaskAfterReceive(_1 as BuddhaBattleFinishNetworkNetTask);
			break;
		case BattleType.BattleType_BossChallenge:
			CollectFromTaskAfterReceive(_1 as BlackJack.ProjectU.UI.BossChallengeBattleFinishReq);
			break;
		case BattleType.BattleType_BossChallengeEx:
			CollectFromTaskAfterReceive(_1 as NewBossChallengeBattleFinishReq);
			break;
		case BattleType.BattleType_ClimbTower:
			CollectFromTaskAfterReceive(_1 as ClimbCompletedEventReqOnBattleEventNetTask);
			break;
		case BattleType.BattleType_JiuruTower:
			CollectFromTaskAfterReceive(_1 as JiuRuTowerBattleFinishNetTask);
			break;
		case BattleType.BattleType_DivineWeapon:
			CollectFromTaskAfterReceive(_1 as DivineWeaponAchievementBattleFinish);
			break;
		case BattleType.BattleType_GuildBattleAttack:
			CollectFromTaskAfterReceive(_1 as GuildBattleAttackFinishNetTask);
			break;
		case BattleType.BattleType_GuildBattlePveMonster:
		case BattleType.BattleType_GuildBattlePveHero:
			CollectFromTaskAfterReceive(_1 as GuildBattlePveFinishNetTask);
			break;
		case BattleType.BattleType_BaoQingTian:
			CollectFromTaskAfterReceive(_1 as BaoQingTianCourtBattleFinishNetTask);
			break;
		case BattleType.BattleType_CliqueChallengeNormal:
		case BattleType.BattleType_CliqueChallengeChallenge:
			CollectFromTaskAfterReceive(_1 as JianghuBattleFinishNetTask);
			break;
		case BattleType.BattleType_AbysslChallenge:
			CollectFromTaskAfterReceive(_1 as AbyssChallengeFinishNetTask);
			break;
		case BattleType.BattleType_AbysslChallengeNewHard:
			CollectFromTaskAfterReceive(_1 as SoulAbyssNewHardBattleFinishNetTask);
			break;
		case BattleType.BattleType_YiJianLu:
			CollectFromTaskAfterReceive_YiJianLu(_1 as YiJianLuLevelFinishNetTask);
			break;
		case BattleType.BattleType_TearlessGate:
			CollectFromTaskAfterReceive_TearlessGate(_1 as TearlessGateBattleFinishNetTask);
			break;
		case BattleType.BattleType_YunShanRepeat:
			CollectFromTaskAfterReceive(_1 as YunShanRepeatChallengeBattleFinishNetTask);
			break;
		case BattleType.BattleType_YunShan:
			CollectFromTaskAfterReceive_yunshan(_1 as YunShanEventBattleFinishNetTask);
			break;
		case BattleType.BattleType_SelfBuildSect:
			CollectFromTaskAfterReceive(_1 as SBSectAttackCityFinishNetTask);
			break;
		case BattleType.BattleType_PreviewLevel:
			CollectFromTaskAfterReceive(_1 as PreviewLevelBattleFinishNetTask);
			break;
		case BattleType.BattleType_FaBaoChallenge:
			CollectFromTaskAfterReceive(_1 as FaBaoChallengeBattleFinishNetwork);
			break;
		case BattleType.BattleType_SouShenMonsterRefiner:
		case BattleType.BattleType_SouShenNormal:
		case BattleType.BattleType_SouShenBoss:
			CollectFromTaskAfterReceive(_1 as SouShenBattleFinishNetTask);
			break;
		case BattleType.BattleType_XiyouBoss:
			CollectFromTaskAfterReceive(_1 as XiYouBossChallengeFinishBattleNetTask);
			break;
		case BattleType.BattleType_XiyouStory:
		case BattleType.BattleType_XiyouStoryBoss:
			CollectFromTaskAfterReceive(_1 as XiYouRogueFinishBattleNetTask);
			break;
		case BattleType.BattleType_JiuruCompanion:
			CollectFromTaskAfterReceive(_1 as JiuRuCompanionBattleFinishNetTask);
			break;
		case BattleType.BattleType_AbyssReappear:
			CollectFromTaskAfterReceive(_1 as WangZhiYuanBattleFinishNetTask);
			break;
		case BattleType.BattleType_CloudGallery:
			CollectFromTaskAfterReceive(_1 as CloudGalleryBattleFinishReqNetTask);
			break;
		case BattleType.BattleType_Crossword:
			CollectFromTaskAfterReceive(_1 as CrosswordBattleFinishNetTask);
			break;
		case BattleType.BattleType_GDTribulation:
			CollectFromTaskAfterReceive(_1 as GDBattleFinishNetTask);
			break;
		case BattleType.BattleType_RelicBattle:
			CollectFromTaskAfterReceive(_1 as RelicBattleFinishNetTask);
			break;
		case BattleType.BattleType_WuDaoCup:
			CollectFromTaskAfterReceive(_1 as WuDaoCupBattleFinishNetTask);
			break;
		case BattleType.BattleType_CTriditionalStyle:
			CollectFromTaskAfterReceive(_1 as CTriditionalStyleBattleFinishNetTask);
			break;
		case BattleType.BattleType_SixXuanXu:
			CollectFromTaskAfterReceive(_1 as SixXuanXuBattleFinishNetTask);
			break;
		case BattleType.BattleType_BotGame:
		case BattleType.BattleType_BotGameOldWorld:
			if (_1 is BotGameBattleFinishNetTask botGameBattleFinishNetTask)
			{
				CollectFromTaskAfterReceive(botGameBattleFinishNetTask);
			}
			else
			{
				CollectFromTaskAfterReceive(_1 as NetWorkTaskBase);
			}
			break;
		case BattleType.BattleType_FengShen:
		case BattleType.BattleType_JiuRuPro:
		case BattleType.BattleType_BotGameReward:
		case BattleType.BattleType_BotGameRewardOldWorld:
			CollectFromTaskAfterReceive(_1 as NetWorkTaskBase);
			break;
		case BattleType.BattleType_Level:
		case BattleType.BattleType_PVP:
		case BattleType.BattleType_GMTest:
		case BattleType.BattleType_ArenaBattle:
		case BattleType.BattleType_OldRegionTeam:
		case BattleType.BattleType_PeakArena:
		case BattleType.BattleType_FastMatchingArena:
		case BattleType.BattleType_TianDiZhanJi:
		case BattleType.BattleType_YunShanReview:
		case BattleType.BattleType_SelfBuildSect_DefenceTest:
		case BattleType.BattleType_SouShenReview:
		case BattleType.BattleType_SouShenPVPFast:
		case BattleType.BattleType_PeakArenaPlus:
		case BattleType.BattleType_BotGamePreview:
		case BattleType.BattleType_PeakArenaLobby:
		case BattleType.BattleType_SkillEffectPreview:
		case BattleType.BattleType_PeakArenaOldWorld:
		case BattleType.BattleType_TianYaoYiGe:
			break;
		}
	}

	private void CollectFromTaskAfterReceive(UnRealSeaBattleNetTask _1)
	{
		result = _1.result;
		UpdateRewardList(_1.Rewards, normalRewardList);
		UpdateRewardList(_1.AchievementRewards, achieveRewardList);
		UpdateAchievementIdList(_1.Achievements);
	}

	private void CollectFromTaskAfterReceive(DreamSealBattleNetTask _1)
	{
		result = _1.result;
		UpdateRewardList(_1.Rewards, normalRewardList);
	}

	private void CollectFromTaskAfterReceive(WayPointEventBattleFinishedNetTask _1)
	{
		result = _1.result;
		UpdateRewardList(_1.Rewards, normalRewardList);
		UpdateRewardList(_1.TreasureRewards, treasureRewardList);
		UpdateRewardList(_1.AchievementRewards, achieveRewardList);
		UpdateAchievementIdList(_1.Achievements);
		gainTreasureCount = _1.TreasureBoxIds.Count;
		friendAidRewardInfo = _1.FriendAidRewardInfo;
	}

	private void CollectFromTaskAfterReceive(RiftBattleSectionFinishedNetTask _1)
	{
		result = _1.Result;
		friendAidRewardInfo = _1.m_friendAidRewardInfo;
		UpdateRewardList(_1.Rewards, normalRewardList);
		UpdateRewardList(_1.m_treasureRewards, treasureRewardList);
		UpdateRewardList(_1.m_achievementRewards, achieveRewardList);
		UpdateRewardList(_1.m_noviceSpeedRewards, newbeeRewardList);
		UpdateAchievementIdList(_1.Achievements);
	}

	private void CollectFromTaskAfterReceive(FaBaoChallengeBattleFinishNetwork _1)
	{
		result = _1.Result;
		UpdateAchievementIdListFormLocalRecord();
	}

	private void CollectFromTaskAfterReceive(NetWorkTaskBase _1)
	{
		result = _1.Result;
		UpdateAchievementIdListFormLocalRecord();
	}

	private void CollectFromTaskAfterReceive(BotGameBattleFinishNetTask _1)
	{
		if (_1 != null)
		{
			result = _1.Result;
			if (result == 0 && botGameBattleResultContext != null)
			{
				botGameBattleResultContext.SetBattleDisplayInfo(_1.BattleDisplayInfo);
			}
			UpdateAchievementIdListFormLocalRecord();
		}
	}

	private void CollectFromTaskAfterReceive(RiftReviewBattleSectionFinishedNetTask _1)
	{
		result = _1.Result;
		UpdateRewardList(_1.Rewards, normalRewardList);
		UpdateRewardList(_1.m_treasureRewards, treasureRewardList);
		UpdateRewardList(_1.m_achievementRewards, achieveRewardList);
		UpdateAchievementIdList(_1.Achievements);
	}

	private void CollectFromTaskAfterReceive(WayPointEventSweepNetTask _1)
	{
		result = _1.Result;
		UpdateRewardList(_1.m_rewardItems, normalRewardList);
	}

	private void CollectFromTaskAfterReceive(JiuRuTowerSweepNetTask _1)
	{
		result = _1.Result;
		UpdateRewardList(_1.RewardList, normalRewardList);
	}

	private void CollectFromTaskAfterReceive(NewBossChallengeSweepNetTask _1)
	{
		result = _1.Result;
		UpdateRewardList(_1.m_reward, normalRewardList);
	}

	private void CollectFromTaskAfterReceive(ArenaBattleFinishedNetTask _1)
	{
		result = _1.result;
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		winPointValue = projectUPlayerContext.GamePlayer._0024jGD().VictoryPoints;
		reputationValue = preReputationValue + _1.ArenaPointValueChanged;
		needShowArenaSweep = isWin;
		UpdateRewardList(_1.Rewards, normalRewardList);
		UpdateAchievementIdList(null);
	}

	private void CollectFromTaskAfterReceive(ArenaBattleSweepReqNetTask _1)
	{
		result = _1.Result;
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		reputationValue = projectUPlayerContext.GamePlayer._0024jGD().Points;
		winPointValue = projectUPlayerContext.GamePlayer._0024jGD().VictoryPoints;
		needShowArenaSweep = true;
		UpdateRewardList(_1.rewards, normalRewardList);
		UpdateAchievementIdList(null);
	}

	private void CollectFromTaskAfterReceive(TianDiZhanJiChallengeBattleFinishNetTask _1)
	{
		result = _1.Result;
		tianDiZhanJiLevelInfo = _1.LevelInfo;
		UpdateRewardList(_1.LevelRewards, normalRewardList);
		UpdateRewardList(_1.ScoreRewards, buddhaHighRewardList);
		UpdateRewardList(_1.AchievementRewards, achieveRewardList);
		UpdateRewardList(_1.TreasureRewards, treasureRewardList);
		UpdateAchievementIdList(null);
	}

	private void CollectFromTaskAfterReceive(ArenaBattleCancelNetTask _1)
	{
		result = _1.result;
	}

	private void CollectFromTaskAfterReceive(FinishSecretsDailyCopyNetTask _1)
	{
		result = _1.result;
		friendAidRewardInfo = _1.friendAidRewardInfo;
		secretInfo = _1.info;
		if (secretInfo == null)
		{
			return;
		}
		UpdateAchievementIdList(secretInfo.GainAchievements);
		UpdateRewardList(secretInfo.CompletedRewards, normalRewardList);
		UpdateRewardList(secretInfo.DailyRewards, dailyRewardList);
		UpdateRewardList(secretInfo.NoviceSpeedRewards, newbeeRewardList);
		if (secretInfo.CopyType != SecretsCopyType.SecretsCopyType_ArrestWarrant)
		{
			return;
		}
		enemyInfoList.Clear();
		bossInfoList.Clear();
		ConfigDataArrestWarrantLevelInfo configDataArrestWarrantLevelInfo = ConfigDataLoader.Instance.GetConfigDataArrestWarrantLevelInfo(secretInfo.SectionId);
		for (int i = 0; i < configDataArrestWarrantLevelInfo.Bandits_ID.Count; i++)
		{
			ConfigDataBanditInfo configDataBanditInfo = ConfigDataLoader.Instance.GetConfigDataBanditInfo(configDataArrestWarrantLevelInfo.Bandits_ID.get_Item(i));
			EnemyResultInfo item = new EnemyResultInfo
			{
				charId = configDataBanditInfo.CharId
			};
			secretInfo.ArrestWarrantInfo.KillBanditsList.TryGetValue(configDataBanditInfo.ID, out var value);
			item.count = value;
			item.perMoney = configDataBanditInfo.Gold;
			if (configDataBanditInfo.IsBoss)
			{
				bossInfoList.Add(item);
			}
			else
			{
				enemyInfoList.Add(item);
			}
		}
	}

	private void CollectFromTaskAfterReceive(MountainBattleFinishNetTask _1)
	{
		result = _1.Result;
		UpdateRewardList(_1.rewardList, normalRewardList);
	}

	private void CollectFromTaskAfterReceive(SweepSecretsDailyCopyNetTask _1)
	{
		result = _1.Result;
		UpdateRewardList(_1.info.CompletedRewards, normalRewardList);
		UpdateRewardList(_1.info.DailyRewards, dailyRewardList);
		UpdateRewardList(_1.info.NoviceSpeedRewards, newbeeRewardList);
	}

	private void CollectFromTaskAfterReceive(RiftBattleSectionRaidNetTask _1)
	{
		result = _1.Result;
		UpdateRewardList(_1.Reward, normalRewardList);
		UpdateRewardList(_1.NoviceSpeedRewards, newbeeRewardList);
	}

	private void CollectFromTaskAfterReceive(MoziRoadStoryBattleFinishNetTask _1)
	{
		if (_1 != null)
		{
			result = _1.Result;
			UpdateRewardList(_1.Rewards, normalRewardList);
			UpdateRewardList(_1.TreasureBoxRewards, treasureRewardList);
			UpdateRewardList(_1.AchievementRewards, achieveRewardList);
		}
	}

	private void CollectFromTaskAfterReceive(MoziRoadBossBattleFinishNetTask _1)
	{
		if (_1 != null)
		{
			result = _1.Result;
			finalScore = _1.FinalScore;
			UpdateRewardList(_1.CommonRewards, normalRewardList);
			UpdateRewardList(_1.TreasureBoxRewards, treasureRewardList);
			UpdateRewardList(_1.AchievementRewards, achieveRewardList);
		}
	}

	private void CollectFromTaskAfterReceive(OldRegionBattleFinishNetTask _1)
	{
		if (_1 != null)
		{
			result = _1.Result;
			finalScore = _1.LevelScore;
			UpdateRewardList(_1.RewardItems, normalRewardList);
			UpdateRewardList(_1.ExtraRewardItems, normalRewardList);
			UpdateRewardList(_1.AchievementRewardItems, achieveRewardList);
			UpdateRewardList(_1.TreasureBoxRewardItems, treasureRewardList);
			UpdateAchievementIdListFormLocalRecord();
		}
	}

	private void CollectFromTaskAfterReceive(BuddhaBattleFinishNetworkNetTask _1)
	{
		if (_1 != null)
		{
			result = _1.Result;
			preBuddhaLevel = _1.oldHighestScore;
			curBuddhaLevel = Mathf.Max(_1.newHighestScore, _1.oldHighestScore);
			UpdateRewardList(_1.battleResult.DropRewards, normalRewardList);
			UpdateRewardList(_1.battleResult.HighestDifficultyRewards, buddhaHighRewardList);
			UpdateRewardList(_1.battleResult.AchievementRewards, achieveRewardList);
			UpdateRewardList(_1.battleResult.TreasureRewards, treasureRewardList);
			UpdateAchievementIdListFormLocalRecord();
		}
	}

	private void CollectFromTaskAfterReceive(ClimbCompletedEventReqOnBattleEventNetTask _1)
	{
		if (_1 != null)
		{
			result = _1.Result;
			if (_1.m_eventResult != null && _1.m_eventResult.BattleEventResult != null)
			{
				UpdateRewardList(_1.m_eventResult.BattleEventResult.CompletedRewards, normalRewardList);
			}
		}
	}

	private void CollectFromTaskAfterReceive(JiuRuTowerBattleFinishNetTask _1)
	{
		if (_1 != null)
		{
			result = _1.Result;
			curJiuRuTowerSubLevelId = _1.SubLevelId;
			UpdateRewardList(_1.completedRewards, normalRewardList);
		}
	}

	private void CollectFromTaskAfterReceive(JiuRuCompanionBattleFinishNetTask _1)
	{
		if (_1 != null)
		{
			result = _1.Result;
			UpdateRewardList(_1.completedRewards, normalRewardList);
		}
	}

	private void CollectFromTaskAfterReceive(CrosswordBattleFinishNetTask _1)
	{
		if (_1 != null)
		{
			result = _1.Result;
			UpdateRewardList(_1.AchievementRewardRewards, achieveRewardList);
			UpdateAchievementIdList(_1.AchievementIds);
		}
	}

	private void CollectFromTaskAfterReceive(GDBattleFinishNetTask _1)
	{
		if (_1 != null)
		{
			result = _1.Result;
			UpdateRewardList(_1.CompletedRewards, normalRewardList);
			UpdateRewardList(_1.AchievementRewardRewards, achieveRewardList);
			UpdateAchievementIdList(_1.AchievementIds);
		}
	}

	private void CollectFromTaskAfterReceive(RelicBattleFinishNetTask _1)
	{
		if (_1 != null)
		{
			result = _1.Result;
			UpdateRewardList(_1.CompletedRewards, normalRewardList);
		}
	}

	private void CollectFromTaskAfterReceive(WuDaoCupBattleFinishNetTask _1)
	{
		if (_1 != null)
		{
			result = _1.Result;
			UpdateRewardList(_1.Rewards, normalRewardList);
			UpdateRewardList(_1.AchievementRewards, achieveRewardList);
		}
	}

	private void CollectFromTaskAfterReceive(CTriditionalStyleBattleFinishNetTask _1)
	{
		if (_1 != null)
		{
			result = _1.Result;
			UpdateRewardList(_1.Rewards, normalRewardList);
		}
	}

	private void CollectFromTaskAfterReceive(SixXuanXuBattleFinishNetTask _1)
	{
		if (_1 != null)
		{
			result = _1.Result;
			SetIntParam("sixXuanXuRankScore", _1.RankScore);
			SetIntParam("sixXuanXuIsRecordUpdated", _1.IsRecordUpdated ? 1 : 0);
			SetIntParam("sixXuanXuIsFirstComplete", _1.IsFirstComplete ? 1 : 0);
			UpdateSixXuanXuRewardList(_1);
			UpdateAchievementIdListFormLocalRecord();
		}
	}

	private void UpdateSixXuanXuRewardList(SixXuanXuBattleFinishNetTask _1)
	{
		if (IsSixXuanXuBigLevel(_1))
		{
			UpdateRewardList(_1.Rewards, achieveRewardList);
		}
		else
		{
			UpdateRewardList(_1.Rewards, normalRewardList);
		}
	}

	private bool IsSixXuanXuBigLevel(SixXuanXuBattleFinishNetTask _1)
	{
		if (_1 == null || _1.FinishResult == null)
		{
			return false;
		}
		return SixXuanXuUtil.IsBigLevel(ConfigDataLoader.Instance.GetConfigDataSixXuanXuLevelInfo(_1.FinishResult.LevelId));
	}

	private void CollectFromTaskAfterReceive(DivineWeaponAchievementBattleFinish _1)
	{
		if (_1 != null)
		{
			result = _1.Result;
		}
	}

	private void CollectFromTaskAfterReceive(GuildBattleAttackFinishNetTask _1)
	{
		if (_1 != null)
		{
			result = _1.Result;
			UpdateRewardList(_1.CompleteRewardList, normalRewardList);
		}
	}

	private void CollectFromTaskAfterReceive(GuildBattlePveFinishNetTask _1)
	{
		if (_1 != null)
		{
			result = _1.Result;
			UpdateRewardList(_1.CompletedRewardList, normalRewardList);
		}
	}

	private void CollectFromTaskAfterReceive(BlackJack.ProjectU.UI.BossChallengeBattleFinishReq _1)
	{
		if (_1 != null)
		{
			result = _1.Result;
			finalScore = _1.LevelScore;
			UpdateRewardList(_1.RewardItems, normalRewardList);
			UpdateRewardList(_1.ScoreRewardItems, buddhaHighRewardList);
			UpdateRewardList(_1.AchievementRewardItems, achieveRewardList);
			UpdateRewardList(_1.TreasureBoxRewardItems, treasureRewardList);
			UpdateAchievementIdListFormLocalRecord();
		}
	}

	private void CollectFromTaskAfterReceive(NewBossChallengeBattleFinishReq _1)
	{
		if (_1 != null)
		{
			result = _1.Result;
			UpdateRewardList(_1.RewardItems, normalRewardList);
			UpdateRewardList(_1.AchievementRewardItems, achieveRewardList);
			UpdateRewardList(_1.TreasureBoxRewardItems, treasureRewardList);
			UpdateAchievementIdListFormLocalRecord();
		}
	}

	public void CollectFromGameSessionAfterReceive(GameSessionEndRewardInfo _1)
	{
		isWinBefore = true;
		result = 0;
		UpdateRewardList(_1.CompletedReward, normalRewardList);
		UpdateRewardList(_1.DailyReward, dailyRewardList);
		UpdateRewardList(_1.TeamPlusReward, teamRewardList);
		UpdateRewardList(_1.NoviceSpeedRewards, newbeeRewardList);
	}

	public void CollectFromTaskAfterReceive(BaoQingTianCourtBattleFinishNetTask _1)
	{
		if (_1 != null)
		{
			result = _1.Result;
			UpdateRewardList(_1.RewardList, normalRewardList);
		}
	}

	public void CollectFromTaskAfterReceive(JianghuBattleFinishNetTask _1)
	{
		if (_1 != null)
		{
			result = _1.Result;
			UpdateRewardList(_1.CompletedRewards, normalRewardList);
			UpdateRewardList(_1.AchievementRewardRewards, achieveRewardList);
			UpdateAchievementIdList(_1.AchievementIds);
		}
	}

	private void CollectFromTaskAfterReceive(AbyssChallengeFinishNetTask _1)
	{
		if (_1 != null)
		{
			result = _1.Result;
		}
	}

	private void CollectFromTaskAfterReceive(SoulAbyssNewHardBattleFinishNetTask _1)
	{
		if (_1 != null)
		{
			result = _1.Result;
			UpdateRewardList(_1.CompletedRewards, normalRewardList);
			UpdateAchievementIdList(_1.AchievementIds);
		}
	}

	private void CollectFromTaskAfterReceive(YunShanRepeatChallengeBattleFinishNetTask _1)
	{
		if (_1 != null)
		{
			result = _1.Result;
			UpdateRewardList(_1.CompletedRewards, normalRewardList);
		}
	}

	private void CollectFromTaskAfterReceive_yunshan(YunShanEventBattleFinishNetTask _1)
	{
		if (_1 != null)
		{
			result = _1.Result;
			UpdateRewardList(_1.CompletedRewards, normalRewardList);
		}
	}

	private void CollectFromTaskAfterReceive(SBSectAttackCityFinishNetTask _1)
	{
		if (_1 != null)
		{
			m_sbSectAttackCityBattleResult = _1.m_battleResult;
			m_SBSectAttackCityReputationInfos = _1.ReputationInfos;
			result = _1.Result;
		}
	}

	private void CollectFromTaskAfterReceive_YiJianLu(YiJianLuLevelFinishNetTask _1)
	{
		if (_1 != null)
		{
			result = _1.Result;
			UpdateRewardList(_1.Rewards, normalRewardList);
		}
	}

	private void CollectFromTaskAfterReceive_TearlessGate(TearlessGateBattleFinishNetTask _1)
	{
		if (_1 != null)
		{
			result = _1.Result;
			if (_1.finishResult != null)
			{
				UpdateRewardList(_1.finishResult.RewardItems, normalRewardList);
				tearlessEnergyCost = _1.finishResult.CostFatigueValue;
			}
		}
	}

	private void CollectFromTaskAfterReceive(UnRealSeaBattleSweepReqNetTask _1)
	{
		if (_1 != null)
		{
			result = _1.Result;
			UpdateRewardList(_1.Reward, normalRewardList);
		}
	}

	private void CollectFromTaskAfterReceive(PreviewLevelBattleFinishNetTask _1)
	{
		result = _1.Result;
		if (_1.FinishInfo != null)
		{
			UpdateRewardList(_1.FinishInfo.CompletedRewards, normalRewardList);
			UpdateRewardList(_1.FinishInfo.AchievementRewards, achieveRewardList);
			UpdateAchievementIdList(_1.FinishInfo.GainAchievements);
		}
	}

	private void CollectFromTaskAfterReceive(SouShenBattleFinishNetTask _1)
	{
		result = _1.Result;
		List<BagItem> list = null;
		if (_1.ResultInfo != null && _1.ResultInfo.Rewards.Count > 0)
		{
			list = new List<BagItem>(_1.ResultInfo.Rewards.Count);
			foreach (BagItem reward in _1.ResultInfo.Rewards)
			{
				if (reward.m_type != ItemType.ItemType_SouShenOriginalCard)
				{
					list.Add(reward);
				}
			}
		}
		UpdateAchievementIdListFormLocalRecord();
	}

	private void CollectFromTaskAfterReceive(XiYouBossChallengeFinishBattleNetTask _1)
	{
		result = _1.Result;
		if (_1.BattleResultInfo != null)
		{
			UpdateRewardList(_1.BattleResultInfo.Rewards, normalRewardList);
		}
		UpdateAchievementIdListFormLocalRecord();
	}

	private void CollectFromTaskAfterReceive(XiYouRogueFinishBattleNetTask _1)
	{
		if (_1 != null)
		{
			result = _1.Result;
			beforeBattleRefinnerHp = _1.m_beforeBattleHp;
			UpdateAchievementIdListFormLocalRecord();
		}
	}

	private void CollectFromTaskAfterReceive(EightDiagramFinishBattleNetTask _1)
	{
		if (_1 != null)
		{
			result = _1.Result;
			UpdateRewardList(_1.m_rewards, normalRewardList);
		}
	}

	private void CollectFromTaskAfterReceive(CloudGalleryBattleFinishReqNetTask _1)
	{
		Debug.Log("CollectFromTaskAfterReceive CloudGalleryBattleFinishReqNetTask");
		if (_1 != null)
		{
			result = _1.Result;
			m_cloudGalleryBattleFinishAck = _1.m_ack;
		}
	}

	private void CollectFromTaskAfterReceive(StoreSweepNetTask _1)
	{
		if (_1 != null)
		{
			result = _1.Result;
			UpdateRewardList(_1.Rewards, normalRewardList);
		}
	}

	private void CollectFromTaskAfterReceive(AbyssChallengeNewHardSweepNetTask _1)
	{
		if (_1 != null)
		{
			result = _1.Result;
			UpdateRewardList(_1.Rewards, normalRewardList);
			UpdateRewardList(_1.MCRewards, blessRewardList);
		}
	}

	private void CollectFromTaskAfterReceive(SoulAbyssSweepNetTask _1)
	{
		if (_1 != null)
		{
			result = _1.Result;
			UpdateRewardList(_1.SweepRewards, normalRewardList);
		}
	}

	private void CollectFromTaskAfterReceive(SweepSpiritLightNetTask _1)
	{
		if (_1 != null)
		{
			result = _1.Result;
			UpdateRewardList(_1.Rewards, normalRewardList);
		}
	}

	private void CollectFromTaskAfterReceive(JianghuSweepNetTask _1)
	{
		if (_1 != null)
		{
			result = _1.Result;
			UpdateRewardList(_1.RewardList, normalRewardList);
		}
	}

	private void CollectFromTaskAfterReceive(WangZhiYuanBattleFinishNetTask _1)
	{
		if (_1 != null)
		{
			result = _1.Result;
		}
	}

	private BagItem GetGoldItem()
	{
		return new BagItem
		{
			m_type = ItemType.ItemType_Currency,
			m_itemId = 1,
			m_count = (int)(GameStaticVar.gamePlayer._0024ajD(CurrencyType.CurrencyType_Gold) - preMoneyCount)
		};
	}

	public void AddGoldItem()
	{
		BagItem goldItem = GetGoldItem();
		if (goldItem.m_count > 0)
		{
			normalRewardList.Add(goldItem);
			normalRewardList.Sort(UIUtility.OnBagItemSort);
		}
	}

	private void UpdateRewardList(IList<BagItem> _1, List<BagItem> _1)
	{
		if (_1 == null)
		{
			return;
		}
		for (int i = 0; i < _1.Count; i++)
		{
			BagItem bagItem = _1.get_Item(i);
			if (bagItem.m_type == ItemType.ItemType_Character)
			{
				BagItemHelper._0024nLB(_1, bagItem);
			}
			else if (bagItem.ItemConfig.DirectUse)
			{
				if (ConfigDataLoader.Instance.GetConfigDataItemInfo(bagItem.m_itemId).FunType != ItemFunType.ItemFunType_TreasureBox)
				{
					BagItemHelper._0024nLB(_1, bagItem);
				}
			}
			else if (bagItem.m_type == ItemType.ItemType_Currency)
			{
				if (bagItem.m_itemId == 1)
				{
					preMoneyCount += bagItem.m_count;
					BagItemHelper._0024nLB(_1, bagItem);
				}
				else
				{
					BagItemHelper._0024nLB(_1, bagItem);
				}
			}
			else
			{
				BagItemHelper._0024nLB(_1, bagItem);
			}
		}
		_1.Sort(UIUtility.OnBagItemSort);
	}

	private void UpdateAchievementIdListFormLocalRecord()
	{
		List<int> list = new List<int>();
		if (isWin && statInfo != null && statInfo.m_completedAchievementIds != null && statInfo.m_completedAchievementIds.Count > 0)
		{
			foreach (int completedAchievementId in statInfo.m_completedAchievementIds)
			{
				list.Add(completedAchievementId);
			}
		}
		UpdateAchievementIdList(list);
	}

	private void UpdateAchievementIdList(IList<int> _1)
	{
		achivementIdList.Clear();
		if (_1 == null)
		{
			return;
		}
		for (int i = 0; i < _1.Count; i++)
		{
			ConfigDataBattleAchievementInfo configDataBattleAchievementInfo = ConfigDataLoader.Instance.GetConfigDataBattleAchievementInfo(_1.get_Item(i));
			if (configDataBattleAchievementInfo != null && !configDataBattleAchievementInfo.IsHide)
			{
				achivementIdList.Add(_1.get_Item(i));
			}
		}
	}

	public void CollectTreasureBoxCount()
	{
		curTreasureCount = 0;
		maxTreasureCount = 0;
		ConfigDataBattleSceneInfo configDataBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(battleConfigId);
		if (configDataBattleSceneInfo == null)
		{
			return;
		}
		foreach (ConfigDataBattleTreasureBoxInfo battleTreasureBoxInfo in configDataBattleSceneInfo.BattleTreasureBoxInfos)
		{
			if (IsGaindedTreasure(battleTreasureBoxInfo.ID))
			{
				curTreasureCount++;
			}
			maxTreasureCount++;
		}
	}

	public void SetIntParam(string _1, int _1)
	{
		if (m_intParamDicts == null)
		{
			m_intParamDicts = new Dictionary<string, int>();
		}
		m_intParamDicts.set_Item(_1, _1);
	}

	public bool GetIntParam(string _1, out int _1)
	{
		_1 = 0;
		if (m_intParamDicts == null)
		{
			return false;
		}
		return m_intParamDicts.TryGetValue(_1, out _1);
	}

	private bool IsGaindedTreasure(int _1)
	{
		foreach (int item in (PlayerContextBase.GetInstance() as ProjectUPlayerContext).GamePlayer._0024QJd())
		{
			if (_1 == item)
			{
				return true;
			}
		}
		return false;
	}
}
