using System;
using System.Collections.Generic;
using System.Linq;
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
		HappeningManager.SetOncePerformanceEnable(_1: false);
		UITaskBase  = null;
		bool flag = true;
		if (GetStructParam<int>("c_id") > 0)
		{
			 = HandleCharListTask();
		}
		else
		{
			WorldMapUITask instance = WorldMapUITask.Instance;
			switch (BattleType)
			{
			case BattleType.BattleType_WayPointEvent:
			case BattleType.BattleType_WayPointRandomEvent:
				 = HandleWayPointEvent();
				break;
			case BattleType.BattleType_Rift:
				 = HandleBattleRift();
				break;
			case BattleType.BattleType_SecretsCreateLife:
			case BattleType.BattleType_SecretsSpiritLight:
			case BattleType.BattleType_SecretsArrestWarrant:
			case BattleType.BattleType_ExpInstance:
				 = HandleSecretsCopyType();
				break;
			case BattleType.BattleType_ArenaAttack:
				 = HandleArena();
				break;
			case BattleType.BattleType_PeakArena:
			case BattleType.BattleType_FastMatchingArena:
			case BattleType.BattleType_PeakArenaPlus:
			case BattleType.BattleType_PeakArenaOldWorld:
				 = HandlePeakArena();
				break;
			case BattleType.BattleType_PeakArenaLobby:
				 = HandlePVPLobby();
				break;
			case BattleType.BattleType_Mountain:
				 = HandleMountain();
				break;
			case BattleType.BattleType_MoziScenario:
				 = HandleMoziScenario(instance);
				break;
			case BattleType.BattleType_MoziBoss:
				 = HandleMoziBoss(instance);
				break;
			case BattleType.BattleType_OldRegion:
				 = HandleOldRegion();
				break;
			case BattleType.BattleType_OldRegionTeam:
				 = HanleOldRegionTeamm();
				break;
			case BattleType.BattleType_UnrealSea:
				flag = HandleUnRealSea(instance, ref );
				break;
			case BattleType.BattleType_BuddhaDaily:
			case BattleType.BattleType_BuddhaChallenge:
				 = HandleBuddha(instance);
				break;
			case BattleType.BattleType_BossChallenge:
				 = HandleBossChallenge();
				break;
			case BattleType.BattleType_ClimbTower:
				 = HandleClimbTower(instance);
				break;
			case BattleType.BattleType_JiuruTower:
				 = HandleJiuRuTower(instance);
				break;
			case BattleType.BattleType_DivineWeapon:
				 = HanldeDivineWeapon(instance);
				break;
			case BattleType.BattleType_GuildBattlePveMonster:
			case BattleType.BattleType_GuildBattlePveHero:
			case BattleType.BattleType_GuildBattleAttack:
				flag = HandleGuildBattle(instance);
				break;
			case BattleType.BattleType_BaoQingTian:
				 = HandleBaoQingTian(instance);
				break;
			case BattleType.BattleType_FaBaoChallenge:
				 = HandleFabaoChallenge(instance);
				break;
			case BattleType.BattleType_BossChallengeEx:
				 = HandleNewBossChallenge(instance);
				break;
			case BattleType.BattleType_CliqueChallengeNormal:
			case BattleType.BattleType_CliqueChallengeChallenge:
				 = HandleJianghu(instance);
				break;
			case BattleType.BattleType_AbysslChallenge:
				 = HandleAbyssChallengeChallenge(instance);
				break;
			case BattleType.BattleType_AbysslChallengeNewHard:
				 = HandleAbyssChallengeNewHardChallenge(instance);
				break;
			case BattleType.BattleType_YiJianLu:
				 = HandleYiJianLu();
				break;
			case BattleType.BattleType_TianDiZhanJi:
				 = HandleTianDiZhanJi();
				break;
			case BattleType.BattleType_TearlessGate:
				 = HandleTearGate(instance);
				break;
			case BattleType.BattleType_YunShan:
				 = HandleYunShan(instance);
				break;
			case BattleType.BattleType_FengShen:
				flag = HandleFengShen(instance);
				break;
			case BattleType.BattleType_YunShanRepeat:
				 = HandleYunShanRepeat(instance);
				break;
			case BattleType.BattleType_YunShanReview:
				 = HandleYunShanReview(instance);
				break;
			case BattleType.BattleType_SelfBuildSect:
			case BattleType.BattleType_SelfBuildSect_DefenceTest:
				 = HandleSelfBuildSect(instance);
				flag = false;
				break;
			case BattleType.BattleType_PreviewLevel:
				 = HandlePreviewLevel(instance);
				break;
			case BattleType.BattleType_SouShenMonsterRefiner:
			case BattleType.BattleType_SouShenNormal:
			case BattleType.BattleType_SouShenBoss:
				 = HandleSouShen(instance);
				flag = false;
				break;
			case BattleType.BattleType_SouShenPVPFast:
				 = HandleSouShenPvP(instance);
				flag = false;
				break;
			case BattleType.BattleType_XiyouBoss:
			case BattleType.BattleType_XiyouStory:
			case BattleType.BattleType_XiyouStoryBoss:
				 = HandleXiYouRogue(instance);
				break;
			case BattleType.BattleType_RiftReview:
				 = HandleRiftReview(instance);
				break;
			case BattleType.BattleType_JiuruCompanion:
				 = HandleJiuRuCompanion(instance);
				break;
			case BattleType.BattleType_EightDiagram:
				 = HandleEightDiagram(instance);
				break;
			case BattleType.BattleType_AbyssReappear:
				 = HandleWangZhiYuan(instance);
				break;
			case BattleType.BattleType_CloudGallery:
				 = HandleCloudGallery(instance);
				break;
			case BattleType.BattleType_Crossword:
				 = HandleCrossword(instance);
				break;
			case BattleType.BattleType_GDTribulation:
				 = HandleGdTribulation(instance);
				break;
			case BattleType.BattleType_RelicBattle:
				 = HandleRelicBattle(instance);
				break;
			case BattleType.BattleType_CTriditionalStyle:
				 = HandleCTriditionalStyleBattle(instance);
				break;
			case BattleType.BattleType_SixXuanXu:
				 = HandleSixXuanXuBattle(instance);
				break;
			case BattleType.BattleType_BotGame:
			case BattleType.BattleType_BotGamePreview:
			case BattleType.BattleType_BotGameReward:
			case BattleType.BattleType_BotGameOldWorld:
			case BattleType.BattleType_BotGameRewardOldWorld:
				 = HandleBotGameBattle(instance);
				break;
			case BattleType.BattleType_JiuRuPro:
				 = HandleJiuRuProBattle(instance);
				break;
			case BattleType.BattleType_WuDaoCup:
				 = HandleWuDaoCupBattle(instance);
				break;
			case BattleType.BattleType_SkillEffectPreview:
				 = HandleSkillEffectPreview(instance);
				break;
			default:
				if (ActivityIntegrationEntryUITask.ActivityEntryUIIntentWhoStartBattle != null)
				{
					 = UIManager.Instance.StartUITask(ActivityIntegrationEntryUITask.ActivityEntryUIIntentWhoStartBattle);
					Debug.Log("return ActivityEntryUIIntentWhoStartBattle: " + ActivityIntegrationEntryUITask.ActivityEntryUIIntentWhoStartBattle.TargetTaskName);
					instance?.Pause();
				}
				break;
			}
		}
		ActivityIntegrationEntryUITask.ActivityEntryUIIntentWhoStartBattle = null;
		Singleton<GuideManager>.Instance.SetCanTriggerCampGuideFromBattle(_1: false);
		CommonUITask.Instance.InitShowSubTask = ;
		if (( == null) & flag)
		{
			Singleton<GuideManager>.Instance.SetCanTriggerCampGuideFromBattle(_1: true);
			if (WorldMapTask.IsActive || XianJianMapTask.IsActive)
			{
				CommonUtility.FireWorldMapEnterEnd();
			}
		}
		End();
		m_happeningManager.NextHappeningStep();
		m_happeningManager.CheckBattleEnd();
	}

	private bool HandleUnRealSea(WorldMapUITask _1, ref UITaskBase _1)
	{
		UIIntent uIIntent = null;
		if (_1 != null)
		{
			UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1.CurrentIntent, typeof(UnchartedUITask).Name);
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
						_1?.Pause();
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
						_1?.Pause();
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
					if (_1 != null)
					{
						uIIntent = new UIIntentReturnable(_1.CurrentIntent, typeof(MidAutumnActivityEntryUITask_OB33).Name);
					}
					_1 = UnRealSeaUITask_ZhongQiuOB33.StartUITask(uIIntent, num, belong.ID);
					_1?.Pause();
					return false;
				}
				if (settingCfg.UI == UnrealSeaUI.UnrealSeaUI_Default)
				{
					ConfigDataTianDiCollectXunTianJiInfo configDataTianDiCollectXunTianJiInfo = ConfigDataLoader.Instance.GetConfigDataTianDiCollectXunTianJiInfo(settingCfg.ID);
					ILBOperationalActivityBase iLBOperationalActivityBase = GameStaticVar.gamePlayer._0024VYD(settingCfg.ActivityID);
					if (configDataTianDiCollectXunTianJiInfo != null)
					{
						if (iLBOperationalActivityBase != null && iLBOperationalActivityBase._0024vIe(GameStaticVar.playerContext.GetCurrServerTime()))
						{
							uIIntent = new UIIntentReturnable(_1.CurrentIntent, typeof(ActivityIntegrationEntryUITask).Name);
						}
						else
						{
							uIIntent = new UIIntentReturnable(_1.CurrentIntent, typeof(RiftUITask).Name);
							uIIntent = new UIIntentReturnable(uIIntent, typeof(XunTianJiEnterUITask).Name);
						}
					}
					if (configDataTianDiCollectXunTianJiInfo != null && (iLBOperationalActivityBase == null || !iLBOperationalActivityBase._0024vIe(GameStaticVar.playerContext.GetCurrServerTime())))
					{
						if (!TianDiJiUITask.IsOpen())
						{
							return true;
						}
						_1 = UnRealSeaManualUITask_V5.StartUITask(num, 0, uIIntent);
					}
					else
					{
						uIIntent = ((BattleStaticVar.PreIntent == null) ? uIIntent : BattleStaticVar.PreIntent);
						_1 = UnRealSeaManualUITask.StartUITask(num, 0, uIIntent);
					}
					_1?.Pause();
					return false;
				}
				if (settingCfg.UI == UnrealSeaUI.UnrealSeaUI_Simple)
				{
					UIIntent uIIntent2;
					if (settingCfg.Quit != 0)
					{
						uIIntent2 = null;
					}
					else
					{
						uIIntent2 = ((UnRealSeaManualUITask_V2.s_preUITaskIntent != null && UnRealSeaManualUITask_V2.s_preUITaskIntent.TargetTaskName == typeof(UnchartedUITask).Name) ? uIIntent : _1.CurrentIntent);
					}
					_1 = UnRealSeaManualUITask_V2.StartUITask(num, uIIntent2);
					_1?.Pause();
					return false;
				}
				if (settingCfg.UI == UnrealSeaUI.UnrealSeaUI_ThreeCostPreHeat)
				{
					_1 = UnRealSeaManualUITask_3CPreHeat.StartUITask(num, (settingCfg.Quit == 0) ? uIIntent : null);
					_1?.Pause();
					return false;
				}
				if (settingCfg.UI == UnrealSeaUI.UnrealSeaUI_GreenSnake)
				{
					GetStructParam<int>("UnRealSeaLevelId");
					ConfigDataUnrealSeaInfo belong2 = ConfigDataLoader.Instance.GetConfigDataUnrealSeaLevelInfo(GetStructParam<int>("UnRealSeaLevelId")).Belong.Belong;
					if (_1 != null)
					{
						uIIntent = new UIIntentReturnable(_1.CurrentIntent, typeof(GreenSnakeEntryUITask).Name);
					}
					_1 = GreenSnakeUITask.StartTask(uIIntent, belong2.ID);
					_1?.Pause();
					return false;
				}
				if (settingCfg.UI == UnrealSeaUI.UnrealSeaUI_XiYou)
				{
					_ = ConfigDataLoader.Instance.GetConfigDataUnrealSeaLevelInfo(GetStructParam<int>("UnRealSeaLevelId")).Belong.Belong;
					if (_1 != null)
					{
						uIIntent = new UIIntentReturnable(_1.CurrentIntent, typeof(XiYouEntryUITask).Name);
					}
					_1 = XiYouMainUITask.StartUITask(uIIntent);
					_1?.Pause();
					return false;
				}
				if (settingCfg.UI == UnrealSeaUI.UnrealSeaUI_SpringLevel && FestivalUtility.GetFestivalLevelInfo() != null)
				{
					FestivalSpLevelUITask.StartUITask(FestivalSpUtils.GetFestivalLevelInfo()._0024pIe(), null);
					return false;
				}
				if (settingCfg.UI == UnrealSeaUI.UnrealSeaUI_TianDiZhanJi)
				{
					if (TianDiZhanJiUtils.IsActivityOpen())
					{
						_1 = TianDiZhanJiUITask.StartTask(uIIntent, null, TianDiZhanJiUITask.UIType.Story);
						_1?.Pause();
						return false;
					}
				}
				else
				{
					if (settingCfg.UI == UnrealSeaUI.UnrealSeaUI_DunHuang)
					{
						GetStructParam<int>("UnRealSeaLevelId");
						ConfigDataUnrealSeaInfo belong3 = ConfigDataLoader.Instance.GetConfigDataUnrealSeaLevelInfo(GetStructParam<int>("UnRealSeaLevelId")).Belong.Belong;
						if (_1 != null)
						{
							uIIntent = new UIIntentReturnable(_1.CurrentIntent, typeof(DunHuangMainUITask).Name);
						}
						_1 = DunHuangChapterUITask.StartUITask(uIIntent, belong3.ID);
						_1?.Pause();
						return false;
					}
					if (settingCfg.UI == UnrealSeaUI.UnrealSeaUI_OB39)
					{
						int structParam3 = GetStructParam<int>("UnRealSeaLevelId");
						bool structParam4 = GetStructParam<bool>("IsWin");
						bool structParam5 = GetStructParam<bool>("IsWinBefore");
						GaoHuangJunMainUITask.activityID = num;
						ConfigDataUnrealSeaInfo belong4 = ConfigDataLoader.Instance.GetConfigDataUnrealSeaLevelInfo(structParam3).Belong.Belong;
						if (_1 != null)
						{
							_1.Pause();
							if (structParam4 && !structParam5 && GaoHuangJunUtils.IsUnrealSeaChapterLastLevel(num, structParam3, out var _2))
							{
								_1 = GaoHuangJunMainUITask.StartUITask(_1.CurrentIntent, num, null, _1: true, _2, belong4.ID);
							}
							else
							{
								UIIntentReturnable uIIntentReturnable2 = new UIIntentReturnable(_1.CurrentIntent, typeof(GaoHuangJunMainUITask).Name);
								uIIntentReturnable2.SetParam("isBattleBack", false);
								uIIntent = uIIntentReturnable2;
								_1 = UnRealSeaManualUITask_OB39.StartUITask(uIIntent, num, belong4.ID);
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
							if (!FengShenYanYiPlotUtil.IsActivityOpen(_1: true))
							{
								return false;
							}
							if (_1 != null)
							{
								_1.Pause();
								uIIntent = BattleStaticVar.PreIntent ?? new UIIntentReturnable(_1.CurrentIntent, typeof(ActivityIntegrationEntryUITask).Name);
							}
							int structParam6 = GetStructParam<int>("UnRealSeaLevelId");
							bool structParam7 = GetStructParam<bool>("IsWin");
							bool structParam8 = GetStructParam<bool>("IsWinBefore");
							_1 = FengShenYanYiPlotMainUITask.StartUITask(uIIntent, structParam6, structParam7, structParam8);
							return false;
						}
						if (settingCfg.UI == UnrealSeaUI.UnrealSeaUI_LiBai)
						{
							if (!UnRealSeaLiBaiUITask.IsActivityOpen(num, _1: true))
							{
								return false;
							}
							if (_1 != null)
							{
								_1.Pause();
								uIIntent = new UIIntentReturnable(_1.CurrentIntent, typeof(ActivityIntegrationEntryUITask).Name);
							}
							int structParam9 = GetStructParam<int>("UnRealSeaLevelId");
							GetStructParam<bool>("IsWin");
							bool structParam10 = GetStructParam<bool>("IsWinBefore");
							_1 = UnRealSeaLiBaiUITask.StartUITaskFromBattle(uIIntent, num, structParam9, structParam10);
							return false;
						}
						if (settingCfg.UI == UnrealSeaUI.UnrealSeaUI_BLZC)
						{
							if (!UnRealSea3DBLZCMainUITask.IsUnrealSeaSettingOpen(num, _1: true))
							{
								return false;
							}
							ConfigDataTianDiCollectGodDemonStoryInfo configDataTianDiCollectGodDemonStoryInfo = ConfigDataLoader.Instance.GetConfigDataTianDiCollectGodDemonStoryInfo(settingCfg.ID);
							ILBOperationalActivityBase iLBOperationalActivityBase2 = GameStaticVar.gamePlayer._0024VYD(settingCfg.ActivityID);
							UIIntent uIIntent3 = null;
							if (_1 != null)
							{
								_1.Pause();
								uIIntent3 = _1.CurrentIntent;
							}
							if (BattleStaticVar.PreIntent != null)
							{
								uIIntent = BattleStaticVar.PreIntent;
							}
							else if ((iLBOperationalActivityBase2 == null || !iLBOperationalActivityBase2._0024vIe(GameStaticVar.playerContext.GetCurrServerTime())) && configDataTianDiCollectGodDemonStoryInfo != null)
							{
								uIIntent = new UIIntentReturnable(uIIntent3, typeof(RiftUITask).Name);
								uIIntent = new UIIntentReturnable(uIIntent, typeof(ShenMoBookEntryUITask).Name);
							}
							else
							{
								uIIntent = new UIIntentReturnable(uIIntent3, typeof(ActivityIntegrationEntryUITask).Name);
							}
							int structParam11 = GetStructParam<int>("UnRealSeaLevelId");
							_1 = UnRealSea3DBLZCMainUITask.StartUITaskFromBattle(uIIntent, num, structParam11);
							return false;
						}
						if (settingCfg.UI == UnrealSeaUI.UnrealSeaUI_SanGuoXHCM)
						{
							if (!UnRealSeaUtil.IsUnrealSeaSettingOpen(num, _1: true))
							{
								return false;
							}
							ConfigDataTianDiCollectGodDemonStoryInfo configDataTianDiCollectGodDemonStoryInfo2 = ConfigDataLoader.Instance.GetConfigDataTianDiCollectGodDemonStoryInfo(settingCfg.ID);
							ILBOperationalActivityBase iLBOperationalActivityBase3 = GameStaticVar.gamePlayer._0024VYD(settingCfg.ActivityID);
							UIIntent uIIntent4 = null;
							if (_1 != null)
							{
								_1.Pause();
								uIIntent4 = _1.CurrentIntent;
							}
							if (BattleStaticVar.PreIntent != null)
							{
								uIIntent = BattleStaticVar.PreIntent;
							}
							else if ((iLBOperationalActivityBase3 == null || !iLBOperationalActivityBase3._0024vIe(GameStaticVar.playerContext.GetCurrServerTime())) && configDataTianDiCollectGodDemonStoryInfo2 != null)
							{
								uIIntent = new UIIntentReturnable(uIIntent4, typeof(RiftUITask).Name);
								uIIntent = new UIIntentReturnable(uIIntent, typeof(ShenMoBookEntryUITask).Name);
							}
							else
							{
								uIIntent = new UIIntentReturnable(uIIntent4, typeof(ActivityIntegrationEntryUITask).Name);
							}
							int structParam12 = GetStructParam<int>("UnRealSeaLevelId");
							_1 = UnRealSeaSanGuoXHCMUITask.StartUITask(uIIntent, num, null, structParam12);
							return false;
						}
						if (settingCfg.UI == UnrealSeaUI.UnrealSeaUI_TaiWu)
						{
							if (!UnRealSeaUtil.IsUnrealSeaSettingOpen(num, _1: true))
							{
								return false;
							}
							ConfigDataTianDiCollectGodDemonStoryInfo configDataTianDiCollectGodDemonStoryInfo3 = ConfigDataLoader.Instance.GetConfigDataTianDiCollectGodDemonStoryInfo(settingCfg.ID);
							ILBOperationalActivityBase iLBOperationalActivityBase4 = GameStaticVar.gamePlayer._0024VYD(settingCfg.ActivityID);
							UIIntent uIIntent5 = null;
							if (_1 != null)
							{
								_1.Pause();
								uIIntent5 = _1.CurrentIntent;
							}
							if (BattleStaticVar.PreIntent != null)
							{
								uIIntent = BattleStaticVar.PreIntent;
							}
							else if ((iLBOperationalActivityBase4 == null || !iLBOperationalActivityBase4._0024vIe(GameStaticVar.playerContext.GetCurrServerTime())) && configDataTianDiCollectGodDemonStoryInfo3 != null)
							{
								uIIntent = new UIIntentReturnable(uIIntent5, typeof(RiftUITask).Name);
								uIIntent = new UIIntentReturnable(uIIntent, typeof(ShenMoBookEntryUITask).Name);
							}
							else
							{
								uIIntent = new UIIntentReturnable(uIIntent5, typeof(ActivityIntegrationEntryUITask).Name);
							}
							int structParam13 = GetStructParam<int>("UnRealSeaLevelId");
							bool structParam14 = GetStructParam<bool>("IsSectionCompleteBefore");
							_1 = TaiWuUnrealSeaUITask.StartUITaskFromBattle(uIIntent, num, structParam13, structParam14);
							return false;
						}
						if (settingCfg.UI == UnrealSeaUI.UnrealSeaUI_ShenMo)
						{
							ConfigDataTianDiCollectGodDemonStoryInfo configDataTianDiCollectGodDemonStoryInfo4 = ConfigDataLoader.Instance.GetConfigDataTianDiCollectGodDemonStoryInfo(settingCfg.ID);
							ILBOperationalActivityBase iLBOperationalActivityBase5 = GameStaticVar.gamePlayer._0024VYD(settingCfg.ActivityID);
							int structParam15 = GetStructParam<int>("UnRealSeaLevelId");
							ConfigDataUnrealSeaLevelInfo configDataUnrealSeaLevelInfo3 = ConfigDataLoader.Instance.GetConfigDataUnrealSeaLevelInfo(structParam15);
							if (BattleStaticVar.PreIntent != null)
							{
								uIIntent = BattleStaticVar.PreIntent;
							}
							else if ((iLBOperationalActivityBase5 == null || !iLBOperationalActivityBase5._0024vIe(GameStaticVar.playerContext.GetCurrServerTime())) && configDataTianDiCollectGodDemonStoryInfo4 != null)
							{
								uIIntent = new UIIntentReturnable(_1.CurrentIntent, typeof(RiftUITask).Name);
								uIIntent = new UIIntentReturnable(uIIntent, typeof(ShenMoBookEntryUITask).Name);
							}
							else
							{
								uIIntent = new UIIntentReturnable(_1.CurrentIntent, typeof(ActivityIntegrationEntryUITask).Name);
							}
							UnrealSeaShenMoUITask.StartUITaskByActivityId(uIIntent, num, configDataUnrealSeaLevelInfo3.Belong.Belong.ID);
							_1?.Pause();
							return false;
						}
						if (settingCfg.UI == UnrealSeaUI.UnrealSeaUI_CTriditionalStyle)
						{
							ConfigDataTianDiCollectGodDemonStoryInfo configDataTianDiCollectGodDemonStoryInfo5 = ConfigDataLoader.Instance.GetConfigDataTianDiCollectGodDemonStoryInfo(settingCfg.ID);
							ILBOperationalActivityBase iLBOperationalActivityBase6 = GameStaticVar.gamePlayer._0024VYD(settingCfg.ActivityID);
							int structParam16 = GetStructParam<int>("UnRealSeaLevelId");
							ConfigDataUnrealSeaLevelInfo configDataUnrealSeaLevelInfo4 = ConfigDataLoader.Instance.GetConfigDataUnrealSeaLevelInfo(structParam16);
							if (BattleStaticVar.PreIntent != null)
							{
								uIIntent = BattleStaticVar.PreIntent;
							}
							else if ((iLBOperationalActivityBase6 == null || !iLBOperationalActivityBase6._0024vIe(GameStaticVar.playerContext.GetCurrServerTime())) && configDataTianDiCollectGodDemonStoryInfo5 != null)
							{
								uIIntent = new UIIntentReturnable(_1.CurrentIntent, typeof(RiftUITask).Name);
								uIIntent = new UIIntentReturnable(uIIntent, typeof(ShenMoBookEntryUITask).Name);
							}
							else
							{
								uIIntent = new UIIntentReturnable(_1.CurrentIntent, typeof(ActivityIntegrationEntryUITask).Name);
							}
							if (CTriditionalStyleStoryUITask.StartUITaskByActivityId(uIIntent, num, configDataUnrealSeaLevelInfo4.ID) == null)
							{
								ActivityIntegrationEntryUITask.StartUITask(0, _1.CurrentIntent);
							}
							_1?.Pause();
							return false;
						}
						UIIntent uIIntent6 = BattleStaticVar.PreIntent ?? uIIntent;
						CommonUITask.Instance.EnterMLScene(num, uIIntent6);
						_1?.Pause();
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
					iLBOperationalActivityBase7 = GameStaticVar.gamePlayer._0024VYD(settingCfg.ActivityID);
					if (_1 != null)
					{
						bool flag = CharacterUtil.IsURBoxValid(boxId);
						if ((structParam17 == 1 || !flag) && iLBOperationalActivityBase7 != null && iLBOperationalActivityBase7._0024vIe(GameStaticVar.playerContext.GetCurrServerTime()))
						{
							uIIntent = new UIIntentReturnable(_1.CurrentIntent, typeof(ActivityIntegrationEntryUITask).Name);
							bool isULRActivityComp = LocalUserConfig.Instance.Data.ULRActivityComp;
							_1 = ULRCollectActivityUITask.StartUITaskByActivityId(iLBOperationalActivityBase7._0024pIe(), uIIntent, () =>
							{
								UITaskBase uITaskBase = UIUtility.FindUITaskWithType(typeof(ULRCollectActivityUITask));
								UIUtility.UITaskLoadAllResCompleted(typeof(ULRCollectActivityUITask));
								if (uITaskBase != null && (isULRActivityComp || !GameStaticVar.gamePlayer._0024OzD(settingCfg.EndID)))
								{
									ULRCollectLevelUITask.StartUITaskByBoxId(boxId, uITaskBase.CurrentIntent, lvcfg.Belong.Belong.ID);
								}
							});
						}
						else if (flag)
						{
							UIIntentReturnable uIIntentReturnable3 = new UIIntentReturnable(_1.CurrentIntent, typeof(CampBookUITask).Name);
							ULRBoxInfo uLRBoxInfo = new List<ULRBoxInfo>(GameStaticVar.gamePlayer._0024DDD()).Find((ULRBoxInfo uLRBoxInfo2) => uLRBoxInfo2.BoxId == boxId);
							if (configDataULRBoxInfo != null)
							{
								CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(null);
								_1 = ULRCollectMainUITask.StartUITask(uLRBoxInfo, uIIntentReturnable3, null, (bool flag2) =>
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
						if (_1 != null && WorldMapUITask.Instance != null)
						{
							WorldMapUITask.Instance.Pause();
						}
					}
				}
			}
		}
		return true;
	}

	private UITaskBase HandleJiuRuTower(WorldMapUITask _1)
	{
		UITaskBase uITaskBase = null;
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1.CurrentIntent, "OldWorldClassicMainUITask");
		JiuruTowerType structParam = GetStructParam<JiuruTowerType>("TowerType");
		int structParam2 = GetStructParam<int>("LevelId");
		int structParam3 = GetStructParam<int>("SubLevelId");
		int structParam4 = GetStructParam<int>("BattleFinishNetResult");
		bool structParam5 = GetStructParam<bool>("AttackLastLevel");
		uITaskBase = ((!JiuRuTowerUtil.IsTowerNewOpen()) ? ((UITask)JiuRuTowerUITask.StartUITask(uIIntentReturnable, structParam, structParam5, IsWin && structParam4 == 0, structParam2, structParam3)) : ((UITask)OldWorldClassicMainUITask.StartTask(_1.CurrentIntent)));
		if (uITaskBase != null)
		{
			_1.Pause();
		}
		return uITaskBase;
	}

	private UITaskBase HandleJiuRuCompanion(WorldMapUITask _1)
	{
		int structParam = GetStructParam<int>("LevelId");
		int structParam2 = GetStructParam<int>("BattleFinishNetResult");
		ConfigDataJiuruCompanionLevelInfo configDataJiuruCompanionLevelInfo = ConfigDataLoader.Instance.GetConfigDataJiuruCompanionLevelInfo(structParam);
		int num = 0;
		if (configDataJiuruCompanionLevelInfo != null)
		{
			ConfigDataJiuruCompanionDifficultyInfo configDataJiuruCompanionDifficultyInfo = ConfigDataLoader.Instance.GetConfigDataJiuruCompanionDifficultyInfo(configDataJiuruCompanionLevelInfo.DifficultyId);
			if (configDataJiuruCompanionDifficultyInfo != null)
			{
				num = configDataJiuruCompanionDifficultyInfo.Level;
			}
		}
		JiuRuCompanionUITask jiuRuCompanionUITask = JiuRuCompanionUITask.StartUITask(new UIIntentReturnable(_1.CurrentIntent, typeof(ActivityIntegrationEntryUITask).Name), num, (structParam2 == 0 && IsWin) ? structParam : 0);
		if (jiuRuCompanionUITask != null)
		{
			_1.Pause();
		}
		return jiuRuCompanionUITask;
	}

	private UITaskBase HandleEightDiagram(WorldMapUITask _1)
	{
		if (!EightDiagramUtils.IsActivityOpen())
		{
			return null;
		}
		GetStructParam<int>("LevelId");
		EightDiagramUITask eightDiagramUITask = EightDiagramUITask.StartUITask(new UIIntentReturnable(_1.CurrentIntent, typeof(ActivityIntegrationEntryUITask).Name), null);
		if (eightDiagramUITask != null)
		{
			_1.Pause();
		}
		return eightDiagramUITask;
	}

	private UITaskBase HandleCloudGallery(WorldMapUITask _1)
	{
		if (!CloudGalleryHelper.CurrentEntryId().HasValue)
		{
			return null;
		}
		UITaskBase uITaskBase = null;
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1.CurrentIntent, typeof(ActivityIntegrationEntryUITask).Name);
		if (CloudGalleryHelper.HasActiveLevelList())
		{
			UIIntentReturnable uIIntentReturnable2 = new UIIntentReturnable(uIIntentReturnable, typeof(CloudGalleryMainUITask).Name);
			bool flag = IsWin && CloudGalleryHelper.CurrentCanStartLevelIndex() > 0;
			uITaskBase = CloudGalleryLevelListUITask.StartUITask(uIIntentReturnable2, flag, null);
		}
		else
		{
			uITaskBase = CloudGalleryMainUITask.StartUITask(uIIntentReturnable);
		}
		if (uITaskBase != null)
		{
			_1.Pause();
		}
		return uITaskBase;
	}

	private UITaskBase HandleCrossword(WorldMapUITask _1)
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
			_1.Pause();
			UIIntentReturnable rootIntent = new UIIntentReturnable(_1.CurrentIntent, typeof(ActivityIntegrationEntryUITask).Name);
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

	private UITaskBase HandleGdTribulation(WorldMapUITask _1)
	{
		int structParam = GetStructParam<int>("LevelId");
		UIIntent uIIntent = ((BattleStaticVar.PreIntent != null) ? BattleStaticVar.PreIntent : new UIIntentReturnable(_1.CurrentIntent, typeof(ActivityIntegrationEntryUITask).Name));
		ConfigDataGDTribulationLevelInfo configDataGDTribulationLevelInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationLevelInfo(structParam);
		int num = configDataGDTribulationLevelInfo?.EntryId ?? 0;
		if (num != 0)
		{
			UITaskBase uITaskBase = null;
			uITaskBase = ((configDataGDTribulationLevelInfo.LevelType == GDTribulationLevelType.GDTribulationLevelType_BossBattle) ? GDTribulationMainUtil.StartBossChallengeUITask(uIIntent, num, structParam) : GDTribulationMainUtil.StartMainUITask(uIIntent, num, structParam, null, _1: true));
			_1.Pause();
			return uITaskBase;
		}
		if (ActivityIntegrationEntryUITask.ActivityEntryUIIntentWhoStartBattle == null)
		{
			return null;
		}
		UITaskBase result = UIManager.Instance.StartUITask(ActivityIntegrationEntryUITask.ActivityEntryUIIntentWhoStartBattle);
		_1?.Pause();
		return result;
	}

	private UITaskBase HandleRelicBattle(WorldMapUITask _1)
	{
		UIIntent uIIntent = ((BattleStaticVar.PreIntent != null) ? BattleStaticVar.PreIntent : new UIIntentReturnable(_1.CurrentIntent, typeof(ActivityIntegrationEntryUITask).Name));
		int curEntryId = RelicBattleMainUtil.GetCurEntryId();
		if (curEntryId != 0)
		{
			RelicBattleMainUITask result = RelicBattleMainUITask.StartUITask(uIIntent, curEntryId);
			_1.Pause();
			return result;
		}
		UITaskBase result2 = UIManager.Instance.StartUITask(ActivityIntegrationEntryUITask.ActivityEntryUIIntentWhoStartBattle);
		_1?.Pause();
		return result2;
	}

	private UITaskBase HandleCTriditionalStyleBattle(WorldMapUITask _1)
	{
		UIIntent uIIntent = ((BattleStaticVar.PreIntent != null) ? BattleStaticVar.PreIntent : new UIIntentReturnable(_1.CurrentIntent, typeof(ActivityIntegrationEntryUITask).Name));
		int structParam = GetStructParam<int>("EntryId");
		if (GameStaticVar.gamePlayer._0024ClD(structParam) != null)
		{
			UITaskBase result = CTriditionalStyleUtil.StartUITask(uIIntent, structParam);
			_1.Pause();
			return result;
		}
		if (ActivityIntegrationEntryUITask.ActivityEntryUIIntentWhoStartBattle != null)
		{
			UITaskBase result2 = UIManager.Instance.StartUITask(ActivityIntegrationEntryUITask.ActivityEntryUIIntentWhoStartBattle);
			_1?.Pause();
			return result2;
		}
		return null;
	}

	private UITaskBase HandleSixXuanXuBattle(WorldMapUITask _1)
	{
		int structParam = GetStructParam<int>("EntryId");
		int structParam2 = GetStructParam<int>("LevelId");
		UIIntent uIIntent = BattleStaticVar.PreIntent;
		if (uIIntent == null && _1 != null)
		{
			uIIntent = _1.CurrentIntent;
		}
		List<int> classParam = GetClassParam<List<int>>("unlockedTalismanIds");
		int structParam3 = GetStructParam<int>("unlockedSlotCount");
		BattleStaticVar.PreIntent = null;
		structParam2 = GetSixXuanXuBattleReturnLevelId(structParam, structParam2);
		SixXuanXuLevelUITask sixXuanXuLevelUITask = SixXuanXuLevelUITask.StartUITaskFromBattle(uIIntent, structParam, structParam2, classParam, structParam3);
		if (sixXuanXuLevelUITask != null)
		{
			_1?.Pause();
		}
		return sixXuanXuLevelUITask;
	}

	private int GetSixXuanXuBattleReturnLevelId(int _1, int _1)
	{
		if (_1 <= 0 || !SixXuanXuUtil.IsLevelCompleted(_1, _1))
		{
			return _1;
		}
		ConfigDataSixXuanXuLevelInfo sixXuanXuNextDisplayLevelConfig = GetSixXuanXuNextDisplayLevelConfig(_1, _1);
		bool flag = sixXuanXuNextDisplayLevelConfig != null && SixXuanXuUtil.IsLevelCompleted(_1, sixXuanXuNextDisplayLevelConfig.ID);
		if (sixXuanXuNextDisplayLevelConfig == null || flag)
		{
			return _1;
		}
		return sixXuanXuNextDisplayLevelConfig.ID;
	}

	private ConfigDataSixXuanXuLevelInfo GetSixXuanXuNextDisplayLevelConfig(int _1, int _1)
	{
		int maxLayer = SixXuanXuUtil.GetMaxLayer(_1);
		if (maxLayer <= 0)
		{
			return null;
		}
		int layerByLevelId = SixXuanXuUtil.GetLayerByLevelId(_1, _1);
		if (layerByLevelId <= 0)
		{
			return null;
		}
		for (int i = layerByLevelId; i <= maxLayer; i++)
		{
			List<ConfigDataSixXuanXuLevelInfo> layerLevelConfigs = SixXuanXuUtil.GetLayerLevelConfigs(_1, i);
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
				if (configDataSixXuanXuLevelInfo != null && configDataSixXuanXuLevelInfo.ID == _1 && j + 1 < layerLevelConfigs.Count)
				{
					return layerLevelConfigs.get_Item(j + 1);
				}
			}
		}
		return null;
	}

	private UITaskBase HandleBotGameBattle(WorldMapUITask _1)
	{
		if (BattleStaticVar.PreIntent != null)
		{
			UITaskBase result = UIManager.Instance.StartUITask(BattleStaticVar.PreIntent);
			if (_1 != null)
			{
				_1.Pause();
				return result;
			}
		}
		return null;
	}

	private UITaskBase HandleJiuRuProBattle(WorldMapUITask _1)
	{
		if (GameStaticVar.gamePlayer._0024sce() != null)
		{
			int structParam = GetStructParam<int>("Level");
			bool structParam2 = GetStructParam<bool>("FromLastBattle");
			JiuRuProUITask result = JiuRuProUITask.StartUITask((BattleStaticVar.PreIntent != null) ? BattleStaticVar.PreIntent : _1.CurrentIntent, structParam2, IsWin, structParam);
			_1?.Pause();
			return result;
		}
		return null;
	}

	private UITaskBase HandleWuDaoCupBattle(WorldMapUITask _1)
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
				uITaskBase = WuDaoCupMainUITask.StartUITask(_1?.CurrentIntent, num, null, structParam);
			}
		}
		if (uITaskBase != null)
		{
			_1?.Pause();
		}
		return uITaskBase;
	}

	private UITaskBase HandleJianghu(WorldMapUITask _1)
	{
		UITaskBase uITaskBase = null;
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1.CurrentIntent, "OldWorldClassicMainUITask");
		uIIntentReturnable = new UIIntentReturnable(uIIntentReturnable, JianghuPracticeMainUITask.TaskName);
		int structParam = GetStructParam<int>("CliqueChallengeType");
		ConfigDataCliqueChallengeCliqueInfo configDataCliqueChallengeCliqueInfo = ConfigDataLoader.Instance.GetConfigDataCliqueChallengeCliqueInfo(structParam);
		if (configDataCliqueChallengeCliqueInfo == null)
		{
			return null;
		}
		List<int> cliqueChallengeIdsByUIIndex = JianghuPracticeUtil.GetCliqueChallengeIdsByUIIndex(configDataCliqueChallengeCliqueInfo.UIIndex, _1: false);
		uITaskBase = ((cliqueChallengeIdsByUIIndex != null && cliqueChallengeIdsByUIIndex.Count > 1) ? JianghuPracticeStoryExUITask.StartUITask(uIIntentReturnable, cliqueChallengeIdsByUIIndex, (BattleType.BattleType_CliqueChallengeNormal == BattleType) ? CliqueChallengeMode.CliqueChallengeMode_Normal : CliqueChallengeMode.CliqueChallengeMode_Challenge, null, structParam) : JianghuPracticeStoryUITask.StartUITask(uIIntentReturnable, structParam, (BattleType.BattleType_CliqueChallengeNormal == BattleType) ? CliqueChallengeMode.CliqueChallengeMode_Normal : CliqueChallengeMode.CliqueChallengeMode_Challenge));
		if (uITaskBase != null)
		{
			_1.Pause();
		}
		return uITaskBase;
	}

	private UITaskBase HandleBuddha(WorldMapUITask _1)
	{
		UITaskBase uITaskBase = null;
		int structParam = GetStructParam<int>("levelId");
		if (structParam > 0)
		{
			ConfigDataBuddhaAffixLevelInfo configDataBuddhaAffixLevelInfo = ConfigDataLoader.Instance.GetConfigDataBuddhaAffixLevelInfo(structParam);
			ConfigDataBuddhaCityInfo configDataBuddhaCityInfo = ((configDataBuddhaAffixLevelInfo != null) ? ConfigDataLoader.Instance.GetConfigDataBuddhaCityInfo(configDataBuddhaAffixLevelInfo.BuddhaId) : null);
			if (configDataBuddhaCityInfo != null && configDataBuddhaCityInfo.Type == BuddhaType.BuddhaType_Activity)
			{
				UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1.CurrentIntent, "ActivityIntegrationEntryUITask");
				uITaskBase = BuddhaUITask.StartTask(structParam, uIIntentReturnable);
			}
			else
			{
				UIIntentReturnable uIIntentReturnable2 = new UIIntentReturnable(_1.CurrentIntent, "OldWorldClassicMainUITask");
				UIIntentReturnable uIIntentReturnable3 = new UIIntentReturnable(uIIntentReturnable2, "OldRegionUITask");
				uIIntentReturnable2.SetParam("OldRegionCopyType", OldRegionCopyType.OldRegionCopyType_Buddha);
				uITaskBase = BuddhaOldRegionUITask.StartTask(structParam, uIIntentReturnable3);
			}
			if (uITaskBase != null)
			{
				_1.Pause();
			}
		}
		return uITaskBase;
	}

	private UITaskBase HandleClimbTower(WorldMapUITask _1)
	{
		UITaskBase uITaskBase = null;
		int structParam = GetStructParam<int>("towerId");
		if (structParam > 0)
		{
			UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1.CurrentIntent, typeof(XuanYuanSwordMainUITask).Name);
			uIIntentReturnable.SetParam(XuanYuanSwordMainUITask.ParamKey_ClimbTowerGameId, structParam);
			uIIntentReturnable.SetParam(XuanYuanSwordMainUITask.ParamKey_IsNeedCloseScene, true);
			uITaskBase = XuanYuanSwordTowerUITask.StartTaskFromBattle(structParam, uIIntentReturnable);
		}
		if (uITaskBase != null)
		{
			_1.Pause();
		}
		return uITaskBase;
	}

	private UITaskBase HandleFabaoChallenge(WorldMapUITask _1)
	{
		int structParam = GetStructParam<int>("difficulty");
		int structParam2 = GetStructParam<int>("number");
		UITask uITask = FaBaoChallengeUITask.StartUITask(new UIIntentReturnable(_1.CurrentIntent, typeof(ActivityIntegrationEntryUITask).Name), structParam, structParam2);
		if (uITask != null)
		{
			_1.Pause();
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
			if (!RiftUnrealSeaUtil.IsUnrealSeaActivityOpen(_1: true))
			{
				return null;
			}
			ConfigDataRiftSectionExtInfo configDataRiftSectionExtInfo = ConfigDataLoader.Instance.GetConfigDataRiftSectionExtInfo(classParam.ID);
			instance.Pause();
			UIIntent uIIntent = ((BattleStaticVar.PreIntent != null && BattleStaticVar.PreIntent is UIIntentReturnable) ? (BattleStaticVar.PreIntent as UIIntentReturnable).PrevTaskIntent : new UIIntentReturnable(instance.CurrentIntent, typeof(ActivityIntegrationEntryUITask).Name));
			return RiftUnrealSeaUITask.StartUITaskByUnrealSeaSettingId(GameStaticVar.gamePlayer._0024uWD().ID, uIIntent, configDataRiftSectionExtInfo.ChapterId, configDataRiftSectionExtInfo.ID);
		}
		instance.Pause();
		return RiftMapUITask.StartTask((BattleStaticVar.PreIntent != null && BattleStaticVar.PreIntent is UIIntentReturnable) ? (BattleStaticVar.PreIntent as UIIntentReturnable).PrevTaskIntent : instance.CurrentIntent, chapterInfo, classParam, _1: true);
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
			bool flag = GameStaticVar.gamePlayer._0024oyD();
			ISectionTeam sectionTeam = GameStaticVar.gamePlayer._0024jCD();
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
			ReloginBySessionUIIntent reloginBySessionUIIntent = new ReloginBySessionUIIntent("ReloginUITask", null);
			UIManager.Instance.StartUITask(reloginBySessionUIIntent);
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
			UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(instance.CurrentIntent, "OldRegionTeamUITask");
			bool flag = GameStaticVar.gamePlayer._0024oyD();
			ISectionTeam sectionTeam = GameStaticVar.gamePlayer._0024jCD();
			if (flag && sectionTeam != null)
			{
				uIIntentReturnable = new UIIntentReturnable(new UIIntentReturnable(instance.CurrentIntent, "OldRegionTeamUITask"), "TeamSelectUITask");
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
			UIIntentReturnable uIIntentReturnable2 = new UIIntentReturnable(instance.CurrentIntent, "OldWorldClassicMainUITask");
			uIIntentReturnable2.SetParam("topType", SecretsTopType.SecretsTopType_DailyLimit);
			uITaskBase = OldRegionTeamUITask.StartUITask(new UIIntentReturnable(uIIntentReturnable2, "OldRegionUITask"));
		}
		if (uITaskBase != null)
		{
			instance.Pause();
		}
		return uITaskBase;
	}

	private UITaskBase HandleMoziScenario(WorldMapUITask _1)
	{
		int structParam = GetStructParam<int>("sectionId");
		ConfigDataMoziBattleSectionInfo configDataMoziBattleSectionInfo = ConfigDataLoader.Instance.GetConfigDataMoziBattleSectionInfo(structParam);
		ConfigDataMoziContent configDataMoziContent = ConfigDataLoader.Instance.GetConfigDataMoziContent(configDataMoziBattleSectionInfo.ContentId);
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1.CurrentIntent, typeof(UnchartedUITask).Name);
		uIIntentReturnable.SetParam("topType", OperateActivityUIUtil.IsPastActivity(configDataMoziContent.ActivityId) ? SecretsTopType.SecretsTopType_Past : SecretsTopType.SecretsTopType_DailyLimit);
		MoziRoadUITask moziRoadUITask = MoziRoadUITask.StartTask(uIIntentReturnable, MoziRoadUITask.StartUIType.Story, 0, null, null, configDataMoziContent.ActivityId);
		if (moziRoadUITask != null)
		{
			_1.Pause();
		}
		return moziRoadUITask;
	}

	private UITaskBase HandleYunShan(WorldMapUITask _1)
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
			uITaskBase = YunShanBigMapUITask.StartUITask(_1.CurrentIntent);
		}
		else
		{
			ConfigDataYunShanEntryInfo configDataYunShanEntryInfo = ((configDataYunShanAreaInfo != null) ? ConfigDataLoader.Instance.GetConfigDataYunShanEntryInfo(configDataYunShanAreaInfo.EntryId) : null);
			uITaskBase = ((configDataYunShanEntryInfo == null || configDataYunShanEntryInfo.FirstEventId != structParam || IsWin) ? YunShanMapUITask.StartUITask(new UIIntentReturnable(_1.CurrentIntent, typeof(YunShanBigMapUITask).Name), configDataYunShanEventInfo.Area, !IsWin) : null);
		}
		if (uITaskBase != null)
		{
			_1.Pause();
		}
		return uITaskBase;
	}

	private bool HandleFengShen(WorldMapUITask _1)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1.CurrentIntent, typeof(ActivityIntegrationEntryUITask).Name);
		FengShenFinalStatisticsInfo classParam = GetClassParam<FengShenFinalStatisticsInfo>("info");
		if (!FengShenGameUtil.CanOpen())
		{
			return true;
		}
		FengShenGameMainUITask.StartUITaskAfterBattle(uIIntentReturnable, classParam, (bool flag) =>
		{
			if (flag)
			{
				_1.Pause();
			}
		});
		return false;
	}

	private UITaskBase HandleYunShanRepeat(WorldMapUITask _1)
	{
		int structParam = GetStructParam<int>("LevelId");
		ConfigDataYunShanRepeatInfo configDataYunShanRepeatInfo = ConfigDataLoader.Instance.GetConfigDataYunShanRepeatInfo(structParam);
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1.CurrentIntent, typeof(UnchartedUITask).Name);
		uIIntentReturnable.SetParam("topType", OperateActivityUIUtil.IsPastActivity(YunShanBigMapUIUtil.GetActivityInfo()._0024pIe()) ? SecretsTopType.SecretsTopType_Past : SecretsTopType.SecretsTopType_DailyLimit);
		YunShanBigMapUITask.StartUITask(uIIntentReturnable);
		YunShanRepeatChallengeUITask yunShanRepeatChallengeUITask = YunShanRepeatChallengeUITask.StartUITask(new UIIntentReturnable(uIIntentReturnable, typeof(YunShanBigMapUITask).Name), configDataYunShanRepeatInfo.Area);
		if (yunShanRepeatChallengeUITask != null)
		{
			_1.Pause();
		}
		return yunShanRepeatChallengeUITask;
	}

	private UITaskBase HandleYunShanReview(WorldMapUITask _1)
	{
		int eventId = GetStructParam<int>("eventId");
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1.CurrentIntent, typeof(UnchartedUITask).Name);
		uIIntentReturnable.SetParam("topType", OperateActivityUIUtil.IsPastActivity(YunShanBigMapUIUtil.GetActivityInfo()._0024pIe()) ? SecretsTopType.SecretsTopType_Past : SecretsTopType.SecretsTopType_DailyLimit);
		YunShanBigMapUITask yunShanBigMapUITask = YunShanBigMapUITask.StartUITask(uIIntentReturnable, _1: false, delegate
		{
			ConfigDataYunShanEventInfo configDataYunShanEventInfo = ConfigDataLoader.Instance.GetConfigDataYunShanEventInfo(eventId);
			YunShanReviewUITask.StartUITask(UIManager.Instance.FindUITaskWithName(typeof(YunShanBigMapUITask).Name)?.CurrentIntent, configDataYunShanEventInfo?.Area ?? 0);
		});
		if (yunShanBigMapUITask != null)
		{
			_1.Pause();
		}
		return yunShanBigMapUITask;
	}

	private UITaskBase HandleSelfBuildSect(WorldMapUITask _1)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1.CurrentIntent, typeof(SBSectHomeUITask).Name);
		bool structParam = GetStructParam<bool>("IsDefendSetting");
		int structParam2 = GetStructParam<int>("SelectCityId");
		bool structParam3 = GetStructParam<bool>("isReportReplay");
		UITaskBase uITaskBase = null;
		if (structParam3)
		{
			switch (GetStructParam<int>("reportSource"))
			{
			case 3:
				if (GameStaticVar.gamePlayer._0024qyD())
				{
					uITaskBase = GuildUITask.StartTask(GuildPipelineMask.ShowGuildDynamic, _1.CurrentIntent);
				}
				break;
			case 4:
			case 5:
				uITaskBase = ChatUITask.StartTask(ChatChannelType.World);
				break;
			default:
				SBSectHomeUITask.StartUITask(_1.CurrentIntent, delegate
				{
					SBSectBattleReportUITask.StartUITask(null);
					_1.Pause();
				});
				break;
			}
		}
		else
		{
			SBSectChallengeInfo sBSectChallengeInfo = GameStaticVar.gamePlayer._0024ZDe();
			AttackResultData result = Singleton<SBSectAttackResultLocalDataManager>.Instance.GetResult();
			bool flag = sBSectChallengeInfo == null || (sBSectChallengeInfo.Status == SBSectChallengeStatus.End && result == null) || (result != null && result.ChallengeInstanceId != sBSectChallengeInfo.InstanceId);
			if (!structParam & flag)
			{
				SBSectHomeUITask.StartUITask(_1.CurrentIntent, delegate
				{
					_1.Pause();
				});
			}
			else
			{
				uITaskBase = SBSectPrepareDefenseAttackUITask.StartUITask(structParam, sBSectChallengeInfo, uIIntentReturnable, null, structParam2);
				if (uITaskBase != null)
				{
					_1.Pause();
				}
			}
		}
		return uITaskBase;
	}

	private UITaskBase HandlePreviewLevel(WorldMapUITask _1)
	{
		int cardPoolId = GetStructParam<int>("cardPoolId");
		UITask uITask;
		if (BattleStaticVar.PreIntent != null)
		{
			uITask = OperateActivityUIUtil.JumpToActivityIntegrationEntry(GameStaticVar.gamePlayer._0024TYD(OperationalActivityType.OperationalActivityType_ActivityIntegrationEntry).LastOrDefault(), _1.CurrentIntent, () =>
			{
				List<UTuple<int, int>> list = new List<UTuple<int, int>>();
				PreviewLevelUIUtility.GetCanPreviewCardGroup(list);
				SelectCardPreviewLevelUITask.StartUITask(list);
			});
			BattleStaticVar.PreIntent = null;
		}
		else
		{
			uITask = SelectCardUITask.StartTask(_1.CurrentIntent, () =>
			{
				ILBOperationalActivityBase iLBOperationalActivityBase = GameStaticVar.gamePlayer._0024Yae(cardPoolId);
				int num = ((iLBOperationalActivityBase != null && iLBOperationalActivityBase._0024QIe().OperationalActivityParms.Count > 0) ? iLBOperationalActivityBase._0024QIe().OperationalActivityParms.get_Item(0).P2 : 0);
				if (num > 0)
				{
					SelectCardPreviewLevelUITask.StartUITask(cardPoolId, num);
				}
				UIUtility.FindUITaskWithType(typeof(SelectCardUITask))?.ReturnFromRedirectPipLineOnLoadAllResCompleted();
			}, cardPoolId);
		}
		if (uITask != null)
		{
			_1.Pause();
		}
		return uITask;
	}

	private UITaskBase HandleSouShenReview(WorldMapUITask _1, SouShenBattleParam _1, bool _1)
	{
		HallUITask hallUITask = HallUITask.StartUITask(_1.CurrentIntent, () =>
		{
			UITaskBase uiTask = UIUtility.FindUITaskWithType(typeof(HallUITask));
			UIUtility.UITaskLoadAllResCompleted(typeof(HallUITask));
			ConfigDataSouShenExploreEventInfo configDataSouShenExploreEventInfo = ConfigDataLoader.Instance.GetConfigDataSouShenExploreEventInfo(_1.m_param1);
			if (!_1 || configDataSouShenExploreEventInfo == null || configDataSouShenExploreEventInfo.DialogAfterId <= 0)
			{
				SouShenReviewUITask.StartUITask(uiTask.CurrentIntent);
			}
			else
			{
				DialogUITask.StartDialogUITask(configDataSouShenExploreEventInfo.DialogAfterId, DialogCallType.Normal, delegate
				{
					SouShenReviewUITask.StartUITask(uiTask.CurrentIntent);
				});
			}
		});
		if (hallUITask != null)
		{
			_1.Pause();
		}
		return hallUITask;
	}

	private UITaskBase HandleSouShen(WorldMapUITask _1)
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
			return HandleSouShenReview(_1, battleParam, isWin);
		}
		if (battleFrom == 1)
		{
			uITaskBase = HallUITask.StartUITask(_1.CurrentIntent, () =>
			{
				UITaskBase uITaskBase2 = UIUtility.FindUITaskWithType(typeof(HallUITask));
				if (uITaskBase2 != null && param1 == 1)
				{
					HallBossUITask.StartUITask(uITaskBase2.CurrentIntent);
				}
				UIUtility.UITaskLoadAllResCompleted(typeof(HallUITask));
				SouShenActionWhenResLoaded(battleParam, resultInfo, isWin);
			}, _1: false);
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
			uITaskBase = SouShenMapUITask.StartUITaskFromBattle(_1.CurrentIntent, configDataSouShenExploreEventInfo.Area, !IsWin, () =>
			{
				UIUtility.FindUITaskWithType(typeof(SouShenMapUITask));
				UIUtility.UITaskLoadAllResCompleted(typeof(SouShenMapUITask));
				SouShenActionWhenResLoaded(battleParam, resultInfo, isWin);
			});
		}
		if (uITaskBase != null)
		{
			_1.Pause();
		}
		return uITaskBase;
	}

	private UITaskBase HandleSouShenPvP(WorldMapUITask _1)
	{
		bool structParam = GetStructParam<bool>("isReportReplay");
		UITaskBase uITaskBase = null;
		if (structParam)
		{
			switch (GetStructParam<int>("reportSource"))
			{
			case 3:
				if (GameStaticVar.gamePlayer._0024qyD())
				{
					uITaskBase = GuildUITask.StartTask(GuildPipelineMask.ShowGuildDynamic, _1.CurrentIntent);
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
				SouShenPvPUITask.StartUITask(_1.CurrentIntent, (bool flag) =>
				{
					if (!flag)
					{
						_1.Resume();
					}
				});
				_1.Pause();
			}
			else
			{
				uITaskBase = HallUITask.StartUITask(_1.CurrentIntent, () =>
				{
					UITaskBase uITaskBase2 = UIUtility.FindUITaskWithType(typeof(HallUITask));
					if (uITaskBase2 != null)
					{
						SouShenPvPUITask.StartUITask(uITaskBase2.CurrentIntent);
					}
					UIUtility.UITaskLoadAllResCompleted(typeof(HallUITask));
				}, _1: false);
			}
			if (uITaskBase != null)
			{
				_1.Pause();
			}
		}
		return uITaskBase;
	}

	private void ShowSouShenLotteryUITask(SouShenBattleParam _1, SouShenBattleResultInfo _1)
	{
		if (_1 == null || _1 == null)
		{
			OnShowSouShenLotteryUITaskEnd();
			return;
		}
		List<int> list = new List<int>(8);
		List<int> list2 = new List<int>(8);
		List<BagItem> normalRewards = new List<BagItem>();
		bool flag = false;
		foreach (BagItem reward in _1.Rewards)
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
		if (_1.IsFromHall && _1.m_monsterRefinerId > 0)
		{
			if (_1.RollCardIds.Count > 0)
			{
				SouShenGuildHallMonsterRefinerInfo souShenGuildHallMonsterRefinerInfo = GameStaticVar.gamePlayer._0024Vee(_1.m_monsterRefinerId);
				if (souShenGuildHallMonsterRefinerInfo != null)
				{
					foreach (RewardCardInfo item in souShenGuildHallMonsterRefinerInfo._0024SLb())
					{
						list.Add(item.CardId);
					}
				}
				foreach (int rollCardId in _1.RollCardIds)
				{
					list.Add(rollCardId);
					list2.Add(rollCardId);
				}
			}
			else if (_1.Rewards.Count > 0)
			{
				flag = true;
			}
		}
		if (list.Count > 0 && list2.Count > 0)
		{
			bool flag2 = list.Count != list2.Count;
			SouShenLotteryUITask.StartTask(list, list2, flag2).EventOnStop += delegate
			{
				if (normalRewards.Count > 0)
				{
					ShowRewardUITask.StartUITask(normalRewards, _1: false, OnShowSouShenLotteryUITaskEnd);
				}
				else
				{
					OnShowSouShenLotteryUITaskEnd();
				}
			};
		}
		else if (flag)
		{
			ShowRewardUITask.StartUITask(_1.Rewards, _1: false, OnShowSouShenLotteryUITaskEnd);
		}
		else
		{
			OnShowSouShenLotteryUITaskEnd();
		}
	}

	private void SouShenActionWhenResLoaded(SouShenBattleParam _1, SouShenBattleResultInfo _1, bool _1)
	{
		if (!_1.IsFromHall)
		{
			SouShenUIUtility.AddEventProcessBlock("SouShenActionWhenResLoaded");
			ConfigDataSouShenExploreEventInfo configDataSouShenExploreEventInfo = ConfigDataLoader.Instance.GetConfigDataSouShenExploreEventInfo(_1.m_param1);
			if (!_1 || configDataSouShenExploreEventInfo == null || configDataSouShenExploreEventInfo.DialogAfterId <= 0)
			{
				ShowSouShenLotteryUITask(_1, _1);
				return;
			}
			DialogUITask.StartDialogUITask(configDataSouShenExploreEventInfo.DialogAfterId, DialogCallType.Normal, delegate
			{
				ShowSouShenLotteryUITask(_1, _1);
			});
		}
		else
		{
			ShowSouShenLotteryUITask(_1, _1);
		}
	}

	private void OnShowSouShenLotteryUITaskEnd()
	{
		SouShenUIUtility.RemoveEventProcessBlock("SouShenActionWhenResLoaded");
	}

	private UITaskBase HandleMoziBoss(WorldMapUITask _1)
	{
		int structParam = GetStructParam<int>("bossBattleId");
		ConfigDataMoziBossInfo configDataMoziBossInfo = ConfigDataLoader.Instance.GetConfigDataMoziBossInfo(structParam);
		ConfigDataMoziContent configDataMoziContent = ConfigDataLoader.Instance.GetConfigDataMoziContent(configDataMoziBossInfo.ContentId);
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1.CurrentIntent, typeof(UnchartedUITask).Name);
		uIIntentReturnable.SetParam("topType", OperateActivityUIUtil.IsPastActivity(configDataMoziContent.ActivityId) ? SecretsTopType.SecretsTopType_Past : SecretsTopType.SecretsTopType_DailyLimit);
		MoziRoadUITask moziRoadUITask = MoziRoadUITask.StartTask(uIIntentReturnable, MoziRoadUITask.StartUIType.Boss, 0, null, null, configDataMoziContent.ActivityId);
		if (moziRoadUITask != null)
		{
			_1.Pause();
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
				if (GameStaticVar.gamePlayer._0024qyD())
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
				if (m_param.TryGetParam("ArenaKnockoutsGroupType", out var ))
				{
					ArenaKnockoutsGroupType arenaKnockoutsGroupType = (ArenaKnockoutsGroupType);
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
		else if (!GetStructParam<int>("BattleMode")._0024keb() && PeakArenaUtils.IsFuncOpen())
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
		if (!PVPLobbyUtils.IsFuncOpen(_1: false))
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
		uITaskBase = ((GameStaticVar.gamePlayer._0024Myd() != MountainSeasonState.NotStart) ? ((UITask)CaveRaidScrollUITask.StartTask(new UIIntentReturnable(uIIntentReturnable, "CaveRaidSelectUITask"), _1: true, classParam)) : ((UITask)CaveRaidSelectUITask.StartTask(uIIntentReturnable, _1: true)));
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
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(new UIIntentReturnable(instance.CurrentIntent, "OldWorldClassicMainUITask"), "OldRegionUITask");
		uITaskBase = ((configDataOldRegionLevelInfo == null || configDataOldRegionLevelInfo.m_belongCopyInfo == null || configDataOldRegionLevelInfo.m_belongCopyInfo.CopyType != OldRegionCopyType.OldRegionCopyType_Team) ? ((UITask)OldRegionSingleUITask.StartUITask(uIIntentReturnable, structParam)) : ((UITask)OldRegionTeamUITask.StartUITask(uIIntentReturnable)));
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
		int num = (IsWin ? configDataBossChallengeLevelInfo.AfterDialogueId : 0);
		return XianJianChallengeUITask.StartUITask(new UIIntentReturnable(currentIntent, typeof(XianJianChallengeUITask).Name), XianJianChallengeUITask.ChallengeUIMode.Detail, configDataBossChallengeLevelInfo.NodeId, num);
	}

	private UITaskBase HanldeDivineWeapon(WorldMapUITask _1)
	{
		int structParam = GetStructParam<int>("charId");
		int structParam2 = GetStructParam<int>("achievementId");
		CharacterListUITask result = CharacterListUITask.StartTask(new UIIntentReturnable(_1.CurrentIntent, typeof(CharacterListUITask).Name), null, structParam, CharacterListMode.CharacterWeapon);
		ConfigDataDivineWeaponInfo divineWeaponInfo = (GameStaticVar.gamePlayer._0024qmD(structParam) as StaticActor)._0024HMd().Config.DivineWeaponInfo;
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
			CommonUITask.Instance.SetWorldMapLoadStateLoading(_1: false);
		}
	}

	private bool HandleGuildBattle(WorldMapUITask _1)
	{
		if (!GuildBattleMainUIUtil.IsGuildBattleValid())
		{
			return true;
		}
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(new UIIntentReturnable(_1.CurrentIntent, typeof(GuildUITask).Name), GuildBattleMainUITask.m_taskName);
		bool isGuildBattleAttackBattleType = BattleType == BattleType.BattleType_GuildBattleAttack;
		bool isDefendingSetting = isGuildBattleAttackBattleType && GetStructParam<bool>("IsDefendSetting");
		bool isSimulateAttack = isGuildBattleAttackBattleType && GetStructParam<int>("BattleTypeTag") == 1;
		int battleFinishNetResult = GetStructParam<int>("BattleFinishNetResult");
		bool isWin = IsWin;
		ulong targetGuildId = GetStructParam<ulong>("TargetGuildId");
		int breakIndex = GetStructParam<int>("BreakIndex");
		Action<bool> action = (bool flag) =>
		{
			if (flag)
			{
				_1.Pause();
				if (isGuildBattleAttackBattleType)
				{
					if (isDefendingSetting | isSimulateAttack)
					{
						GuildBattleDefendSettingUITask.StartUITask(null);
					}
					else
					{
						GuildBattleAttackUITask.StartUITask(null, targetGuildId, _1: true, isWin && battleFinishNetResult == 0, breakIndex);
					}
				}
			}
		};
		GuildBattleMainUITask.StartTaskAndClosePrev(uIIntentReturnable, action);
		return false;
	}

	private UITaskBase HandleBaoQingTian(WorldMapUITask _1)
	{
		BaoQTBookUITask baoQTBookUITask = BaoQTBookUITask.StartUITask(new UIIntentReturnable(_1.CurrentIntent, typeof(BaoQTBookUITask).Name));
		if (baoQTBookUITask != null)
		{
			_1.Pause();
			return baoQTBookUITask;
		}
		return null;
	}

	private UITaskBase HandleNewBossChallenge(WorldMapUITask _1)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(new UIIntentReturnable(_1.CurrentIntent, typeof(ActivityIntegrationEntryUITask).Name), typeof(NewBossChallengeUITask).Name);
		int structParam = GetStructParam<int>("levelId");
		NewBossChallengeUITask newBossChallengeUITask = NewBossChallengeUITask.StartTask(uIIntentReturnable, null, structParam);
		if (newBossChallengeUITask != null)
		{
			_1.Pause();
			return newBossChallengeUITask;
		}
		return null;
	}

	private UITaskBase HandleAbyssChallengeChallenge(WorldMapUITask _1)
	{
		int structParam = GetStructParam<int>("levelId");
		List<BagItem> classParam = GetClassParam<List<BagItem>>("rewards");
		SoulAbyssUITask soulAbyssUITask = SoulAbyssUITask.StartTask(new UIIntentReturnable(_1.CurrentIntent, typeof(UnchartedUITask).Name), structParam, classParam);
		if (soulAbyssUITask != null)
		{
			_1.Pause();
			return soulAbyssUITask;
		}
		return null;
	}

	private UITaskBase HandleAbyssChallengeNewHardChallenge(WorldMapUITask _1)
	{
		GetStructParam<int>("roundId");
		GetClassParam<List<BagItem>>("rewards");
		bool structParam = GetStructParam<bool>("isFirstHalf");
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1.CurrentIntent, typeof(UnchartedUITask).Name);
		AbyssChallengeRoundInfo abyssChallengeRoundInfo = GameStaticVar.gamePlayer._0024CgD();
		if (abyssChallengeRoundInfo == null)
		{
			return null;
		}
		SoulAbyssNewHardUITask soulAbyssNewHardUITask = SoulAbyssNewHardUITask.StartUITask(uIIntentReturnable, structParam ? abyssChallengeRoundInfo.FirstHalfConfId : abyssChallengeRoundInfo.SecondHalfConfId);
		if (soulAbyssNewHardUITask != null)
		{
			_1.Pause();
			return soulAbyssNewHardUITask;
		}
		return null;
	}

	private UITaskBase HandleWangZhiYuan(WorldMapUITask _1)
	{
		ILBOperationalActivityBase iLBOperationalActivityBase = GameStaticVar.gamePlayer._0024TYD(OperationalActivityType.OperationalActivityType_AbyssReappear).LastOrDefault();
		if (iLBOperationalActivityBase == null)
		{
			return null;
		}
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(new UIIntentReturnable(_1.CurrentIntent, typeof(WorldMapUITask).Name), typeof(ActivityIntegrationEntryUITask).Name);
		WangZhiYuanUITask wangZhiYuanUITask = WangZhiYuanUITask.StartUITask(iLBOperationalActivityBase._0024pIe(), uIIntentReturnable);
		if (wangZhiYuanUITask != null)
		{
			_1.Pause();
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
		int key = ConfigDataLoader.Instance.GetConfigDataTianDiZhanJiChallengeLevelInfo(structParam).Battle.Where((IntPair intPair) => intPair.Value == battleSceneId).First().Key;
		return TianDiZhanJiUITask.StartTask(classParam2, null, TianDiZhanJiUITask.UIType.Challenge, structParam, key, classParam);
	}

	private UITaskBase HandleTearGate(WorldMapUITask _1)
	{
		if (!FlopGameUtils.CheckFlopOpen(_1: false))
		{
			return null;
		}
		WorldMapUITask.Instance?.Pause();
		return FlopGameUITask.StartUITask(new UIIntentReturnable(new UIIntentReturnable(_1.CurrentIntent, typeof(FlopGameEntryUITask).Name), typeof(FlopGameUITask).Name));
	}

	private UITaskBase HandleCharListTask()
	{
		WorldMapUITask instance = WorldMapUITask.Instance;
		int structParam = GetStructParam<int>("c_id");
		instance.Pause();
		return CharacterListUITask.StartTask(instance.CurrentIntent, null, structParam, CharacterListMode.DetailInfoMode);
	}

	private UITaskBase HandleXiYouRogue(WorldMapUITask _1)
	{
		if (BattleType == BattleType.BattleType_XiyouBoss)
		{
			if (!GameStaticVar.gamePlayer._0024JFe())
			{
				return null;
			}
			if (WorldMapUITask.Instance != null)
			{
				WorldMapUITask.Instance.Pause();
			}
			return XiYouGuardChallengeUITask.StartUITask(new UIIntentReturnable(new UIIntentReturnable(_1.CurrentIntent, typeof(SouShenEntryUITask).Name), typeof(XiYouRogueEnterUITask).Name));
		}
		if (BattleType == BattleType.BattleType_XiyouStory || BattleType == BattleType.BattleType_XiyouStoryBoss)
		{
			if (WorldMapUITask.Instance != null)
			{
				WorldMapUITask.Instance.Pause();
			}
			UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1.CurrentIntent, typeof(SouShenEntryUITask).Name);
			int result = GetStructParam<int>("BattleFinishNetResult");
			return XiYouRogueUITask.StartUITask(uIIntentReturnable, _1: false, null, (bool flag) =>
			{
				if (result == 0 && flag && IsWin)
				{
					Singleton<EventManager>.Instance._0024vNb(EventID.XiYouWayPointFinish);
				}
			});
		}
		return null;
	}

	private UITaskBase HandleRiftReview(WorldMapUITask _1)
	{
		if (RiftReviewUtils.IsActivityOpen() && RiftReviewUtils.GetActivityTypeByRiftReviewSectionID(GetClassParam<ConfigDataRiftReviewSectionInfo>("ConfigDataRiftReviewSectionInfo").ID) == OperationalActivityType.OperationalActivityType_RiftReview)
		{
			_1?.Pause();
			return RiftReviewUITask.StartUITask(new UIIntentReturnable(_1.CurrentIntent, typeof(ActivityIntegrationEntryUITask).Name));
		}
		if (NankeDreamUtils.IsActivityOpen())
		{
			_1?.Pause();
			return NankeDreamMainUITask.StartUITask(new UIIntentReturnable(_1.CurrentIntent, typeof(ActivityIntegrationEntryUITask).Name));
		}
		return null;
	}

	private UITaskBase HandleSkillEffectPreview(WorldMapUITask _1)
	{
		if (BattleStaticVar.PreIntent != null)
		{
			UIIntentReturnable uIIntentReturnable = BattleStaticVar.PreIntent as UIIntentReturnable;
			UIIntentReturnable uIIntentReturnable2 = ((uIIntentReturnable != null) ? (uIIntentReturnable.PrevTaskIntent as UIIntentReturnable) : null);
			UIIntent preIntent = BattleStaticVar.PreIntent;
			if (uIIntentReturnable != null && uIIntentReturnable2 == null)
			{
				uIIntentReturnable.PrevTaskIntent = _1.CurrentIntent;
			}
			UITaskBase result = UIManager.Instance.StartUITask(preIntent);
			BattleStaticVar.PreIntent = null;
			if (_1 != null)
			{
				_1.Pause();
				return result;
			}
		}
		return null;
	}
}
