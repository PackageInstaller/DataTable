using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Common.Components.Client;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class ActivityIntegrationEntryUtility
{
	private static readonly Dictionary<RedPointSystem.E_UIList, RedPointNode.OnPointNumChangeCB> RedPointCallBackMapping = new Dictionary<RedPointSystem.E_UIList, RedPointNode.OnPointNumChangeCB>(new RedPointSystemE_UIListComparer());

	public static void UpdateRedPoint(int p1 = -1)
	{
		if (p1 < 0)
		{
			ILBOperationalActivityBase iLBOperationalActivityBase = GameStaticVar.gamePlayer._0024VZD(OperationalActivityType.OperationalActivityType_ActivityIntegrationEntry).LastOrDefault();
			if (iLBOperationalActivityBase == null)
			{
				return;
			}
			p1 = iLBOperationalActivityBase._0024Fke().OperationalActivityParms.get_Item(0).P2;
		}
		ConfigDataIntegrationActivityJump configDataIntegrationActivityJump = ConfigDataLoader.Instance.GetConfigDataIntegrationActivityJump(p1);
		if (configDataIntegrationActivityJump == null)
		{
			return;
		}
		foreach (JumpInfo item in configDataIntegrationActivityJump.BottomJump)
		{
			string text = Singleton<RedPointSystem>.Instance._0024ZPb(RedPointSystem.E_UIList.E_MAIN_ActivityIntegrationEntry_SubEntry, item.JumpId);
			switch (item.IntegrationActivityJumpType)
			{
			case IntegrationActivityJumpType.IntegrationActivityJumpType_Activity:
			{
				ConfigDataOperationalActivityInfo activityConfig = ConfigDataLoader.Instance.GetConfigDataOperationalActivityInfo(item.JumpId);
				if (activityConfig == null)
				{
					break;
				}
				ConfigDataIntegrationActivityFuncRed configDataIntegrationActivityFuncRed = ConfigDataLoader.Instance.GetConfigDataIntegrationActivityFuncRed(activityConfig.ID);
				if (configDataIntegrationActivityFuncRed != null && !string.IsNullOrEmpty(configDataIntegrationActivityFuncRed.RedPointStr) && Enum.TryParse<RedPointSystem.E_UIList>(configDataIntegrationActivityFuncRed.RedPointStr, out var result))
				{
					TrySetCallBack(result, text);
					break;
				}
				DateTime p2;
				switch (activityConfig.ActivityType)
				{
				case OperationalActivityType.OperationalActivityType_NanKeYiMeng:
					TrySetCallBack(RedPointSystem.E_UIList.E_MAIN_NankeDream, text);
					NankeDreamUtils.UpdateRedPoint();
					break;
				case OperationalActivityType.OperationalActivityType_DianCang:
					TrySetCallBack(RedPointSystem.E_UIList.E_MAIN_ULRACTIVITY, text);
					ULRCollectActivityUITask.UpdateRedPoint();
					break;
				case OperationalActivityType.OperationalActivityType_FaBaoChallenge:
				{
					bool flag9 = FaBaoChallengeUtil.HaveRedMark();
					Singleton<RedPointSystem>.Instance._0024WPb(text, flag9 ? 1 : 0);
					break;
				}
				case OperationalActivityType.OperationalActivityType_AbyssReappear:
					TrySetCallBack(RedPointSystem.E_UIList.E_MAIN_WangZhi, text);
					WangZhiYuanUITask.UpdateRedPoint(activityConfig.ID);
					break;
				case OperationalActivityType.OperationalActivityType_TaiWuXiShuai:
					Singleton<RedPointSystem>.Instance._0024WPb(text, TaiWuUnrealSeaUITask.HaveRedMark(activityConfig.ID) ? 1 : 0);
					break;
				case OperationalActivityType.OperationalActivityType_UnrealSea:
				{
					bool flag7 = false;
					int unrealSeaSettingIdByActivityId = ULRCollectLevelUtils.GetUnrealSeaSettingIdByActivityId(activityConfig.ID);
					ConfigDataUnrealSeaSetting configDataUnrealSeaSetting = ConfigDataLoader.Instance.GetConfigDataUnrealSeaSetting(unrealSeaSettingIdByActivityId);
					if (configDataUnrealSeaSetting != null && configDataUnrealSeaSetting.UI == UnrealSeaUI.UnrealSeaUI_CTriditionalStyle)
					{
						flag7 = CTriditionalStyleStoryUITask.UpdateRedPoint(activityConfig.ID);
						Singleton<RedPointSystem>.Instance._0024WPb(text, flag7 ? 1 : 0);
					}
					else if (configDataUnrealSeaSetting != null && configDataUnrealSeaSetting.UI == UnrealSeaUI.UnrealSeaUI_OB39)
					{
						TrySetCallBack(RedPointSystem.E_UIList.E_MAIN_GAOHUANGJUN, text);
						GaoHuangJunUtils.UpdateRedPoint();
					}
					else if (configDataUnrealSeaSetting != null && configDataUnrealSeaSetting.UI == UnrealSeaUI.UnrealSeaUI_TaiWu)
					{
						flag7 = TaiWuUnrealSeaUITask.HaveRedMark(activityConfig.ID);
						Singleton<RedPointSystem>.Instance._0024WPb(text, flag7 ? 1 : 0);
					}
					else
					{
						flag7 = UnRealSeaManualUITask.HasCanStartLevel(activityConfig.ID);
						Singleton<RedPointSystem>.Instance._0024WPb(text, flag7 ? 1 : 0);
					}
					break;
				}
				case OperationalActivityType.OperationalActivityType_Crossword:
				{
					bool flag6 = CrosswordUtil.UpdateRedPoint();
					Singleton<RedPointSystem>.Instance._0024WPb(text, flag6 ? 1 : 0);
					break;
				}
				case OperationalActivityType.OperationalActivityType_RiftReview:
					TrySetCallBack(RedPointSystem.E_UIList.E_MAIN_RiftReview, text);
					RiftReviewUtils.UpdateRedPoint();
					break;
				case OperationalActivityType.OperationalActivityType_StrangeMaze:
				{
					bool flag3 = StrangeMazeUtil.IsStrgangeMazeHasRedPoint();
					Singleton<RedPointSystem>.Instance._0024WPb(text, flag3 ? 1 : 0);
					break;
				}
				case OperationalActivityType.OperationalActivityType_AccumulateDaysLogin:
					Singleton<RedPointSystem>.Instance._0024WPb(text, OPATPanelSevenDayUIController_V2.HasRedPoint(GameStaticVar.gamePlayer._0024XZD(activityConfig.ID)) ? 1 : 0);
					break;
				case OperationalActivityType.OperationalActivityType_Buddha:
				{
					bool flag2 = BuddhaUIUtil.IsActivityShowRedPoint(p1: true);
					Singleton<RedPointSystem>.Instance._0024WPb(text, flag2 ? 1 : 0);
					break;
				}
				case OperationalActivityType.OperationalActivityType_BossChallengeEx:
					TrySetCallBack(RedPointSystem.E_UIList.E_MAIN_NEWBOSSCHALLENGE, text);
					NewBossChallengeUtils.UpdateRedPoint();
					break;
				case OperationalActivityType.OperationalActivityType_GDTribulation:
				{
					bool flag4 = GDTribulationMainUtil.UpdateRedPoint();
					Singleton<RedPointSystem>.Instance._0024WPb(text, flag4 ? 1 : 0);
					break;
				}
				case OperationalActivityType.OperationalActivityType_XiyouStory:
					TrySetCallBack(RedPointSystem.E_UIList.E_MAIN_XIYOU, text);
					XiYouUtils.UpdateRedPoint();
					break;
				case OperationalActivityType.OperationalActivityType_RelicBattle:
				{
					if (IsJumpActivityUnlock(item, out p2, out var _))
					{
						TrySetCallBack(RedPointSystem.E_UIList.E_MAIN_RelicBattle, text, 1);
						RelicBattleMainUtil.UpdateRedMark();
					}
					break;
				}
				case OperationalActivityType.OperationalActivityType_CloudGallery:
				{
					int p5 = (CloudGalleryHelper.HasAnyRewardCanReceive() ? 1 : 0);
					Singleton<RedPointSystem>.Instance._0024WPb(text, p5);
					break;
				}
				case OperationalActivityType.OperationalActivityType_CTriditionalStyle:
					TrySetCallBack(RedPointSystem.E_UIList.E_MAIN_CTriditionalStyle, text);
					CTriditionalStyleUtil.UpdateRedPoint();
					break;
				case OperationalActivityType.OperationalActivityType_RiftNewChapter:
					Singleton<RedPointSystem>.Instance._0024WPb(text, RiftUnrealSeaUtil.HasRedPoint() ? 1 : 0);
					break;
				case OperationalActivityType.OperationalActivityType_LibaiStory:
					Singleton<RedPointSystem>.Instance._0024WPb(text, UnRealSeaLiBaiUITask.HaveStoreRedPoint(item.JumpId) ? 1 : 0);
					break;
				case OperationalActivityType.OperationalActivityType_UnrealSeaSanGuo:
					Singleton<RedPointSystem>.Instance._0024WPb(text, UnRealSeaSanGuoXHCMUITask.HaveRedMark(item.JumpId) ? 1 : 0);
					break;
				case OperationalActivityType.OperationalActivityType_FengShen:
					Singleton<RedPointSystem>.Instance._0024WPb(text, FengShenGameUtil.HaveMissionRedMark() ? 1 : 0);
					break;
				case OperationalActivityType.OperationalActivityType_BotGame:
					Singleton<RedPointSystem>.Instance._0024WPb(text, BotGameUtility.HasRedPoint() ? 1 : 0);
					break;
				case OperationalActivityType.OperationalActivityType_SwordCompetitionNewChapter:
				{
					bool flag8 = YiJianLuHelper.HasYiJianLuBookAchievementRedPoint();
					Singleton<RedPointSystem>.Instance._0024WPb(text, flag8 ? 1 : 0);
					break;
				}
				case OperationalActivityType.OperationalActivityType_JiuRuPro:
					TrySetCallBack(RedPointSystem.E_UIList.E_MAIN_JiuRuPro, text);
					JiuRuProUtility.UpdateRedPoint();
					break;
				case OperationalActivityType.OperationalActivityType_CelebrityStory:
					TrySetCallBack(RedPointSystem.E_UIList.E_MAIN_CelebrifyStory, text);
					CelebrifyStoryUtility.UpdateRedPoint();
					break;
				case OperationalActivityType.OperationalActivityType_SpringFestival:
					TrySetCallBack(RedPointSystem.E_UIList.E_MAIN_SPRINGFESTIVAL, text);
					FestivalUtility.UpdateRedPoint();
					break;
				case OperationalActivityType.OperationalActivityType_UnrealSeaAnniversary:
				{
					bool flag5 = UnRealSea3DBLZCUtil.HaveRedMark(activityConfig.ID);
					Singleton<RedPointSystem>.Instance._0024WPb(text, flag5 ? 1 : 0);
					break;
				}
				case OperationalActivityType.OperationalActivityType_SimulationGame:
					SimulationGameUtility.RefreshAllRedPoint();
					TrySetCallBack(RedPointSystem.E_UIList.E_MAIN_SIMULATIONGAME, text);
					break;
				case OperationalActivityType.OperationalActivityType_MajorBattleField:
				{
					ConfigDataMajorBattleFieldEntryInfo configDataMajorBattleFieldEntryInfo = ConfigDataLoader.Instance.GetAllConfigDataMajorBattleFieldEntryInfo().Values.FirstOrDefault((ConfigDataMajorBattleFieldEntryInfo configDataMajorBattleFieldEntryInfo2) => configDataMajorBattleFieldEntryInfo2.OperationalActivityId == activityConfig.ID);
					Singleton<RedPointSystem>.Instance._0024WPb(text, (configDataMajorBattleFieldEntryInfo != null && IsJumpActivityUnlock(item, out p2, out var _) && MajorBattleFieldEntryUITask.UpdateRedPoints(configDataMajorBattleFieldEntryInfo.ID)) ? 1 : 0);
					break;
				}
				case OperationalActivityType.OperationalActivityType_SixXuanXu:
					if (!activityConfig.OperationalActivityParms.IsNullOrEmpty())
					{
						ActivityParam activityParam = activityConfig.OperationalActivityParms.get_Item(0);
						bool flag = SixXuanXuUtil.HasMissionRedPoint(ConfigDataLoader.Instance.GetConfigDataSixXuanXuEntryInfo(activityParam.P1));
						Singleton<RedPointSystem>.Instance._0024WPb(text, flag ? 1 : 0);
					}
					break;
				}
				break;
			}
			case IntegrationActivityJumpType.IntegrationActivityJumpType_BossChallenge:
				TrySetCallBack(RedPointSystem.E_UIList.E_MAIN_XIANJIAN_BOSS, text);
				XianJianChallengeUtils.UpdateChallengeRedPoint(p1: true);
				break;
			}
		}
		UpdateStorySummaryRedPoint();
		ArenaHelper._0024reb(GameStaticVar.gamePlayer._0024lHD());
		TrySetCallBack(RedPointSystem.E_UIList.E_MAIN_ARENA_REWARD_SHILUN, Singleton<RedPointSystem>.Instance._0024zPb(RedPointSystem.E_UIList.E_MAIN_ActivityIntegrationEntry_ShiLun));
	}

	private static void TrySetCallBack(RedPointSystem.E_UIList p1, string p2, int p3 = int.MaxValue)
	{
		if (!RedPointCallBackMapping.ContainsKey(p1))
		{
			RedPointCallBackMapping.Add(p1, (RedPointNode redPointNode) =>
			{
				Singleton<RedPointSystem>.Instance._0024WPb(p2, redPointNode.PointNum, p3);
			});
		}
		Singleton<RedPointSystem>.Instance._0024wPb(p1, RedPointCallBackMapping.get_Item(p1));
		Singleton<RedPointSystem>.Instance._0024WPb(p2, Singleton<RedPointSystem>.Instance._0024XPb(p1));
	}

	public static bool IsJumpActivityUnlock(JumpInfo p1, out DateTime p2, out DateTime p3)
	{
		p2 = DateTime.MinValue;
		p3 = DateTime.MinValue;
		if (p1.IntegrationActivityJumpType == IntegrationActivityJumpType.IntegrationActivityJumpType_Activity)
		{
			ILBOperationalActivityBase activityInfo = GetActivityInfo(p1);
			if (activityInfo == null)
			{
				return false;
			}
			p2 = activityInfo._0024Gke();
			p3 = activityInfo._0024Hke();
			if (!GameStaticVar.gamePlayer._0024mBe(activityInfo._0024fke(), out var _, ActivtyOpenLimitFlag.RewardEnd))
			{
				return false;
			}
			switch (activityInfo._0024fke())
			{
			case OperationalActivityType.OperationalActivityType_FaBaoChallenge:
				if (!FaBaoChallengeUtil.CanOpen(p1: false))
				{
					return false;
				}
				break;
			case OperationalActivityType.OperationalActivityType_BossChallengeEx:
				if (!NewBossChallengeUtils.IsNewBossChallengeOpen(p1: false))
				{
					return false;
				}
				break;
			case OperationalActivityType.OperationalActivityType_WuDaoCup:
				if (!WuDaoCupUtility.IsFuncOpen())
				{
					return false;
				}
				break;
			case OperationalActivityType.OperationalActivityType_MajorBattleField:
				if (!UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_MajorBattleField, p2: false))
				{
					return false;
				}
				break;
			}
			if (GameStaticVar.gamePlayer._0024wjD() < activityInfo._0024Fke().ShowPlayerLevel && activityInfo._0024Fke().ShowPlayerLevel <= GameStaticVar.gamePlayer._0024WjD())
			{
				return false;
			}
		}
		if (p1.IntegrationActivityJumpType == IntegrationActivityJumpType.IntegrationActivityJumpType_BossChallenge)
		{
			p2 = DateTime.MinValue;
			bool p5 = false;
			XianJianChallengeUtils.GetBossChallegneOpen(ref p5, ref p2);
			return p5;
		}
		if (p1.IntegrationActivityJumpType == IntegrationActivityJumpType.IntegrationActivityJumpType_SoulAbyssNewHard)
		{
			p2 = DateTime.MinValue;
			return SoulAbyssNewHardUtil.IsFuncOpen();
		}
		return true;
	}

	private static ILBOperationalActivityBase GetActivityInfo(JumpInfo p1)
	{
		if (p1.IntegrationActivityJumpType == IntegrationActivityJumpType.IntegrationActivityJumpType_Activity)
		{
			return OperateActivityUIUtil.GetActivityInfo(p1.JumpId);
		}
		return null;
	}

	public static void UpdateStorySummaryRedPoint()
	{
		IGamePlayer gamePlayer = GameStaticVar.gamePlayer;
		GameFunctionType p = GameFunctionType.GameFunctionType_StorySummaryEntrance;
		Dictionary<int, ConfigDataStorySumEntryInfo> allConfigDataStorySumEntryInfo = ConfigDataLoader.Instance.GetAllConfigDataStorySumEntryInfo();
		RedPointSystem instance = Singleton<RedPointSystem>.Instance;
		foreach (KeyValuePair<int, ConfigDataStorySumEntryInfo> item in allConfigDataStorySumEntryInfo.OrderBy((KeyValuePair<int, ConfigDataStorySumEntryInfo> keyValuePair) => keyValuePair.Key))
		{
			foreach (int dirId in item.Value.DirIds)
			{
				ConfigDataStorySumCatalogInfo configDataStorySumCatalogInfo = ConfigDataLoader.Instance.GetConfigDataStorySumCatalogInfo(dirId);
				if (configDataStorySumCatalogInfo.ChildIds.IsNullOrEmpty())
				{
					continue;
				}
				bool flag = false;
				foreach (int childId in configDataStorySumCatalogInfo.ChildIds)
				{
					if (ConfigDataLoader.Instance.GetConfigDataStorySumCatalogInfo(childId).IsNewCollection)
					{
						flag = !gamePlayer._0024xaD(p, childId);
						string p2 = instance._0024aqb(RedPointSystem.E_UIList.E_MAIN_StorySummary_Tab_Entry, item.Key, childId);
						instance._0024WPb(p2, flag ? 1 : 0);
					}
				}
				if ((dirId == 40100 || dirId == 40200 || dirId == 40300 || dirId == 10300) && configDataStorySumCatalogInfo.ChildIds.Count > 0)
				{
					string p3 = instance._0024aqb(RedPointSystem.E_UIList.E_MAIN_StorySummary_Tab_Entry, item.Key, dirId);
					instance._0024WPb(p3, flag ? 1 : 0);
				}
			}
		}
		int p4 = 1;
		string p5 = instance._0024ZPb(RedPointSystem.E_UIList.E_MAIN_ActivityIntegrationEntry_SubEntry, p4);
		int num = instance._0024XPb(RedPointSystem.E_UIList.E_MAIN_StorySummary);
		instance._0024WPb(p5, (num > 0) ? 1 : 0);
	}
}
