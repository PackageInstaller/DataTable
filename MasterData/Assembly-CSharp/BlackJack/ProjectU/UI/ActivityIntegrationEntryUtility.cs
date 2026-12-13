using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Common.Components.Client;

namespace BlackJack.ProjectU.UI;

public class ActivityIntegrationEntryUtility
{
	private static readonly Dictionary<RedPointSystem.E_UIList, RedPointNode.OnPointNumChangeCB> RedPointCallBackMapping = new Dictionary<RedPointSystem.E_UIList, RedPointNode.OnPointNumChangeCB>(new RedPointSystemE_UIListComparer());

	public static void UpdateRedPoint(int _1 = -1)
	{
		if (_1 < 0)
		{
			ILBOperationalActivityBase iLBOperationalActivityBase = GameStaticVar.gamePlayer._0024TYD(OperationalActivityType.OperationalActivityType_ActivityIntegrationEntry).LastOrDefault();
			if (iLBOperationalActivityBase == null)
			{
				return;
			}
			_1 = iLBOperationalActivityBase._0024QIe().OperationalActivityParms.get_Item(0).P2;
		}
		ConfigDataIntegrationActivityJump configDataIntegrationActivityJump = ConfigDataLoader.Instance.GetConfigDataIntegrationActivityJump(_1);
		if (configDataIntegrationActivityJump == null)
		{
			return;
		}
		foreach (JumpInfo item in configDataIntegrationActivityJump.BottomJump)
		{
			string text = Singleton<RedPointSystem>.Instance._0024spb(RedPointSystem.E_UIList.E_MAIN_ActivityIntegrationEntry_SubEntry, item.JumpId);
			switch (item.IntegrationActivityJumpType)
			{
			case IntegrationActivityJumpType.IntegrationActivityJumpType_Activity:
			{
				ConfigDataOperationalActivityInfo configDataOperationalActivityInfo = ConfigDataLoader.Instance.GetConfigDataOperationalActivityInfo(item.JumpId);
				if (configDataOperationalActivityInfo == null)
				{
					break;
				}
				ConfigDataIntegrationActivityFuncRed configDataIntegrationActivityFuncRed = ConfigDataLoader.Instance.GetConfigDataIntegrationActivityFuncRed(configDataOperationalActivityInfo.ID);
				if (configDataIntegrationActivityFuncRed != null && !string.IsNullOrEmpty(configDataIntegrationActivityFuncRed.RedPointStr) && Enum.TryParse<RedPointSystem.E_UIList>(configDataIntegrationActivityFuncRed.RedPointStr, out var result))
				{
					TrySetCallBack(result, text);
					break;
				}
				switch (configDataOperationalActivityInfo.ActivityType)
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
					bool flag8 = FaBaoChallengeUtil.HaveRedMark();
					Singleton<RedPointSystem>.Instance._0024ppb(text, flag8 ? 1 : 0);
					break;
				}
				case OperationalActivityType.OperationalActivityType_AbyssReappear:
					TrySetCallBack(RedPointSystem.E_UIList.E_MAIN_WangZhi, text);
					WangZhiYuanUITask.UpdateRedPoint(configDataOperationalActivityInfo.ID);
					break;
				case OperationalActivityType.OperationalActivityType_TaiWuXiShuai:
					Singleton<RedPointSystem>.Instance._0024ppb(text, TaiWuUnrealSeaUITask.HaveRedMark(configDataOperationalActivityInfo.ID) ? 1 : 0);
					break;
				case OperationalActivityType.OperationalActivityType_UnrealSea:
				{
					bool flag6 = false;
					int unrealSeaSettingIdByActivityId = ULRCollectLevelUtils.GetUnrealSeaSettingIdByActivityId(configDataOperationalActivityInfo.ID);
					ConfigDataUnrealSeaSetting configDataUnrealSeaSetting = ConfigDataLoader.Instance.GetConfigDataUnrealSeaSetting(unrealSeaSettingIdByActivityId);
					if (configDataUnrealSeaSetting != null && configDataUnrealSeaSetting.UI == UnrealSeaUI.UnrealSeaUI_CTriditionalStyle)
					{
						flag6 = CTriditionalStyleStoryUITask.UpdateRedPoint(configDataOperationalActivityInfo.ID);
						Singleton<RedPointSystem>.Instance._0024ppb(text, flag6 ? 1 : 0);
					}
					else if (configDataUnrealSeaSetting != null && configDataUnrealSeaSetting.UI == UnrealSeaUI.UnrealSeaUI_OB39)
					{
						TrySetCallBack(RedPointSystem.E_UIList.E_MAIN_GAOHUANGJUN, text);
						GaoHuangJunUtils.UpdateRedPoint();
					}
					else if (configDataUnrealSeaSetting != null && configDataUnrealSeaSetting.UI == UnrealSeaUI.UnrealSeaUI_TaiWu)
					{
						flag6 = TaiWuUnrealSeaUITask.HaveRedMark(configDataOperationalActivityInfo.ID);
						Singleton<RedPointSystem>.Instance._0024ppb(text, flag6 ? 1 : 0);
					}
					else
					{
						flag6 = UnRealSeaManualUITask.HasCanStartLevel(configDataOperationalActivityInfo.ID);
						Singleton<RedPointSystem>.Instance._0024ppb(text, flag6 ? 1 : 0);
					}
					break;
				}
				case OperationalActivityType.OperationalActivityType_Crossword:
				{
					bool flag5 = CrosswordUtil.UpdateRedPoint();
					Singleton<RedPointSystem>.Instance._0024ppb(text, flag5 ? 1 : 0);
					break;
				}
				case OperationalActivityType.OperationalActivityType_RiftReview:
					TrySetCallBack(RedPointSystem.E_UIList.E_MAIN_RiftReview, text);
					RiftReviewUtils.UpdateRedPoint();
					break;
				case OperationalActivityType.OperationalActivityType_StrangeMaze:
				{
					bool flag3 = StrangeMazeUtil.IsStrgangeMazeHasRedPoint();
					Singleton<RedPointSystem>.Instance._0024ppb(text, flag3 ? 1 : 0);
					break;
				}
				case OperationalActivityType.OperationalActivityType_AccumulateDaysLogin:
					Singleton<RedPointSystem>.Instance._0024ppb(text, OPATPanelSevenDayUIController_V2.HasRedPoint(GameStaticVar.gamePlayer._0024VYD(configDataOperationalActivityInfo.ID)) ? 1 : 0);
					break;
				case OperationalActivityType.OperationalActivityType_Buddha:
				{
					bool flag2 = BuddhaUIUtil.IsActivityShowRedPoint(_1: true);
					Singleton<RedPointSystem>.Instance._0024ppb(text, flag2 ? 1 : 0);
					break;
				}
				case OperationalActivityType.OperationalActivityType_BossChallengeEx:
					TrySetCallBack(RedPointSystem.E_UIList.E_MAIN_NEWBOSSCHALLENGE, text);
					NewBossChallengeUtils.UpdateRedPoint();
					break;
				case OperationalActivityType.OperationalActivityType_GDTribulation:
				{
					bool flag9 = GDTribulationMainUtil.UpdateRedPoint();
					Singleton<RedPointSystem>.Instance._0024ppb(text, flag9 ? 1 : 0);
					break;
				}
				case OperationalActivityType.OperationalActivityType_XiyouStory:
					TrySetCallBack(RedPointSystem.E_UIList.E_MAIN_XIYOU, text);
					XiYouUtils.UpdateRedPoint();
					break;
				case OperationalActivityType.OperationalActivityType_RelicBattle:
				{
					if (IsJumpActivityUnlock(item, out var _, out var _))
					{
						TrySetCallBack(RedPointSystem.E_UIList.E_MAIN_RelicBattle, text, 1);
						RelicBattleMainUtil.UpdateRedMark();
					}
					break;
				}
				case OperationalActivityType.OperationalActivityType_CloudGallery:
				{
					int num = (CloudGalleryHelper.HasAnyRewardCanReceive() ? 1 : 0);
					Singleton<RedPointSystem>.Instance._0024ppb(text, num);
					break;
				}
				case OperationalActivityType.OperationalActivityType_CTriditionalStyle:
					TrySetCallBack(RedPointSystem.E_UIList.E_MAIN_CTriditionalStyle, text);
					CTriditionalStyleUtil.UpdateRedPoint();
					break;
				case OperationalActivityType.OperationalActivityType_RiftNewChapter:
					Singleton<RedPointSystem>.Instance._0024ppb(text, RiftUnrealSeaUtil.HasRedPoint() ? 1 : 0);
					break;
				case OperationalActivityType.OperationalActivityType_LibaiStory:
					Singleton<RedPointSystem>.Instance._0024ppb(text, UnRealSeaLiBaiUITask.HaveStoreRedPoint(item.JumpId) ? 1 : 0);
					break;
				case OperationalActivityType.OperationalActivityType_UnrealSeaSanGuo:
					Singleton<RedPointSystem>.Instance._0024ppb(text, UnRealSeaSanGuoXHCMUITask.HaveRedMark(item.JumpId) ? 1 : 0);
					break;
				case OperationalActivityType.OperationalActivityType_FengShen:
					Singleton<RedPointSystem>.Instance._0024ppb(text, FengShenGameUtil.HaveMissionRedMark() ? 1 : 0);
					break;
				case OperationalActivityType.OperationalActivityType_BotGame:
					Singleton<RedPointSystem>.Instance._0024ppb(text, BotGameUtility.HasRedPoint() ? 1 : 0);
					break;
				case OperationalActivityType.OperationalActivityType_SwordCompetitionNewChapter:
				{
					bool flag7 = YiJianLuHelper.HasYiJianLuBookAchievementRedPoint();
					Singleton<RedPointSystem>.Instance._0024ppb(text, flag7 ? 1 : 0);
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
					bool flag4 = UnRealSea3DBLZCUtil.HaveRedMark(configDataOperationalActivityInfo.ID);
					Singleton<RedPointSystem>.Instance._0024ppb(text, flag4 ? 1 : 0);
					break;
				}
				case OperationalActivityType.OperationalActivityType_SimulationGame:
					SimulationGameUtility.RefreshAllRedPoint();
					TrySetCallBack(RedPointSystem.E_UIList.E_MAIN_SIMULATIONGAME, text);
					break;
				case OperationalActivityType.OperationalActivityType_SixXuanXu:
					if (!configDataOperationalActivityInfo.OperationalActivityParms.IsNullOrEmpty())
					{
						ActivityParam activityParam = configDataOperationalActivityInfo.OperationalActivityParms.get_Item(0);
						bool flag = SixXuanXuUtil.HasMissionRedPoint(ConfigDataLoader.Instance.GetConfigDataSixXuanXuEntryInfo(activityParam.P1));
						Singleton<RedPointSystem>.Instance._0024ppb(text, flag ? 1 : 0);
					}
					break;
				}
				break;
			}
			case IntegrationActivityJumpType.IntegrationActivityJumpType_BossChallenge:
				TrySetCallBack(RedPointSystem.E_UIList.E_MAIN_XIANJIAN_BOSS, text);
				XianJianChallengeUtils.UpdateChallengeRedPoint(_1: true);
				break;
			}
		}
		UpdateStorySummaryRedPoint();
		ArenaHelper._0024LDb(GameStaticVar.gamePlayer._0024jGD());
		TrySetCallBack(RedPointSystem.E_UIList.E_MAIN_ARENA_REWARD_SHILUN, Singleton<RedPointSystem>.Instance._0024Rpb(RedPointSystem.E_UIList.E_MAIN_ActivityIntegrationEntry_ShiLun));
	}

	private static void TrySetCallBack(RedPointSystem.E_UIList _1, string _1, int _1 = int.MaxValue)
	{
		if (!RedPointCallBackMapping.ContainsKey(_1))
		{
			RedPointCallBackMapping.Add(_1, (RedPointNode redPointNode) =>
			{
				Singleton<RedPointSystem>.Instance._0024ppb(_1, redPointNode.PointNum, _1);
			});
		}
		Singleton<RedPointSystem>.Instance._0024Opb(_1, RedPointCallBackMapping.get_Item(_1));
		Singleton<RedPointSystem>.Instance._0024ppb(_1, Singleton<RedPointSystem>.Instance._0024qpb(_1));
	}

	public static bool IsJumpActivityUnlock(JumpInfo _1, out DateTime _1, out DateTime _1)
	{
		_1 = DateTime.MinValue;
		_1 = DateTime.MinValue;
		if (_1.IntegrationActivityJumpType == IntegrationActivityJumpType.IntegrationActivityJumpType_Activity)
		{
			ILBOperationalActivityBase activityInfo = GetActivityInfo(_1);
			if (activityInfo == null)
			{
				return false;
			}
			_1 = activityInfo._0024RIe();
			_1 = activityInfo._0024SIe();
			if (!GameStaticVar.gamePlayer._0024kAe(activityInfo._0024qIe(), out var _, ActivtyOpenLimitFlag.RewardEnd))
			{
				return false;
			}
			switch (activityInfo._0024qIe())
			{
			case OperationalActivityType.OperationalActivityType_FaBaoChallenge:
				if (!FaBaoChallengeUtil.CanOpen(_1: false))
				{
					return false;
				}
				break;
			case OperationalActivityType.OperationalActivityType_BossChallengeEx:
				if (!NewBossChallengeUtils.IsNewBossChallengeOpen(_1: false))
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
			}
			if (GameStaticVar.gamePlayer._0024uiD() < activityInfo._0024QIe().ShowPlayerLevel && activityInfo._0024QIe().ShowPlayerLevel <= GameStaticVar.gamePlayer._0024UiD())
			{
				return false;
			}
		}
		if (_1.IntegrationActivityJumpType == IntegrationActivityJumpType.IntegrationActivityJumpType_BossChallenge)
		{
			_1 = DateTime.MinValue;
			bool _3 = false;
			XianJianChallengeUtils.GetBossChallegneOpen(ref _3, ref _1);
			return _3;
		}
		if (_1.IntegrationActivityJumpType == IntegrationActivityJumpType.IntegrationActivityJumpType_SoulAbyssNewHard)
		{
			_1 = DateTime.MinValue;
			return SoulAbyssNewHardUtil.IsFuncOpen();
		}
		return true;
	}

	private static ILBOperationalActivityBase GetActivityInfo(JumpInfo _1)
	{
		if (_1.IntegrationActivityJumpType == IntegrationActivityJumpType.IntegrationActivityJumpType_Activity)
		{
			return OperateActivityUIUtil.GetActivityInfo(_1.JumpId);
		}
		return null;
	}

	public static void UpdateStorySummaryRedPoint()
	{
		IGamePlayer gamePlayer = GameStaticVar.gamePlayer;
		GameFunctionType gameFunctionType = GameFunctionType.GameFunctionType_StorySummaryEntrance;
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
						flag = !gamePlayer._0024vzd(gameFunctionType, childId);
						string text = instance._0024Spb(RedPointSystem.E_UIList.E_MAIN_StorySummary_Tab_Entry, item.Key, childId);
						instance._0024ppb(text, flag ? 1 : 0);
					}
				}
				if ((dirId == 40100 || dirId == 40200 || dirId == 40300 || dirId == 10300) && configDataStorySumCatalogInfo.ChildIds.Count > 0)
				{
					string text2 = instance._0024Spb(RedPointSystem.E_UIList.E_MAIN_StorySummary_Tab_Entry, item.Key, dirId);
					instance._0024ppb(text2, flag ? 1 : 0);
				}
			}
		}
		int num = 1;
		string text3 = instance._0024spb(RedPointSystem.E_UIList.E_MAIN_ActivityIntegrationEntry_SubEntry, num);
		int num2 = instance._0024qpb(RedPointSystem.E_UIList.E_MAIN_StorySummary);
		instance._0024ppb(text3, (num2 > 0) ? 1 : 0);
	}
}
