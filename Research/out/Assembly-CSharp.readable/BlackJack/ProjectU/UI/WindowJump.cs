using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Camp;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using BlackJack.ProjectU.WorldMap;

namespace BlackJack.ProjectU.UI;

public class WindowJump
{
	public enum JumpType
	{
		Survey,
		WebAction,
		WebActionCustom
	}

	private static WindowJumpIntent m_SDKWebJumpIntent;

	public static bool CanJump(JumpType p1)
	{
		return true;
	}

	public static bool isJumpFunctionUnlock(GameFunctionType p1, int p2 = 0, int p3 = 0, bool p4 = false)
	{
		StoreId storeId = GetStoreId(p1);
		switch (p1)
		{
		case GameFunctionType.GameFunctionType_Rift:
		{
			if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext))
			{
				return true;
			}
			if (p2 == 0 || p3 == 0)
			{
				return UIUtility.CheckFunctionOpen(p1, p4);
			}
			int p5 = 0;
			int p6 = 0;
			bool flag4 = projectUPlayerContext.GamePlayer._0024RXD(p2, out p5);
			bool flag5 = projectUPlayerContext.GamePlayer._0024rXD(p3, out p6);
			bool flag = flag4 & flag5;
			if (!flag4 & p4)
			{
				CommonUtility.ShowErrorCodeStringInfo(p5);
			}
			else if (!flag5 & p4)
			{
				CommonUtility.ShowErrorCodeStringInfo(p6);
			}
			return flag;
		}
		case GameFunctionType.GameFunctionType_GuildExpedition:
		case GameFunctionType.GameFunctionType_GuildEvent:
		case GameFunctionType.GameFunctionType_GuildMissionList:
			return IsHaveUnion(p4);
		case GameFunctionType.GameFunctionType_ItemDecompose:
		case GameFunctionType.GameFunctionType_ItemCompose:
		case GameFunctionType.GameFunctionType_SoulStoneSelect:
			return IsComposeUnlock(p2, p3, p4);
		case GameFunctionType.GameFunctionType_DelegateMission:
			if (p2 > 0 && Enum.IsDefined(typeof(DistrictType), p2))
			{
				bool flag = GameStaticVar.gamePlayer._0024lyD((DistrictType)p2);
				if (!flag & p4)
				{
					CommonUtility.ShowErrorCodeStringInfo(4209);
				}
				return flag;
			}
			return UIUtility.CheckFunctionOpen(p1, p4);
		case GameFunctionType.GameFunctionType_JiuruTower:
		{
			bool flag2 = JiuRuTowerUtil.IsJiuRuTowerOpen(p4);
			if (p2 > 0 && Enum.IsDefined(typeof(JiuruTowerType), p2))
			{
				bool flag3 = JiuRuTowerUtil.CanEnterTower((JiuruTowerType)p2);
				return flag2 & flag3;
			}
			return flag2;
		}
		case GameFunctionType.GameFunctionType_CatDiceTable:
			return RotaryTableUtils.IsFuncOpen(p4);
		case GameFunctionType.GameFunctionType_WorldMapFortuitous:
			return UIUtility.CheckFunctionOpen(p1, p4);
		case GameFunctionType.GameFunctionType_AppointGetItem:
			return AppointUtils.IsAppointUnitOpen(p2);
		default:
			if (storeId != StoreId.StoreId_None)
			{
				return IsStoreOpen(storeId, p4);
			}
			return UIUtility.CheckFunctionOpen(p1, p4);
		}
	}

	public static bool CanOpenJumpFunction(GameFunctionType p1, int p2 = 0, int p3 = 0, bool p4 = false)
	{
		StoreId storeId = GetStoreId(p1);
		if (!isJumpFunctionUnlock(p1, p2, p3, p4))
		{
			return false;
		}
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		switch (p1)
		{
		case GameFunctionType.GameFunctionType_Rift:
		{
			if (p2 == 0 && p3 == 0)
			{
				return true;
			}
			int p5 = 0;
			bool flag4 = RiftUtils.IsLevelCanFight(p3, out p5);
			if (p4 && !flag4)
			{
				CommonUtility.ShowErrorCodeStringInfo(p5);
			}
			return flag4;
		}
		case GameFunctionType.GameFunctionType_Arena:
		{
			if (projectUPlayerContext == null || projectUPlayerContext.GamePlayer == null)
			{
				return false;
			}
			bool flag = projectUPlayerContext.GamePlayer._0024iHD();
			if (flag & p4)
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_ArenaresultCanNotBattle);
			}
			bool flag2 = projectUPlayerContext.GamePlayer._0024JHD();
			if (flag2 & p4)
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_ArenaSeasonSettlement);
			}
			bool flag3 = UIUtility.CheckFunctionGMTClose(ClientFuncEntry.ClientFuncEntry_Arena, p4);
			if (!flag && !flag2)
			{
				return !flag3;
			}
			return false;
		}
		case GameFunctionType.GameFunctionType_Guild:
		case GameFunctionType.GameFunctionType_GuildExpedition:
		case GameFunctionType.GameFunctionType_GuildEvent:
		case GameFunctionType.GameFunctionType_GuildMissionList:
			return IsHaveUnion(p4);
		case GameFunctionType.GameFunctionType_Mozi:
		case GameFunctionType.GameFunctionType_MoziScenario:
		case GameFunctionType.GameFunctionType_MoziBoss:
			return MoziRoadUtils.IsActivityOpen((p2 <= 0) ? MoziRoadUITask.s_moziActivityId : p2, p4);
		case GameFunctionType.GameFunctionType_CatDiceTable:
			return RotaryTableUtils.CanEnterDice(p4);
		case GameFunctionType.GameFunctionType_CliqueChallenge:
			if (p2 == 0 && p3 == 0)
			{
				return JianghuPracticeUtil.IsFuncOpen(p4);
			}
			if (p2 != 0)
			{
				ConfigDataCliqueChallengeCliqueInfo configDataCliqueChallengeCliqueInfo = ConfigDataLoader.Instance.GetConfigDataCliqueChallengeCliqueInfo(p2);
				if (JianghuPracticeUtil.IsFuncOpen(p4) && configDataCliqueChallengeCliqueInfo != null)
				{
					return JianghuPracticeUtil.IsUIIndexUnlock(configDataCliqueChallengeCliqueInfo.UIIndex);
				}
				return false;
			}
			if (p3 != 0)
			{
				if (JianghuPracticeUtil.IsFuncOpen(p4))
				{
					return JianghuPracticeUtil.IsSweepTypeShow(p3);
				}
				return false;
			}
			return false;
		case GameFunctionType.GameFunctionType_None:
			if (p4)
			{
				TipWindowUITask.ShowTipWindow(ConfigDataUtils._0024thb(StringTableId.StringTableId_GuildNetworkTypeError));
			}
			return false;
		case GameFunctionType.GameFunctionType_AbysslChallenge:
			return SoulAbyssUITask.IsSoulAbyssLevelsOpen(p2, p4);
		case GameFunctionType.GameFunctionType_WorldMapFortuitous:
			return AdventureEventSweepUtils.isFuncOpen(p4);
		case GameFunctionType.GameFunctionType_SouShenPVPFast:
			return SouShenPvPUITask.IsPvPFuncOpen(p4);
		case GameFunctionType.GameFunctionType_Appoint:
			return UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_Appoint);
		case GameFunctionType.GameFunctionType_OldRegionBattle:
			if (!UIUtility.CheckFunctionGMTClose(ClientFuncEntry.ClientFuncEntry_OldRegion))
			{
				return UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_OldRegionBattle);
			}
			return false;
		case GameFunctionType.GameFunctionType_SouShenGuildHallBoss:
			return HallBossUITask.IsHallBossOpen(p1: true);
		case GameFunctionType.GameFunctionType_XiYouRogue:
			return UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_XiYouRogue);
		case GameFunctionType.GameFunctionType_XiYouBossChallenge:
			return XiYouGuardChallengeUITask.IsOpen(p1: true);
		case GameFunctionType.GameFunctionType_FengShen:
			return FengShenYanYiPlotUtil.IsActivityOpen(p4);
		case GameFunctionType.GameFunctionType_AbysslChallengeNewHard:
			return SoulAbyssNewHardUtil.IsFuncOpen(p1: true);
		case GameFunctionType.GameFunctionType_GDTribulation:
			return GDTribulationMainUtil.IsFuncOpen((p2 > 0) ? p2 : GDTribulationMainUtil.GetCurEntryId(), p4);
		case GameFunctionType.GameFunctionType_RelicBattle:
			return RelicBattleMainUtil.IsFuncOpen(p4);
		default:
			if (storeId != StoreId.StoreId_None)
			{
				return IsStoreOpen(storeId, p4);
			}
			return true;
		}
	}

	public static void JumpTo(JumpType p1, WindowJumpIntent p2 = null)
	{
		_ = p2?.m_prevIntent;
		string arg = ((p2 != null) ? p2.ToString() : string.Empty);
		Debug.Log($"WindowJump to {p1}, jumpIntent:{arg}");
		switch (p1)
		{
		case JumpType.Survey:
			if (Singleton<SDKProxy>.Instance.IsInit)
			{
				m_SDKWebJumpIntent = p2;
				int p8 = p2?.GetStructParam<int>(0) ?? 0;
				Singleton<EventManager>.Instance._0024zob<string>(EventID.SDK_QUESTION_SUCCESS, OnSuccessSurvey);
				Singleton<EventManager>.Instance._0024zob<string>(EventID.SDK_QUESTION_FAIL, OnFailSurvey);
				Singleton<EventManager>.Instance._0024Wob<string>(EventID.SDK_QUESTION_SUCCESS, OnSuccessSurvey);
				Singleton<EventManager>.Instance._0024Wob<string>(EventID.SDK_QUESTION_FAIL, OnFailSurvey);
				Singleton<SDKProxy>.Instance.WebInvestigation(p8);
			}
			else if (p2 != null && p2.m_onBack != null)
			{
				Debug.Log("OnSurvey SDK not Init");
				p2.m_onBack(p2, arg2: false);
			}
			break;
		case JumpType.WebAction:
			if (Singleton<SDKProxy>.Instance.IsInit)
			{
				m_SDKWebJumpIntent = p2;
				string p6 = ((p2 != null) ? p2.GetClassParam<string>(0) : "");
				string p7 = ((p2 != null) ? p2.GetClassParam<string>(1) : "");
				string text = ((p2 != null) ? p2.GetClassParam<string>(2) : "");
				if (string.IsNullOrEmpty(text))
				{
					text = "tag";
				}
				Singleton<SDKProxy>.Instance.WebAction(p6, p7, text);
			}
			else if (p2 != null && p2.m_onBack != null)
			{
				Debug.Log("OnSurvey SDK not Init");
				p2.m_onBack(p2, arg2: false);
			}
			break;
		case JumpType.WebActionCustom:
			if (Singleton<SDKProxy>.Instance.IsInit)
			{
				m_SDKWebJumpIntent = p2;
				string p3 = ((p2 != null) ? p2.GetClassParam<string>(0) : "");
				List<string> p4 = p2?.GetClassParam<List<string>>(1);
				List<string> p5 = p2?.GetClassParam<List<string>>(2);
				Singleton<SDKProxy>.Instance.WebAction(p3, p4, p5);
			}
			else if (p2 != null && p2.m_onBack != null)
			{
				Debug.Log("OnSurvey SDK not Init");
				p2.m_onBack(p2, arg2: false);
			}
			break;
		}
	}

	public static bool JumpTo(GameFunctionType p1, WindowJumpIntent p2 = null, bool p3 = false, Action p4 = null)
	{
		bool flag = true;
		bool flag2 = true;
		int p5 = p2?.GetStructParam<int>(0) ?? 0;
		int num = p2?.GetStructParam<int>(1) ?? 0;
		StoreId storeId = GetStoreId(p1);
		bool flag3 = CanOpenJumpFunction(p1, p5, num, p3);
		UIIntent prevIntent = p2?.m_prevIntent;
		string arg = ((p2 != null) ? p2.ToString() : string.Empty);
		Debug.Log($"WindowJump to {p1}, canOpen:{flag3}, jumpIntent:{arg}");
		if (!flag3)
		{
			return false;
		}
		switch (p1)
		{
		case GameFunctionType.GameFunctionType_Rift:
		{
			ItemGetApproachData p8 = p2?.GetClassParam<ItemGetApproachData>(2);
			if (p8 != null)
			{
				ConfigDataRiftChapterInfo configDataRiftChapterInfo = ConfigDataLoader.Instance.GetConfigDataRiftChapterInfo(p5);
				ConfigDataRiftSectionInfo configDataRiftSectionInfo = ConfigDataLoader.Instance.GetConfigDataRiftSectionInfo(num);
				JumpToRiftWithFade(prevIntent, configDataRiftChapterInfo, configDataRiftSectionInfo, p8);
				break;
			}
			if (p5 != 0 || num != 0)
			{
				JumpToRiftWithFade(prevIntent, p5, num);
				break;
			}
			int num2 = p2?.GetStructParam<int>(2) ?? 0;
			if (num2 > 0)
			{
				JumpToRiftWithBookId(prevIntent, num2);
			}
			else
			{
				JumpToRiftWithFade(prevIntent);
			}
			break;
		}
		case GameFunctionType.GameFunctionType_DelegateMission:
			CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
			{
				CommonUITask.Instance.HideFadeOutLoadingFadeIn();
				if (prevIntent != null)
				{
					UIManager.Instance.PauseUITask(prevIntent.TargetTaskName);
				}
				if (p5 > 0 && Enum.IsDefined(typeof(DistrictType), p5))
				{
					DelegateDispatchUITask.StartTask(prevIntent, (DistrictType)p5);
				}
				else
				{
					DelegateUITask.StartTask(prevIntent, null);
				}
			});
			break;
		case GameFunctionType.GameFunctionType_Raffle:
			JumpToRaffleWithFade(prevIntent, p5);
			break;
		case GameFunctionType.GameFunctionType_CreateLife:
			CreateLifeUITask.StartTask(prevIntent);
			break;
		case GameFunctionType.GameFunctionType_ExpInstance:
			ExpInstanceUITask.StartTask(prevIntent);
			break;
		case GameFunctionType.GameFunctionType_SpiritLight:
		{
			ItemGetApproachData p8 = p2?.GetClassParam<ItemGetApproachData>(2);
			SpiritLightUITask.StartTask(prevIntent, p5, p8);
			break;
		}
		case GameFunctionType.GameFunctionType_Arena:
			if (!ArenaHelper._0024Neb())
			{
				flag2 = false;
			}
			else
			{
				JumpToArenaWithFade(prevIntent);
			}
			break;
		case GameFunctionType.GameFunctionType_ItemDecompose:
		case GameFunctionType.GameFunctionType_ItemCompose:
		case GameFunctionType.GameFunctionType_SoulStoneSelect:
		{
			ComposeUIMode p6 = ComposeUIMode.SelectCard;
			if (Enum.IsDefined(typeof(ComposeUIMode), p5))
			{
				p6 = (ComposeUIMode)p5;
			}
			ComposeDisplayType p7 = ComposeDisplayType.Item;
			if (Enum.IsDefined(typeof(ComposeDisplayType), num))
			{
				p7 = (ComposeDisplayType)num;
			}
			ComposeUITask.StartTask(prevIntent, null, p6, p7);
			break;
		}
		case GameFunctionType.GameFunctionType_GuildEvent:
			JumpToGuildWithFade(prevIntent, GuildPipelineMask.ShowGuildDynamic);
			break;
		case GameFunctionType.GameFunctionType_Guild:
			JumpToGuildWithFade(prevIntent, GuildPipelineMask.UpdateLayer);
			break;
		case GameFunctionType.GameFunctionType_GuildExpedition:
			JumpToGuildWithFade(prevIntent, GuildPipelineMask.ShowGuildExpeditBG);
			break;
		case GameFunctionType.GameFunctionType_Mountain:
			CaveRaidSelectUITask.StartTask(prevIntent);
			break;
		case GameFunctionType.GameFunctionType_CharacterStargazingUI:
			JumpToDestinyWithFade(prevIntent);
			break;
		case GameFunctionType.GameFunctionType_WorldMapFortuitous:
			CommonUITask.Instance.EnterWorldMap(0, 0, p3: true, () =>
			{
				if (WorldMapTask.IsActive)
				{
					WorldMapUITask.Instance.ShowAdventureEvtList();
				}
			});
			break;
		case GameFunctionType.GameFunctionType_CharacterLevelUp:
			CharacterListUITask.ShowCharacterTaskWithFade(prevIntent);
			break;
		case GameFunctionType.GameFunctionType_Mozi:
			MoziRoadUITask.EnterMoziRoad(prevIntent, null, MoziRoadUITask.StartUIType.Default, p5);
			break;
		case GameFunctionType.GameFunctionType_MoziScenario:
			MoziRoadUITask.EnterMoziRoad(prevIntent, null, MoziRoadUITask.StartUIType.Story);
			break;
		case GameFunctionType.GameFunctionType_MoziBoss:
			MoziRoadUITask.EnterMoziRoad(prevIntent, null, MoziRoadUITask.StartUIType.Boss);
			break;
		case GameFunctionType.GameFunctionType_ArrestWarrant:
			ArrestWarrantUITask.StartTask(prevIntent);
			break;
		case GameFunctionType.GameFunctionType_JiuruTower:
			JiuRuTowerUITask.StartUITask(prevIntent, (JiuruTowerType)p5);
			break;
		case GameFunctionType.GameFunctionType_HomeCooking:
			CookingMiniGameEntryUITask.StartUITask(prevIntent, null);
			break;
		case GameFunctionType.GameFunctionType_HomeTravel:
			if (!TravelUITask.CheckOpen(p1: true))
			{
				flag2 = false;
			}
			else
			{
				TravelUITask.StartTask(prevIntent);
			}
			break;
		case GameFunctionType.GameFunctionType_HomePlant:
			FarmUITask.StartTask(prevIntent);
			break;
		case GameFunctionType.GameFunctionType_CatDiceTable:
			JumpToCatDiceTableWithFade(prevIntent);
			break;
		case GameFunctionType.GameFunctionType_OperationalActivity:
			OperateActivityUITask.StartTask(prevIntent);
			break;
		case GameFunctionType.GameFunctionType_WebActivityJump:
			WebInfoUIUtil.SetRedPoint();
			p2 = ((p2 != null) ? p2 : new WindowJumpIntent());
			p2.PushParam("userInfo");
			JumpTo(JumpType.WebAction, p2);
			break;
		case GameFunctionType.GameFunctionType_CliqueChallenge:
			if (p5 == 0 && num == 0)
			{
				JianghuPracticeMainUITask.StartUITask(prevIntent);
				break;
			}
			if (p5 != 0)
			{
				ConfigDataCliqueChallengeCliqueInfo configDataCliqueChallengeCliqueInfo = ConfigDataLoader.Instance.GetConfigDataCliqueChallengeCliqueInfo(p5);
				if (configDataCliqueChallengeCliqueInfo != null)
				{
					JianghuPracticeUtil.EnterStoryTask(configDataCliqueChallengeCliqueInfo.UIIndex, prevIntent, null, p5);
					break;
				}
			}
			if (num != 0)
			{
				ItemGetApproachData p9 = p2?.GetClassParam<ItemGetApproachData>(2);
				flag2 = JianghuPracticeUtil.EnterSweepTask(num, prevIntent, p9) != null;
			}
			else
			{
				flag2 = false;
			}
			break;
		case GameFunctionType.GameFunctionType_AbysslChallenge:
			JumpToSoulAbyss(prevIntent, p5);
			break;
		case GameFunctionType.GameFunctionType_FaBao:
			JumpToFabao(prevIntent);
			break;
		case GameFunctionType.GameFunctionType_TearlessGate:
			JumpToFlopGame(prevIntent, p5);
			break;
		case GameFunctionType.GameFunctionType_Uncharted:
			JumpToUnchart(prevIntent, p5);
			break;
		case GameFunctionType.GameFunctionType_YiJianLu:
			JumpToYiJianLu(prevIntent);
			break;
		case GameFunctionType.GameFunctionType_CharacterList:
			JumpToCharaterList(prevIntent);
			break;
		case GameFunctionType.GameFunctionType_InnerForce:
			JumpToInnerForce(prevIntent);
			break;
		case GameFunctionType.GameFunctionType_ExchangeStore:
		{
			if (p5 <= 0)
			{
				break;
			}
			int? recycleStoreInstanceId = ConfigDataExchangeStoreHelper.GetRecycleStoreInstanceId(p5);
			ExchangeStore exchangeStore = (recycleStoreInstanceId.HasValue ? GameStaticVar.gamePlayer._0024Axd(recycleStoreInstanceId.Value) : null);
			if (exchangeStore == null)
			{
				flag2 = false;
			}
			else if (exchangeStore.Conf.StoreID == StoreId.StoreId_DiceTable)
			{
				ILBOperationalActivityBase activityInfo = OperateActivityUIUtil.GetActivityInfo(exchangeStore.Conf.ActivityID);
				if (activityInfo == null || !OperateActivityUIUtil.IsActivityOpen(activityInfo))
				{
					flag2 = false;
				}
				else
				{
					RotaryTableUtils.StartUITaskWithOpenShop(prevIntent);
				}
			}
			else
			{
				ActivityStoreExchangeUITask.StartTask(recycleStoreInstanceId.Value, prevIntent);
			}
			break;
		}
		case GameFunctionType.GameFunctionType_SouShenAchievement:
			SouShenAchievementUITask.StartUITask(prevIntent, (SouShenAchieveType)p5, num);
			break;
		case GameFunctionType.GameFunctionType_SouShenRoll:
			SouShenDrawCardUITask.StartTask();
			break;
		case GameFunctionType.GameFunctionType_SouShenMentorVolume:
			MentorVolumeUITask.StartUITask(prevIntent, p5);
			break;
		case GameFunctionType.GameFunctionType_SouShenPVPFast:
			SouShenPvPUITask.StartUITask(prevIntent);
			break;
		case GameFunctionType.GameFunctionType_OldRegionBattle:
			OldRegionUITask.StartUITask(prevIntent);
			break;
		case GameFunctionType.GameFunctionType_SouShenGuildHallBoss:
			HallBossUITask.StartUITask(prevIntent);
			break;
		case GameFunctionType.GameFunctionType_XiYouRogue:
			XiYouRogueEnterUITask.StartRogue(prevIntent);
			break;
		case GameFunctionType.GameFunctionType_XiYouBossChallenge:
			XiYouGuardChallengeUITask.StartUITask(prevIntent);
			break;
		case GameFunctionType.GameFunctionType_Appoint:
			AppointUtils.EnterAppointUI(prevIntent);
			break;
		case GameFunctionType.GameFunctionType_AppointGetItem:
			AppointUtils.EnterAppointInfoUI(prevIntent, p5);
			break;
		case GameFunctionType.GameFunctionType_AbysslChallengeNewHard:
		{
			AbyssChallengeRoundInfo abyssChallengeRoundInfo = GameStaticVar.gamePlayer._0024EhD();
			flag2 = SoulAbyssNewHardUITask.StartUITask(prevIntent, (p5 == 0) ? abyssChallengeRoundInfo._0024Geb().ID : abyssChallengeRoundInfo._0024geb().ID) != null;
			break;
		}
		case GameFunctionType.GameFunctionType_SelectWishJewelry:
			flag2 = WishJewelryUITask.StartUITask(prevIntent) != null;
			break;
		case GameFunctionType.GameFunctionType_GDTribulation:
			flag2 = GDTribulationMainUtil.StartMainUITaskCheckDialog(prevIntent, (p5 <= 0) ? GDTribulationMainUtil.GetCurEntryId() : p5);
			break;
		case GameFunctionType.GameFunctionType_RelicBattle:
			flag2 = RelicBattleMainUITask.StartUITask(prevIntent, RelicBattleMainUtil.GetCurEntryId()) != null;
			break;
		case GameFunctionType.GameFunctionType_TianDiCollect_XunTianJi:
			flag2 = XunTianJiEnterUITask.IsOpen(p1: true) && XunTianJiEnterUITask.StartUITask(prevIntent) != null;
			break;
		case GameFunctionType.GameFunctionType_TianDiCollect_GodDemonStory:
			flag2 = ShenMoBookEntryUITask.IsOpen(p1: true) && ShenMoBookEntryUITask.StartUITask(prevIntent) != null;
			break;
		case GameFunctionType.GameFunctionType_WorldMapChapter:
			flag2 = GotoWorldMapChapter(p2);
			break;
		case GameFunctionType.GameFunctionType_UnrealSea:
			flag2 = JumpToUnrealSea(prevIntent, p5);
			break;
		case GameFunctionType.GameFunctionType_ULRBox:
			flag2 = GotoULRBox(prevIntent, p5);
			break;
		case GameFunctionType.GameFunctionType_SouShenEntry:
			flag2 = GotoSouShen(prevIntent);
			break;
		case GameFunctionType.GameFunctionType_QianNv:
			flag2 = JumpToQianNv(prevIntent);
			break;
		case GameFunctionType.GameFunctionType_GreenSnake:
			flag2 = OnQingSheCb(prevIntent);
			break;
		case GameFunctionType.GameFunctionType_BaoQingTian:
			flag2 = OperateActivityUIUtil.JumpToBaoQingTian(prevIntent);
			break;
		case GameFunctionType.GameFunctionType_DunHuang:
			flag2 = JumpToDunHuang(prevIntent);
			break;
		case GameFunctionType.GameFunctionType_Friend:
			flag2 = FriendUITask.StartTask(prevIntent, null) != null;
			break;
		case GameFunctionType.GameFunctionType_OldWorldClassic:
		case GameFunctionType.GameFunctionType_OldWorldClassicTruly:
			flag2 = OldWorldClassicMainUITask.StartTask(prevIntent) != null;
			break;
		case GameFunctionType.GameFunctionType_Xiyou:
			OperateActivityUIUtil.JumpToXiYou(prevIntent);
			break;
		case GameFunctionType.GameFunctionType_FengShen:
			OperateActivityUIUtil.JumpToFengShenStoryMain(prevIntent);
			break;
		default:
			if (storeId != StoreId.StoreId_None)
			{
				flag2 = JumpToStore(storeId, p5, prevIntent, p3);
				break;
			}
			TipWindowUITask.ShowTipWindow("Error in WindowJump.JumpTo");
			flag2 = false;
			break;
		}
		if (flag2 & flag)
		{
			p4?.Invoke();
		}
		return flag2;
	}

	public static bool GotoWorldMapChapter(WindowJumpIntent p1)
	{
		Action action = () =>
		{
			if (WorldMapTask.Instance() != null)
			{
				int num = GameStaticVar.gamePlayer._0024MED();
				GameStaticVar.gamePlayer._0024NED();
				bool flag2 = GameStaticVar.gamePlayer._0024fXD(ConfigDataUtils._0024Uhb(ConfigableConstId.ConfigableConstId_MirrorWayPointEventId1));
				bool flag3 = GameStaticVar.gamePlayer._0024fXD(ConfigDataUtils._0024Uhb(ConfigableConstId.ConfigableConstId_MirrorWayPointEventId2));
				bool flag4 = GameStaticVar.gamePlayer._0024eMD(30);
				bool flag5 = GameStaticVar.gamePlayer._0024fXD(ConfigDataUtils._0024Uhb(ConfigableConstId.ConfigableConstId_Mirror2WayPointEventId1));
				bool flag6 = GameStaticVar.gamePlayer._0024fXD(ConfigDataUtils._0024Uhb(ConfigableConstId.ConfigableConstId_Mirror2WayPointEventId2));
				if (num <= 0)
				{
					if (!flag2 || !flag3)
					{
						CurScenarioInternal(ConfigDataUtils._0024Uhb(ConfigableConstId.ConfigableConstId_MirrorWayPointId));
					}
					else if (flag4 && (!flag5 || !flag6))
					{
						CurScenarioInternal(ConfigDataUtils._0024Uhb(ConfigableConstId.ConfigableConstId_Mirror2WayPointId));
					}
					else
					{
						TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_EventReviewTip4);
					}
				}
				else
				{
					CurScenarioInternal(num);
				}
			}
		};
		ConfigDataWorldMapInfo curMapInfo = WorldMapUtil.GetCurMapInfo();
		bool flag = curMapInfo != null && WorldMapUtil.IsWorldMapByType(curMapInfo.Type);
		if (WorldMapTask.IsActive & flag)
		{
			if (WorldMapUITask.Instance != null && WorldMapUITask.Instance.State != Task.TaskState.Running)
			{
				WorldMapTask.Instance().StartWorldMapUITask();
			}
			action();
		}
		else
		{
			CommonUITask.Instance.EnterWorldMap(0, 0, p3: true, action);
		}
		return true;
	}

	private static void CurScenarioInternal(int p1)
	{
		WayPointInfo p2 = GameStaticVar.gamePlayer._0024eXD(p1);
		if (WorldMapUtil.GetWorldMapIdByWayPointId(p1) == GameStaticVar.gamePlayer._0024mED())
		{
			Singleton<EventManager>.Instance._0024BOb(EventID.WolrdMap_OnRoadPointClick, p2);
			return;
		}
		int worldMapIdByWayPointId = WorldMapUtil.GetWorldMapIdByWayPointId(p1);
		WorldMapTask.Instance().ChangeWorldMap(worldMapIdByWayPointId, WorldMapPipeType.MapChange, p1);
	}

	private static bool GotoULRBox(UIIntent p1, int p2)
	{
		ULRBoxInfo info = ULRCollectUtils.GetBoxInfoById(p2);
		if (info == null)
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_ULRSoundDiscLockTip);
			return false;
		}
		CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
		{
			ULRCollectMainUITask.StartUITask(info, p1, () =>
			{
				UIUtility.UITaskLoadAllResCompleted(typeof(ULRCollectMainUITask));
			}, (bool flag) =>
			{
				if (flag)
				{
					Singleton<EventManager>.Instance._0024cOb(EventID.ULR_Type_Click, ULRBoxPosIndex.ULRBoxPosIndex_HeroDisplay, 0);
				}
			});
		});
		return true;
	}

	private static bool GotoSouShen(UIIntent p1)
	{
		if (!UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_SouShenEntry))
		{
			return false;
		}
		CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
		{
			SouShenEntryUITask.StartUITask(p1);
			CommonUITask.Instance.HideFadeOutLoadingFadeIn();
		});
		return true;
	}

	public static bool JumpToQianNv(UIIntent p1)
	{
		if (!UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_QianNv))
		{
			return false;
		}
		ILBOperationalActivityBase activityInfo = OperateActivityUIUtil.GetActivityInfo(OperationalActivityType.OperationalActivityType_QianNv);
		if (activityInfo == null)
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_ActivityNotOpen);
			return false;
		}
		CommonUITask.Instance.EnterActivityCamp(activityInfo._0024eke(), null, p1);
		return true;
	}

	public static bool OnQingSheCb(UIIntent p1)
	{
		if (GreenSnakeUtils.IsActivityEnd(p1: true))
		{
			return false;
		}
		CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
		{
			GreenSnakeEntryUITask.StartTask(p1, () =>
			{
				UIUtility.UITaskLoadAllResCompleted(typeof(GreenSnakeEntryUITask));
			});
		});
		return true;
	}

	public static bool JumpToUnrealSea(UIIntent p1, int p2)
	{
		ConfigDataUnrealSeaSetting configDataUnrealSeaSetting = ConfigDataLoader.Instance.GetConfigDataUnrealSeaSetting(p2);
		if (configDataUnrealSeaSetting == null)
		{
			return false;
		}
		ILBOperationalActivityBase iLBOperationalActivityBase = GameStaticVar.gamePlayer._0024XZD(configDataUnrealSeaSetting.ActivityID);
		if (iLBOperationalActivityBase == null)
		{
			int unrealSeaSettingIdByActivityId = ULRCollectLevelUtils.GetUnrealSeaSettingIdByActivityId(configDataUnrealSeaSetting.ActivityID);
			if (ConfigDataLoader.Instance.GetConfigDataTianDiCollectGodDemonStoryInfo(unrealSeaSettingIdByActivityId) != null)
			{
				UnRealSeaUtil.JumpUnrealSeaWithPermanentActivity(configDataUnrealSeaSetting.ActivityID, p1);
				return true;
			}
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_ActivityNotOpen);
			Debug.LogWarning($"ActivityNotOpen {configDataUnrealSeaSetting.ActivityID}");
			return false;
		}
		return OperateActivityUIUtil.JumpToUnrealSea(iLBOperationalActivityBase, p1, null);
	}

	public static bool JumpToDunHuang(UIIntent p1)
	{
		if (!DunHuangHelper.IsActivityOpen(p1: true))
		{
			return false;
		}
		return DunHuangMainUITask.StartUITask(p1) != null;
	}

	private static int GetWayPointIdByEventId(int p1)
	{
		return ConfigDataLoader.Instance.GetConfigDataWayPointEventInfo(p1)?.GetWayPointId() ?? 0;
	}

	public static bool IsHaveUnion(bool p1 = true)
	{
		bool flag = GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext && projectUPlayerContext.GamePlayer._0024szD();
		bool flag2 = GuildUITask.CanOpenGuildPage(GuildPipelineMask.UpdateLayer, p1);
		if ((flag2 && !flag) & p1)
		{
			TipWindowUITask.ShowTipWindow(ConfigDataUtils._0024thb(StringTableId.StringTableId_NeedJoinGuild));
		}
		return flag2 & flag;
	}

	public static bool IsComposeUnlock(int p1, int p2, bool p3 = true)
	{
		ComposeUIMode composeUIMode = ComposeUIMode.SelectCard;
		if (Enum.IsDefined(typeof(ComposeUIMode), p1))
		{
			composeUIMode = (ComposeUIMode)p1;
		}
		ComposeDisplayType composeDisplayType = ComposeDisplayType.Item;
		if (Enum.IsDefined(typeof(ComposeDisplayType), p2))
		{
			composeDisplayType = (ComposeDisplayType)p2;
		}
		bool flag = true;
		switch (composeUIMode)
		{
		case ComposeUIMode.Compose:
			flag &= UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_ItemCompose, p3);
			break;
		case ComposeUIMode.DeCompose:
			flag &= UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_ItemDecompose, p3);
			break;
		case ComposeUIMode.SelectCard:
			flag &= UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_SoulStoneSelect, p3);
			break;
		}
		switch (composeDisplayType)
		{
		case ComposeDisplayType.Item:
			flag &= UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_ItemDecompose, p3);
			break;
		case ComposeDisplayType.EnchantmentScroll:
			flag &= UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_ItemDecomposeEnchantment, p3);
			break;
		case ComposeDisplayType.Special:
			flag &= UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_ItemComposeSpecial, p3);
			break;
		case ComposeDisplayType.Weapon:
			flag &= UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_ItemComposeWeaponAtlas, p3);
			break;
		case ComposeDisplayType.Enchant:
			flag &= UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_ItemComposeEnchantment, p3);
			break;
		}
		return flag;
	}

	public static bool IsStoreOpen(StoreId p1, bool p2, int p3 = 0)
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return false;
		}
		int p4 = 0;
		if (!projectUPlayerContext.GamePlayer._0024dVD(GameFunctionType.GameFunctionType_FixedStore, out p4))
		{
			if (p2)
			{
				CommonUtility.ShoGameFunctionOpenMessage(GameFunctionType.GameFunctionType_FixedStore);
			}
			return false;
		}
		if (!StoreUITask.IsStoreUnlock(p1, p2))
		{
			return false;
		}
		if (UIUtility.CheckFunctionGMTClose(ClientFuncEntry.ClientFuncEntry_Shop, p2))
		{
			return false;
		}
		bool flag = true;
		if (p3 > 0)
		{
			flag = StoreUITask.GoodShowInStore(p1, p3);
		}
		if (!flag & p2)
		{
			CommonUtility.ShowErrorCodeStringInfo(5005);
		}
		return flag;
	}

	public static StoreId GetStoreId(GameFunctionType p1)
	{
		StoreId result = StoreId.StoreId_None;
		switch (p1)
		{
		case GameFunctionType.GameFunctionType_FriendshipShop:
			result = StoreId.StoreId_Friendship;
			break;
		case GameFunctionType.GameFunctionType_HonorShop:
			result = StoreId.StoreId_Honor;
			break;
		case GameFunctionType.GameFunctionType_PrestigeShop:
			result = StoreId.StoreId_PrestigeShop;
			break;
		case GameFunctionType.GameFunctionType_GuildShop:
			result = StoreId.StoreId_Union;
			break;
		case GameFunctionType.GameFunctionType_DewShop:
			result = StoreId.StoreId_Equipment;
			break;
		case GameFunctionType.GameFunctionType_MonthCard:
			result = StoreId.StoreId_Privilege;
			break;
		case GameFunctionType.GameFunctionType_RMBGift:
			result = StoreId.StoreId_SpGift;
			break;
		case GameFunctionType.GameFunctionType_RechargeStore:
			result = StoreId.StoreId_Recharge;
			break;
		case GameFunctionType.GameFunctionType_LevelGift:
			result = StoreId.StoreId_LevelGift;
			break;
		case GameFunctionType.GameFunctionType_NewPlayerLimitGift:
			result = StoreId.StoreId_NewPlayerLimitGift;
			break;
		case GameFunctionType.GameFunctionType_OldWorldClassicShop:
			result = StoreId.StoreId_OldWorldClassic;
			break;
		}
		return result;
	}

	public static bool JumpToStore(StoreId p1, int p2 = 0, UIIntent p3 = null, bool p4 = true, int p5 = -1, int p6 = -1, int p7 = -1)
	{
		bool flag = IsStoreOpen(p1, p4);
		Debug.Log($"WindowJump to store {p1}, goodId:{p2}, bopen:{flag}");
		if (!flag)
		{
			return false;
		}
		if (p1 == StoreId.StoreId_OldRegionDiTing || p1 == StoreId.StoreId_DustOfTime)
		{
			if (p3 is UIIntentReturnable { TargetTaskName: "CommonActivityStoreUITask" } uIIntentReturnable)
			{
				object obj;
				if (uIIntentReturnable != null)
				{
					UIIntentReturnable uIIntentReturnable2 = uIIntentReturnable;
					obj = uIIntentReturnable2.PrevTaskIntent;
				}
				else
				{
					obj = null;
				}
				p3 = (UIIntent)obj;
			}
			CommonActivityStoreUITask.StartUITask(p3, p1, (bool flag2) =>
			{
				if (flag2 && p3 != null)
				{
					UIManager.Instance.PauseUITask(p3.TargetTaskName);
				}
			});
		}
		else
		{
			CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
			{
				if (p3 != null)
				{
					UIManager.Instance.PauseUITask(p3.TargetTaskName);
				}
				Action p8 = () =>
				{
					UIUtility.UITaskLoadAllResCompleted(typeof(StoreUITask));
				};
				StoreUITask.StartUITask(p1, p2, p8, p3, p5, p6, p7);
			}, FadeStyle.Black, 0f);
		}
		return true;
	}

	private static void OnSuccessSurvey(string p1)
	{
		Singleton<EventManager>.Instance._0024zob<string>(EventID.SDK_QUESTION_SUCCESS, OnSuccessSurvey);
		Singleton<EventManager>.Instance._0024zob<string>(EventID.SDK_QUESTION_FAIL, OnFailSurvey);
		Debug.Log($"OnSuccessSurvey result:{p1}");
		if (m_SDKWebJumpIntent != null && m_SDKWebJumpIntent.m_onBack != null)
		{
			Action<WindowJumpIntent, bool> onBack = m_SDKWebJumpIntent.m_onBack;
			m_SDKWebJumpIntent.m_onBack = null;
			onBack(m_SDKWebJumpIntent, arg2: true);
		}
	}

	private static void OnFailSurvey(string p1)
	{
		Singleton<EventManager>.Instance._0024zob<string>(EventID.SDK_QUESTION_SUCCESS, OnSuccessSurvey);
		Singleton<EventManager>.Instance._0024zob<string>(EventID.SDK_QUESTION_FAIL, OnFailSurvey);
		Debug.Log($"OnFailSurvey result:{p1}");
		if (m_SDKWebJumpIntent != null && m_SDKWebJumpIntent.m_onBack != null)
		{
			Action<WindowJumpIntent, bool> onBack = m_SDKWebJumpIntent.m_onBack;
			m_SDKWebJumpIntent.m_onBack = null;
			onBack(m_SDKWebJumpIntent, arg2: false);
		}
	}

	public static bool CanJumpToMission(MissionCompleteCondInfo p1)
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return false;
		}
		int p2 = 0;
		switch (p1.CondType)
		{
		case MissionCompleteCondType.MissionCompleteCondType_PlayerLevel:
			return true;
		case MissionCompleteCondType.MissionCompleteCondType_WayPointEventFortuitousTimes:
		case MissionCompleteCondType.MissionCompleteCondType_AccWayPointEventFortuitousTimes:
		case MissionCompleteCondType.MissionCompleteCondType_CompletedDangerFortuitousNum:
			if (!projectUPlayerContext.GamePlayer._0024dVD(GameFunctionType.GameFunctionType_WorldMapFortuitous, out p2))
			{
				CommonUtility.ShoGameFunctionOpenMessage(GameFunctionType.GameFunctionType_WorldMapFortuitous);
				return false;
			}
			if (CampMapTask.IsActive && !CampMapTask.Instance.CheckCanLeaveCamp())
			{
				return false;
			}
			return true;
		case MissionCompleteCondType.MissionCompleteCondType_CompleteWayPointEvent:
		{
			int p4 = p1.P1;
			if (CampMapTask.IsActive && !CampMapTask.Instance.CheckCanLeaveCamp())
			{
				return false;
			}
			bool flag = projectUPlayerContext.GamePlayer._0024EXD(p4, out p2);
			if (!flag)
			{
				CommonUtility.ShowErrorCodeStringInfo(p2);
			}
			return flag;
		}
		case MissionCompleteCondType.MissionCompleteCondType_CompleteRiftSection:
			return CanOpenJumpFunction(GameFunctionType.GameFunctionType_Rift, 0, p1.P1, p4: true);
		case MissionCompleteCondType.MissionCompleteCondType_RiftWinTimes:
		case MissionCompleteCondType.MissionCompleteCondType_AccRiftWinTimes:
		case MissionCompleteCondType.MissionCompleteCondType_RiftChapterStarNums:
			return CanOpenJumpFunction(GameFunctionType.GameFunctionType_Rift, 0, 0, p4: true);
		case MissionCompleteCondType.MissionCompleteCondType_SelectCard:
		case MissionCompleteCondType.MissionCompleteCondType_AccSelectCard:
		case MissionCompleteCondType.MissionCompleteCondType_AccSelectCardRatiyCharacter:
		case MissionCompleteCondType.MissionCompleteCondType_CharacterStarNums:
		case MissionCompleteCondType.MissionCompleteCondType_CharacterNums:
		case MissionCompleteCondType.MissionCompleteCondType_CharacterRatiyNums:
		case MissionCompleteCondType.MissionCompleteCondType_CharacterRatiyCareerNums:
		case MissionCompleteCondType.MissionCompleteCondType_CharacterStarRirityNums:
			if (!projectUPlayerContext.GamePlayer._0024dVD(GameFunctionType.GameFunctionType_CharacterSelect, out p2))
			{
				CommonUtility.ShoGameFunctionOpenMessage(GameFunctionType.GameFunctionType_CharacterSelect);
				return false;
			}
			return true;
		case MissionCompleteCondType.MissionCompleteCondType_ConsumeCrystal:
		case MissionCompleteCondType.MissionCompleteCondType_ConsumeGold:
		case MissionCompleteCondType.MissionCompleteCondType_AccConsumeCrystal:
		case MissionCompleteCondType.MissionCompleteCondType_AccConsumeGold:
			return IsStoreOpen(StoreId.StoreId_OldWorldClassic, p2: true);
		case MissionCompleteCondType.MissionCompleteCondType_Recharge:
			return IsStoreOpen(StoreId.StoreId_Recharge, p2: true);
		case MissionCompleteCondType.MissionCompleteCondType_InMonthCardValid:
			return IsStoreOpen(StoreId.StoreId_Privilege, p2: true);
		case MissionCompleteCondType.MissionCompleteCondType_BuyItemFromFixedStore:
		{
			StoreId p3 = StoreId.StoreId_OldWorldClassic;
			if (Enum.IsDefined(typeof(StoreId), p1.P1))
			{
				p3 = (StoreId)p1.P1;
			}
			return IsStoreOpen(p3, p2: true);
		}
		case MissionCompleteCondType.MissionCompleteCondType_ConsumeEnergy:
		case MissionCompleteCondType.MissionCompleteCondType_AccConsumeEnergy:
			return CanOpenJumpFunction(GameFunctionType.GameFunctionType_Rift, 0, 0, p4: true);
		case MissionCompleteCondType.MissionCompleteCondType_CrystalBuyEngeryTimes:
			return true;
		case MissionCompleteCondType.MissionCompleteCondType_CharacterLearnSkill:
			return true;
		case MissionCompleteCondType.MissionCompleteCondType_CharacterLevel:
			return true;
		case MissionCompleteCondType.MissionCompleteCondType_CharacterLevelNums:
		case MissionCompleteCondType.MissionCompleteCondType_CharacterEquipSectionNums:
		case MissionCompleteCondType.MissionCompleteCondType_CharacterUseAddExpItem:
		case MissionCompleteCondType.MissionCompleteCondType_AccCharacterUseAddExpItem:
		case MissionCompleteCondType.MissionCompleteCondType_ResetSkillNums:
			return true;
		case MissionCompleteCondType.MissionCompleteCondType_CharacterEquipEnchantmentTimes:
			if (!projectUPlayerContext.GamePlayer._0024dVD(GameFunctionType.GameFunctionType_EquipEnhantment, out p2))
			{
				CommonUtility.ShoGameFunctionOpenMessage(GameFunctionType.GameFunctionType_EquipEnhantment);
				return false;
			}
			return true;
		case MissionCompleteCondType.MissionCompleteCondType_CharacterEquipEnhanceTimes:
		case MissionCompleteCondType.MissionCompleteCondType_CharacterEquipEnchantment:
			if (!projectUPlayerContext.GamePlayer._0024dVD(GameFunctionType.GameFunctionType_EquipEnhance, out p2))
			{
				CommonUtility.ShoGameFunctionOpenMessage(GameFunctionType.GameFunctionType_EquipEnhance);
				return false;
			}
			return true;
		case MissionCompleteCondType.MissionCompleteCondType_CharacterWeaponGrade:
		case MissionCompleteCondType.MissionCompleteCondType_CharacterWeaponLevelNums:
		case MissionCompleteCondType.MissionCompleteCondType_CharacterWeaponGradeNums:
		case MissionCompleteCondType.MissionCompleteCondType_CharacterWeaponEnhanceNum:
			if (!projectUPlayerContext.GamePlayer._0024dVD(GameFunctionType.GameFunctionType_WeaponEnhance, out p2))
			{
				CommonUtility.ShoGameFunctionOpenMessage(GameFunctionType.GameFunctionType_WeaponEnhance);
				return false;
			}
			return true;
		case MissionCompleteCondType.MissionCompleteCondType_CharacterInnerMaxGradeNums:
		case MissionCompleteCondType.MissionCompleteCondType_CharacterInnerGradeNums:
		case MissionCompleteCondType.MissionCompleteCondType_CharacterInnerGrade:
		case MissionCompleteCondType.MissionCompleteCondType_CharacterInnerLevelTimes:
			if (!projectUPlayerContext.GamePlayer._0024dVD(GameFunctionType.GameFunctionType_InnerPower, out p2))
			{
				CommonUtility.ShoGameFunctionOpenMessage(GameFunctionType.GameFunctionType_InnerPower);
				return false;
			}
			return true;
		case MissionCompleteCondType.MissionCompleteCondType_CharacterStargazingNums:
		case MissionCompleteCondType.MissionCompleteCondType_CharacterStargazingLevelUpTimes:
		case MissionCompleteCondType.MissionCompleteCondType_CharacterStargazingTotalLevelNums:
		case MissionCompleteCondType.MissionCompleteCondType_CharacterAchievementPointsNums:
		case MissionCompleteCondType.MissionCompleteCondType_GetFootprint:
			if (!projectUPlayerContext.GamePlayer._0024dVD(GameFunctionType.GameFunctionType_CharacterStargazingUI, out p2))
			{
				CommonUtility.ShoGameFunctionOpenMessage(GameFunctionType.GameFunctionType_CharacterStargazingUI);
				return false;
			}
			return true;
		case MissionCompleteCondType.MissionCompleteCondType_AccCharacterJoinBattle:
			return true;
		case MissionCompleteCondType.MissionCompleteCondType_FriendInviteNums:
		case MissionCompleteCondType.MissionCompleteCondType_AccFriendInviteNums:
		case MissionCompleteCondType.MissionCompleteCondType_FriendNums:
			if (!projectUPlayerContext.GamePlayer._0024dVD(GameFunctionType.GameFunctionType_Friend, out p2))
			{
				CommonUtility.ShoGameFunctionOpenMessage(GameFunctionType.GameFunctionType_Friend);
				return false;
			}
			if (UIUtility.CheckFunctionGMTClose(ClientFuncEntry.ClientFuncEntry_Friend))
			{
				return false;
			}
			return true;
		case MissionCompleteCondType.MissionCompleteCondType_ArenaWinTimes:
		case MissionCompleteCondType.MissionCompleteCondType_AccArenaWinTimes:
		case MissionCompleteCondType.MissionCompleteCondType_AccArenaConsecutiveWin:
		case MissionCompleteCondType.MissionCompleteCondType_ArenaTimes:
		case MissionCompleteCondType.MissionCompleteCondType_AccArenaTimes:
		case MissionCompleteCondType.MissionCompleteCondType_ArenaChallengeMysteryNums:
		case MissionCompleteCondType.MissionCompleteCondType_ArenaPoints:
			if (!ArenaHelper._0024Neb())
			{
				return false;
			}
			return true;
		case MissionCompleteCondType.MissionCompleteCondType_CompleteAllDailyMission:
		case MissionCompleteCondType.MissionCompleteCondType_CompleteMission:
		case MissionCompleteCondType.MissionCompleteCondType_CompleteAllDailyMissionNum:
		case MissionCompleteCondType.MissionCompleteCondType_CompleteMissionNumWhenWaitConfirm:
			return true;
		case MissionCompleteCondType.MissionCompleteCondType_CompleteDelegateMission:
		case MissionCompleteCondType.MissionCompleteCondType_CompleteDelegateMissionNums:
		case MissionCompleteCondType.MissionCompleteCondType_AccCompleteDelegateMissionNums:
		case MissionCompleteCondType.MissionCompleteCondType_CompleteQualityDelegateMissionNums:
		case MissionCompleteCondType.MissionCompleteCondType_AccCompleteQualityDelegateMissionNums:
		case MissionCompleteCondType.MissionCompleteCondType_DistrictPrestigeLevel:
			if (!projectUPlayerContext.GamePlayer._0024dVD(GameFunctionType.GameFunctionType_DelegateMission, out p2))
			{
				CommonUtility.ShoGameFunctionOpenMessage(GameFunctionType.GameFunctionType_DelegateMission);
				return false;
			}
			return true;
		case MissionCompleteCondType.MissionCompleteCondType_CompleteSecretsSection:
		case MissionCompleteCondType.MissionCompleteCondType_SecretsVictoryTimes:
			switch ((SecretsCopyType)p1.P1)
			{
			case SecretsCopyType.SecretsCopyType_CreateLife:
				if (!projectUPlayerContext.GamePlayer._0024dVD(GameFunctionType.GameFunctionType_CreateLife, out p2))
				{
					CommonUtility.ShoGameFunctionOpenMessage(GameFunctionType.GameFunctionType_CreateLife);
					return false;
				}
				return true;
			case SecretsCopyType.SecretsCopyType_ExpInstance:
				if (!projectUPlayerContext.GamePlayer._0024dVD(GameFunctionType.GameFunctionType_ExpInstance, out p2))
				{
					CommonUtility.ShoGameFunctionOpenMessage(GameFunctionType.GameFunctionType_ExpInstance);
					return false;
				}
				return true;
			case SecretsCopyType.SecretsCopyType_ArrestWarrant:
				if (!projectUPlayerContext.GamePlayer._0024dVD(GameFunctionType.GameFunctionType_ArrestWarrant, out p2))
				{
					CommonUtility.ShoGameFunctionOpenMessage(GameFunctionType.GameFunctionType_ArrestWarrant);
					return false;
				}
				return true;
			case SecretsCopyType.SecretsCopyType_SpiritLight:
				if (!projectUPlayerContext.GamePlayer._0024dVD(GameFunctionType.GameFunctionType_SpiritLight, out p2))
				{
					CommonUtility.ShoGameFunctionOpenMessage(GameFunctionType.GameFunctionType_SpiritLight);
					return false;
				}
				return true;
			default:
				return false;
			}
		case MissionCompleteCondType.MissionCompleteCondType_CompleteSpiritLvSections:
		case MissionCompleteCondType.MissionCompleteCondType_BattleWithTeamNum:
			if (!projectUPlayerContext.GamePlayer._0024dVD(GameFunctionType.GameFunctionType_SpiritLight, out p2))
			{
				CommonUtility.ShoGameFunctionOpenMessage(GameFunctionType.GameFunctionType_SpiritLight);
				return false;
			}
			return true;
		case MissionCompleteCondType.MissionCompleteCondType_CompleteCreateLifeLvSections:
			if (!projectUPlayerContext.GamePlayer._0024dVD(GameFunctionType.GameFunctionType_CreateLife, out p2))
			{
				CommonUtility.ShoGameFunctionOpenMessage(GameFunctionType.GameFunctionType_CreateLife);
				return false;
			}
			return true;
		case MissionCompleteCondType.MissionCompleteCondType_AccArrestWarrantDefeatNums:
			if (!projectUPlayerContext.GamePlayer._0024dVD(GameFunctionType.GameFunctionType_ArrestWarrant, out p2))
			{
				CommonUtility.ShoGameFunctionOpenMessage(GameFunctionType.GameFunctionType_ArrestWarrant);
				return false;
			}
			return true;
		case MissionCompleteCondType.MissionCompleteCondType_SelectRecipeNums:
		case MissionCompleteCondType.MissionCompleteCondType_AccSelectRecipeNums:
			if (!projectUPlayerContext.GamePlayer._0024dVD(GameFunctionType.GameFunctionType_ItemDecompose, out p2))
			{
				CommonUtility.ShoGameFunctionOpenMessage(GameFunctionType.GameFunctionType_SoulStoneSelect);
				return false;
			}
			return true;
		case MissionCompleteCondType.MissionCompleteCondType_ComposeItemNums:
		case MissionCompleteCondType.MissionCompleteCondType_AccComposeItemNums:
			if (!projectUPlayerContext.GamePlayer._0024dVD(GameFunctionType.GameFunctionType_ItemCompose, out p2))
			{
				CommonUtility.ShoGameFunctionOpenMessage(GameFunctionType.GameFunctionType_ItemCompose);
				return false;
			}
			return true;
		case MissionCompleteCondType.MissionCompleteCondType_AccDecomposeItemHeavenDustCount:
			if (!projectUPlayerContext.GamePlayer._0024dVD(GameFunctionType.GameFunctionType_ItemDecompose, out p2))
			{
				CommonUtility.ShoGameFunctionOpenMessage(GameFunctionType.GameFunctionType_ItemDecompose);
				return false;
			}
			return true;
		case MissionCompleteCondType.MissionCompleteCondType_SoulStoneUpTimes:
		case MissionCompleteCondType.MissionCompleteCondType_AccSoulStoneUpTimes:
			return true;
		case MissionCompleteCondType.MissionCompleteCondType_AccBattleAchievementNums:
			return CanOpenJumpFunction(GameFunctionType.GameFunctionType_Rift, 0, 0, p4: true);
		case MissionCompleteCondType.MissionCompleteCondType_JoinGuild:
		case MissionCompleteCondType.MissionCompleteCondType_JoinGuildExpeditionNums:
		case MissionCompleteCondType.MissionCompleteCondType_GuildSharedAssistNums:
		case MissionCompleteCondType.MissionCompleteCondType_AccJoinGuildExpeditionNums:
		case MissionCompleteCondType.MissionCompleteCondType_AccGuildSharedAssistNums:
			if (!GuildUITask.CanOpenGuildPage())
			{
				return false;
			}
			return true;
		case MissionCompleteCondType.MissionCompleteCondType_CompleteMountainChapterTimes:
			if (!projectUPlayerContext.GamePlayer._0024dVD(GameFunctionType.GameFunctionType_Mountain, out p2))
			{
				CommonUtility.ShoGameFunctionOpenMessage(GameFunctionType.GameFunctionType_Mountain);
				return false;
			}
			return true;
		case MissionCompleteCondType.MissionCompleteCondType_HaveSoulStone:
			return true;
		case MissionCompleteCondType.MissionCompleteCondType_ComposeSeal:
			if (!projectUPlayerContext.GamePlayer._0024dVD(GameFunctionType.GameFunctionType_ItemComposeEnchantment, out p2))
			{
				CommonUtility.ShoGameFunctionOpenMessage(GameFunctionType.GameFunctionType_ItemComposeEnchantment);
				return false;
			}
			return true;
		case MissionCompleteCondType.MissionCompleteCondType_CompleteCliqueMission:
			if (!projectUPlayerContext.GamePlayer._0024dVD(GameFunctionType.GameFunctionType_Diary, out p2))
			{
				CommonUtility.ShoGameFunctionOpenMessage(GameFunctionType.GameFunctionType_Diary);
				return false;
			}
			if (!projectUPlayerContext.GamePlayer._0024dVD(GameFunctionType.GameFunctionType_CliqueManual, out p2))
			{
				CommonUtility.ShoGameFunctionOpenMessage(GameFunctionType.GameFunctionType_CliqueManual);
				return false;
			}
			if (!projectUPlayerContext.GamePlayer._0024dVD(GameFunctionType.GameFunctionType_BambooRoom, out p2))
			{
				CommonUtility.ShoGameFunctionOpenMessage(GameFunctionType.GameFunctionType_BambooRoom);
				return false;
			}
			if (UIUtility.CheckFunctionGMTClose(ClientFuncEntry.ClientFuncEntry_CliqueManual))
			{
				return false;
			}
			return true;
		case MissionCompleteCondType.MissionCompleteCondType_ShareNum:
			if (!projectUPlayerContext.GamePlayer._0024dVD(GameFunctionType.GameFunctionType_ShareBook, out p2))
			{
				CommonUtility.ShoGameFunctionOpenMessage(GameFunctionType.GameFunctionType_ShareBook);
				return false;
			}
			if (UIUtility.CheckFunctionGMTClose(ClientFuncEntry.ClientFuncEntry_LifeRecord))
			{
				return false;
			}
			return true;
		case MissionCompleteCondType.MissionCompleteCondType_CompletedHalloweenNums:
			if (!projectUPlayerContext.GamePlayer._0024dVD(GameFunctionType.GameFunctionType_Halloween, out p2))
			{
				CommonUtility.ShoGameFunctionOpenMessage(GameFunctionType.GameFunctionType_Halloween);
				return false;
			}
			return true;
		case MissionCompleteCondType.MissionCompleteCondType_TributeShrineNum:
			if (!projectUPlayerContext.GamePlayer._0024dVD(GameFunctionType.GameFunctionType_Shrine, out p2))
			{
				CommonUtility.ShoGameFunctionOpenMessage(GameFunctionType.GameFunctionType_Shrine);
				return false;
			}
			return true;
		case MissionCompleteCondType.MissionCompleteCondType_FriendAidUseComplete:
			if (!projectUPlayerContext.GamePlayer._0024dVD(GameFunctionType.GameFunctionType_FriendAssistance, out p2))
			{
				CommonUtility.ShoGameFunctionOpenMessage(GameFunctionType.GameFunctionType_FriendAssistance);
				return false;
			}
			return true;
		default:
			return false;
		}
	}

	public static void JumpToMission(MissionCompleteCondInfo p1, UIIntent p2)
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext) || !CanJumpToMission(p1))
		{
			return;
		}
		switch (p1.CondType)
		{
		case MissionCompleteCondType.MissionCompleteCondType_WayPointEventFortuitousTimes:
		case MissionCompleteCondType.MissionCompleteCondType_AccWayPointEventFortuitousTimes:
		case MissionCompleteCondType.MissionCompleteCondType_CompletedDangerFortuitousNum:
			if (!WorldMapTask.IsActive)
			{
				CommonUITask.Instance.EnterWorldMap();
			}
			else if (WorldMapUITask.Instance != null)
			{
				WorldMapUITask.Instance.Resume();
			}
			if (p2 != null)
			{
				UIManager.Instance.PauseUITask(p2.TargetTaskName);
			}
			break;
		case MissionCompleteCondType.MissionCompleteCondType_CompleteWayPointEvent:
		{
			int p6 = p1.P1;
			if (WorldMapTask.IsActive)
			{
				WorldMapTask.Instance().EnterWayPointByScenarid(p6);
				if (WorldMapUITask.Instance != null)
				{
					WorldMapUITask.Instance.Resume();
				}
			}
			else
			{
				CommonUITask.Instance.EnterWorldMap(p6);
			}
			if (p2 != null)
			{
				UIManager.Instance.PauseUITask(p2.TargetTaskName);
			}
			break;
		}
		case MissionCompleteCondType.MissionCompleteCondType_CompleteRiftSection:
		{
			ConfigDataRiftSectionInfo configDataRiftSectionInfo = ConfigDataLoader.Instance.GetConfigDataRiftSectionInfo(p1.P1);
			if (configDataRiftSectionInfo != null)
			{
				JumpToRiftWithFade(p2, configDataRiftSectionInfo.ChapterInfo, configDataRiftSectionInfo, null);
			}
			break;
		}
		case MissionCompleteCondType.MissionCompleteCondType_RiftWinTimes:
		case MissionCompleteCondType.MissionCompleteCondType_AccRiftWinTimes:
		case MissionCompleteCondType.MissionCompleteCondType_RiftChapterStarNums:
			JumpToRiftWithFade(p2);
			break;
		case MissionCompleteCondType.MissionCompleteCondType_SelectCard:
		case MissionCompleteCondType.MissionCompleteCondType_AccSelectCard:
		case MissionCompleteCondType.MissionCompleteCondType_AccSelectCardRatiyCharacter:
		case MissionCompleteCondType.MissionCompleteCondType_CharacterStarNums:
		case MissionCompleteCondType.MissionCompleteCondType_CharacterNums:
		case MissionCompleteCondType.MissionCompleteCondType_CharacterRatiyNums:
		case MissionCompleteCondType.MissionCompleteCondType_CharacterRatiyCareerNums:
		case MissionCompleteCondType.MissionCompleteCondType_CharacterStarRirityNums:
			JumpToRaffleWithFade(p2, 0);
			break;
		case MissionCompleteCondType.MissionCompleteCondType_ConsumeCrystal:
		case MissionCompleteCondType.MissionCompleteCondType_ConsumeGold:
		case MissionCompleteCondType.MissionCompleteCondType_AccConsumeCrystal:
		case MissionCompleteCondType.MissionCompleteCondType_AccConsumeGold:
			JumpToStore(StoreId.StoreId_OldWorldClassic, 0, p2);
			break;
		case MissionCompleteCondType.MissionCompleteCondType_Recharge:
			JumpToStore(StoreId.StoreId_Recharge, 0, p2);
			break;
		case MissionCompleteCondType.MissionCompleteCondType_InMonthCardValid:
			JumpToStore(StoreId.StoreId_Privilege, p1.P1, p2);
			break;
		case MissionCompleteCondType.MissionCompleteCondType_BuyItemFromFixedStore:
		{
			StoreId p5 = StoreId.StoreId_OldWorldClassic;
			if (Enum.IsDefined(typeof(StoreId), p1.P1))
			{
				p5 = (StoreId)p1.P1;
			}
			JumpToStore(p5, 0, p2);
			break;
		}
		case MissionCompleteCondType.MissionCompleteCondType_ConsumeEnergy:
		case MissionCompleteCondType.MissionCompleteCondType_AccConsumeEnergy:
			JumpToRiftWithFade(p2);
			break;
		case MissionCompleteCondType.MissionCompleteCondType_CrystalBuyEngeryTimes:
			BuyEnergyUITask.StartUITask();
			break;
		case MissionCompleteCondType.MissionCompleteCondType_CharacterLearnSkill:
			CharacterListUITask.ShowCharacterTaskWithFade(p2, p1.P1, CharacterListMode.CharacterUniqueSkill);
			if (p2 != null)
			{
				UIManager.Instance.PauseUITask(p2.TargetTaskName);
			}
			break;
		case MissionCompleteCondType.MissionCompleteCondType_CharacterLevel:
			CharacterListUITask.ShowCharacterTaskWithFade(p2, p1.P1, CharacterListMode.DetailInfoMode);
			if (p2 != null)
			{
				UIManager.Instance.PauseUITask(p2.TargetTaskName);
			}
			break;
		case MissionCompleteCondType.MissionCompleteCondType_CharacterLevelNums:
		case MissionCompleteCondType.MissionCompleteCondType_CharacterEquipEnchantmentTimes:
		case MissionCompleteCondType.MissionCompleteCondType_CharacterEquipSectionNums:
		case MissionCompleteCondType.MissionCompleteCondType_CharacterInnerMaxGradeNums:
		case MissionCompleteCondType.MissionCompleteCondType_CharacterUseAddExpItem:
		case MissionCompleteCondType.MissionCompleteCondType_AccCharacterUseAddExpItem:
		case MissionCompleteCondType.MissionCompleteCondType_CharacterInnerGradeNums:
		case MissionCompleteCondType.MissionCompleteCondType_CharacterInnerLevelTimes:
		case MissionCompleteCondType.MissionCompleteCondType_CharacterWeaponGrade:
		case MissionCompleteCondType.MissionCompleteCondType_CharacterWeaponLevelNums:
		case MissionCompleteCondType.MissionCompleteCondType_CharacterWeaponGradeNums:
		case MissionCompleteCondType.MissionCompleteCondType_CharacterEquipEnhanceTimes:
		case MissionCompleteCondType.MissionCompleteCondType_CharacterEquipEnchantment:
		case MissionCompleteCondType.MissionCompleteCondType_ResetSkillNums:
		case MissionCompleteCondType.MissionCompleteCondType_CharacterWeaponEnhanceNum:
			CharacterListUITask.ShowCharacterTaskWithFade(p2);
			if (p2 != null)
			{
				UIManager.Instance.PauseUITask(p2.TargetTaskName);
			}
			break;
		case MissionCompleteCondType.MissionCompleteCondType_CharacterInnerGrade:
			InnerUpgradeUITask.StartTask(p1.P1, p2);
			if (p2 != null)
			{
				UIManager.Instance.PauseUITask(p2.TargetTaskName);
			}
			break;
		case MissionCompleteCondType.MissionCompleteCondType_CharacterStargazingNums:
		case MissionCompleteCondType.MissionCompleteCondType_CharacterStargazingLevelUpTimes:
		case MissionCompleteCondType.MissionCompleteCondType_CharacterStargazingTotalLevelNums:
		case MissionCompleteCondType.MissionCompleteCondType_CharacterAchievementPointsNums:
		case MissionCompleteCondType.MissionCompleteCondType_GetFootprint:
			JumpToDestinyWithFade(p2);
			break;
		case MissionCompleteCondType.MissionCompleteCondType_FriendInviteNums:
		case MissionCompleteCondType.MissionCompleteCondType_AccFriendInviteNums:
		case MissionCompleteCondType.MissionCompleteCondType_FriendNums:
			FriendUITask.StartTask(p2, null);
			if (p2 != null)
			{
				UIManager.Instance.PauseUITask(p2.TargetTaskName);
			}
			break;
		case MissionCompleteCondType.MissionCompleteCondType_ArenaWinTimes:
		case MissionCompleteCondType.MissionCompleteCondType_AccArenaWinTimes:
		case MissionCompleteCondType.MissionCompleteCondType_AccArenaConsecutiveWin:
		case MissionCompleteCondType.MissionCompleteCondType_ArenaTimes:
		case MissionCompleteCondType.MissionCompleteCondType_AccArenaTimes:
		case MissionCompleteCondType.MissionCompleteCondType_ArenaChallengeMysteryNums:
		case MissionCompleteCondType.MissionCompleteCondType_ArenaPoints:
			ArenaUITask.StartUITask(ArenaPanelType.ArenaMain, null, p2);
			if (p2 != null)
			{
				UIManager.Instance.PauseUITask(p2.TargetTaskName);
			}
			break;
		case MissionCompleteCondType.MissionCompleteCondType_CompleteAllDailyMission:
		case MissionCompleteCondType.MissionCompleteCondType_CompleteMission:
		case MissionCompleteCondType.MissionCompleteCondType_CompleteAllDailyMissionNum:
		case MissionCompleteCondType.MissionCompleteCondType_CompleteMissionNumWhenWaitConfirm:
			MissionUITask.StartUITask(p2);
			if (p2 != null)
			{
				UIManager.Instance.PauseUITask(p2.TargetTaskName);
			}
			break;
		case MissionCompleteCondType.MissionCompleteCondType_CompleteDelegateMission:
		case MissionCompleteCondType.MissionCompleteCondType_CompleteDelegateMissionNums:
		case MissionCompleteCondType.MissionCompleteCondType_AccCompleteDelegateMissionNums:
		case MissionCompleteCondType.MissionCompleteCondType_CompleteQualityDelegateMissionNums:
		case MissionCompleteCondType.MissionCompleteCondType_AccCompleteQualityDelegateMissionNums:
		case MissionCompleteCondType.MissionCompleteCondType_DistrictPrestigeLevel:
			DelegateUITask.StartTask(p2, null);
			if (p2 != null)
			{
				UIManager.Instance.PauseUITask(p2.TargetTaskName);
			}
			break;
		case MissionCompleteCondType.MissionCompleteCondType_CompleteSecretsSection:
		case MissionCompleteCondType.MissionCompleteCondType_SecretsVictoryTimes:
		{
			int p4 = p1.P1;
			bool flag = false;
			if (p4 == 100)
			{
				CreateLifeUITask.StartTask(p2);
				flag = true;
			}
			if (p4 == 103)
			{
				ExpInstanceUITask.StartTask(p2);
				flag = true;
			}
			if (p4 == 102)
			{
				ArrestWarrantUITask.StartTask(p2);
				flag = true;
			}
			if (p4 == 101)
			{
				SpiritLightUITask.StartTask(p2);
				flag = true;
			}
			if ((p2 != null) & flag)
			{
				UIManager.Instance.PauseUITask(p2.TargetTaskName);
			}
			break;
		}
		case MissionCompleteCondType.MissionCompleteCondType_CompleteSpiritLvSections:
			SpiritLightUITask.StartTask(p2);
			if (p2 != null)
			{
				UIManager.Instance.PauseUITask(p2.TargetTaskName);
			}
			break;
		case MissionCompleteCondType.MissionCompleteCondType_CompleteCreateLifeLvSections:
			CreateLifeUITask.StartTask(p2);
			if (p2 != null)
			{
				UIManager.Instance.PauseUITask(p2.TargetTaskName);
			}
			break;
		case MissionCompleteCondType.MissionCompleteCondType_AccArrestWarrantDefeatNums:
		case MissionCompleteCondType.MissionCompleteCondType_BattleWithTeamNum:
			UnchartedUITask.StartTask(p2);
			if (p2 != null)
			{
				UIManager.Instance.PauseUITask(p2.TargetTaskName);
			}
			break;
		case MissionCompleteCondType.MissionCompleteCondType_SelectRecipeNums:
		case MissionCompleteCondType.MissionCompleteCondType_AccSelectRecipeNums:
			ComposeUITask.StartTask(p2, null);
			if (p2 != null)
			{
				UIManager.Instance.PauseUITask(p2.TargetTaskName);
			}
			break;
		case MissionCompleteCondType.MissionCompleteCondType_ComposeItemNums:
		case MissionCompleteCondType.MissionCompleteCondType_AccComposeItemNums:
			ComposeUITask.StartTask(p2, null, ComposeUIMode.Compose);
			if (p2 != null)
			{
				UIManager.Instance.PauseUITask(p2.TargetTaskName);
			}
			break;
		case MissionCompleteCondType.MissionCompleteCondType_AccDecomposeItemHeavenDustCount:
			ComposeUITask.StartTask(p2, null, ComposeUIMode.DeCompose);
			if (p2 != null)
			{
				UIManager.Instance.PauseUITask(p2.TargetTaskName);
			}
			break;
		case MissionCompleteCondType.MissionCompleteCondType_SoulStoneUpTimes:
		case MissionCompleteCondType.MissionCompleteCondType_AccSoulStoneUpTimes:
			BagUITask.StartTask(p2, BagType.BagType_Soul);
			if (p2 != null)
			{
				UIManager.Instance.PauseUITask(p2.TargetTaskName);
			}
			break;
		case MissionCompleteCondType.MissionCompleteCondType_AccBattleAchievementNums:
			JumpToRiftWithFade(p2);
			break;
		case MissionCompleteCondType.MissionCompleteCondType_JoinGuild:
		case MissionCompleteCondType.MissionCompleteCondType_JoinGuildExpeditionNums:
		case MissionCompleteCondType.MissionCompleteCondType_GuildSharedAssistNums:
		case MissionCompleteCondType.MissionCompleteCondType_AccJoinGuildExpeditionNums:
		case MissionCompleteCondType.MissionCompleteCondType_AccGuildSharedAssistNums:
			JumpToGuildWithFade(p2, GuildPipelineMask.UpdateLayer);
			break;
		case MissionCompleteCondType.MissionCompleteCondType_CompleteMountainChapterTimes:
			CaveRaidSelectUITask.StartTask(p2);
			if (p2 != null)
			{
				UIManager.Instance.PauseUITask(p2.TargetTaskName);
			}
			break;
		case MissionCompleteCondType.MissionCompleteCondType_HaveSoulStone:
			BagUITask.StartTask(p2, BagType.BagType_Soul);
			if (p2 != null)
			{
				UIManager.Instance.PauseUITask(p2.TargetTaskName);
			}
			break;
		case MissionCompleteCondType.MissionCompleteCondType_ComposeSeal:
			ComposeUITask.StartTask(p2, null, ComposeUIMode.Compose, ComposeDisplayType.Enchant);
			if (p2 != null)
			{
				UIManager.Instance.PauseUITask(p2.TargetTaskName);
			}
			break;
		case MissionCompleteCondType.MissionCompleteCondType_CompleteCliqueMission:
			if (!CampMapTask.IsActive)
			{
				CommonUITask.Instance.EnterCamp(() =>
				{
					CampCliqueManualUITask.StartUITask(p2, () =>
					{
						CampBookUITask.StartUITask(p2, GameFunctionType.GameFunctionType_BambooRoom);
						if (WorldMapUITask.Instance != null)
						{
							WorldMapUITask.Instance.Pause();
						}
						UIUtility.FindUITaskWithType(typeof(CampCliqueManualUITask))?.ReturnFromRedirectPipLineOnLoadAllResCompleted();
						if (p2 != null)
						{
							UIManager.Instance.PauseUITask(p2.TargetTaskName);
						}
					});
					return true;
				});
				break;
			}
			CampCliqueManualUITask.StartUITask(p2, () =>
			{
				CampBookUITask.StartUITask(p2, GameFunctionType.GameFunctionType_BambooRoom);
				if (WorldMapUITask.Instance != null)
				{
					WorldMapUITask.Instance.Pause();
				}
				UIUtility.FindUITaskWithType(typeof(CampCliqueManualUITask))?.ReturnFromRedirectPipLineOnLoadAllResCompleted();
				if (p2 != null)
				{
					UIManager.Instance.PauseUITask(p2.TargetTaskName);
				}
			});
			break;
		case MissionCompleteCondType.MissionCompleteCondType_ShareNum:
			if (!CampMapTask.IsActive)
			{
				CommonUITask.Instance.EnterCamp(() =>
				{
					CampLifeRecordUITask.StartUITask(p2, () =>
					{
						CampBookUITask.StartUITask(p2, GameFunctionType.GameFunctionType_ShareBook);
						if (WorldMapUITask.Instance != null)
						{
							WorldMapUITask.Instance.Pause();
						}
						UIUtility.FindUITaskWithType(typeof(CampLifeRecordUITask))?.ReturnFromRedirectPipLineOnLoadAllResCompleted();
						if (p2 != null)
						{
							UIManager.Instance.PauseUITask(p2.TargetTaskName);
						}
					});
					return true;
				});
				break;
			}
			CampLifeRecordUITask.StartUITask(p2, () =>
			{
				CampBookUITask.StartUITask(p2, GameFunctionType.GameFunctionType_ShareBook);
				if (WorldMapUITask.Instance != null)
				{
					WorldMapUITask.Instance.Pause();
				}
				UIUtility.FindUITaskWithType(typeof(CampLifeRecordUITask))?.ReturnFromRedirectPipLineOnLoadAllResCompleted();
				if (p2 != null)
				{
					UIManager.Instance.PauseUITask(p2.TargetTaskName);
				}
			});
			break;
		case MissionCompleteCondType.MissionCompleteCondType_CompletedHalloweenNums:
			if (!CampMapTask.IsActive)
			{
				CommonUITask.Instance.EnterCamp(() =>
				{
					CharacterSlotSetting characterSlotSetting3 = CampMapTask.Instance.FindCharacterSlotSettingBySlotType(CampSlotType.CampSlotType_DreamSeal);
					if (characterSlotSetting3 != null && characterSlotSetting3.Character != null)
					{
						characterSlotSetting3.Character.OnInteraction();
					}
					return true;
				});
			}
			else
			{
				if (WorldMapUITask.Instance != null)
				{
					WorldMapUITask.Instance.Resume();
				}
				CharacterSlotSetting characterSlotSetting2 = CampMapTask.Instance.FindCharacterSlotSettingBySlotType(CampSlotType.CampSlotType_DreamSeal);
				if (characterSlotSetting2 != null && characterSlotSetting2.Character != null)
				{
					characterSlotSetting2.Character.OnInteraction();
				}
			}
			if (p2 != null)
			{
				UIManager.Instance.PauseUITask(p2.TargetTaskName);
			}
			break;
		case MissionCompleteCondType.MissionCompleteCondType_TributeShrineNum:
			if (!CampMapTask.IsActive)
			{
				CommonUITask.Instance.EnterCamp(() =>
				{
					CharacterSlotSetting characterSlotSetting3 = CampMapTask.Instance.FindCharacterSlotSettingBySlotType(CampSlotType.CampSlotType_Shrine);
					if (characterSlotSetting3 != null && characterSlotSetting3.Character != null)
					{
						characterSlotSetting3.Character.OnInteraction();
					}
					return true;
				});
			}
			else
			{
				if (WorldMapUITask.Instance != null)
				{
					WorldMapUITask.Instance.Resume();
				}
				CharacterSlotSetting characterSlotSetting = CampMapTask.Instance.FindCharacterSlotSettingBySlotType(CampSlotType.CampSlotType_Shrine);
				if (characterSlotSetting != null && characterSlotSetting.Character != null)
				{
					characterSlotSetting.Character.OnInteraction();
				}
			}
			if (p2 != null)
			{
				UIManager.Instance.PauseUITask(p2.TargetTaskName);
			}
			break;
		case MissionCompleteCondType.MissionCompleteCondType_FriendAidUseComplete:
		{
			if (!projectUPlayerContext.GamePlayer._0024dVD(GameFunctionType.GameFunctionType_Rift, out var _))
			{
				CommonUtility.ShoGameFunctionOpenMessage(GameFunctionType.GameFunctionType_Rift);
			}
			else
			{
				JumpToRiftWithFade(p2);
			}
			break;
		}
		}
	}

	public static void JumpToRiftWithFade(UIIntent p1, ConfigDataRiftChapterInfo p2, ConfigDataRiftSectionInfo p3, ItemGetApproachData p4)
	{
		CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
		{
			CommonUITask.Instance.HideFadeOutLoadingFadeIn();
			if (p1 != null)
			{
				UIManager.Instance.PauseUITask(p1.TargetTaskName);
			}
			RiftMapUITask.StartTaskFromItemGetApproach(p1, p2, p3, p4);
		});
	}

	public static void JumpToRiftWithFade(UIIntent p1)
	{
		if (p1 != null)
		{
			UIManager.Instance.PauseUITask(p1.TargetTaskName);
		}
		RiftUITask.StartTask(p1, () =>
		{
			UIUtility.UITaskLoadAllResCompleted(typeof(RiftUITask));
		});
	}

	public static void JumpToRiftWithBookId(UIIntent p1, int p2)
	{
		CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
		{
			if (p1 != null)
			{
				UIManager.Instance.PauseUITask(p1.TargetTaskName);
			}
			RiftUITask.StartTaskWithBookId(p1, p2, () =>
			{
				UIUtility.UITaskLoadAllResCompleted(typeof(RiftUITask));
			});
		});
	}

	public static void JumpToRiftWithFade(UIIntent p1, int p2, int p3)
	{
		ConfigDataRiftChapterInfo configDataRiftChapterInfo = ConfigDataLoader.Instance.GetConfigDataRiftChapterInfo(p2);
		ConfigDataRiftSectionInfo configDataRiftSectionInfo = ConfigDataLoader.Instance.GetConfigDataRiftSectionInfo(p3);
		if (configDataRiftSectionInfo == null && configDataRiftChapterInfo == null)
		{
			Debug.LogError("JumpToRiftWithFade: confRiftSectionInfo and chapterCnf are null, chapterId=" + p2 + ", sectionId=" + p3);
			return;
		}
		if (!GameStaticVar.gamePlayer._0024RXD(p2, out var p4))
		{
			p3 = ((p3 <= 0) ? configDataRiftChapterInfo.RiftSectionIds.get_Item(0) : p3);
			CommonUtility.ShowDetailLevelLockTip(GameFunctionType.GameFunctionType_RiftChapter, p3);
			return;
		}
		if (configDataRiftSectionInfo != null && !GameStaticVar.gamePlayer._0024rXD(p3, out p4))
		{
			CommonUtility.ShowErrorCodeStringInfo(p4);
			return;
		}
		if (p1 != null)
		{
			UIManager.Instance.PauseUITask(p1.TargetTaskName);
		}
		ConfigDataRiftChapterInfo p5 = ((configDataRiftSectionInfo != null) ? configDataRiftSectionInfo.ChapterInfo : configDataRiftChapterInfo);
		RiftMapUITask.StartTaskAndOpenStageInfoPanel(p1, p5, configDataRiftSectionInfo);
	}

	public static void JumpToRaffleWithFade(UIIntent p1, int p2)
	{
		int cardPoolID = p2;
		if (ConfigDataLoader.Instance.GetConfigDataCharacterInfo(p2) != null)
		{
			cardPoolID = SelectCardUITask.GetCardPoolIdByCharacterId(p2);
		}
		CardPoolInfo cardPoolInfo = GameStaticVar.gamePlayer._0024cyD(cardPoolID);
		if (cardPoolInfo != null && cardPoolInfo.Config.IsCustom && cardPoolInfo.Config.CustomActivePool.Count > 0)
		{
			DateTime curDateTime = GameStaticVar.gamePlayer._0024PUd();
			int num = cardPoolInfo.Config.CustomActivePool.FirstOrDefault((int p3) => GameStaticVar.gamePlayer._0024XXD(p3, p2: true, curDateTime, out var _, out var _));
			if (num > 0)
			{
				cardPoolID = num;
			}
		}
		CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
		{
			if (p1 != null)
			{
				UIManager.Instance.PauseUITask(p1.TargetTaskName);
			}
			SelectCardUITask.StartTask(p1, () =>
			{
				UIUtility.UITaskLoadAllResCompleted(typeof(SelectCardUITask));
			}, cardPoolID);
		});
	}

	public static void JumpToArenaWithFade(UIIntent p1)
	{
		CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
		{
			if (p1 != null)
			{
				UIManager.Instance.PauseUITask(p1.TargetTaskName);
			}
			ArenaUITask.StartUITask(ArenaPanelType.ArenaMain, () =>
			{
				UIUtility.UITaskLoadAllResCompleted(typeof(ArenaUITask));
			}, p1);
		});
	}

	public static void JumpToGuildWithFade(UIIntent p1, GuildPipelineMask p2, string p3 = "")
	{
		CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
		{
			if (p1 != null)
			{
				UIManager.Instance.PauseUITask(p1.TargetTaskName);
			}
			GuildUITask.StartTask(p2, p1, () =>
			{
				UIUtility.UITaskLoadAllResCompleted(typeof(GuildUITask));
			}, p3);
		});
	}

	public static void JumpToDestinyWithFade(UIIntent p1)
	{
		CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
		{
			if (p1 != null)
			{
				UIManager.Instance.PauseUITask(p1.TargetTaskName);
			}
			DestinyUITask.StartUITask(p1, () =>
			{
				UIUtility.UITaskLoadAllResCompleted(typeof(DestinyUITask));
			});
		});
	}

	public static void JumpToCatDiceTableWithFade(UIIntent p1)
	{
		CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
		{
			CommonUITask.Instance.HideFadeOutLoadingFadeIn();
			RotaryTableUtils.StartUITask(p1);
		});
	}

	public static void JumpToSoulAbyss(UIIntent p1, int p2)
	{
		if (!UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_AbysslChallenge))
		{
			return;
		}
		CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
		{
			SoulAbyssUITask.StartTask(p1, p2, null, () =>
			{
				if (p1 != null)
				{
					UIManager.Instance.PauseUITask(p1.TargetTaskName);
				}
				CommonUITask.Instance.HideFadeOutLoadingFadeIn();
				UIUtility.UITaskLoadAllResCompleted(typeof(SoulAbyssUITask));
			});
		});
	}

	public static void JumpToFabao(UIIntent p1)
	{
		if (!UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_FaBao))
		{
			return;
		}
		CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
		{
			FaBaoMainUITask.StartUITask(p1, () =>
			{
				if (p1 != null)
				{
					UIManager.Instance.PauseUITask(p1.TargetTaskName);
				}
				CommonUITask.Instance.HideFadeOutLoadingFadeIn();
				UIUtility.UITaskLoadAllResCompleted(typeof(FaBaoMainUITask));
			});
		});
	}

	public static void JumpToFlopGame(UIIntent p1, int p2 = 0)
	{
		if (!FlopGameUtils.CheckFlopOpen(p1: true))
		{
			return;
		}
		CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
		{
			FlopGameEntryUITask.StartUITask(p1, () =>
			{
				if (p1 != null)
				{
					UIManager.Instance.PauseUITask(p1.TargetTaskName);
				}
				CommonUITask.Instance.HideFadeOutLoadingFadeIn();
				UIUtility.UITaskLoadAllResCompleted(typeof(FlopGameEntryUITask));
			}, p2);
		});
	}

	public static void JumpToInnerForce(UIIntent p1)
	{
		if (!UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_InnerForce))
		{
			return;
		}
		IStaticActor actor = GameStaticVar.gamePlayer._0024SnD().FirstOrDefault((IStaticActor staticActor) => GameStaticVar.gamePlayer._0024WnD(staticActor._0024IJC(), InnerPowerBranch.InnerPowerBranch_Main, out var _));
		if (actor == null)
		{
			Debug.LogError("JumpToInnerForce: CanLearnInnerPower actor is null");
			actor = GameStaticVar.gamePlayer._0024SnD().FirstOrDefault();
			if (actor == null)
			{
				Debug.LogError("JumpToInnerForce: actor is null");
				return;
			}
		}
		CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
		{
			InnerUpgradeUITask.StartTask(actor._0024IJC(), p1, InnerPowerBranch.InnerPowerBranch_Unknow, null, () =>
			{
				if (p1 != null)
				{
					UIManager.Instance.PauseUITask(p1.TargetTaskName);
				}
				CommonUITask.Instance.HideFadeOutLoadingFadeIn();
				UIUtility.UITaskLoadAllResCompleted(typeof(InnerUpgradeUITask));
			});
		});
	}

	public static void JumpToCharaterList(UIIntent p1)
	{
		CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
		{
			CharacterListUITask.StartTask(p1, () =>
			{
				if (p1 != null)
				{
					UIManager.Instance.PauseUITask(p1.TargetTaskName);
				}
				CommonUITask.Instance.HideFadeOutLoadingFadeIn();
				UIUtility.UITaskLoadAllResCompleted(typeof(CharacterListUITask));
			});
		});
	}

	public static void JumpToYiJianLu(UIIntent p1)
	{
		if (!UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_YiJianLu) || !YiJianLuHelper.CheckOpen(p1: true))
		{
			return;
		}
		CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
		{
			CommonUITask.Instance.HideFadeOutLoadingFadeIn();
			YiJianLuMainUITask.StartTask(p1, YiJianLuPage.Entry, -1, () =>
			{
				if (p1 != null)
				{
					UIManager.Instance.PauseUITask(p1.TargetTaskName);
				}
				CommonUITask.Instance.HideFadeOutLoadingFadeIn();
				UIUtility.UITaskLoadAllResCompleted(typeof(YiJianLuMainUITask));
			});
		});
	}

	public static void JumpToUnchart(UIIntent p1, int p2 = 0)
	{
		if (!UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_Uncharted))
		{
			return;
		}
		CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
		{
			SecretsTopType p3 = SecretsTopType.SecretsTopType_Unknow;
			if (Enum.IsDefined(typeof(SecretsTopType), p2))
			{
				p3 = (SecretsTopType)p2;
			}
			UnchartedUITask.StartTask(p1, p3, () =>
			{
				if (p1 != null)
				{
					UIManager.Instance.PauseUITask(p1.TargetTaskName);
				}
				CommonUITask.Instance.HideFadeOutLoadingFadeIn();
				UIUtility.UITaskLoadAllResCompleted(typeof(UnchartedUITask));
			});
		});
	}
}
