using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.ActivityCamp;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Guide;
using BlackJack.ProjectU.UI;
using BlackJack.ProjectU.Utility;
using BlackJack.UtilityTools;

namespace BlackJack.ProjectU.WorldMap;

public class WorldMapStepActionBattleEnd : WorldMapStepActionBase
{
	public BattleType BattleType { get; set; }

	public bool IsWin { get; set; }

	public WorldMapStepActionBattleEnd()
	{
		m_setp = HappeningStep.BattleEnd;
	}

	protected override void OnStart()
	{
		Debug.Log($"<color=#0055FF>[WorldMapStepActionBattleEnd] {m_setp}, {BattleType}</color>");
		HappeningManager.SetOncePerformanceEnable(p1: false);
		UITaskBase p = null;
		bool flag = true;
		if (GetStructParam<int>("c_id") > 0)
		{
			p = HandleCharListTask();
		}
		else
		{
			WorldMapUITask instance = WorldMapUITask.Instance;
			switch (BattleType)
			{
			case BattleType.BattleType_WayPointEvent:
			case BattleType.BattleType_WayPointRandomEvent:
				p = HandleWayPointEvent();
				break;
			case BattleType.BattleType_Rift:
				p = HandleBattleRift();
				break;
			case BattleType.BattleType_SecretsCreateLife:
			case BattleType.BattleType_SecretsSpiritLight:
			case BattleType.BattleType_SecretsArrestWarrant:
			case BattleType.BattleType_ExpInstance:
				p = HandleSecretsCopyType();
				break;
			case BattleType.BattleType_ArenaAttack:
				p = HandleArena();
				break;
			case BattleType.BattleType_PeakArena:
			case BattleType.BattleType_FastMatchingArena:
			case BattleType.BattleType_PeakArenaPlus:
			case BattleType.BattleType_PeakArenaOldWorld:
				p = HandlePeakArena();
				break;
			case BattleType.BattleType_PeakArenaLobby:
				p = HandlePVPLobby();
				break;
			case BattleType.BattleType_Mountain:
				p = HandleMountain();
				break;
			case BattleType.BattleType_MoziScenario:
				p = HandleMoziScenario(instance);
				break;
			case BattleType.BattleType_MoziBoss:
				p = HandleMoziBoss(instance);
				break;
			case BattleType.BattleType_OldRegion:
				p = HandleOldRegion();
				break;
			case BattleType.BattleType_OldRegionTeam:
				p = HanleOldRegionTeamm();
				break;
			case BattleType.BattleType_UnrealSea:
				flag = HandleUnRealSea(instance, ref p);
				break;
			case BattleType.BattleType_BuddhaDaily:
			case BattleType.BattleType_BuddhaChallenge:
				p = HandleBuddha(instance);
				break;
			case BattleType.BattleType_BossChallenge:
				p = HandleBossChallenge();
				break;
			case BattleType.BattleType_ClimbTower:
				p = HandleClimbTower(instance);
				break;
			case BattleType.BattleType_JiuruTower:
				p = HandleJiuRuTower(instance);
				break;
			case BattleType.BattleType_DivineWeapon:
				p = HanldeDivineWeapon(instance);
				break;
			case BattleType.BattleType_GuildBattlePveMonster:
			case BattleType.BattleType_GuildBattlePveHero:
			case BattleType.BattleType_GuildBattleAttack:
				flag = HandleGuildBattle(instance);
				break;
			case BattleType.BattleType_BaoQingTian:
				p = HandleBaoQingTian(instance);
				break;
			case BattleType.BattleType_FaBaoChallenge:
				p = HandleFabaoChallenge(instance);
				break;
			case BattleType.BattleType_BossChallengeEx:
				p = HandleNewBossChallenge(instance);
				break;
			case BattleType.BattleType_CliqueChallengeNormal:
			case BattleType.BattleType_CliqueChallengeChallenge:
				p = HandleJianghu(instance);
				break;
			case BattleType.BattleType_AbysslChallenge:
				p = HandleAbyssChallengeChallenge(instance);
				break;
			case BattleType.BattleType_AbysslChallengeNewHard:
				p = HandleAbyssChallengeNewHardChallenge(instance);
				break;
			case BattleType.BattleType_YiJianLu:
				p = HandleYiJianLu();
				break;
			case BattleType.BattleType_TianDiZhanJi:
				p = HandleTianDiZhanJi();
				break;
			case BattleType.BattleType_TearlessGate:
				p = HandleTearGate(instance);
				break;
			case BattleType.BattleType_YunShan:
				p = HandleYunShan(instance);
				break;
			case BattleType.BattleType_FengShen:
				flag = HandleFengShen(instance);
				break;
			case BattleType.BattleType_YunShanRepeat:
				p = HandleYunShanRepeat(instance);
				break;
			case BattleType.BattleType_YunShanReview:
				p = HandleYunShanReview(instance);
				break;
			case BattleType.BattleType_SelfBuildSect:
			case BattleType.BattleType_SelfBuildSect_DefenceTest:
				p = HandleSelfBuildSect(instance);
				flag = false;
				break;
			case BattleType.BattleType_PreviewLevel:
				p = HandlePreviewLevel(instance);
				break;
			case BattleType.BattleType_SouShenMonsterRefiner:
			case BattleType.BattleType_SouShenNormal:
			case BattleType.BattleType_SouShenBoss:
				p = HandleSouShen(instance);
				flag = false;
				break;
			case BattleType.BattleType_SouShenPVPFast:
				p = HandleSouShenPvP(instance);
				flag = false;
				break;
			case BattleType.BattleType_XiyouBoss:
			case BattleType.BattleType_XiyouStory:
			case BattleType.BattleType_XiyouStoryBoss:
				p = HandleXiYouRogue(instance);
				break;
			case BattleType.BattleType_RiftReview:
				p = HandleRiftReview(instance);
				break;
			case BattleType.BattleType_JiuruCompanion:
				p = HandleJiuRuCompanion(instance);
				break;
			case BattleType.BattleType_EightDiagram:
				p = HandleEightDiagram(instance);
				break;
			case BattleType.BattleType_AbyssReappear:
				p = HandleWangZhiYuan(instance);
				break;
			case BattleType.BattleType_CloudGallery:
				p = HandleCloudGallery(instance);
				break;
			case BattleType.BattleType_Crossword:
				p = HandleCrossword(instance);
				break;
			case BattleType.BattleType_GDTribulation:
				p = HandleGdTribulation(instance);
				break;
			case BattleType.BattleType_RelicBattle:
				p = HandleRelicBattle(instance);
				break;
			case BattleType.BattleType_CTriditionalStyle:
				p = HandleCTriditionalStyleBattle(instance);
				break;
			case BattleType.BattleType_MajorBattleField:
				p = HandleMajorBattleFieldBattle(instance);
				break;
			case BattleType.BattleType_SixXuanXu:
				p = HandleSixXuanXuBattle(instance);
				break;
			case BattleType.BattleType_BotGame:
			case BattleType.BattleType_BotGamePreview:
			case BattleType.BattleType_BotGameReward:
			case BattleType.BattleType_BotGameOldWorld:
			case BattleType.BattleType_BotGameRewardOldWorld:
				p = HandleBotGameBattle(instance);
				break;
			case BattleType.BattleType_JiuRuPro:
				p = HandleJiuRuProBattle(instance);
				break;
			case BattleType.BattleType_WuDaoCup:
				p = HandleWuDaoCupBattle(instance);
				break;
			case BattleType.BattleType_SkillEffectPreview:
				p = HandleSkillEffectPreview(instance);
				break;
			default:
				if (ActivityIntegrationEntryUITask.ActivityEntryUIIntentWhoStartBattle != null)
				{
					p = UIManager.Instance.StartUITask(ActivityIntegrationEntryUITask.ActivityEntryUIIntentWhoStartBattle);
					Debug.Log("return ActivityEntryUIIntentWhoStartBattle: " + ActivityIntegrationEntryUITask.ActivityEntryUIIntentWhoStartBattle.TargetTaskName);
					instance?.Pause();
				}
				break;
			}
		}
		ActivityIntegrationEntryUITask.ActivityEntryUIIntentWhoStartBattle = null;
		Singleton<GuideManager>.Instance.SetCanTriggerCampGuideFromBattle(p1: false);
		CommonUITask.Instance.InitShowSubTask = p;
		if ((p == null) & flag)
		{
			Singleton<GuideManager>.Instance.SetCanTriggerCampGuideFromBattle(p1: true);
			if (WorldMapTask.IsActive || XianJianMapTask.IsActive)
			{
				CommonUtility.FireWorldMapEnterEnd();
			}
		}
		End();
		m_happeningManager.NextHappeningStep();
		m_happeningManager.CheckBattleEnd();
	}

	private bool HandleUnRealSea(WorldMapUITask p1, ref UITaskBase p2)
	{
		UIIntent uIIntent = null;
		if (p1 != null)
		{
			UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p1.CurrentIntent, typeof(UnchartedUITask).Name);
			int structParam = GetStructParam<int>("ActivityId");
			uIIntentReturnable.SetParam("topType", OperateActivityUIUtil.IsPastActivity(structParam) ? SecretsTopType.SecretsTopType_Past : SecretsTopType.SecretsTopType_DailyLimit);
			uIIntent = uIIntentReturnable;
		}
		else if (ActivityCampMapTask.Instance != null)
		{
			uIIntent = ActivityCampMapTask.Instance.m_mapUITask.CurrentIntent;
		}
		else if (MidAutumnActivityEntryUITask.Instance != null)
		{
			uIIntent = MidAutumnActivityEntryUITask.Instance.CurrentIntent;
		}
		object classParam = GetClassParam<object>("ActivityId");
		if (classParam != null)
		{
			int num = (int)classParam;
			ConfigDataUnrealSeaSetting settingCfg = null;
			if (num > 0)
			{
				foreach (KeyValuePair<int, ConfigDataUnrealSeaSetting> item in ConfigDataLoader.Instance.GetAllConfigDataUnrealSeaSetting())
				{
					if (item.Value.ActivityID == num)
					{
						settingCfg = item.Value;
						break;
					}
				}
			}
			if (settingCfg == null)
			{
				return true;
			}
			if (settingCfg.UI == UnrealSeaUI.UnrealSeaUI_ActivityCamp)
			{
				ConfigDataUnrealSeaLevelInfo configDataUnrealSeaLevelInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaLevelInfo(GetStructParam<int>("UnRealSeaLevelId"));
				if (configDataUnrealSeaLevelInfo != null)
				{
					int seainfoID = UnRealSeaUtil.FindUnRealSeaInfoByBattleLvID(settingCfg, configDataUnrealSeaLevelInfo.ID);
					if (ActivityCampMapTask.Instance != null)
					{
						if (configDataUnrealSeaLevelInfo.UI == UnrealSeaUI.UnrealSeaUI_Default)
						{
							ActivityCampMapTask.Instance.m_mapUITask.OpenUnRealSea(seainfoID);
						}
						p1?.Pause();
						return false;
					}
					if (IsWin || ActivityCampMapTask.CanEnterMapAfterBattleFailed(settingCfg))
					{
						if (configDataUnrealSeaLevelInfo.UI == UnrealSeaUI.UnrealSeaUI_Default)
						{
							CommonUITask.Instance.EnterActivityCamp(num, () =>
							{
								ActivityCampMapTask.Instance.m_mapUITask.OpenUnRealSea(seainfoID);
								return true;
							});
						}
						else
						{
							CommonUITask.Instance.EnterActivityCamp(num, () => true);
						}
						p1?.Pause();
						return false;
					}
				}
			}
			else
			{
				if (settingCfg.UI == UnrealSeaUI.UnrealSeaUI_ZhongQiu)
				{
					int structParam2 = GetStructParam<int>("UnRealSeaLevelId");
					ConfigDataUnrealSeaLevelInfo configDataUnrealSeaLevelInfo2 = ConfigDataLoader.Instance.GetConfigDataUnrealSeaLevelInfo(structParam2);
					ConfigDataUnrealSeaInfo belong = configDataUnrealSeaLevelInfo2.Belong.Belong;
					if (p1 != null)
					{
						uIIntent = new UIIntentReturnable(p1.CurrentIntent, typeof(MidAutumnActivityEntryUITask_OB33).Name);
					}
					p2 = UnRealSeaUITask_ZhongQiuOB33.StartUITask(uIIntent, num, belong.ID);
					p1?.Pause();
					return false;
				}
				if (settingCfg.UI == UnrealSeaUI.UnrealSeaUI_Default)
				{
					ConfigDataTianDiCollectXunTianJiInfo configDataTianDiCollectXunTianJiInfo = ConfigDataLoader.Instance.GetConfigDataTianDiCollectXunTianJiInfo(settingCfg.ID);
					ILBOperationalActivityBase iLBOperationalActivityBase = GameStaticVar.gamePlayer._0024XZD(settingCfg.ActivityID);
					if (configDataTianDiCollectXunTianJiInfo != null)
					{
						if (iLBOperationalActivityBase != null && iLBOperationalActivityBase._0024kke(GameStaticVar.playerContext.GetCurrServerTime()))
						{
							uIIntent = new UIIntentReturnable(p1.CurrentIntent, typeof(ActivityIntegrationEntryUITask).Name);
						}
						else
						{
							uIIntent = new UIIntentReturnable(p1.CurrentIntent, typeof(RiftUITask).Name);
							uIIntent = new UIIntentReturnable(uIIntent, typeof(XunTianJiEnterUITask).Name);
						}
					}
					if (configDataTianDiCollectXunTianJiInfo != null && (iLBOperationalActivityBase == null || !iLBOperationalActivityBase._0024kke(GameStaticVar.playerContext.GetCurrServerTime())))
					{
						if (!TianDiJiUITask.IsOpen())
						{
							return true;
						}
						p2 = UnRealSeaManualUITask_V5.StartUITask(num, 0, uIIntent);
					}
					else
					{
						uIIntent = ((BattleStaticVar.PreIntent == null) ? uIIntent : BattleStaticVar.PreIntent);
						p2 = UnRealSeaManualUITask.StartUITask(num, 0, uIIntent);
					}
					p1?.Pause();
					return false;
				}
				if (settingCfg.UI == UnrealSeaUI.UnrealSeaUI_Simple)
				{
					UIIntent p3;
					if (settingCfg.Quit != 0)
					{
						p3 = null;
					}
					else
					{
						p3 = ((UnRealSeaManualUITask_V2.s_preUITaskIntent != null && UnRealSeaManualUITask_V2.s_preUITaskIntent.TargetTaskName == typeof(UnchartedUITask).Name) ? uIIntent : p1.CurrentIntent);
					}
					p2 = UnRealSeaManualUITask_V2.StartUITask(num, p3);
					p1?.Pause();
					return false;
				}
				if (settingCfg.UI == UnrealSeaUI.UnrealSeaUI_ThreeCostPreHeat)
				{
					p2 = UnRealSeaManualUITask_3CPreHeat.StartUITask(num, (settingCfg.Quit == 0) ? uIIntent : null);
					p1?.Pause();
					return false;
				}
				if (settingCfg.UI == UnrealSeaUI.UnrealSeaUI_GreenSnake)
				{
					GetStructParam<int>("UnRealSeaLevelId");
					ConfigDataUnrealSeaInfo belong2 = ConfigDataLoader.Instance.GetConfigDataUnrealSeaLevelInfo(GetStructParam<int>("UnRealSeaLevelId")).Belong.Belong;
					if (p1 != null)
					{
						uIIntent = new UIIntentReturnable(p1.CurrentIntent, typeof(GreenSnakeEntryUITask).Name);
					}
					p2 = GreenSnakeUITask.StartTask(uIIntent, belong2.ID);
					p1?.Pause();
					return false;
				}
				if (settingCfg.UI == UnrealSeaUI.UnrealSeaUI_XiYou)
				{
					_ = ConfigDataLoader.Instance.GetConfigDataUnrealSeaLevelInfo(GetStructParam<int>("UnRealSeaLevelId")).Belong.Belong;
					if (p1 != null)
					{
						uIIntent = new UIIntentReturnable(p1.CurrentIntent, typeof(XiYouEntryUITask).Name);
					}
					p2 = XiYouMainUITask.StartUITask(uIIntent);
					p1?.Pause();
					return false;
				}
				if (settingCfg.UI == UnrealSeaUI.UnrealSeaUI_SpringLevel && FestivalUtility.GetFestivalLevelInfo() != null)
				{
					FestivalSpLevelUITask.StartUITask(FestivalSpUtils.GetFestivalLevelInfo()._0024eke(), null);
					return false;
				}
				if (settingCfg.UI == UnrealSeaUI.UnrealSeaUI_TianDiZhanJi)
				{
					if (TianDiZhanJiUtils.IsActivityOpen())
					{
						p2 = TianDiZhanJiUITask.StartTask(uIIntent, null, TianDiZhanJiUITask.UIType.Story);
						p1?.Pause();
						return false;
					}
				}
				else
				{
					if (settingCfg.UI == UnrealSeaUI.UnrealSeaUI_DunHuang)
					{
						GetStructParam<int>("UnRealSeaLevelId");
						ConfigDataUnrealSeaInfo belong3 = ConfigDataLoader.Instance.GetConfigDataUnrealSeaLevelInfo(GetStructParam<int>("UnRealSeaLevelId")).Belong.Belong;
						if (p1 != null)
						{
							uIIntent = new UIIntentReturnable(p1.CurrentIntent, typeof(DunHuangMainUITask).Name);
						}
						p2 = DunHuangChapterUITask.StartUITask(uIIntent, belong3.ID);
						p1?.Pause();
						return false;
					}
					if (settingCfg.UI == UnrealSeaUI.UnrealSeaUI_OB39)
					{
						int structParam3 = GetStructParam<int>("UnRealSeaLevelId");
						bool structParam4 = GetStructParam<bool>("IsWin");
						bool structParam5 = GetStructParam<bool>("IsWinBefore");
						GaoHuangJunMainUITask.activityID = num;
						ConfigDataUnrealSeaInfo belong4 = ConfigDataLoader.Instance.GetConfigDataUnrealSeaLevelInfo(structParam3).Belong.Belong;
						if (p1 != null)
						{
							p1.Pause();
							if (structParam4 && !structParam5 && GaoHuangJunUtils.IsUnrealSeaChapterLastLevel(num, structParam3, out var p4))
							{
								p2 = GaoHuangJunMainUITask.StartUITask(p1.CurrentIntent, num, null, p4: true, p4, belong4.ID);
							}
							else
							{
								UIIntentReturnable uIIntentReturnable2 = new UIIntentReturnable(p1.CurrentIntent, typeof(GaoHuangJunMainUITask).Name);
								uIIntentReturnable2.SetParam("isBattleBack", false);
								uIIntent = uIIntentReturnable2;
								p2 = UnRealSeaManualUITask_OB39.StartUITask(uIIntent, num, belong4.ID);
							}
						}
						else
						{
							Debug.LogErrorFormat("[BattleEndHandleUnrealSea]mapUITask != null, levelId={0},activityId={1}", structParam3, num);
						}
						return false;
					}
					if (settingCfg.UI != UnrealSeaUI.UnrealSeaUI_DianCang)
					{
						if (settingCfg.UI == UnrealSeaUI.UnrealSeaUI_FengShenStore)
						{
							if (!FengShenYanYiPlotUtil.IsActivityOpen(p1: true))
							{
								return false;
							}
							if (p1 != null)
							{
								p1.Pause();
								uIIntent = BattleStaticVar.PreIntent ?? new UIIntentReturnable(p1.CurrentIntent, typeof(ActivityIntegrationEntryUITask).Name);
							}
							int structParam6 = GetStructParam<int>("UnRealSeaLevelId");
							bool structParam7 = GetStructParam<bool>("IsWin");
							bool structParam8 = GetStructParam<bool>("IsWinBefore");
							p2 = FengShenYanYiPlotMainUITask.StartUITask(uIIntent, structParam6, structParam7, structParam8);
							return false;
						}
						if (settingCfg.UI == UnrealSeaUI.UnrealSeaUI_LiBai)
						{
							if (!UnRealSeaLiBaiUITask.IsActivityOpen(num, p2: true))
							{
								return false;
							}
							if (p1 != null)
							{
								p1.Pause();
								uIIntent = new UIIntentReturnable(p1.CurrentIntent, typeof(ActivityIntegrationEntryUITask).Name);
							}
							int structParam9 = GetStructParam<int>("UnRealSeaLevelId");
							GetStructParam<bool>("IsWin");
							bool structParam10 = GetStructParam<bool>("IsWinBefore");
							p2 = UnRealSeaLiBaiUITask.StartUITaskFromBattle(uIIntent, num, structParam9, structParam10);
							return false;
						}
						if (settingCfg.UI == UnrealSeaUI.UnrealSeaUI_BLZC)
						{
							if (!UnRealSea3DBLZCMainUITask.IsUnrealSeaSettingOpen(num, p2: true))
							{
								return false;
							}
							ConfigDataTianDiCollectGodDemonStoryInfo configDataTianDiCollectGodDemonStoryInfo = ConfigDataLoader.Instance.GetConfigDataTianDiCollectGodDemonStoryInfo(settingCfg.ID);
							ILBOperationalActivityBase iLBOperationalActivityBase2 = GameStaticVar.gamePlayer._0024XZD(settingCfg.ActivityID);
							UIIntent p5 = null;
							if (p1 != null)
							{
								p1.Pause();
								p5 = p1.CurrentIntent;
							}
							if (BattleStaticVar.PreIntent != null)
							{
								uIIntent = BattleStaticVar.PreIntent;
							}
							else if ((iLBOperationalActivityBase2 == null || !iLBOperationalActivityBase2._0024kke(GameStaticVar.playerContext.GetCurrServerTime())) && configDataTianDiCollectGodDemonStoryInfo != null)
							{
								uIIntent = new UIIntentReturnable(p5, typeof(RiftUITask).Name);
								uIIntent = new UIIntentReturnable(uIIntent, typeof(ShenMoBookEntryUITask).Name);
							}
							else
							{
								uIIntent = new UIIntentReturnable(p5, typeof(ActivityIntegrationEntryUITask).Name);
							}
							int structParam11 = GetStructParam<int>("UnRealSeaLevelId");
							p2 = UnRealSea3DBLZCMainUITask.StartUITaskFromBattle(uIIntent, num, structParam11);
							return false;
						}
						if (settingCfg.UI == UnrealSeaUI.UnrealSeaUI_SanGuoXHCM)
						{
							if (!UnRealSeaUtil.IsUnrealSeaSettingOpen(num, p2: true))
							{
								return false;
							}
							ConfigDataTianDiCollectGodDemonStoryInfo configDataTianDiCollectGodDemonStoryInfo2 = ConfigDataLoader.Instance.GetConfigDataTianDiCollectGodDemonStoryInfo(settingCfg.ID);
							ILBOperationalActivityBase iLBOperationalActivityBase3 = GameStaticVar.gamePlayer._0024XZD(settingCfg.ActivityID);
							UIIntent p6 = null;
							if (p1 != null)
							{
								p1.Pause();
								p6 = p1.CurrentIntent;
							}
							if (BattleStaticVar.PreIntent != null)
							{
								uIIntent = BattleStaticVar.PreIntent;
							}
							else if ((iLBOperationalActivityBase3 == null || !iLBOperationalActivityBase3._0024kke(GameStaticVar.playerContext.GetCurrServerTime())) && configDataTianDiCollectGodDemonStoryInfo2 != null)
							{
								uIIntent = new UIIntentReturnable(p6, typeof(RiftUITask).Name);
								uIIntent = new UIIntentReturnable(uIIntent, typeof(ShenMoBookEntryUITask).Name);
							}
							else
							{
								uIIntent = new UIIntentReturnable(p6, typeof(ActivityIntegrationEntryUITask).Name);
							}
							int structParam12 = GetStructParam<int>("UnRealSeaLevelId");
							p2 = UnRealSeaSanGuoXHCMUITask.StartUITaskFromBattle(uIIntent, num, structParam12, GetStructParam<bool>("IsWin"));
							return false;
						}
						if (settingCfg.UI == UnrealSeaUI.UnrealSeaUI_TaiWu)
						{
							if (!UnRealSeaUtil.IsUnrealSeaSettingOpen(num, p2: true))
							{
								return false;
							}
							ConfigDataTianDiCollectGodDemonStoryInfo configDataTianDiCollectGodDemonStoryInfo3 = ConfigDataLoader.Instance.GetConfigDataTianDiCollectGodDemonStoryInfo(settingCfg.ID);
							ILBOperationalActivityBase iLBOperationalActivityBase4 = GameStaticVar.gamePlayer._0024XZD(settingCfg.ActivityID);
							UIIntent p7 = null;
							if (p1 != null)
							{
								p1.Pause();
								p7 = p1.CurrentIntent;
							}
							if (BattleStaticVar.PreIntent != null)
							{
								uIIntent = BattleStaticVar.PreIntent;
							}
							else if ((iLBOperationalActivityBase4 == null || !iLBOperationalActivityBase4._0024kke(GameStaticVar.playerContext.GetCurrServerTime())) && configDataTianDiCollectGodDemonStoryInfo3 != null)
							{
								uIIntent = new UIIntentReturnable(p7, typeof(RiftUITask).Name);
								uIIntent = new UIIntentReturnable(uIIntent, typeof(ShenMoBookEntryUITask).Name);
							}
							else
							{
								uIIntent = new UIIntentReturnable(p7, typeof(ActivityIntegrationEntryUITask).Name);
							}
							int structParam13 = GetStructParam<int>("UnRealSeaLevelId");
							bool structParam14 = GetStructParam<bool>("IsSectionCompleteBefore");
							p2 = TaiWuUnrealSeaUITask.StartUITaskFromBattle(uIIntent, num, structParam13, structParam14);
							return false;
						}
						if (settingCfg.UI == UnrealSeaUI.UnrealSeaUI_ShenMo)
						{
							ConfigDataTianDiCollectGodDemonStoryInfo configDataTianDiCollectGodDemonStoryInfo4 = ConfigDataLoader.Instance.GetConfigDataTianDiCollectGodDemonStoryInfo(settingCfg.ID);
							ILBOperationalActivityBase iLBOperationalActivityBase5 = GameStaticVar.gamePlayer._0024XZD(settingCfg.ActivityID);
							int structParam15 = GetStructParam<int>("UnRealSeaLevelId");
							ConfigDataUnrealSeaLevelInfo configDataUnrealSeaLevelInfo3 = ConfigDataLoader.Instance.GetConfigDataUnrealSeaLevelInfo(structParam15);
							if (BattleStaticVar.PreIntent != null)
							{
								uIIntent = BattleStaticVar.PreIntent;
							}
							else if ((iLBOperationalActivityBase5 == null || !iLBOperationalActivityBase5._0024kke(GameStaticVar.playerContext.GetCurrServerTime())) && configDataTianDiCollectGodDemonStoryInfo4 != null)
							{
								uIIntent = new UIIntentReturnable(p1.CurrentIntent, typeof(RiftUITask).Name);
								uIIntent = new UIIntentReturnable(uIIntent, typeof(ShenMoBookEntryUITask).Name);
							}
							else
							{
								uIIntent = new UIIntentReturnable(p1.CurrentIntent, typeof(ActivityIntegrationEntryUITask).Name);
							}
							UnrealSeaShenMoUITask.StartUITaskByActivityId(uIIntent, num, configDataUnrealSeaLevelInfo3.Belong.Belong.ID);
							p1?.Pause();
							return false;
						}
						if (settingCfg.UI == UnrealSeaUI.UnrealSeaUI_CTriditionalStyle)
						{
							ConfigDataTianDiCollectGodDemonStoryInfo configDataTianDiCollectGodDemonStoryInfo5 = ConfigDataLoader.Instance.GetConfigDataTianDiCollectGodDemonStoryInfo(settingCfg.ID);
							ILBOperationalActivityBase iLBOperationalActivityBase6 = GameStaticVar.gamePlayer._0024XZD(settingCfg.ActivityID);
							int structParam16 = GetStructParam<int>("UnRealSeaLevelId");
							ConfigDataUnrealSeaLevelInfo configDataUnrealSeaLevelInfo4 = ConfigDataLoader.Instance.GetConfigDataUnrealSeaLevelInfo(structParam16);
							if (BattleStaticVar.PreIntent != null)
							{
								uIIntent = BattleStaticVar.PreIntent;
							}
							else if ((iLBOperationalActivityBase6 == null || !iLBOperationalActivityBase6._0024kke(GameStaticVar.playerContext.GetCurrServerTime())) && configDataTianDiCollectGodDemonStoryInfo5 != null)
							{
								uIIntent = new UIIntentReturnable(p1.CurrentIntent, typeof(RiftUITask).Name);
								uIIntent = new UIIntentReturnable(uIIntent, typeof(ShenMoBookEntryUITask).Name);
							}
							else
							{
								uIIntent = new UIIntentReturnable(p1.CurrentIntent, typeof(ActivityIntegrationEntryUITask).Name);
							}
							if (CTriditionalStyleStoryUITask.StartUITaskByActivityId(uIIntent, num, configDataUnrealSeaLevelInfo4.ID) == null)
							{
								ActivityIntegrationEntryUITask.StartUITask(0, p1.CurrentIntent);
							}
							p1?.Pause();
							return false;
						}
						UIIntent p8 = BattleStaticVar.PreIntent ?? uIIntent;
						CommonUITask.Instance.EnterMLScene(num, p8);
						p1?.Pause();
						return false;
					}
					int levelId = GetStructParam<int>("UnRealSeaLevelId");
					GetStructParam<bool>("IsWin");
					GetStructParam<bool>("IsWinBefore");
					int structParam17 = GetStructParam<int>("EnterParam");
					ConfigDataUnrealSeaLevelInfo lvcfg = ConfigDataLoader.Instance.GetConfigDataUnrealSeaLevelInfo(levelId);
					int boxId = ULRCollectLevelUtils.GetBoxIdByUnrealSeaSettingId(settingCfg.ID);
					ConfigDataULRBoxInfo configDataULRBoxInfo = ConfigDataLoader.Instance.GetConfigDataULRBoxInfo(boxId);
					ConfigDataLoader.Instance.GetConfigDataUnrealSeaSetting(configDataULRBoxInfo.GetRelatedUnrealSeaSetting());
					ILBOperationalActivityBase iLBOperationalActivityBase7 = null;
					iLBOperationalActivityBase7 = GameStaticVar.gamePlayer._0024XZD(settingCfg.ActivityID);
					if (p1 != null)
					{
						bool flag = CharacterUtil.IsURBoxValid(boxId);
						if ((structParam17 == 1 || !flag) && iLBOperationalActivityBase7 != null && iLBOperationalActivityBase7._0024kke(GameStaticVar.playerContext.GetCurrServerTime()))
						{
							uIIntent = new UIIntentReturnable(p1.CurrentIntent, typeof(ActivityIntegrationEntryUITask).Name);
							bool isULRActivityComp = LocalUserConfig.Instance.Data.ULRActivityComp;
							p2 = ULRCollectActivityUITask.StartUITaskByActivityId(iLBOperationalActivityBase7._0024eke(), uIIntent, () =>
							{
								UITaskBase uITaskBase = UIUtility.FindUITaskWithType(typeof(ULRCollectActivityUITask));
								UIUtility.UITaskLoadAllResCompleted(typeof(ULRCollectActivityUITask));
								if (uITaskBase != null && (isULRActivityComp || !GameStaticVar.gamePlayer._0024Qae(settingCfg.EndID)))
								{
									ULRCollectLevelUITask.StartUITaskByBoxId(boxId, uITaskBase.CurrentIntent, lvcfg.Belong.Belong.ID);
								}
							});
						}
						else if (flag)
						{
							UIIntentReturnable p9 = new UIIntentReturnable(p1.CurrentIntent, typeof(CampBookUITask).Name);
							ULRBoxInfo p10 = new List<ULRBoxInfo>(GameStaticVar.gamePlayer._0024FED()).Find((ULRBoxInfo uLRBoxInfo) => uLRBoxInfo.BoxId == boxId);
							if (configDataULRBoxInfo != null)
							{
								CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(null);
								p2 = ULRCollectMainUITask.StartUITask(p10, p9, null, (bool flag2) =>
								{
									CommonUITask.Instance.HideFadeOutLoadingFadeIn();
									if (flag2)
									{
										UITaskBase uITaskBase = UIManager.Instance.FindUITaskWithName(typeof(ULRCollectMainUITask).Name);
										if (uITaskBase != null)
										{
											ULRCollectCharacterUITask.StartUITask(uITaskBase.CurrentIntent, boxId, levelId);
										}
									}
								});
							}
						}
						if (p2 != null && WorldMapUITask.Instance != null)
						{
							WorldMapUITask.Instance.Pause();
						}
					}
				}
			}
		}
		return true;
	}

	private UITaskBase HandleJiuRuTower(WorldMapUITask p1)
	{
		UITaskBase uITaskBase = null;
		UIIntentReturnable p2 = new UIIntentReturnable(p1.CurrentIntent, "OldWorldClassicMainUITask");
		JiuruTowerType structParam = GetStructParam<JiuruTowerType>("TowerType");
		int structParam2 = GetStructParam<int>("LevelId");
		int structParam3 = GetStructParam<int>("SubLevelId");
		int structParam4 = GetStructParam<int>("BattleFinishNetResult");
		bool structParam5 = GetStructParam<bool>("AttackLastLevel");
		uITaskBase = ((!JiuRuTowerUtil.IsTowerNewOpen()) ? ((UITask)JiuRuTowerUITask.StartUITask(p2, structParam, structParam5, IsWin && structParam4 == 0, structParam2, structParam3)) : ((UITask)OldWorldClassicMainUITask.StartTask(p1.CurrentIntent)));
		if (uITaskBase != null)
		{
			p1.Pause();
		}
		return uITaskBase;
	}

	private UITaskBase HandleJiuRuCompanion(WorldMapUITask p1)
	{
		int structParam = GetStructParam<int>("LevelId");
		int structParam2 = GetStructParam<int>("BattleFinishNetResult");
		ConfigDataJiuruCompanionLevelInfo configDataJiuruCompanionLevelInfo = ConfigDataLoader.Instance.GetConfigDataJiuruCompanionLevelInfo(structParam);
		int p2 = 0;
		if (configDataJiuruCompanionLevelInfo != null)
		{
			ConfigDataJiuruCompanionDifficultyInfo configDataJiuruCompanionDifficultyInfo = ConfigDataLoader.Instance.GetConfigDataJiuruCompanionDifficultyInfo(configDataJiuruCompanionLevelInfo.DifficultyId);
			if (configDataJiuruCompanionDifficultyInfo != null)
			{
				p2 = configDataJiuruCompanionDifficultyInfo.Level;
			}
		}
		JiuRuCompanionUITask jiuRuCompanionUITask = JiuRuCompanionUITask.StartUITask(new UIIntentReturnable(p1.CurrentIntent, typeof(ActivityIntegrationEntryUITask).Name), p2, (structParam2 == 0 && IsWin) ? structParam : 0);
		if (jiuRuCompanionUITask != null)
		{
			p1.Pause();
		}
		return jiuRuCompanionUITask;
	}

	private UITaskBase HandleEightDiagram(WorldMapUITask p1)
	{
		if (!EightDiagramUtils.IsActivityOpen())
		{
			return null;
		}
		GetStructParam<int>("LevelId");
		EightDiagramUITask eightDiagramUITask = EightDiagramUITask.StartUITask(new UIIntentReturnable(p1.CurrentIntent, typeof(ActivityIntegrationEntryUITask).Name), null);
		if (eightDiagramUITask != null)
		{
			p1.Pause();
		}
		return eightDiagramUITask;
	}

	private UITaskBase HandleCloudGallery(WorldMapUITask p1)
	{
		if (!CloudGalleryHelper.CurrentEntryId().HasValue)
		{
			return null;
		}
		UITaskBase uITaskBase = null;
		UIIntentReturnable p2 = new UIIntentReturnable(p1.CurrentIntent, typeof(ActivityIntegrationEntryUITask).Name);
		if (CloudGalleryHelper.HasActiveLevelList())
		{
			UIIntentReturnable p3 = new UIIntentReturnable(p2, typeof(CloudGalleryMainUITask).Name);
			bool p4 = IsWin && CloudGalleryHelper.CurrentCanStartLevelIndex() > 0;
			uITaskBase = CloudGalleryLevelListUITask.StartUITask(p3, p4, null);
		}
		else
		{
			uITaskBase = CloudGalleryMainUITask.StartUITask(p2);
		}
		if (uITaskBase != null)
		{
			p1.Pause();
		}
		return uITaskBase;
	}

	private UITaskBase HandleCrossword(WorldMapUITask p1)
	{
		if (CrosswordUtil.GetActivityId() == 0)
		{
			return null;
		}
		int structParam = GetStructParam<int>("LevelId");
		ConfigDataCrosswordLevelInfo levelConfig = ConfigDataLoader.Instance.GetConfigDataCrosswordLevelInfo(structParam);
		UITaskBase festivalSpTask = UIManager.Instance.FindUITaskWithName(typeof(FestivalSpUITask).Name);
		if (festivalSpTask == null)
		{
			p1.Pause();
			UIIntentReturnable rootIntent = new UIIntentReturnable(p1.CurrentIntent, typeof(ActivityIntegrationEntryUITask).Name);
			return CrosswordMainUITask.StartUITask(rootIntent, () =>
			{
				UIUtility.UITaskLoadAllResCompleted(typeof(CrosswordMainUITask));
				rootIntent = new UIIntentReturnable(rootIntent, typeof(CrosswordMainUITask).Name);
				CrosswordLevelUITask.StartUITask(rootIntent, levelConfig.MapId);
			});
		}
		festivalSpTask.Pause();
		return CrosswordMainUITask.StartUITask(festivalSpTask.CurrentIntent, () =>
		{
			UIUtility.UITaskLoadAllResCompleted(typeof(CrosswordMainUITask));
			CrosswordLevelUITask.StartUITask(new UIIntentReturnable(festivalSpTask.CurrentIntent, typeof(CrosswordMainUITask).Name), levelConfig.MapId);
		});
	}

	private UITaskBase HandleGdTribulation(WorldMapUITask p1)
	{
		int structParam = GetStructParam<int>("LevelId");
		UIIntent p2 = ((BattleStaticVar.PreIntent != null) ? BattleStaticVar.PreIntent : new UIIntentReturnable(p1.CurrentIntent, typeof(ActivityIntegrationEntryUITask).Name));
		ConfigDataGDTribulationLevelInfo configDataGDTribulationLevelInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationLevelInfo(structParam);
		int num = configDataGDTribulationLevelInfo?.EntryId ?? 0;
		if (num != 0)
		{
			UITaskBase uITaskBase = null;
			uITaskBase = ((configDataGDTribulationLevelInfo.LevelType == GDTribulationLevelType.GDTribulationLevelType_BossBattle) ? GDTribulationMainUtil.StartBossChallengeUITask(p2, num, structParam) : GDTribulationMainUtil.StartMainUITask(p2, num, structParam, null, p5: true));
			p1.Pause();
			return uITaskBase;
		}
		if (ActivityIntegrationEntryUITask.ActivityEntryUIIntentWhoStartBattle == null)
		{
			return null;
		}
		UITaskBase result = UIManager.Instance.StartUITask(ActivityIntegrationEntryUITask.ActivityEntryUIIntentWhoStartBattle);
		p1?.Pause();
		return result;
	}

	private UITaskBase HandleRelicBattle(WorldMapUITask p1)
	{
		UIIntent p2 = ((BattleStaticVar.PreIntent != null) ? BattleStaticVar.PreIntent : new UIIntentReturnable(p1.CurrentIntent, typeof(ActivityIntegrationEntryUITask).Name));
		int curEntryId = RelicBattleMainUtil.GetCurEntryId();
		if (curEntryId != 0)
		{
			RelicBattleMainUITask result = RelicBattleMainUITask.StartUITask(p2, curEntryId);
			p1.Pause();
			return result;
		}
		UITaskBase result2 = UIManager.Instance.StartUITask(ActivityIntegrationEntryUITask.ActivityEntryUIIntentWhoStartBattle);
		p1?.Pause();
		return result2;
	}

	private UITaskBase HandleCTriditionalStyleBattle(WorldMapUITask p1)
	{
		UIIntent p2 = ((BattleStaticVar.PreIntent != null) ? BattleStaticVar.PreIntent : new UIIntentReturnable(p1.CurrentIntent, typeof(ActivityIntegrationEntryUITask).Name));
		int structParam = GetStructParam<int>("EntryId");
		if (GameStaticVar.gamePlayer._0024EmD(structParam) != null)
		{
			UITaskBase result = CTriditionalStyleUtil.StartUITask(p2, structParam);
			p1.Pause();
			return result;
		}
		if (ActivityIntegrationEntryUITask.ActivityEntryUIIntentWhoStartBattle != null)
		{
			UITaskBase result2 = UIManager.Instance.StartUITask(ActivityIntegrationEntryUITask.ActivityEntryUIIntentWhoStartBattle);
			p1?.Pause();
			return result2;
		}
		return null;
	}

	private UITaskBase HandleSixXuanXuBattle(WorldMapUITask p1)
	{
		int structParam = GetStructParam<int>("EntryId");
		int structParam2 = GetStructParam<int>("LevelId");
		UIIntent uIIntent = BattleStaticVar.PreIntent;
		if (uIIntent == null && p1 != null)
		{
			uIIntent = p1.CurrentIntent;
		}
		List<int> classParam = GetClassParam<List<int>>("unlockedTalismanIds");
		int structParam3 = GetStructParam<int>("unlockedSlotCount");
		BattleStaticVar.PreIntent = null;
		structParam2 = GetSixXuanXuBattleReturnLevelId(structParam, structParam2);
		SixXuanXuLevelUITask sixXuanXuLevelUITask = SixXuanXuLevelUITask.StartUITaskFromBattle(uIIntent, structParam, structParam2, classParam, structParam3);
		if (sixXuanXuLevelUITask != null)
		{
			p1?.Pause();
		}
		return sixXuanXuLevelUITask;
	}

	private int GetSixXuanXuBattleReturnLevelId(int p1, int p2)
	{
		if (p2 <= 0 || !SixXuanXuUtil.IsLevelCompleted(p1, p2))
		{
			return p2;
		}
		ConfigDataSixXuanXuLevelInfo sixXuanXuNextDisplayLevelConfig = GetSixXuanXuNextDisplayLevelConfig(p1, p2);
		bool flag = sixXuanXuNextDisplayLevelConfig != null && SixXuanXuUtil.IsLevelCompleted(p1, sixXuanXuNextDisplayLevelConfig.ID);
		if (sixXuanXuNextDisplayLevelConfig == null || flag)
		{
			return p2;
		}
		return sixXuanXuNextDisplayLevelConfig.ID;
	}

	private ConfigDataSixXuanXuLevelInfo GetSixXuanXuNextDisplayLevelConfig(int p1, int p2)
	{
		int maxLayer = SixXuanXuUtil.GetMaxLayer(p1);
		if (maxLayer <= 0)
		{
			return null;
		}
		int layerByLevelId = SixXuanXuUtil.GetLayerByLevelId(p1, p2);
		if (layerByLevelId <= 0)
		{
			return null;
		}
		for (int i = layerByLevelId; i <= maxLayer; i++)
		{
			List<ConfigDataSixXuanXuLevelInfo> layerLevelConfigs = SixXuanXuUtil.GetLayerLevelConfigs(p1, i);
			if (i > layerByLevelId)
			{
				if (layerLevelConfigs.Count > 0)
				{
					return layerLevelConfigs.get_Item(0);
				}
				continue;
			}
			for (int j = 0; j < layerLevelConfigs.Count; j++)
			{
				ConfigDataSixXuanXuLevelInfo configDataSixXuanXuLevelInfo = layerLevelConfigs.get_Item(j);
				if (configDataSixXuanXuLevelInfo != null && configDataSixXuanXuLevelInfo.ID == p2 && j + 1 < layerLevelConfigs.Count)
				{
					return layerLevelConfigs.get_Item(j + 1);
				}
			}
		}
		return null;
	}

	private UITaskBase HandleBotGameBattle(WorldMapUITask p1)
	{
		if (BattleStaticVar.PreIntent != null)
		{
			UITaskBase result = UIManager.Instance.StartUITask(BattleStaticVar.PreIntent);
			if (p1 != null)
			{
				p1.Pause();
				return result;
			}
		}
		return null;
	}

	private UITaskBase HandleJiuRuProBattle(WorldMapUITask p1)
	{
		if (GameStaticVar.gamePlayer._0024ude() != null)
		{
			int structParam = GetStructParam<int>("Level");
			bool structParam2 = GetStructParam<bool>("FromLastBattle");
			JiuRuProUITask result = JiuRuProUITask.StartUITask((BattleStaticVar.PreIntent != null) ? BattleStaticVar.PreIntent : p1.CurrentIntent, structParam2, IsWin, structParam);
			p1?.Pause();
			return result;
		}
		return null;
	}

	private UITaskBase HandleMajorBattleFieldBattle(WorldMapUITask p1)
	{
		UIIntent uIIntent = BattleStaticVar.PreIntent;
		BattleStaticVar.PreIntent = null;
		if (uIIntent == null || uIIntent.TargetTaskName != "MajorBattleFieldMapUITask")
		{
			UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p1?.CurrentIntent, "MajorBattleFieldMapUITask");
			uIIntentReturnable.SetParam("EntryId", GetStructParam<int>("EntryId"));
			uIIntent = uIIntentReturnable;
		}
		int structParam = GetStructParam<int>("EntryId");
		MajorBattleFieldRunInfo majorBattleFieldRunInfo = GameStaticVar.gamePlayer._0024pDe(structParam);
		if (IsWin && majorBattleFieldRunInfo != null && majorBattleFieldRunInfo.IsFinish)
		{
			MajorBattleFieldResultUITask majorBattleFieldResultUITask = MajorBattleFieldResultUITask.StartUITask(uIIntent, structParam);
			if (majorBattleFieldResultUITask != null)
			{
				p1?.Pause();
			}
			return majorBattleFieldResultUITask;
		}
		UITaskBase uITaskBase = UIManager.Instance.ReturnUITask(uIIntent);
		if (uITaskBase == null)
		{
			uITaskBase = UIManager.Instance.StartUITask(uIIntent);
		}
		if (uITaskBase != null)
		{
			p1?.Pause();
		}
		return uITaskBase;
	}

	private UITaskBase HandleWuDaoCupBattle(WorldMapUITask p1)
	{
		UITaskBase uITaskBase = null;
		UIIntent preIntent = BattleStaticVar.PreIntent;
		BattleStaticVar.PreIntent = null;
		bool structParam = GetStructParam<bool>("prosperityUp");
		if (preIntent != null && preIntent.TargetTaskName == "WuDaoCupMainUITask")
		{
			if (preIntent is UIIntentCustom uIIntentCustom)
			{
				uIIntentCustom.SetParam("Prosperity", structParam);
			}
			uITaskBase = UIManager.Instance.ReturnUITask(preIntent);
			if (uITaskBase == null)
			{
				uITaskBase = UIManager.Instance.StartUITask(preIntent);
			}
		}
		if (uITaskBase == null)
		{
			int num = GetStructParam<int>("EntryId");
			if (num <= 0)
			{
				num = WuDaoCupUtility.GetOpenEntryConfig()?.ID ?? 0;
			}
			if (num > 0)
			{
				uITaskBase = WuDaoCupMainUITask.StartUITask(p1?.CurrentIntent, num, null, structParam);
			}
		}
		if (uITaskBase != null)
		{
			p1?.Pause();
		}
		return uITaskBase;
	}

	private UITaskBase HandleJianghu(WorldMapUITask p1)
	{
		UITaskBase uITaskBase = null;
		UIIntentReturnable p2 = new UIIntentReturnable(p1.CurrentIntent, "OldWorldClassicMainUITask");
		p2 = new UIIntentReturnable(p2, JianghuPracticeMainUITask.TaskName);
		int structParam = GetStructParam<int>("CliqueChallengeType");
		ConfigDataCliqueChallengeCliqueInfo configDataCliqueChallengeCliqueInfo = ConfigDataLoader.Instance.GetConfigDataCliqueChallengeCliqueInfo(structParam);
		if (configDataCliqueChallengeCliqueInfo == null)
		{
			return null;
		}
		List<int> cliqueChallengeIdsByUIIndex = JianghuPracticeUtil.GetCliqueChallengeIdsByUIIndex(configDataCliqueChallengeCliqueInfo.UIIndex, p2: false);
		uITaskBase = ((cliqueChallengeIdsByUIIndex != null && cliqueChallengeIdsByUIIndex.Count > 1) ? JianghuPracticeStoryExUITask.StartUITask(p2, cliqueChallengeIdsByUIIndex, (BattleType.BattleType_CliqueChallengeNormal == BattleType) ? CliqueChallengeMode.CliqueChallengeMode_Normal : CliqueChallengeMode.CliqueChallengeMode_Challenge, null, structParam) : JianghuPracticeStoryUITask.StartUITask(p2, structParam, (BattleType.BattleType_CliqueChallengeNormal == BattleType) ? CliqueChallengeMode.CliqueChallengeMode_Normal : CliqueChallengeMode.CliqueChallengeMode_Challenge));
		if (uITaskBase != null)
		{
			p1.Pause();
		}
		return uITaskBase;
	}

	private UITaskBase HandleBuddha(WorldMapUITask p1)
	{
		UITaskBase uITaskBase = null;
		int structParam = GetStructParam<int>("levelId");
		if (structParam > 0)
		{
			ConfigDataBuddhaAffixLevelInfo configDataBuddhaAffixLevelInfo = ConfigDataLoader.Instance.GetConfigDataBuddhaAffixLevelInfo(structParam);
			ConfigDataBuddhaCityInfo configDataBuddhaCityInfo = ((configDataBuddhaAffixLevelInfo != null) ? ConfigDataLoader.Instance.GetConfigDataBuddhaCityInfo(configDataBuddhaAffixLevelInfo.BuddhaId) : null);
			if (configDataBuddhaCityInfo != null && configDataBuddhaCityInfo.Type == BuddhaType.BuddhaType_Activity)
			{
				UIIntentReturnable p2 = new UIIntentReturnable(p1.CurrentIntent, "ActivityIntegrationEntryUITask");
				uITaskBase = BuddhaUITask.StartTask(structParam, p2);
			}
			else
			{
				UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p1.CurrentIntent, "OldWorldClassicMainUITask");
				UIIntentReturnable p3 = new UIIntentReturnable(uIIntentReturnable, "OldRegionUITask");
				uIIntentReturnable.SetParam("OldRegionCopyType", OldRegionCopyType.OldRegionCopyType_Buddha);
				uITaskBase = BuddhaOldRegionUITask.StartTask(structParam, p3);
			}
			if (uITaskBase != null)
			{
				p1.Pause();
			}
		}
		return uITaskBase;
	}

	private UITaskBase HandleClimbTower(WorldMapUITask p1)
	{
		UITaskBase uITaskBase = null;
		int structParam = GetStructParam<int>("towerId");
		if (structParam > 0)
		{
			UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p1.CurrentIntent, typeof(XuanYuanSwordMainUITask).Name);
			uIIntentReturnable.SetParam(XuanYuanSwordMainUITask.ParamKey_ClimbTowerGameId, structParam);
			uIIntentReturnable.SetParam(XuanYuanSwordMainUITask.ParamKey_IsNeedCloseScene, true);
			uITaskBase = XuanYuanSwordTowerUITask.StartTaskFromBattle(structParam, uIIntentReturnable);
		}
		if (uITaskBase != null)
		{
			p1.Pause();
		}
		return uITaskBase;
	}

	private UITaskBase HandleFabaoChallenge(WorldMapUITask p1)
	{
		int structParam = GetStructParam<int>("difficulty");
		int structParam2 = GetStructParam<int>("number");
		UITask uITask = FaBaoChallengeUITask.StartUITask(new UIIntentReturnable(p1.CurrentIntent, typeof(ActivityIntegrationEntryUITask).Name), structParam, structParam2);
		if (uITask != null)
		{
			p1.Pause();
		}
		return uITask;
	}

	private UITaskBase HandleBattleRift()
	{
		WorldMapUITask instance = WorldMapUITask.Instance;
		ConfigDataRiftSectionInfo classParam = GetClassParam<ConfigDataRiftSectionInfo>("ConfigDataRiftSectionInfo");
		if (classParam == null)
		{
			Debug.LogError("WorldMapStepActionBattleEnd , ConfigDataRiftSectionInfo is null !");
			return null;
		}
		ConfigDataRiftChapterInfo chapterInfo = classParam.ChapterInfo;
		if ((BattleStaticVar.PreIntent == null && RiftUnrealSeaUtil.IsNewChapterActivityChapter(classParam.ID)) || (BattleStaticVar.PreIntent != null && BattleStaticVar.PreIntent.TargetTaskName == typeof(RiftUnrealSeaUITask).Name))
		{
			if (!RiftUnrealSeaUtil.IsUnrealSeaActivityOpen(p1: true))
			{
				return null;
			}
			ConfigDataRiftSectionExtInfo configDataRiftSectionExtInfo = ConfigDataLoader.Instance.GetConfigDataRiftSectionExtInfo(classParam.ID);
			instance.Pause();
			UIIntent p = ((BattleStaticVar.PreIntent != null && BattleStaticVar.PreIntent is UIIntentReturnable) ? (BattleStaticVar.PreIntent as UIIntentReturnable).PrevTaskIntent : new UIIntentReturnable(instance.CurrentIntent, typeof(ActivityIntegrationEntryUITask).Name));
			return RiftUnrealSeaUITask.StartUITaskByUnrealSeaSettingId(GameStaticVar.gamePlayer._0024wXD().ID, p, configDataRiftSectionExtInfo.ChapterId, configDataRiftSectionExtInfo.ID);
		}
		instance.Pause();
		return RiftMapUITask.StartTask((BattleStaticVar.PreIntent != null && BattleStaticVar.PreIntent is UIIntentReturnable) ? (BattleStaticVar.PreIntent as UIIntentReturnable).PrevTaskIntent : instance.CurrentIntent, chapterInfo, classParam, p4: true);
	}

	private UITaskBase HandleWayPointEvent()
	{
		GetStructParam<int>("WayPointId");
		int structParam = GetStructParam<int>("WayPointEventId");
		ConfigDataWayPointEventInfo configDataWayPointEventInfo = ConfigDataLoader.Instance.GetConfigDataWayPointEventInfo(structParam);
		if (configDataWayPointEventInfo == null)
		{
			return null;
		}
		ConfigDataWorldMapInfo worldMapInfoByEvent = WorldMapUtil.GetWorldMapInfoByEvent(configDataWayPointEventInfo);
		if (worldMapInfoByEvent != null && worldMapInfoByEvent.Type == WorldMapType.WorldMapType_BaoQingTian)
		{
			bool structParam2 = GetStructParam<bool>("WayPointEventWinBefore");
			if (configDataWayPointEventInfo.ToCamp | structParam2)
			{
				WorldMapUITask instance = WorldMapUITask.Instance;
				if (instance == null)
				{
					return null;
				}
				UITaskBase uITaskBase = BaoQTBookUITask.StartUITask(instance.CurrentIntent);
				if (structParam2)
				{
					uITaskBase = BaoQingTianNoteUITask.StartUITask(uITaskBase.CurrentIntent);
				}
				return uITaskBase;
			}
		}
		return null;
	}

	private UITaskBase HandleSecretsCopyType()
	{
		UITaskBase uITaskBase = null;
		WorldMapUITask instance = WorldMapUITask.Instance;
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(instance.CurrentIntent, "UnchartedUITask");
		uIIntentReturnable.SetParam("topType", SecretsTopType.SecretsTopType_Daily);
		if (GetStructParam<bool>("isTeam"))
		{
			bool flag = GameStaticVar.gamePlayer._0024qzD();
			ISectionTeam sectionTeam = GameStaticVar.gamePlayer._0024lDD();
			if (flag && sectionTeam != null)
			{
				uITaskBase = TeamReadyUITask.StartTask(uIIntentReturnable, sectionTeam);
				SetDoNotStopLoading();
			}
			else
			{
				uITaskBase = TeamSelectUITask.StartTask(uIIntentReturnable);
			}
		}
		else
		{
			int structParam = GetStructParam<int>("battleSceneId");
			switch ((SecretsCopyType)GetStructParam<int>("SecretsCopyType"))
			{
			case SecretsCopyType.SecretsCopyType_CreateLife:
				uITaskBase = CreateLifeUITask.StartTask(uIIntentReturnable);
				break;
			case SecretsCopyType.SecretsCopyType_ExpInstance:
				if (OldWorldClassicUtil.OldWorldClassicOpen)
				{
					uIIntentReturnable = new UIIntentReturnable(instance.CurrentIntent, "OldWorldClassicMainUITask");
				}
				uITaskBase = ExpInstanceUITask.StartTask(uIIntentReturnable);
				break;
			case SecretsCopyType.SecretsCopyType_SpiritLight:
			{
				if (OldWorldClassicUtil.OldWorldClassicOpen)
				{
					uIIntentReturnable = new UIIntentReturnable(instance.CurrentIntent, "OldWorldClassicMainUITask");
				}
				int spiritLightId = UnchartedUIUtility.GetSpiritLightId(structParam);
				uITaskBase = SpiritLightUITask.StartTask(uIIntentReturnable, spiritLightId);
				break;
			}
			case SecretsCopyType.SecretsCopyType_ArrestWarrant:
				if (OldWorldClassicUtil.OldWorldClassicOpen)
				{
					uIIntentReturnable = new UIIntentReturnable(instance.CurrentIntent, "OldWorldClassicMainUITask");
				}
				uITaskBase = ArrestWarrantUITask.StartTask(uIIntentReturnable);
				break;
			}
		}
		if (GetStructParam<bool>("needRelogin"))
		{
			ReloginBySessionUIIntent p = new ReloginBySessionUIIntent("ReloginUITask", null);
			UIManager.Instance.StartUITask(p);
		}
		if (uITaskBase != null)
		{
			instance.Pause();
		}
		return uITaskBase;
	}

	private UITaskBase HanleOldRegionTeamm()
	{
		UITaskBase uITaskBase = null;
		WorldMapUITask instance = WorldMapUITask.Instance;
		if (GetStructParam<bool>("isTeam"))
		{
			UIIntentReturnable p = new UIIntentReturnable(instance.CurrentIntent, "OldRegionTeamUITask");
			bool flag = GameStaticVar.gamePlayer._0024qzD();
			ISectionTeam sectionTeam = GameStaticVar.gamePlayer._0024lDD();
			if (flag && sectionTeam != null)
			{
				p = new UIIntentReturnable(new UIIntentReturnable(instance.CurrentIntent, "OldRegionTeamUITask"), "TeamSelectUITask");
				uITaskBase = TeamReadyUITask.StartTask(p, sectionTeam);
				SetDoNotStopLoading();
			}
			else
			{
				uITaskBase = TeamSelectUITask.StartTask(p);
			}
		}
		else
		{
			UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(instance.CurrentIntent, "OldWorldClassicMainUITask");
			uIIntentReturnable.SetParam("topType", SecretsTopType.SecretsTopType_DailyLimit);
			uITaskBase = OldRegionTeamUITask.StartUITask(new UIIntentReturnable(uIIntentReturnable, "OldRegionUITask"));
		}
		if (uITaskBase != null)
		{
			instance.Pause();
		}
		return uITaskBase;
	}

	private UITaskBase HandleMoziScenario(WorldMapUITask p1)
	{
		int structParam = GetStructParam<int>("sectionId");
		ConfigDataMoziBattleSectionInfo configDataMoziBattleSectionInfo = ConfigDataLoader.Instance.GetConfigDataMoziBattleSectionInfo(structParam);
		ConfigDataMoziContent configDataMoziContent = ConfigDataLoader.Instance.GetConfigDataMoziContent(configDataMoziBattleSectionInfo.ContentId);
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p1.CurrentIntent, typeof(UnchartedUITask).Name);
		uIIntentReturnable.SetParam("topType", OperateActivityUIUtil.IsPastActivity(configDataMoziContent.ActivityId) ? SecretsTopType.SecretsTopType_Past : SecretsTopType.SecretsTopType_DailyLimit);
		MoziRoadUITask moziRoadUITask = MoziRoadUITask.StartTask(uIIntentReturnable, MoziRoadUITask.StartUIType.Story, 0, null, null, configDataMoziContent.ActivityId);
		if (moziRoadUITask != null)
		{
			p1.Pause();
		}
		return moziRoadUITask;
	}

	private UITaskBase HandleYunShan(WorldMapUITask p1)
	{
		int structParam = GetStructParam<int>("eventId");
		ConfigDataYunShanEventInfo configDataYunShanEventInfo = ConfigDataLoader.Instance.GetConfigDataYunShanEventInfo(structParam);
		if (configDataYunShanEventInfo == null)
		{
			return null;
		}
		ConfigDataYunShanAreaInfo configDataYunShanAreaInfo = ConfigDataLoader.Instance.GetConfigDataYunShanAreaInfo(configDataYunShanEventInfo.Area);
		UITaskBase uITaskBase = null;
		if (configDataYunShanAreaInfo != null && configDataYunShanAreaInfo.LastEventId == structParam && IsWin)
		{
			if (configDataYunShanAreaInfo.OutVideoID > 0)
			{
				YunShanBigMapUIUtil.PlayPv(configDataYunShanAreaInfo.OutVideoID);
			}
			uITaskBase = YunShanBigMapUITask.StartUITask(p1.CurrentIntent);
		}
		else
		{
			ConfigDataYunShanEntryInfo configDataYunShanEntryInfo = ((configDataYunShanAreaInfo != null) ? ConfigDataLoader.Instance.GetConfigDataYunShanEntryInfo(configDataYunShanAreaInfo.EntryId) : null);
			uITaskBase = ((configDataYunShanEntryInfo == null || configDataYunShanEntryInfo.FirstEventId != structParam || IsWin) ? YunShanMapUITask.StartUITask(new UIIntentReturnable(p1.CurrentIntent, typeof(YunShanBigMapUITask).Name), configDataYunShanEventInfo.Area, !IsWin) : null);
		}
		if (uITaskBase != null)
		{
			p1.Pause();
		}
		return uITaskBase;
	}

	private bool HandleFengShen(WorldMapUITask p1)
	{
		UIIntentReturnable p2 = new UIIntentReturnable(p1.CurrentIntent, typeof(ActivityIntegrationEntryUITask).Name);
		FengShenFinalStatisticsInfo classParam = GetClassParam<FengShenFinalStatisticsInfo>("info");
		if (!FengShenGameUtil.CanOpen())
		{
			return true;
		}
		FengShenGameMainUITask.StartUITaskAfterBattle(p2, classParam, (bool flag) =>
		{
			if (flag)
			{
				p1.Pause();
			}
		});
		return false;
	}

	private UITaskBase HandleYunShanRepeat(WorldMapUITask p1)
	{
		int structParam = GetStructParam<int>("LevelId");
		ConfigDataYunShanRepeatInfo configDataYunShanRepeatInfo = ConfigDataLoader.Instance.GetConfigDataYunShanRepeatInfo(structParam);
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p1.CurrentIntent, typeof(UnchartedUITask).Name);
		uIIntentReturnable.SetParam("topType", OperateActivityUIUtil.IsPastActivity(YunShanBigMapUIUtil.GetActivityInfo()._0024eke()) ? SecretsTopType.SecretsTopType_Past : SecretsTopType.SecretsTopType_DailyLimit);
		YunShanBigMapUITask.StartUITask(uIIntentReturnable);
		YunShanRepeatChallengeUITask yunShanRepeatChallengeUITask = YunShanRepeatChallengeUITask.StartUITask(new UIIntentReturnable(uIIntentReturnable, typeof(YunShanBigMapUITask).Name), configDataYunShanRepeatInfo.Area);
		if (yunShanRepeatChallengeUITask != null)
		{
			p1.Pause();
		}
		return yunShanRepeatChallengeUITask;
	}

	private UITaskBase HandleYunShanReview(WorldMapUITask p1)
	{
		int eventId = GetStructParam<int>("eventId");
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p1.CurrentIntent, typeof(UnchartedUITask).Name);
		uIIntentReturnable.SetParam("topType", OperateActivityUIUtil.IsPastActivity(YunShanBigMapUIUtil.GetActivityInfo()._0024eke()) ? SecretsTopType.SecretsTopType_Past : SecretsTopType.SecretsTopType_DailyLimit);
		YunShanBigMapUITask yunShanBigMapUITask = YunShanBigMapUITask.StartUITask(uIIntentReturnable, p2: false, (bool flag) =>
		{
			ConfigDataYunShanEventInfo configDataYunShanEventInfo = ConfigDataLoader.Instance.GetConfigDataYunShanEventInfo(eventId);
			YunShanReviewUITask.StartUITask(UIManager.Instance.FindUITaskWithName(typeof(YunShanBigMapUITask).Name)?.CurrentIntent, configDataYunShanEventInfo?.Area ?? 0);
		});
		if (yunShanBigMapUITask != null)
		{
			p1.Pause();
		}
		return yunShanBigMapUITask;
	}

	private UITaskBase HandleSelfBuildSect(WorldMapUITask p1)
	{
		UIIntentReturnable p2 = new UIIntentReturnable(p1.CurrentIntent, typeof(SBSectHomeUITask).Name);
		bool structParam = GetStructParam<bool>("IsDefendSetting");
		int structParam2 = GetStructParam<int>("SelectCityId");
		bool structParam3 = GetStructParam<bool>("isReportReplay");
		UITaskBase uITaskBase = null;
		if (structParam3)
		{
			switch (GetStructParam<int>("reportSource"))
			{
			case 3:
				if (GameStaticVar.gamePlayer._0024szD())
				{
					uITaskBase = GuildUITask.StartTask(GuildPipelineMask.ShowGuildDynamic, p1.CurrentIntent);
				}
				break;
			case 4:
			case 5:
				uITaskBase = ChatUITask.StartTask(ChatChannelType.World);
				break;
			default:
				SBSectHomeUITask.StartUITask(p1.CurrentIntent, (bool flag2) =>
				{
					SBSectBattleReportUITask.StartUITask(null);
					p1.Pause();
				});
				break;
			}
		}
		else
		{
			SBSectChallengeInfo sBSectChallengeInfo = GameStaticVar.gamePlayer._0024ife();
			AttackResultData result = Singleton<SBSectAttackResultLocalDataManager>.Instance.GetResult();
			bool flag = sBSectChallengeInfo == null || (sBSectChallengeInfo.Status == SBSectChallengeStatus.End && result == null) || (result != null && result.ChallengeInstanceId != sBSectChallengeInfo.InstanceId);
			if (!structParam & flag)
			{
				SBSectHomeUITask.StartUITask(p1.CurrentIntent, (bool flag2) =>
				{
					p1.Pause();
				});
			}
			else
			{
				uITaskBase = SBSectPrepareDefenseAttackUITask.StartUITask(structParam, sBSectChallengeInfo, p2, null, structParam2);
				if (uITaskBase != null)
				{
					p1.Pause();
				}
			}
		}
		return uITaskBase;
	}

	private UITaskBase HandlePreviewLevel(WorldMapUITask p1)
	{
		int cardPoolId = GetStructParam<int>("cardPoolId");
		UITask uITask;
		if (BattleStaticVar.PreIntent != null)
		{
			uITask = OperateActivityUIUtil.JumpToActivityIntegrationEntry(GameStaticVar.gamePlayer._0024VZD(OperationalActivityType.OperationalActivityType_ActivityIntegrationEntry).LastOrDefault(), p1.CurrentIntent, () =>
			{
				List<UTuple<int, int>> p2 = new List<UTuple<int, int>>();
				PreviewLevelUIUtility.GetCanPreviewCardGroup(p2);
				SelectCardPreviewLevelUITask.StartUITask(p2);
			});
			BattleStaticVar.PreIntent = null;
		}
		else
		{
			uITask = SelectCardUITask.StartTask(p1.CurrentIntent, () =>
			{
				ILBOperationalActivityBase iLBOperationalActivityBase = GameStaticVar.gamePlayer._0024ABe(cardPoolId);
				int num = ((iLBOperationalActivityBase != null && iLBOperationalActivityBase._0024Fke().OperationalActivityParms.Count > 0) ? iLBOperationalActivityBase._0024Fke().OperationalActivityParms.get_Item(0).P2 : 0);
				if (num > 0)
				{
					SelectCardPreviewLevelUITask.StartUITask(cardPoolId, num);
				}
				UIUtility.FindUITaskWithType(typeof(SelectCardUITask))?.ReturnFromRedirectPipLineOnLoadAllResCompleted();
			}, cardPoolId);
		}
		if (uITask != null)
		{
			p1.Pause();
		}
		return uITask;
	}

	private UITaskBase HandleSouShenReview(WorldMapUITask p1, SouShenBattleParam p2, bool p3)
	{
		HallUITask hallUITask = HallUITask.StartUITask(p1.CurrentIntent, () =>
		{
			UITaskBase uiTask = UIUtility.FindUITaskWithType(typeof(HallUITask));
			UIUtility.UITaskLoadAllResCompleted(typeof(HallUITask));
			ConfigDataSouShenExploreEventInfo configDataSouShenExploreEventInfo = ConfigDataLoader.Instance.GetConfigDataSouShenExploreEventInfo(p2.m_param1);
			if (!p3 || configDataSouShenExploreEventInfo == null || configDataSouShenExploreEventInfo.DialogAfterId <= 0)
			{
				SouShenReviewUITask.StartUITask(uiTask.CurrentIntent);
			}
			else
			{
				DialogUITask.StartDialogUITask(configDataSouShenExploreEventInfo.DialogAfterId, DialogCallType.Normal, (int num) =>
				{
					SouShenReviewUITask.StartUITask(uiTask.CurrentIntent);
				});
			}
		});
		if (hallUITask != null)
		{
			p1.Pause();
		}
		return hallUITask;
	}

	private UITaskBase HandleSouShen(WorldMapUITask p1)
	{
		SouShenBattleParam battleParam = GetClassParam<SouShenBattleParam>("BattleParam");
		if (battleParam == null)
		{
			return null;
		}
		SouShenBattleResultInfo resultInfo = GetClassParam<SouShenBattleResultInfo>("ResultInfo");
		BattleResultDataCollection classParam = GetClassParam<BattleResultDataCollection>("collection");
		bool isWin = false;
		if (classParam != null)
		{
			isWin = classParam.isWin;
		}
		int battleFrom = battleParam.m_battleFrom;
		int param1 = battleParam.m_param1;
		_ = battleParam.m_param2;
		bool isReviewBattle = battleParam.m_isReviewBattle;
		UITaskBase uITaskBase = null;
		if (isReviewBattle)
		{
			return HandleSouShenReview(p1, battleParam, isWin);
		}
		if (battleFrom == 1)
		{
			uITaskBase = HallUITask.StartUITask(p1.CurrentIntent, () =>
			{
				UITaskBase uITaskBase2 = UIUtility.FindUITaskWithType(typeof(HallUITask));
				if (uITaskBase2 != null && param1 == 1)
				{
					HallBossUITask.StartUITask(uITaskBase2.CurrentIntent);
				}
				UIUtility.UITaskLoadAllResCompleted(typeof(HallUITask));
				SouShenActionWhenResLoaded(battleParam, resultInfo, isWin);
			}, p3: false);
		}
		else
		{
			ConfigDataSouShenExploreEventInfo configDataSouShenExploreEventInfo = ConfigDataLoader.Instance.GetConfigDataSouShenExploreEventInfo(param1);
			if (configDataSouShenExploreEventInfo == null)
			{
				return null;
			}
			if (!SouShenUIUtility.HasAreaFirstEventPass(configDataSouShenExploreEventInfo.Area))
			{
				return null;
			}
			uITaskBase = SouShenMapUITask.StartUITaskFromBattle(p1.CurrentIntent, configDataSouShenExploreEventInfo.Area, !IsWin, () =>
			{
				UIUtility.FindUITaskWithType(typeof(SouShenMapUITask));
				UIUtility.UITaskLoadAllResCompleted(typeof(SouShenMapUITask));
				SouShenActionWhenResLoaded(battleParam, resultInfo, isWin);
			});
		}
		if (uITaskBase != null)
		{
			p1.Pause();
		}
		return uITaskBase;
	}

	private UITaskBase HandleSouShenPvP(WorldMapUITask p1)
	{
		bool structParam = GetStructParam<bool>("isReportReplay");
		UITaskBase uITaskBase = null;
		if (structParam)
		{
			switch (GetStructParam<int>("reportSource"))
			{
			case 3:
				if (GameStaticVar.gamePlayer._0024szD())
				{
					uITaskBase = GuildUITask.StartTask(GuildPipelineMask.ShowGuildDynamic, p1.CurrentIntent);
				}
				break;
			case 4:
			case 5:
				uITaskBase = ChatUITask.StartTask(ChatChannelType.World);
				break;
			}
		}
		if (uITaskBase == null)
		{
			if (Singleton<SouShenLocalDataManager>.Instance.PvpReturnToCamp)
			{
				SouShenPvPUITask.StartUITask(p1.CurrentIntent, (bool flag) =>
				{
					if (!flag)
					{
						p1.Resume();
					}
				});
				p1.Pause();
			}
			else
			{
				uITaskBase = HallUITask.StartUITask(p1.CurrentIntent, () =>
				{
					UITaskBase uITaskBase2 = UIUtility.FindUITaskWithType(typeof(HallUITask));
					if (uITaskBase2 != null)
					{
						SouShenPvPUITask.StartUITask(uITaskBase2.CurrentIntent);
					}
					UIUtility.UITaskLoadAllResCompleted(typeof(HallUITask));
				}, p3: false);
			}
			if (uITaskBase != null)
			{
				p1.Pause();
			}
		}
		return uITaskBase;
	}

	private void ShowSouShenLotteryUITask(SouShenBattleParam p1, SouShenBattleResultInfo p2)
	{
		if (p1 == null || p2 == null)
		{
			OnShowSouShenLotteryUITaskEnd();
			return;
		}
		List<int> list = new List<int>(8);
		List<int> list2 = new List<int>(8);
		List<BagItem> normalRewards = new List<BagItem>();
		bool flag = false;
		foreach (BagItem reward in p2.Rewards)
		{
			if (reward.m_type == ItemType.ItemType_SouShenOriginalCard && reward.ItemConfig.FunParams.Count > 0)
			{
				list.Add(reward.ItemConfig.FunParams.get_Item(0));
				list2.Add(reward.ItemConfig.FunParams.get_Item(0));
			}
			else
			{
				flag = true;
				normalRewards.Add(reward);
			}
		}
		if (p1.IsFromHall && p1.m_monsterRefinerId > 0)
		{
			if (p2.RollCardIds.Count > 0)
			{
				SouShenGuildHallMonsterRefinerInfo souShenGuildHallMonsterRefinerInfo = GameStaticVar.gamePlayer._0024eFe(p1.m_monsterRefinerId);
				if (souShenGuildHallMonsterRefinerInfo != null)
				{
					foreach (RewardCardInfo item in souShenGuildHallMonsterRefinerInfo._0024Ymb())
					{
						list.Add(item.CardId);
					}
				}
				foreach (int rollCardId in p2.RollCardIds)
				{
					list.Add(rollCardId);
					list2.Add(rollCardId);
				}
			}
			else if (p2.Rewards.Count > 0)
			{
				flag = true;
			}
		}
		if (list.Count > 0 && list2.Count > 0)
		{
			bool p3 = list.Count != list2.Count;
			SouShenLotteryUITask.StartTask(list, list2, p3).EventOnStop += (Task task) =>
			{
				if (normalRewards.Count > 0)
				{
					ShowRewardUITask.StartUITask(normalRewards, p2: false, OnShowSouShenLotteryUITaskEnd);
				}
				else
				{
					OnShowSouShenLotteryUITaskEnd();
				}
			};
		}
		else if (flag)
		{
			ShowRewardUITask.StartUITask(p2.Rewards, p2: false, OnShowSouShenLotteryUITaskEnd);
		}
		else
		{
			OnShowSouShenLotteryUITaskEnd();
		}
	}

	private void SouShenActionWhenResLoaded(SouShenBattleParam p1, SouShenBattleResultInfo p2, bool p3)
	{
		if (!p1.IsFromHall)
		{
			SouShenUIUtility.AddEventProcessBlock("SouShenActionWhenResLoaded");
			ConfigDataSouShenExploreEventInfo configDataSouShenExploreEventInfo = ConfigDataLoader.Instance.GetConfigDataSouShenExploreEventInfo(p1.m_param1);
			if (!p3 || configDataSouShenExploreEventInfo == null || configDataSouShenExploreEventInfo.DialogAfterId <= 0)
			{
				ShowSouShenLotteryUITask(p1, p2);
				return;
			}
			DialogUITask.StartDialogUITask(configDataSouShenExploreEventInfo.DialogAfterId, DialogCallType.Normal, (int num) =>
			{
				ShowSouShenLotteryUITask(p1, p2);
			});
		}
		else
		{
			ShowSouShenLotteryUITask(p1, p2);
		}
	}

	private void OnShowSouShenLotteryUITaskEnd()
	{
		SouShenUIUtility.RemoveEventProcessBlock("SouShenActionWhenResLoaded");
	}

	private UITaskBase HandleMoziBoss(WorldMapUITask p1)
	{
		int structParam = GetStructParam<int>("bossBattleId");
		ConfigDataMoziBossInfo configDataMoziBossInfo = ConfigDataLoader.Instance.GetConfigDataMoziBossInfo(structParam);
		ConfigDataMoziContent configDataMoziContent = ConfigDataLoader.Instance.GetConfigDataMoziContent(configDataMoziBossInfo.ContentId);
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p1.CurrentIntent, typeof(UnchartedUITask).Name);
		uIIntentReturnable.SetParam("topType", OperateActivityUIUtil.IsPastActivity(configDataMoziContent.ActivityId) ? SecretsTopType.SecretsTopType_Past : SecretsTopType.SecretsTopType_DailyLimit);
		MoziRoadUITask moziRoadUITask = MoziRoadUITask.StartTask(uIIntentReturnable, MoziRoadUITask.StartUIType.Boss, 0, null, null, configDataMoziContent.ActivityId);
		if (moziRoadUITask != null)
		{
			p1.Pause();
		}
		return moziRoadUITask;
	}

	private UITaskBase HandleArena()
	{
		WorldMapUITask instance = WorldMapUITask.Instance;
		if (GetStructParam<bool>("isGuild"))
		{
			return GuildUITask.StartTask(GuildPipelineMask.ShowGuildDynamic, instance.CurrentIntent);
		}
		return ArenaUITask.StartUITask(ArenaPanelType.None, null, instance.CurrentIntent);
	}

	private UITaskBase HandlePeakArena()
	{
		UITaskBase uITaskBase = null;
		WorldMapUITask instance = WorldMapUITask.Instance;
		if (GetStructParam<bool>("isReportReplay"))
		{
			switch (GetStructParam<int>("reportSource"))
			{
			case 3:
				if (GameStaticVar.gamePlayer._0024szD())
				{
					uITaskBase = GuildUITask.StartTask(GuildPipelineMask.ShowGuildDynamic, instance.CurrentIntent);
				}
				break;
			case 4:
			case 5:
				uITaskBase = ChatUITask.StartTask(ChatChannelType.World);
				break;
			case 8:
				BattleReportWallUITask.StartUITask(null);
				break;
			case 9:
			{
				ulong structParam2 = GetStructParam<ulong>("reportinsid");
				UIIntentReturnable uIIntentReturnable2 = new UIIntentReturnable(null, BattleReportWallUITask.TaskName);
				uIIntentReturnable2.SetParam("reportinsid", structParam2);
				BattleReportWallUITask.StartUITaskByIntent(uIIntentReturnable2);
				break;
			}
			case 2:
				if (PeakArenaUtils.IsFuncOpen())
				{
					ulong structParam3 = GetStructParam<ulong>("reportinsid");
					UIIntentReturnable uIIntentReturnable3 = new UIIntentReturnable(instance.CurrentIntent, typeof(PeakArenaUITask).Name);
					uIIntentReturnable3.SetParam("reportinsid", structParam3);
					uITaskBase = PeakArenaUITask.StartUITaskWithIntent(uIIntentReturnable3);
					if (uITaskBase != null)
					{
						instance.Pause();
					}
				}
				break;
			case 10:
				if (PeakArenaUtils.IsFuncOpen())
				{
					ArenaKnockoutsGroupType structParam = (ArenaKnockoutsGroupType)GetStructParam<int>("customParam");
					UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(instance.CurrentIntent, typeof(PeakArenaUITask).Name);
					uIIntentReturnable.SetParam("EnterKnockoutSituationAndSelectGroup", structParam);
					uITaskBase = PeakArenaUITask.StartUITaskWithIntent(uIIntentReturnable);
					if (uITaskBase != null)
					{
						instance.Pause();
					}
				}
				break;
			default:
				if (PeakArenaUtils.IsFuncOpen())
				{
					uITaskBase = PeakArenaUITask.StartUITask(instance.CurrentIntent);
					if (uITaskBase != null)
					{
						instance.Pause();
					}
				}
				break;
			}
		}
		else if (GetStructParam<bool>("isWatchBattle"))
		{
			if (PeakArenaUtils.IsFuncOpen())
			{
				if (m_param.TryGetParam("ArenaKnockoutsGroupType", out var p))
				{
					ArenaKnockoutsGroupType arenaKnockoutsGroupType = (ArenaKnockoutsGroupType)p;
					UIIntentReturnable uIIntentReturnable4 = new UIIntentReturnable(instance.CurrentIntent, typeof(PeakArenaUITask).Name);
					uIIntentReturnable4.SetParam("EnterKnockoutSituationAndSelectGroup", arenaKnockoutsGroupType);
					uITaskBase = PeakArenaUITask.StartUITaskWithIntent(uIIntentReturnable4);
				}
				else
				{
					uITaskBase = PeakArenaUITask.StartUITask(instance.CurrentIntent);
				}
				if (uITaskBase != null)
				{
					instance.Pause();
				}
			}
		}
		else if (!GetStructParam<int>("BattleMode")._0024PEb() && PeakArenaUtils.IsFuncOpen())
		{
			uITaskBase = PeakArenaUITask.StartUITask(instance.CurrentIntent);
			if (uITaskBase != null)
			{
				instance.Pause();
			}
		}
		return uITaskBase;
	}

	private UITaskBase HandlePVPLobby()
	{
		UITaskBase uITaskBase = null;
		if (!PVPLobbyUtils.IsFuncOpen(p1: false))
		{
			PVPLobbyRoomUtil.SendQuitRoomReq();
			return null;
		}
		WorldMapUITask instance = WorldMapUITask.Instance;
		if (!GetStructParam<bool>("isReportReplay"))
		{
			uITaskBase = ((!PVPLobbyRoomUtil.HaveRoom()) ? ((UITask)PVPLobbyMainUITask.StartUITask(instance.CurrentIntent)) : ((UITask)PVPLobbyRoomUITask.StartUITask(new UIIntentReturnable(instance.CurrentIntent, typeof(PVPLobbyMainUITask).Name))));
		}
		else
		{
			GetStructParam<ulong>("reportinsid");
			PVPLobbyMainUITask.StartUITask(instance.CurrentIntent);
			uITaskBase = PVPLobbyReportPanelUITask.StartUITask();
		}
		if (uITaskBase != null)
		{
			instance.Pause();
		}
		return uITaskBase;
	}

	private UITaskBase HandleMountain()
	{
		UITaskBase uITaskBase = null;
		WorldMapUITask instance = WorldMapUITask.Instance;
		BattleResultDataCollection classParam = GetClassParam<BattleResultDataCollection>("collection");
		UIIntentReturnable uIIntentReturnable = null;
		if (OldWorldClassicUtil.OldWorldClassicOpen)
		{
			uIIntentReturnable = new UIIntentReturnable(instance.CurrentIntent, "OldWorldClassicMainUITask");
		}
		else
		{
			uIIntentReturnable = new UIIntentReturnable(instance.CurrentIntent, "UnchartedUITask");
			uIIntentReturnable.SetParam("topType", SecretsTopType.SecretsTopType_Daily);
		}
		uITaskBase = ((GameStaticVar.gamePlayer._0024Ozd() != MountainSeasonState.NotStart) ? ((UITask)CaveRaidScrollUITask.StartTask(new UIIntentReturnable(uIIntentReturnable, "CaveRaidSelectUITask"), p2: true, classParam)) : ((UITask)CaveRaidSelectUITask.StartTask(uIIntentReturnable, p2: true)));
		SetDoNotStopLoading();
		instance.Pause();
		return uITaskBase;
	}

	private UITaskBase HandleOldRegion()
	{
		WorldMapUITask instance = WorldMapUITask.Instance;
		UITaskBase uITaskBase = null;
		int structParam = GetStructParam<int>("OldRegionId");
		ConfigDataOldRegionLevelInfo configDataOldRegionLevelInfo = ConfigDataLoader.Instance.GetConfigDataOldRegionLevelInfo(structParam);
		UIIntentReturnable p = new UIIntentReturnable(new UIIntentReturnable(instance.CurrentIntent, "OldWorldClassicMainUITask"), "OldRegionUITask");
		uITaskBase = ((configDataOldRegionLevelInfo == null || configDataOldRegionLevelInfo.m_belongCopyInfo == null || configDataOldRegionLevelInfo.m_belongCopyInfo.CopyType != OldRegionCopyType.OldRegionCopyType_Team) ? ((UITask)OldRegionSingleUITask.StartUITask(p, structParam)) : ((UITask)OldRegionTeamUITask.StartUITask(p)));
		if (uITaskBase != null)
		{
			instance.Pause();
		}
		return uITaskBase;
	}

	private UITaskBase HandleBossChallenge()
	{
		UITaskBase uITaskBase = UIManager.Instance.FindUITaskWithName(typeof(WorldMapUITask).Name);
		if (uITaskBase == null)
		{
			Debug.LogError("in HandleBossChallenge, mapUITask is null !");
			return null;
		}
		int structParam = GetStructParam<int>("levelId");
		ConfigDataBossChallengeLevelInfo configDataBossChallengeLevelInfo = ConfigDataLoader.Instance.GetConfigDataBossChallengeLevelInfo(structParam);
		if (configDataBossChallengeLevelInfo == null)
		{
			Debug.LogError("in HandleBossChallenge, conf Error !");
			return null;
		}
		uITaskBase.Pause();
		UIIntent currentIntent = uITaskBase.CurrentIntent;
		if (configDataBossChallengeLevelInfo.UI == BossChallengeUI.BossChallengeUI_BaoQT)
		{
			currentIntent = new UIIntentReturnable(uITaskBase.CurrentIntent, typeof(BaoQTBookUITask).Name);
		}
		else if (configDataBossChallengeLevelInfo.UI == BossChallengeUI.BossChallengeUI_DunHuang && DunHuangHelper.GetActivityInfo() != null)
		{
			currentIntent = new UIIntentReturnable(uITaskBase.CurrentIntent, typeof(DunHuangMainUITask).Name);
		}
		else if (configDataBossChallengeLevelInfo.UI == BossChallengeUI.BossChallengeUI_YunShan && YunShanBigMapUIUtil.IsYunShanOpen())
		{
			currentIntent = new UIIntentReturnable(uITaskBase.CurrentIntent, typeof(YunShanBigMapUITask).Name);
		}
		else if (BattleStaticVar.PreIntent != null)
		{
			currentIntent = BattleStaticVar.PreIntent;
			BattleStaticVar.PreIntent = null;
		}
		else
		{
			currentIntent = new UIIntentReturnable(uITaskBase.CurrentIntent, typeof(ActivityIntegrationEntryUITask).Name);
		}
		int p = (IsWin ? configDataBossChallengeLevelInfo.AfterDialogueId : 0);
		return XianJianChallengeUITask.StartUITask(new UIIntentReturnable(currentIntent, typeof(XianJianChallengeUITask).Name), XianJianChallengeUITask.ChallengeUIMode.Detail, configDataBossChallengeLevelInfo.NodeId, p);
	}

	private UITaskBase HanldeDivineWeapon(WorldMapUITask p1)
	{
		int structParam = GetStructParam<int>("charId");
		int structParam2 = GetStructParam<int>("achievementId");
		CharacterListUITask result = CharacterListUITask.StartTask(new UIIntentReturnable(p1.CurrentIntent, typeof(CharacterListUITask).Name), null, structParam, CharacterListMode.CharacterWeapon);
		ConfigDataDivineWeaponInfo divineWeaponInfo = (GameStaticVar.gamePlayer._0024snD(structParam) as StaticActor)._0024JNd().Config.DivineWeaponInfo;
		if (divineWeaponInfo != null && divineWeaponInfo.Achievements.Count != 0 && divineWeaponInfo.Achievements.get_Item(divineWeaponInfo.Achievements.Count - 1) != structParam2)
		{
			ArtifactQuestUITask.StartUITask(null, structParam);
		}
		return result;
	}

	private void SetDoNotStopLoading()
	{
		if (CommonUITask.Instance != null)
		{
			CommonUITask.Instance.SetWorldMapLoadStateLoading(p1: false);
		}
	}

	private bool HandleGuildBattle(WorldMapUITask p1)
	{
		if (!GuildBattleMainUIUtil.IsGuildBattleValid())
		{
			return true;
		}
		UIIntentReturnable p2 = new UIIntentReturnable(new UIIntentReturnable(p1.CurrentIntent, typeof(GuildUITask).Name), GuildBattleMainUITask.m_taskName);
		bool isGuildBattleAttackBattleType = BattleType == BattleType.BattleType_GuildBattleAttack;
		bool isDefendingSetting = isGuildBattleAttackBattleType && GetStructParam<bool>("IsDefendSetting");
		bool isSimulateAttack = isGuildBattleAttackBattleType && GetStructParam<int>("BattleTypeTag") == 1;
		int battleFinishNetResult = GetStructParam<int>("BattleFinishNetResult");
		bool isWin = IsWin;
		ulong targetGuildId = GetStructParam<ulong>("TargetGuildId");
		int breakIndex = GetStructParam<int>("BreakIndex");
		Action<bool> p3 = (bool flag) =>
		{
			if (flag)
			{
				p1.Pause();
				if (isGuildBattleAttackBattleType)
				{
					if (isDefendingSetting | isSimulateAttack)
					{
						GuildBattleDefendSettingUITask.StartUITask(null);
					}
					else
					{
						GuildBattleAttackUITask.StartUITask(null, targetGuildId, p3: true, isWin && battleFinishNetResult == 0, breakIndex);
					}
				}
			}
		};
		GuildBattleMainUITask.StartTaskAndClosePrev(p2, p3);
		return false;
	}

	private UITaskBase HandleBaoQingTian(WorldMapUITask p1)
	{
		BaoQTBookUITask baoQTBookUITask = BaoQTBookUITask.StartUITask(new UIIntentReturnable(p1.CurrentIntent, typeof(BaoQTBookUITask).Name));
		if (baoQTBookUITask != null)
		{
			p1.Pause();
			return baoQTBookUITask;
		}
		return null;
	}

	private UITaskBase HandleNewBossChallenge(WorldMapUITask p1)
	{
		UIIntentReturnable p2 = new UIIntentReturnable(new UIIntentReturnable(p1.CurrentIntent, typeof(ActivityIntegrationEntryUITask).Name), typeof(NewBossChallengeUITask).Name);
		int structParam = GetStructParam<int>("levelId");
		NewBossChallengeUITask newBossChallengeUITask = NewBossChallengeUITask.StartTask(p2, null, structParam);
		if (newBossChallengeUITask != null)
		{
			p1.Pause();
			return newBossChallengeUITask;
		}
		return null;
	}

	private UITaskBase HandleAbyssChallengeChallenge(WorldMapUITask p1)
	{
		int structParam = GetStructParam<int>("levelId");
		List<BagItem> classParam = GetClassParam<List<BagItem>>("rewards");
		SoulAbyssUITask soulAbyssUITask = SoulAbyssUITask.StartTask(new UIIntentReturnable(p1.CurrentIntent, typeof(UnchartedUITask).Name), structParam, classParam);
		if (soulAbyssUITask != null)
		{
			p1.Pause();
			return soulAbyssUITask;
		}
		return null;
	}

	private UITaskBase HandleAbyssChallengeNewHardChallenge(WorldMapUITask p1)
	{
		GetStructParam<int>("roundId");
		GetClassParam<List<BagItem>>("rewards");
		bool structParam = GetStructParam<bool>("isFirstHalf");
		UIIntentReturnable p2 = new UIIntentReturnable(p1.CurrentIntent, typeof(UnchartedUITask).Name);
		AbyssChallengeRoundInfo abyssChallengeRoundInfo = GameStaticVar.gamePlayer._0024EhD();
		if (abyssChallengeRoundInfo == null)
		{
			return null;
		}
		SoulAbyssNewHardUITask soulAbyssNewHardUITask = SoulAbyssNewHardUITask.StartUITask(p2, structParam ? abyssChallengeRoundInfo.FirstHalfConfId : abyssChallengeRoundInfo.SecondHalfConfId);
		if (soulAbyssNewHardUITask != null)
		{
			p1.Pause();
			return soulAbyssNewHardUITask;
		}
		return null;
	}

	private UITaskBase HandleWangZhiYuan(WorldMapUITask p1)
	{
		ILBOperationalActivityBase iLBOperationalActivityBase = GameStaticVar.gamePlayer._0024VZD(OperationalActivityType.OperationalActivityType_AbyssReappear).LastOrDefault();
		if (iLBOperationalActivityBase == null)
		{
			return null;
		}
		UIIntentReturnable p2 = new UIIntentReturnable(new UIIntentReturnable(p1.CurrentIntent, typeof(WorldMapUITask).Name), typeof(ActivityIntegrationEntryUITask).Name);
		WangZhiYuanUITask wangZhiYuanUITask = WangZhiYuanUITask.StartUITask(iLBOperationalActivityBase._0024eke(), p2);
		if (wangZhiYuanUITask != null)
		{
			p1.Pause();
			return wangZhiYuanUITask;
		}
		return null;
	}

	private UITaskBase HandleYiJianLu()
	{
		WorldMapUITask instance = WorldMapUITask.Instance;
		int structParam = GetStructParam<int>("LevelId");
		UIIntent classParam = GetClassParam<UIIntent>("PrevIntent");
		instance?.Pause();
		return YiJianLuMainUITask.StartTask(classParam, YiJianLuPage.LevelGraph, structParam);
	}

	private UITaskBase HandleTianDiZhanJi()
	{
		if (!TianDiZhanJiUtils.IsActivityOpen())
		{
			return null;
		}
		int structParam = GetStructParam<int>("LevelId");
		int battleSceneId = GetStructParam<int>("BattleSceneId");
		IEnumerable<int> classParam = GetClassParam<IEnumerable<int>>("AffixIds");
		UIIntent classParam2 = GetClassParam<UIIntent>("PrevIntent");
		int key = ConfigDataLoader.Instance.GetConfigDataTianDiZhanJiChallengeLevelInfo(structParam).Battle.Where((IntPair p1) => p1.Value == battleSceneId).First().Key;
		return TianDiZhanJiUITask.StartTask(classParam2, null, TianDiZhanJiUITask.UIType.Challenge, structParam, key, classParam);
	}

	private UITaskBase HandleTearGate(WorldMapUITask p1)
	{
		if (!FlopGameUtils.CheckFlopOpen(p1: false))
		{
			return null;
		}
		WorldMapUITask.Instance?.Pause();
		return FlopGameUITask.StartUITask(new UIIntentReturnable(new UIIntentReturnable(p1.CurrentIntent, typeof(FlopGameEntryUITask).Name), typeof(FlopGameUITask).Name));
	}

	private UITaskBase HandleCharListTask()
	{
		WorldMapUITask instance = WorldMapUITask.Instance;
		int structParam = GetStructParam<int>("c_id");
		instance.Pause();
		return CharacterListUITask.StartTask(instance.CurrentIntent, null, structParam, CharacterListMode.DetailInfoMode);
	}

	private UITaskBase HandleXiYouRogue(WorldMapUITask p1)
	{
		if (BattleType == BattleType.BattleType_XiyouBoss)
		{
			if (!GameStaticVar.gamePlayer._0024uGe())
			{
				return null;
			}
			if (WorldMapUITask.Instance != null)
			{
				WorldMapUITask.Instance.Pause();
			}
			return XiYouGuardChallengeUITask.StartUITask(new UIIntentReturnable(new UIIntentReturnable(p1.CurrentIntent, typeof(SouShenEntryUITask).Name), typeof(XiYouRogueEnterUITask).Name));
		}
		if (BattleType == BattleType.BattleType_XiyouStory || BattleType == BattleType.BattleType_XiyouStoryBoss)
		{
			if (WorldMapUITask.Instance != null)
			{
				WorldMapUITask.Instance.Pause();
			}
			UIIntentReturnable p2 = new UIIntentReturnable(p1.CurrentIntent, typeof(SouShenEntryUITask).Name);
			int result = GetStructParam<int>("BattleFinishNetResult");
			return XiYouRogueUITask.StartUITask(p2, p2: false, null, (bool flag) =>
			{
				if (result == 0 && flag && IsWin)
				{
					Singleton<EventManager>.Instance._0024bOb(EventID.XiYouWayPointFinish);
				}
			});
		}
		return null;
	}

	private UITaskBase HandleRiftReview(WorldMapUITask p1)
	{
		if (RiftReviewUtils.IsActivityOpen() && RiftReviewUtils.GetActivityTypeByRiftReviewSectionID(GetClassParam<ConfigDataRiftReviewSectionInfo>("ConfigDataRiftReviewSectionInfo").ID) == OperationalActivityType.OperationalActivityType_RiftReview)
		{
			p1?.Pause();
			return RiftReviewUITask.StartUITask(new UIIntentReturnable(p1.CurrentIntent, typeof(ActivityIntegrationEntryUITask).Name));
		}
		if (NankeDreamUtils.IsActivityOpen())
		{
			p1?.Pause();
			return NankeDreamMainUITask.StartUITask(new UIIntentReturnable(p1.CurrentIntent, typeof(ActivityIntegrationEntryUITask).Name));
		}
		return null;
	}

	private UITaskBase HandleSkillEffectPreview(WorldMapUITask p1)
	{
		if (BattleStaticVar.PreIntent != null)
		{
			UIIntentReturnable uIIntentReturnable = BattleStaticVar.PreIntent as UIIntentReturnable;
			UIIntentReturnable uIIntentReturnable2 = ((uIIntentReturnable != null) ? (uIIntentReturnable.PrevTaskIntent as UIIntentReturnable) : null);
			UIIntent preIntent = BattleStaticVar.PreIntent;
			if (uIIntentReturnable != null && uIIntentReturnable2 == null)
			{
				uIIntentReturnable.PrevTaskIntent = p1.CurrentIntent;
			}
			UITaskBase result = UIManager.Instance.StartUITask(preIntent);
			BattleStaticVar.PreIntent = null;
			if (p1 != null)
			{
				p1.Pause();
				return result;
			}
		}
		return null;
	}
}
