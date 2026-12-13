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

	public static bool CanJump(JumpType _1)
	{
		return true;
	}

	public static bool isJumpFunctionUnlock(GameFunctionType _1, int _1 = 0, int _1 = 0, bool _1 = false)
	{
		StoreId storeId = GetStoreId(_1);
		switch (_1)
		{
		case GameFunctionType.GameFunctionType_Rift:
		{
			if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext))
			{
				return true;
			}
			if (_1 == 0 || _1 == 0)
			{
				return UIUtility.CheckFunctionOpen(_1, _1);
			}
			int _2 = 0;
			int _3 = 0;
			bool flag4 = projectUPlayerContext.GamePlayer._0024yrD(_1, out _2);
			bool flag5 = projectUPlayerContext.GamePlayer._0024XrD(_1, out _3);
			bool flag = flag4 & flag5;
			if (!flag4 & _1)
			{
				CommonUtility.ShowErrorCodeStringInfo(_2);
			}
			else if (!flag5 & _1)
			{
				CommonUtility.ShowErrorCodeStringInfo(_3);
			}
			return flag;
		}
		case GameFunctionType.GameFunctionType_GuildExpedition:
		case GameFunctionType.GameFunctionType_GuildEvent:
		case GameFunctionType.GameFunctionType_GuildMissionList:
			return IsHaveUnion(_1);
		case GameFunctionType.GameFunctionType_ItemDecompose:
		case GameFunctionType.GameFunctionType_ItemCompose:
		case GameFunctionType.GameFunctionType_SoulStoneSelect:
			return IsComposeUnlock(_1, _1, _1);
		case GameFunctionType.GameFunctionType_DelegateMission:
			if (_1 > 0 && Enum.IsDefined(typeof(DistrictType), _1))
			{
				bool flag = GameStaticVar.gamePlayer._0024RRD((DistrictType)_1);
				if (!flag & _1)
				{
					CommonUtility.ShowErrorCodeStringInfo(4209);
				}
				return flag;
			}
			return UIUtility.CheckFunctionOpen(_1, _1);
		case GameFunctionType.GameFunctionType_JiuruTower:
		{
			bool flag2 = JiuRuTowerUtil.IsJiuRuTowerOpen(_1);
			if (_1 > 0 && Enum.IsDefined(typeof(JiuruTowerType), _1))
			{
				bool flag3 = JiuRuTowerUtil.CanEnterTower((JiuruTowerType)_1);
				return flag2 & flag3;
			}
			return flag2;
		}
		case GameFunctionType.GameFunctionType_CatDiceTable:
			return RotaryTableUtils.IsFuncOpen(_1);
		case GameFunctionType.GameFunctionType_WorldMapFortuitous:
			return UIUtility.CheckFunctionOpen(_1, _1);
		case GameFunctionType.GameFunctionType_AppointGetItem:
			return AppointUtils.IsAppointUnitOpen(_1);
		default:
			if (storeId != StoreId.StoreId_None)
			{
				return IsStoreOpen(storeId, _1);
			}
			return UIUtility.CheckFunctionOpen(_1, _1);
		}
	}

	public static bool CanOpenJumpFunction(GameFunctionType _1, int _1 = 0, int _1 = 0, bool _1 = false)
	{
		StoreId storeId = GetStoreId(_1);
		if (!isJumpFunctionUnlock(_1, _1, _1, _1))
		{
			return false;
		}
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		switch (_1)
		{
		case GameFunctionType.GameFunctionType_Rift:
		{
			if (_1 == 0 && _1 == 0)
			{
				return true;
			}
			int _2 = 0;
			bool flag4 = RiftUtils.IsLevelCanFight(_1, out _2);
			if (_1 && !flag4)
			{
				CommonUtility.ShowErrorCodeStringInfo(_2);
			}
			return flag4;
		}
		case GameFunctionType.GameFunctionType_Arena:
		{
			if (projectUPlayerContext == null || projectUPlayerContext.GamePlayer == null)
			{
				return false;
			}
			bool flag = projectUPlayerContext.GamePlayer._0024HBD();
			if (flag & _1)
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_ArenaresultCanNotBattle);
			}
			bool flag2 = projectUPlayerContext.GamePlayer._0024jBD();
			if (flag2 & _1)
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_ArenaSeasonSettlement);
			}
			bool flag3 = UIUtility.CheckFunctionGMTClose(ClientFuncEntry.ClientFuncEntry_Arena, _1);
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
			return IsHaveUnion(_1);
		case GameFunctionType.GameFunctionType_Mozi:
		case GameFunctionType.GameFunctionType_MoziScenario:
		case GameFunctionType.GameFunctionType_MoziBoss:
			return MoziRoadUtils.IsActivityOpen((_1 <= 0) ? MoziRoadUITask.s_moziActivityId : _1, _1);
		case GameFunctionType.GameFunctionType_CatDiceTable:
			return RotaryTableUtils.CanEnterDice(_1);
		case GameFunctionType.GameFunctionType_CliqueChallenge:
			if (_1 == 0 && _1 == 0)
			{
				return JianghuPracticeUtil.IsFuncOpen(_1);
			}
			if (_1 != 0)
			{
				ConfigDataCliqueChallengeCliqueInfo configDataCliqueChallengeCliqueInfo = ConfigDataLoader.Instance.GetConfigDataCliqueChallengeCliqueInfo(_1);
				if (JianghuPracticeUtil.IsFuncOpen(_1) && configDataCliqueChallengeCliqueInfo != null)
				{
					return JianghuPracticeUtil.IsUIIndexUnlock(configDataCliqueChallengeCliqueInfo.UIIndex);
				}
				return false;
			}
			if (_1 != 0)
			{
				if (JianghuPracticeUtil.IsFuncOpen(_1))
				{
					return JianghuPracticeUtil.IsSweepTypeShow(_1);
				}
				return false;
			}
			return false;
		case GameFunctionType.GameFunctionType_None:
			if (_1)
			{
				TipWindowUITask.ShowTipWindow(ConfigDataUtils._0024KGb(StringTableId.StringTableId_GuildNetworkTypeError));
			}
			return false;
		case GameFunctionType.GameFunctionType_AbysslChallenge:
			return SoulAbyssUITask.IsSoulAbyssLevelsOpen(_1, _1);
		case GameFunctionType.GameFunctionType_WorldMapFortuitous:
			return AdventureEventSweepUtils.isFuncOpen(_1);
		case GameFunctionType.GameFunctionType_SouShenPVPFast:
			return SouShenPvPUITask.IsPvPFuncOpen(_1);
		case GameFunctionType.GameFunctionType_Appoint:
			return UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_Appoint);
		case GameFunctionType.GameFunctionType_OldRegionBattle:
			if (!UIUtility.CheckFunctionGMTClose(ClientFuncEntry.ClientFuncEntry_OldRegion))
			{
				return UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_OldRegionBattle);
			}
			return false;
		case GameFunctionType.GameFunctionType_SouShenGuildHallBoss:
			return HallBossUITask.IsHallBossOpen(_1: true);
		case GameFunctionType.GameFunctionType_XiYouRogue:
			return UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_XiYouRogue);
		case GameFunctionType.GameFunctionType_XiYouBossChallenge:
			return XiYouGuardChallengeUITask.IsOpen(_1: true);
		case GameFunctionType.GameFunctionType_FengShen:
			return FengShenYanYiPlotUtil.IsActivityOpen(_1);
		case GameFunctionType.GameFunctionType_AbysslChallengeNewHard:
			return SoulAbyssNewHardUtil.IsFuncOpen(_1: true);
		case GameFunctionType.GameFunctionType_GDTribulation:
			return GDTribulationMainUtil.IsFuncOpen((_1 > 0) ? _1 : GDTribulationMainUtil.GetCurEntryId(), _1);
		case GameFunctionType.GameFunctionType_RelicBattle:
			return RelicBattleMainUtil.IsFuncOpen(_1);
		default:
			if (storeId != StoreId.StoreId_None)
			{
				return IsStoreOpen(storeId, _1);
			}
			return true;
		}
	}

	public static void JumpTo(JumpType _1, WindowJumpIntent _1 = null)
	{
		_ = _1?.m_prevIntent;
		string arg = ((_1 != null) ? _1.ToString() : string.Empty);
		Debug.Log($"WindowJump to {_1}, jumpIntent:{arg}");
		switch (_1)
		{
		case JumpType.Survey:
			if (Singleton<SDKProxy>.Instance.IsInit)
			{
				m_SDKWebJumpIntent = _1;
				int num = _1?.GetStructParam<int>(0) ?? 0;
				Singleton<EventManager>.Instance._0024PNb<string>(EventID.SDK_QUESTION_SUCCESS, OnSuccessSurvey);
				Singleton<EventManager>.Instance._0024PNb<string>(EventID.SDK_QUESTION_FAIL, OnFailSurvey);
				Singleton<EventManager>.Instance._0024nNb<string>(EventID.SDK_QUESTION_SUCCESS, OnSuccessSurvey);
				Singleton<EventManager>.Instance._0024nNb<string>(EventID.SDK_QUESTION_FAIL, OnFailSurvey);
				Singleton<SDKProxy>.Instance.WebInvestigation(num);
			}
			else if (_1 != null && _1.m_onBack != null)
			{
				Debug.Log("OnSurvey SDK not Init");
				_1.m_onBack(_1, arg2: false);
			}
			break;
		case JumpType.WebAction:
			if (Singleton<SDKProxy>.Instance.IsInit)
			{
				m_SDKWebJumpIntent = _1;
				string text2 = ((_1 != null) ? _1.GetClassParam<string>(0) : "");
				string text3 = ((_1 != null) ? _1.GetClassParam<string>(1) : "");
				string text4 = ((_1 != null) ? _1.GetClassParam<string>(2) : "");
				if (string.IsNullOrEmpty(text4))
				{
					text4 = "tag";
				}
				Singleton<SDKProxy>.Instance.WebAction(text2, text3, text4);
			}
			else if (_1 != null && _1.m_onBack != null)
			{
				Debug.Log("OnSurvey SDK not Init");
				_1.m_onBack(_1, arg2: false);
			}
			break;
		case JumpType.WebActionCustom:
			if (Singleton<SDKProxy>.Instance.IsInit)
			{
				m_SDKWebJumpIntent = _1;
				string text = ((_1 != null) ? _1.GetClassParam<string>(0) : "");
				List<string> list = _1?.GetClassParam<List<string>>(1);
				List<string> list2 = _1?.GetClassParam<List<string>>(2);
				Singleton<SDKProxy>.Instance.WebAction(text, list, list2);
			}
			else if (_1 != null && _1.m_onBack != null)
			{
				Debug.Log("OnSurvey SDK not Init");
				_1.m_onBack(_1, arg2: false);
			}
			break;
		}
	}

	public static bool JumpTo(GameFunctionType _1, WindowJumpIntent _1 = null, bool _1 = false, Action _1 = null)
	{
		bool flag = true;
		bool flag2 = true;
		int p1 = _1?.GetStructParam<int>(0) ?? 0;
		int num = _1?.GetStructParam<int>(1) ?? 0;
		StoreId storeId = GetStoreId(_1);
		bool flag3 = CanOpenJumpFunction(_1, p1, num, _1);
		UIIntent prevIntent = _1?.m_prevIntent;
		string arg = ((_1 != null) ? _1.ToString() : string.Empty);
		Debug.Log($"WindowJump to {_1}, canOpen:{flag3}, jumpIntent:{arg}");
		if (!flag3)
		{
			return false;
		}
		switch (_1)
		{
		case GameFunctionType.GameFunctionType_Rift:
		{
			ItemGetApproachData itemGetApproachData = _1?.GetClassParam<ItemGetApproachData>(2);
			if (itemGetApproachData != null)
			{
				ConfigDataRiftChapterInfo configDataRiftChapterInfo = ConfigDataLoader.Instance.GetConfigDataRiftChapterInfo(p1);
				ConfigDataRiftSectionInfo configDataRiftSectionInfo = ConfigDataLoader.Instance.GetConfigDataRiftSectionInfo(num);
				JumpToRiftWithFade(prevIntent, configDataRiftChapterInfo, configDataRiftSectionInfo, itemGetApproachData);
				break;
			}
			if (p1 != 0 || num != 0)
			{
				JumpToRiftWithFade(prevIntent, p1, num);
				break;
			}
			int num2 = _1?.GetStructParam<int>(2) ?? 0;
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
				if (p1 > 0 && Enum.IsDefined(typeof(DistrictType), p1))
				{
					DelegateDispatchUITask.StartTask(prevIntent, (DistrictType)p1);
				}
				else
				{
					DelegateUITask.StartTask(prevIntent, null);
				}
			});
			break;
		case GameFunctionType.GameFunctionType_Raffle:
			JumpToRaffleWithFade(prevIntent, p1);
			break;
		case GameFunctionType.GameFunctionType_CreateLife:
			CreateLifeUITask.StartTask(prevIntent);
			break;
		case GameFunctionType.GameFunctionType_ExpInstance:
			ExpInstanceUITask.StartTask(prevIntent);
			break;
		case GameFunctionType.GameFunctionType_SpiritLight:
		{
			ItemGetApproachData itemGetApproachData = _1?.GetClassParam<ItemGetApproachData>(2);
			SpiritLightUITask.StartTask(prevIntent, p1, itemGetApproachData);
			break;
		}
		case GameFunctionType.GameFunctionType_Arena:
			if (!ArenaHelper._0024GDb())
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
			ComposeUIMode composeUIMode = ComposeUIMode.SelectCard;
			if (Enum.IsDefined(typeof(ComposeUIMode), p1))
			{
				composeUIMode = (ComposeUIMode)p1;
			}
			ComposeDisplayType composeDisplayType = ComposeDisplayType.Item;
			if (Enum.IsDefined(typeof(ComposeDisplayType), num))
			{
				composeDisplayType = (ComposeDisplayType)num;
			}
			ComposeUITask.StartTask(prevIntent, null, composeUIMode, composeDisplayType);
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
			CommonUITask.Instance.EnterWorldMap(0, 0, _1: true, () =>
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
			MoziRoadUITask.EnterMoziRoad(prevIntent, null, MoziRoadUITask.StartUIType.Default, p1);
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
			JiuRuTowerUITask.StartUITask(prevIntent, (JiuruTowerType)p1);
			break;
		case GameFunctionType.GameFunctionType_HomeCooking:
			CookingMiniGameEntryUITask.StartUITask(prevIntent, null);
			break;
		case GameFunctionType.GameFunctionType_HomeTravel:
			if (!TravelUITask.CheckOpen(_1: true))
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
			_1 = ((_1 != null) ? _1 : new WindowJumpIntent());
			_1.PushParam("userInfo");
			JumpTo(JumpType.WebAction, _1);
			break;
		case GameFunctionType.GameFunctionType_CliqueChallenge:
			if (p1 == 0 && num == 0)
			{
				JianghuPracticeMainUITask.StartUITask(prevIntent);
				break;
			}
			if (p1 != 0)
			{
				ConfigDataCliqueChallengeCliqueInfo configDataCliqueChallengeCliqueInfo = ConfigDataLoader.Instance.GetConfigDataCliqueChallengeCliqueInfo(p1);
				if (configDataCliqueChallengeCliqueInfo != null)
				{
					JianghuPracticeUtil.EnterStoryTask(configDataCliqueChallengeCliqueInfo.UIIndex, prevIntent, null, p1);
					break;
				}
			}
			if (num != 0)
			{
				ItemGetApproachData itemGetApproachData2 = _1?.GetClassParam<ItemGetApproachData>(2);
				flag2 = JianghuPracticeUtil.EnterSweepTask(num, prevIntent, itemGetApproachData2) != null;
			}
			else
			{
				flag2 = false;
			}
			break;
		case GameFunctionType.GameFunctionType_AbysslChallenge:
			JumpToSoulAbyss(prevIntent, p1);
			break;
		case GameFunctionType.GameFunctionType_FaBao:
			JumpToFabao(prevIntent);
			break;
		case GameFunctionType.GameFunctionType_TearlessGate:
			JumpToFlopGame(prevIntent, p1);
			break;
		case GameFunctionType.GameFunctionType_Uncharted:
			JumpToUnchart(prevIntent, p1);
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
			if (p1 <= 0)
			{
				break;
			}
			int? recycleStoreInstanceId = ConfigDataExchangeStoreHelper.GetRecycleStoreInstanceId(p1);
			ExchangeStore exchangeStore = (recycleStoreInstanceId.HasValue ? GameStaticVar.gamePlayer._0024Urd(recycleStoreInstanceId.Value) : null);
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
			SouShenAchievementUITask.StartUITask(prevIntent, (SouShenAchieveType)p1, num);
			break;
		case GameFunctionType.GameFunctionType_SouShenRoll:
			SouShenDrawCardUITask.StartTask();
			break;
		case GameFunctionType.GameFunctionType_SouShenMentorVolume:
			MentorVolumeUITask.StartUITask(prevIntent, p1);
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
			AppointUtils.EnterAppointInfoUI(prevIntent, p1);
			break;
		case GameFunctionType.GameFunctionType_AbysslChallengeNewHard:
		{
			AbyssChallengeRoundInfo abyssChallengeRoundInfo = GameStaticVar.gamePlayer._0024ebD();
			flag2 = SoulAbyssNewHardUITask.StartUITask(prevIntent, (p1 == 0) ? abyssChallengeRoundInfo._0024Zdb().ID : abyssChallengeRoundInfo._0024zdb().ID) != null;
			break;
		}
		case GameFunctionType.GameFunctionType_SelectWishJewelry:
			flag2 = WishJewelryUITask.StartUITask(prevIntent) != null;
			break;
		case GameFunctionType.GameFunctionType_GDTribulation:
			flag2 = GDTribulationMainUtil.StartMainUITaskCheckDialog(prevIntent, (p1 <= 0) ? GDTribulationMainUtil.GetCurEntryId() : p1);
			break;
		case GameFunctionType.GameFunctionType_RelicBattle:
			flag2 = RelicBattleMainUITask.StartUITask(prevIntent, RelicBattleMainUtil.GetCurEntryId()) != null;
			break;
		case GameFunctionType.GameFunctionType_TianDiCollect_XunTianJi:
			flag2 = XunTianJiEnterUITask.IsOpen(_1: true) && XunTianJiEnterUITask.StartUITask(prevIntent) != null;
			break;
		case GameFunctionType.GameFunctionType_TianDiCollect_GodDemonStory:
			flag2 = ShenMoBookEntryUITask.IsOpen(_1: true) && ShenMoBookEntryUITask.StartUITask(prevIntent) != null;
			break;
		case GameFunctionType.GameFunctionType_WorldMapChapter:
			flag2 = GotoWorldMapChapter(_1);
			break;
		case GameFunctionType.GameFunctionType_UnrealSea:
			flag2 = JumpToUnrealSea(prevIntent, p1);
			break;
		case GameFunctionType.GameFunctionType_ULRBox:
			flag2 = GotoULRBox(prevIntent, p1);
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
				flag2 = JumpToStore(storeId, p1, prevIntent, _1);
				break;
			}
			TipWindowUITask.ShowTipWindow("Error in WindowJump.JumpTo");
			flag2 = false;
			break;
		}
		if (flag2 & flag)
		{
			_1?.Invoke();
		}
		return flag2;
	}

	public static bool GotoWorldMapChapter(WindowJumpIntent _1)
	{
		Action action = () =>
		{
			if (WorldMapTask.Instance() != null)
			{
				int num = GameStaticVar.gamePlayer._0024nYd();
				GameStaticVar.gamePlayer._0024oYd();
				bool flag2 = GameStaticVar.gamePlayer._0024LrD(ConfigDataUtils._0024mGb(ConfigableConstId.ConfigableConstId_MirrorWayPointEventId1));
				bool flag3 = GameStaticVar.gamePlayer._0024LrD(ConfigDataUtils._0024mGb(ConfigableConstId.ConfigableConstId_MirrorWayPointEventId2));
				bool flag4 = GameStaticVar.gamePlayer._0024DGD(30);
				bool flag5 = GameStaticVar.gamePlayer._0024LrD(ConfigDataUtils._0024mGb(ConfigableConstId.ConfigableConstId_Mirror2WayPointEventId1));
				bool flag6 = GameStaticVar.gamePlayer._0024LrD(ConfigDataUtils._0024mGb(ConfigableConstId.ConfigableConstId_Mirror2WayPointEventId2));
				if (num <= 0)
				{
					if (!flag2 || !flag3)
					{
						CurScenarioInternal(ConfigDataUtils._0024mGb(ConfigableConstId.ConfigableConstId_MirrorWayPointId));
					}
					else if (flag4 && (!flag5 || !flag6))
					{
						CurScenarioInternal(ConfigDataUtils._0024mGb(ConfigableConstId.ConfigableConstId_Mirror2WayPointId));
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
			CommonUITask.Instance.EnterWorldMap(0, 0, _1: true, action);
		}
		return true;
	}

	private static void CurScenarioInternal(int _1)
	{
		WayPointInfo wayPointInfo = GameStaticVar.gamePlayer._0024KrD(_1);
		if (WorldMapUtil.GetWorldMapIdByWayPointId(_1) == GameStaticVar.gamePlayer._0024MYd())
		{
			Singleton<EventManager>.Instance._0024sNb(EventID.WolrdMap_OnRoadPointClick, wayPointInfo);
			return;
		}
		int worldMapIdByWayPointId = WorldMapUtil.GetWorldMapIdByWayPointId(_1);
		WorldMapTask.Instance().ChangeWorldMap(worldMapIdByWayPointId, WorldMapPipeType.MapChange, _1);
	}

	private static bool GotoULRBox(UIIntent _1, int _1)
	{
		ULRBoxInfo info = ULRCollectUtils.GetBoxInfoById(_1);
		if (info == null)
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_ULRSoundDiscLockTip);
			return false;
		}
		CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
		{
			ULRCollectMainUITask.StartUITask(info, _1, () =>
			{
				UIUtility.UITaskLoadAllResCompleted(typeof(ULRCollectMainUITask));
			}, (bool flag) =>
			{
				if (flag)
				{
					Singleton<EventManager>.Instance._0024SNb(EventID.ULR_Type_Click, ULRBoxPosIndex.ULRBoxPosIndex_HeroDisplay, 0);
				}
			});
		});
		return true;
	}

	private static bool GotoSouShen(UIIntent _1)
	{
		if (!UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_SouShenEntry))
		{
			return false;
		}
		CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
		{
			SouShenEntryUITask.StartUITask(_1);
			CommonUITask.Instance.HideFadeOutLoadingFadeIn();
		});
		return true;
	}

	public static bool JumpToQianNv(UIIntent _1)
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
		CommonUITask.Instance.EnterActivityCamp(activityInfo._0024dCe(), null, _1);
		return true;
	}

	public static bool OnQingSheCb(UIIntent _1)
	{
		if (GreenSnakeUtils.IsActivityEnd(_1: true))
		{
			return false;
		}
		CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
		{
			GreenSnakeEntryUITask.StartTask(_1, () =>
			{
				UIUtility.UITaskLoadAllResCompleted(typeof(GreenSnakeEntryUITask));
			});
		});
		return true;
	}

	public static bool JumpToUnrealSea(UIIntent _1, int _1)
	{
		ConfigDataUnrealSeaSetting configDataUnrealSeaSetting = ConfigDataLoader.Instance.GetConfigDataUnrealSeaSetting(_1);
		if (configDataUnrealSeaSetting == null)
		{
			return false;
		}
		ILBOperationalActivityBase iLBOperationalActivityBase = GameStaticVar.gamePlayer._0024eTD(configDataUnrealSeaSetting.ActivityID);
		if (iLBOperationalActivityBase == null)
		{
			int unrealSeaSettingIdByActivityId = ULRCollectLevelUtils.GetUnrealSeaSettingIdByActivityId(configDataUnrealSeaSetting.ActivityID);
			if (ConfigDataLoader.Instance.GetConfigDataTianDiCollectGodDemonStoryInfo(unrealSeaSettingIdByActivityId) != null)
			{
				UnRealSeaUtil.JumpUnrealSeaWithPermanentActivity(configDataUnrealSeaSetting.ActivityID, _1);
				return true;
			}
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_ActivityNotOpen);
			Debug.LogWarning($"ActivityNotOpen {configDataUnrealSeaSetting.ActivityID}");
			return false;
		}
		return OperateActivityUIUtil.JumpToUnrealSea(iLBOperationalActivityBase, _1, null);
	}

	public static bool JumpToDunHuang(UIIntent _1)
	{
		if (!DunHuangHelper.IsActivityOpen(_1: true))
		{
			return false;
		}
		return DunHuangMainUITask.StartUITask(_1) != null;
	}

	private static int GetWayPointIdByEventId(int _1)
	{
		return ConfigDataLoader.Instance.GetConfigDataWayPointEventInfo(_1)?.GetWayPointId() ?? 0;
	}

	public static bool IsHaveUnion(bool _1 = true)
	{
		bool flag = GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext && projectUPlayerContext.GamePlayer._0024YSD();
		bool flag2 = GuildUITask.CanOpenGuildPage(GuildPipelineMask.UpdateLayer, _1);
		if ((flag2 && !flag) & _1)
		{
			TipWindowUITask.ShowTipWindow(ConfigDataUtils._0024KGb(StringTableId.StringTableId_NeedJoinGuild));
		}
		return flag2 & flag;
	}

	public static bool IsComposeUnlock(int _1, int _1, bool _1 = true)
	{
		ComposeUIMode composeUIMode = ComposeUIMode.SelectCard;
		if (Enum.IsDefined(typeof(ComposeUIMode), _1))
		{
			composeUIMode = (ComposeUIMode)_1;
		}
		ComposeDisplayType composeDisplayType = ComposeDisplayType.Item;
		if (Enum.IsDefined(typeof(ComposeDisplayType), _1))
		{
			composeDisplayType = (ComposeDisplayType)_1;
		}
		bool flag = true;
		switch (composeUIMode)
		{
		case ComposeUIMode.Compose:
			flag &= UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_ItemCompose, _1);
			break;
		case ComposeUIMode.DeCompose:
			flag &= UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_ItemDecompose, _1);
			break;
		case ComposeUIMode.SelectCard:
			flag &= UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_SoulStoneSelect, _1);
			break;
		}
		switch (composeDisplayType)
		{
		case ComposeDisplayType.Item:
			flag &= UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_ItemDecompose, _1);
			break;
		case ComposeDisplayType.EnchantmentScroll:
			flag &= UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_ItemDecomposeEnchantment, _1);
			break;
		case ComposeDisplayType.Special:
			flag &= UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_ItemComposeSpecial, _1);
			break;
		case ComposeDisplayType.Weapon:
			flag &= UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_ItemComposeWeaponAtlas, _1);
			break;
		case ComposeDisplayType.Enchant:
			flag &= UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_ItemComposeEnchantment, _1);
			break;
		}
		return flag;
	}

	public static bool IsStoreOpen(StoreId _1, bool _1, int _1 = 0)
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return false;
		}
		int _2 = 0;
		if (!projectUPlayerContext.GamePlayer._0024lpD(GameFunctionType.GameFunctionType_FixedStore, out _2))
		{
			if (_1)
			{
				CommonUtility.ShoGameFunctionOpenMessage(GameFunctionType.GameFunctionType_FixedStore);
			}
			return false;
		}
		if (!StoreUITask.IsStoreUnlock(_1, _1))
		{
			return false;
		}
		if (UIUtility.CheckFunctionGMTClose(ClientFuncEntry.ClientFuncEntry_Shop, _1))
		{
			return false;
		}
		bool flag = true;
		if (_1 > 0)
		{
			flag = StoreUITask.GoodShowInStore(_1, _1);
		}
		if (!flag & _1)
		{
			CommonUtility.ShowErrorCodeStringInfo(5005);
		}
		return flag;
	}

	public static StoreId GetStoreId(GameFunctionType _1)
	{
		StoreId result = StoreId.StoreId_None;
		switch (_1)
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

	public static bool JumpToStore(StoreId _1, int _1 = 0, UIIntent _1 = null, bool _1 = true, int _1 = -1, int _1 = -1, int _1 = -1)
	{
		bool flag = IsStoreOpen(_1, _1);
		Debug.Log($"WindowJump to store {_1}, goodId:{_1}, bopen:{flag}");
		if (!flag)
		{
			return false;
		}
		if (_1 == StoreId.StoreId_OldRegionDiTing || _1 == StoreId.StoreId_DustOfTime)
		{
			if (_1 is UIIntentReturnable { TargetTaskName: "CommonActivityStoreUITask" } uIIntentReturnable)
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
				_1 = (UIIntent)obj;
			}
			CommonActivityStoreUITask.StartUITask(_1, _1, (bool flag2) =>
			{
				if (flag2 && _1 != null)
				{
					UIManager.Instance.PauseUITask(_1.TargetTaskName);
				}
			});
		}
		else
		{
			CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
			{
				if (_1 != null)
				{
					UIManager.Instance.PauseUITask(_1.TargetTaskName);
				}
				Action action = () =>
				{
					UIUtility.UITaskLoadAllResCompleted(typeof(StoreUITask));
				};
				StoreUITask.StartUITask(_1, _1, action, _1, _1, _1, _1);
			}, FadeStyle.Black, 0f);
		}
		return true;
	}

	private static void OnSuccessSurvey(string _1)
	{
		Singleton<EventManager>.Instance._0024PNb<string>(EventID.SDK_QUESTION_SUCCESS, OnSuccessSurvey);
		Singleton<EventManager>.Instance._0024PNb<string>(EventID.SDK_QUESTION_FAIL, OnFailSurvey);
		Debug.Log($"OnSuccessSurvey result:{_1}");
		if (m_SDKWebJumpIntent != null && m_SDKWebJumpIntent.m_onBack != null)
		{
			Action<WindowJumpIntent, bool> onBack = m_SDKWebJumpIntent.m_onBack;
			m_SDKWebJumpIntent.m_onBack = null;
			onBack(m_SDKWebJumpIntent, arg2: true);
		}
	}

	private static void OnFailSurvey(string _1)
	{
		Singleton<EventManager>.Instance._0024PNb<string>(EventID.SDK_QUESTION_SUCCESS, OnSuccessSurvey);
		Singleton<EventManager>.Instance._0024PNb<string>(EventID.SDK_QUESTION_FAIL, OnFailSurvey);
		Debug.Log($"OnFailSurvey result:{_1}");
		if (m_SDKWebJumpIntent != null && m_SDKWebJumpIntent.m_onBack != null)
		{
			Action<WindowJumpIntent, bool> onBack = m_SDKWebJumpIntent.m_onBack;
			m_SDKWebJumpIntent.m_onBack = null;
			onBack(m_SDKWebJumpIntent, arg2: false);
		}
	}

	public static bool CanJumpToMission(MissionCompleteCondInfo _1)
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return false;
		}
		int _2 = 0;
		switch (_1.CondType)
		{
		case MissionCompleteCondType.MissionCompleteCondType_PlayerLevel:
			return true;
		case MissionCompleteCondType.MissionCompleteCondType_WayPointEventFortuitousTimes:
		case MissionCompleteCondType.MissionCompleteCondType_AccWayPointEventFortuitousTimes:
		case MissionCompleteCondType.MissionCompleteCondType_CompletedDangerFortuitousNum:
			if (!projectUPlayerContext.GamePlayer._0024lpD(GameFunctionType.GameFunctionType_WorldMapFortuitous, out _2))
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
			int p = _1.P1;
			if (CampMapTask.IsActive && !CampMapTask.Instance.CheckCanLeaveCamp())
			{
				return false;
			}
			bool flag = projectUPlayerContext.GamePlayer._0024lrD(p, out _2);
			if (!flag)
			{
				CommonUtility.ShowErrorCodeStringInfo(_2);
			}
			return flag;
		}
		case MissionCompleteCondType.MissionCompleteCondType_CompleteRiftSection:
			return CanOpenJumpFunction(GameFunctionType.GameFunctionType_Rift, 0, _1.P1, _1: true);
		case MissionCompleteCondType.MissionCompleteCondType_RiftWinTimes:
		case MissionCompleteCondType.MissionCompleteCondType_AccRiftWinTimes:
		case MissionCompleteCondType.MissionCompleteCondType_RiftChapterStarNums:
			return CanOpenJumpFunction(GameFunctionType.GameFunctionType_Rift, 0, 0, _1: true);
		case MissionCompleteCondType.MissionCompleteCondType_SelectCard:
		case MissionCompleteCondType.MissionCompleteCondType_AccSelectCard:
		case MissionCompleteCondType.MissionCompleteCondType_AccSelectCardRatiyCharacter:
		case MissionCompleteCondType.MissionCompleteCondType_CharacterStarNums:
		case MissionCompleteCondType.MissionCompleteCondType_CharacterNums:
		case MissionCompleteCondType.MissionCompleteCondType_CharacterRatiyNums:
		case MissionCompleteCondType.MissionCompleteCondType_CharacterRatiyCareerNums:
		case MissionCompleteCondType.MissionCompleteCondType_CharacterStarRirityNums:
			if (!projectUPlayerContext.GamePlayer._0024lpD(GameFunctionType.GameFunctionType_CharacterSelect, out _2))
			{
				CommonUtility.ShoGameFunctionOpenMessage(GameFunctionType.GameFunctionType_CharacterSelect);
				return false;
			}
			return true;
		case MissionCompleteCondType.MissionCompleteCondType_ConsumeCrystal:
		case MissionCompleteCondType.MissionCompleteCondType_ConsumeGold:
		case MissionCompleteCondType.MissionCompleteCondType_AccConsumeCrystal:
		case MissionCompleteCondType.MissionCompleteCondType_AccConsumeGold:
			return IsStoreOpen(StoreId.StoreId_OldWorldClassic, true);
		case MissionCompleteCondType.MissionCompleteCondType_Recharge:
			return IsStoreOpen(StoreId.StoreId_Recharge, true);
		case MissionCompleteCondType.MissionCompleteCondType_InMonthCardValid:
			return IsStoreOpen(StoreId.StoreId_Privilege, true);
		case MissionCompleteCondType.MissionCompleteCondType_BuyItemFromFixedStore:
		{
			StoreId storeId = StoreId.StoreId_OldWorldClassic;
			if (Enum.IsDefined(typeof(StoreId), _1.P1))
			{
				storeId = (StoreId)_1.P1;
			}
			return IsStoreOpen(storeId, true);
		}
		case MissionCompleteCondType.MissionCompleteCondType_ConsumeEnergy:
		case MissionCompleteCondType.MissionCompleteCondType_AccConsumeEnergy:
			return CanOpenJumpFunction(GameFunctionType.GameFunctionType_Rift, 0, 0, _1: true);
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
			if (!projectUPlayerContext.GamePlayer._0024lpD(GameFunctionType.GameFunctionType_EquipEnhantment, out _2))
			{
				CommonUtility.ShoGameFunctionOpenMessage(GameFunctionType.GameFunctionType_EquipEnhantment);
				return false;
			}
			return true;
		case MissionCompleteCondType.MissionCompleteCondType_CharacterEquipEnhanceTimes:
		case MissionCompleteCondType.MissionCompleteCondType_CharacterEquipEnchantment:
			if (!projectUPlayerContext.GamePlayer._0024lpD(GameFunctionType.GameFunctionType_EquipEnhance, out _2))
			{
				CommonUtility.ShoGameFunctionOpenMessage(GameFunctionType.GameFunctionType_EquipEnhance);
				return false;
			}
			return true;
		case MissionCompleteCondType.MissionCompleteCondType_CharacterWeaponGrade:
		case MissionCompleteCondType.MissionCompleteCondType_CharacterWeaponLevelNums:
		case MissionCompleteCondType.MissionCompleteCondType_CharacterWeaponGradeNums:
		case MissionCompleteCondType.MissionCompleteCondType_CharacterWeaponEnhanceNum:
			if (!projectUPlayerContext.GamePlayer._0024lpD(GameFunctionType.GameFunctionType_WeaponEnhance, out _2))
			{
				CommonUtility.ShoGameFunctionOpenMessage(GameFunctionType.GameFunctionType_WeaponEnhance);
				return false;
			}
			return true;
		case MissionCompleteCondType.MissionCompleteCondType_CharacterInnerMaxGradeNums:
		case MissionCompleteCondType.MissionCompleteCondType_CharacterInnerGradeNums:
		case MissionCompleteCondType.MissionCompleteCondType_CharacterInnerGrade:
		case MissionCompleteCondType.MissionCompleteCondType_CharacterInnerLevelTimes:
			if (!projectUPlayerContext.GamePlayer._0024lpD(GameFunctionType.GameFunctionType_InnerPower, out _2))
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
			if (!projectUPlayerContext.GamePlayer._0024lpD(GameFunctionType.GameFunctionType_CharacterStargazingUI, out _2))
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
			if (!projectUPlayerContext.GamePlayer._0024lpD(GameFunctionType.GameFunctionType_Friend, out _2))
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
			if (!ArenaHelper._0024GDb())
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
			if (!projectUPlayerContext.GamePlayer._0024lpD(GameFunctionType.GameFunctionType_DelegateMission, out _2))
			{
				CommonUtility.ShoGameFunctionOpenMessage(GameFunctionType.GameFunctionType_DelegateMission);
				return false;
			}
			return true;
		case MissionCompleteCondType.MissionCompleteCondType_CompleteSecretsSection:
		case MissionCompleteCondType.MissionCompleteCondType_SecretsVictoryTimes:
			switch ((SecretsCopyType)_1.P1)
			{
			case SecretsCopyType.SecretsCopyType_CreateLife:
				if (!projectUPlayerContext.GamePlayer._0024lpD(GameFunctionType.GameFunctionType_CreateLife, out _2))
				{
					CommonUtility.ShoGameFunctionOpenMessage(GameFunctionType.GameFunctionType_CreateLife);
					return false;
				}
				return true;
			case SecretsCopyType.SecretsCopyType_ExpInstance:
				if (!projectUPlayerContext.GamePlayer._0024lpD(GameFunctionType.GameFunctionType_ExpInstance, out _2))
				{
					CommonUtility.ShoGameFunctionOpenMessage(GameFunctionType.GameFunctionType_ExpInstance);
					return false;
				}
				return true;
			case SecretsCopyType.SecretsCopyType_ArrestWarrant:
				if (!projectUPlayerContext.GamePlayer._0024lpD(GameFunctionType.GameFunctionType_ArrestWarrant, out _2))
				{
					CommonUtility.ShoGameFunctionOpenMessage(GameFunctionType.GameFunctionType_ArrestWarrant);
					return false;
				}
				return true;
			case SecretsCopyType.SecretsCopyType_SpiritLight:
				if (!projectUPlayerContext.GamePlayer._0024lpD(GameFunctionType.GameFunctionType_SpiritLight, out _2))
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
			if (!projectUPlayerContext.GamePlayer._0024lpD(GameFunctionType.GameFunctionType_SpiritLight, out _2))
			{
				CommonUtility.ShoGameFunctionOpenMessage(GameFunctionType.GameFunctionType_SpiritLight);
				return false;
			}
			return true;
		case MissionCompleteCondType.MissionCompleteCondType_CompleteCreateLifeLvSections:
			if (!projectUPlayerContext.GamePlayer._0024lpD(GameFunctionType.GameFunctionType_CreateLife, out _2))
			{
				CommonUtility.ShoGameFunctionOpenMessage(GameFunctionType.GameFunctionType_CreateLife);
				return false;
			}
			return true;
		case MissionCompleteCondType.MissionCompleteCondType_AccArrestWarrantDefeatNums:
			if (!projectUPlayerContext.GamePlayer._0024lpD(GameFunctionType.GameFunctionType_ArrestWarrant, out _2))
			{
				CommonUtility.ShoGameFunctionOpenMessage(GameFunctionType.GameFunctionType_ArrestWarrant);
				return false;
			}
			return true;
		case MissionCompleteCondType.MissionCompleteCondType_SelectRecipeNums:
		case MissionCompleteCondType.MissionCompleteCondType_AccSelectRecipeNums:
			if (!projectUPlayerContext.GamePlayer._0024lpD(GameFunctionType.GameFunctionType_ItemDecompose, out _2))
			{
				CommonUtility.ShoGameFunctionOpenMessage(GameFunctionType.GameFunctionType_SoulStoneSelect);
				return false;
			}
			return true;
		case MissionCompleteCondType.MissionCompleteCondType_ComposeItemNums:
		case MissionCompleteCondType.MissionCompleteCondType_AccComposeItemNums:
			if (!projectUPlayerContext.GamePlayer._0024lpD(GameFunctionType.GameFunctionType_ItemCompose, out _2))
			{
				CommonUtility.ShoGameFunctionOpenMessage(GameFunctionType.GameFunctionType_ItemCompose);
				return false;
			}
			return true;
		case MissionCompleteCondType.MissionCompleteCondType_AccDecomposeItemHeavenDustCount:
			if (!projectUPlayerContext.GamePlayer._0024lpD(GameFunctionType.GameFunctionType_ItemDecompose, out _2))
			{
				CommonUtility.ShoGameFunctionOpenMessage(GameFunctionType.GameFunctionType_ItemDecompose);
				return false;
			}
			return true;
		case MissionCompleteCondType.MissionCompleteCondType_SoulStoneUpTimes:
		case MissionCompleteCondType.MissionCompleteCondType_AccSoulStoneUpTimes:
			return true;
		case MissionCompleteCondType.MissionCompleteCondType_AccBattleAchievementNums:
			return CanOpenJumpFunction(GameFunctionType.GameFunctionType_Rift, 0, 0, _1: true);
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
			if (!projectUPlayerContext.GamePlayer._0024lpD(GameFunctionType.GameFunctionType_Mountain, out _2))
			{
				CommonUtility.ShoGameFunctionOpenMessage(GameFunctionType.GameFunctionType_Mountain);
				return false;
			}
			return true;
		case MissionCompleteCondType.MissionCompleteCondType_HaveSoulStone:
			return true;
		case MissionCompleteCondType.MissionCompleteCondType_ComposeSeal:
			if (!projectUPlayerContext.GamePlayer._0024lpD(GameFunctionType.GameFunctionType_ItemComposeEnchantment, out _2))
			{
				CommonUtility.ShoGameFunctionOpenMessage(GameFunctionType.GameFunctionType_ItemComposeEnchantment);
				return false;
			}
			return true;
		case MissionCompleteCondType.MissionCompleteCondType_CompleteCliqueMission:
			if (!projectUPlayerContext.GamePlayer._0024lpD(GameFunctionType.GameFunctionType_Diary, out _2))
			{
				CommonUtility.ShoGameFunctionOpenMessage(GameFunctionType.GameFunctionType_Diary);
				return false;
			}
			if (!projectUPlayerContext.GamePlayer._0024lpD(GameFunctionType.GameFunctionType_CliqueManual, out _2))
			{
				CommonUtility.ShoGameFunctionOpenMessage(GameFunctionType.GameFunctionType_CliqueManual);
				return false;
			}
			if (!projectUPlayerContext.GamePlayer._0024lpD(GameFunctionType.GameFunctionType_BambooRoom, out _2))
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
			if (!projectUPlayerContext.GamePlayer._0024lpD(GameFunctionType.GameFunctionType_ShareBook, out _2))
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
			if (!projectUPlayerContext.GamePlayer._0024lpD(GameFunctionType.GameFunctionType_Halloween, out _2))
			{
				CommonUtility.ShoGameFunctionOpenMessage(GameFunctionType.GameFunctionType_Halloween);
				return false;
			}
			return true;
		case MissionCompleteCondType.MissionCompleteCondType_TributeShrineNum:
			if (!projectUPlayerContext.GamePlayer._0024lpD(GameFunctionType.GameFunctionType_Shrine, out _2))
			{
				CommonUtility.ShoGameFunctionOpenMessage(GameFunctionType.GameFunctionType_Shrine);
				return false;
			}
			return true;
		case MissionCompleteCondType.MissionCompleteCondType_FriendAidUseComplete:
			if (!projectUPlayerContext.GamePlayer._0024lpD(GameFunctionType.GameFunctionType_FriendAssistance, out _2))
			{
				CommonUtility.ShoGameFunctionOpenMessage(GameFunctionType.GameFunctionType_FriendAssistance);
				return false;
			}
			return true;
		default:
			return false;
		}
	}

	public static void JumpToMission(MissionCompleteCondInfo _1, UIIntent _1)
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext) || !CanJumpToMission(_1))
		{
			return;
		}
		switch (_1.CondType)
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
			if (_1 != null)
			{
				UIManager.Instance.PauseUITask(_1.TargetTaskName);
			}
			break;
		case MissionCompleteCondType.MissionCompleteCondType_CompleteWayPointEvent:
		{
			int p2 = _1.P1;
			if (WorldMapTask.IsActive)
			{
				WorldMapTask.Instance().EnterWayPointByScenarid(p2);
				if (WorldMapUITask.Instance != null)
				{
					WorldMapUITask.Instance.Resume();
				}
			}
			else
			{
				CommonUITask.Instance.EnterWorldMap(p2);
			}
			if (_1 != null)
			{
				UIManager.Instance.PauseUITask(_1.TargetTaskName);
			}
			break;
		}
		case MissionCompleteCondType.MissionCompleteCondType_CompleteRiftSection:
		{
			ConfigDataRiftSectionInfo configDataRiftSectionInfo = ConfigDataLoader.Instance.GetConfigDataRiftSectionInfo(_1.P1);
			if (configDataRiftSectionInfo != null)
			{
				JumpToRiftWithFade(_1, configDataRiftSectionInfo.ChapterInfo, configDataRiftSectionInfo, null);
			}
			break;
		}
		case MissionCompleteCondType.MissionCompleteCondType_RiftWinTimes:
		case MissionCompleteCondType.MissionCompleteCondType_AccRiftWinTimes:
		case MissionCompleteCondType.MissionCompleteCondType_RiftChapterStarNums:
			JumpToRiftWithFade(_1);
			break;
		case MissionCompleteCondType.MissionCompleteCondType_SelectCard:
		case MissionCompleteCondType.MissionCompleteCondType_AccSelectCard:
		case MissionCompleteCondType.MissionCompleteCondType_AccSelectCardRatiyCharacter:
		case MissionCompleteCondType.MissionCompleteCondType_CharacterStarNums:
		case MissionCompleteCondType.MissionCompleteCondType_CharacterNums:
		case MissionCompleteCondType.MissionCompleteCondType_CharacterRatiyNums:
		case MissionCompleteCondType.MissionCompleteCondType_CharacterRatiyCareerNums:
		case MissionCompleteCondType.MissionCompleteCondType_CharacterStarRirityNums:
			JumpToRaffleWithFade(_1, 0);
			break;
		case MissionCompleteCondType.MissionCompleteCondType_ConsumeCrystal:
		case MissionCompleteCondType.MissionCompleteCondType_ConsumeGold:
		case MissionCompleteCondType.MissionCompleteCondType_AccConsumeCrystal:
		case MissionCompleteCondType.MissionCompleteCondType_AccConsumeGold:
			JumpToStore(StoreId.StoreId_OldWorldClassic, 0, _1);
			break;
		case MissionCompleteCondType.MissionCompleteCondType_Recharge:
			JumpToStore(StoreId.StoreId_Recharge, 0, _1);
			break;
		case MissionCompleteCondType.MissionCompleteCondType_InMonthCardValid:
			JumpToStore(StoreId.StoreId_Privilege, _1.P1, _1);
			break;
		case MissionCompleteCondType.MissionCompleteCondType_BuyItemFromFixedStore:
		{
			StoreId storeId = StoreId.StoreId_OldWorldClassic;
			if (Enum.IsDefined(typeof(StoreId), _1.P1))
			{
				storeId = (StoreId)_1.P1;
			}
			JumpToStore(storeId, 0, _1);
			break;
		}
		case MissionCompleteCondType.MissionCompleteCondType_ConsumeEnergy:
		case MissionCompleteCondType.MissionCompleteCondType_AccConsumeEnergy:
			JumpToRiftWithFade(_1);
			break;
		case MissionCompleteCondType.MissionCompleteCondType_CrystalBuyEngeryTimes:
			BuyEnergyUITask.StartUITask();
			break;
		case MissionCompleteCondType.MissionCompleteCondType_CharacterLearnSkill:
			CharacterListUITask.ShowCharacterTaskWithFade(_1, _1.P1, CharacterListMode.CharacterUniqueSkill);
			if (_1 != null)
			{
				UIManager.Instance.PauseUITask(_1.TargetTaskName);
			}
			break;
		case MissionCompleteCondType.MissionCompleteCondType_CharacterLevel:
			CharacterListUITask.ShowCharacterTaskWithFade(_1, _1.P1, CharacterListMode.DetailInfoMode);
			if (_1 != null)
			{
				UIManager.Instance.PauseUITask(_1.TargetTaskName);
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
			CharacterListUITask.ShowCharacterTaskWithFade(_1);
			if (_1 != null)
			{
				UIManager.Instance.PauseUITask(_1.TargetTaskName);
			}
			break;
		case MissionCompleteCondType.MissionCompleteCondType_CharacterInnerGrade:
			InnerUpgradeUITask.StartTask(_1.P1, _1);
			if (_1 != null)
			{
				UIManager.Instance.PauseUITask(_1.TargetTaskName);
			}
			break;
		case MissionCompleteCondType.MissionCompleteCondType_CharacterStargazingNums:
		case MissionCompleteCondType.MissionCompleteCondType_CharacterStargazingLevelUpTimes:
		case MissionCompleteCondType.MissionCompleteCondType_CharacterStargazingTotalLevelNums:
		case MissionCompleteCondType.MissionCompleteCondType_CharacterAchievementPointsNums:
		case MissionCompleteCondType.MissionCompleteCondType_GetFootprint:
			JumpToDestinyWithFade(_1);
			break;
		case MissionCompleteCondType.MissionCompleteCondType_FriendInviteNums:
		case MissionCompleteCondType.MissionCompleteCondType_AccFriendInviteNums:
		case MissionCompleteCondType.MissionCompleteCondType_FriendNums:
			FriendUITask.StartTask(_1, null);
			if (_1 != null)
			{
				UIManager.Instance.PauseUITask(_1.TargetTaskName);
			}
			break;
		case MissionCompleteCondType.MissionCompleteCondType_ArenaWinTimes:
		case MissionCompleteCondType.MissionCompleteCondType_AccArenaWinTimes:
		case MissionCompleteCondType.MissionCompleteCondType_AccArenaConsecutiveWin:
		case MissionCompleteCondType.MissionCompleteCondType_ArenaTimes:
		case MissionCompleteCondType.MissionCompleteCondType_AccArenaTimes:
		case MissionCompleteCondType.MissionCompleteCondType_ArenaChallengeMysteryNums:
		case MissionCompleteCondType.MissionCompleteCondType_ArenaPoints:
			ArenaUITask.StartUITask(ArenaPanelType.ArenaMain, null, _1);
			if (_1 != null)
			{
				UIManager.Instance.PauseUITask(_1.TargetTaskName);
			}
			break;
		case MissionCompleteCondType.MissionCompleteCondType_CompleteAllDailyMission:
		case MissionCompleteCondType.MissionCompleteCondType_CompleteMission:
		case MissionCompleteCondType.MissionCompleteCondType_CompleteAllDailyMissionNum:
		case MissionCompleteCondType.MissionCompleteCondType_CompleteMissionNumWhenWaitConfirm:
			MissionUITask.StartUITask(_1);
			if (_1 != null)
			{
				UIManager.Instance.PauseUITask(_1.TargetTaskName);
			}
			break;
		case MissionCompleteCondType.MissionCompleteCondType_CompleteDelegateMission:
		case MissionCompleteCondType.MissionCompleteCondType_CompleteDelegateMissionNums:
		case MissionCompleteCondType.MissionCompleteCondType_AccCompleteDelegateMissionNums:
		case MissionCompleteCondType.MissionCompleteCondType_CompleteQualityDelegateMissionNums:
		case MissionCompleteCondType.MissionCompleteCondType_AccCompleteQualityDelegateMissionNums:
		case MissionCompleteCondType.MissionCompleteCondType_DistrictPrestigeLevel:
			DelegateUITask.StartTask(_1, null);
			if (_1 != null)
			{
				UIManager.Instance.PauseUITask(_1.TargetTaskName);
			}
			break;
		case MissionCompleteCondType.MissionCompleteCondType_CompleteSecretsSection:
		case MissionCompleteCondType.MissionCompleteCondType_SecretsVictoryTimes:
		{
			int p = _1.P1;
			bool flag = false;
			if (p == 100)
			{
				CreateLifeUITask.StartTask(_1);
				flag = true;
			}
			if (p == 103)
			{
				ExpInstanceUITask.StartTask(_1);
				flag = true;
			}
			if (p == 102)
			{
				ArrestWarrantUITask.StartTask(_1);
				flag = true;
			}
			if (p == 101)
			{
				SpiritLightUITask.StartTask(_1);
				flag = true;
			}
			if ((_1 != null) & flag)
			{
				UIManager.Instance.PauseUITask(_1.TargetTaskName);
			}
			break;
		}
		case MissionCompleteCondType.MissionCompleteCondType_CompleteSpiritLvSections:
			SpiritLightUITask.StartTask(_1);
			if (_1 != null)
			{
				UIManager.Instance.PauseUITask(_1.TargetTaskName);
			}
			break;
		case MissionCompleteCondType.MissionCompleteCondType_CompleteCreateLifeLvSections:
			CreateLifeUITask.StartTask(_1);
			if (_1 != null)
			{
				UIManager.Instance.PauseUITask(_1.TargetTaskName);
			}
			break;
		case MissionCompleteCondType.MissionCompleteCondType_AccArrestWarrantDefeatNums:
		case MissionCompleteCondType.MissionCompleteCondType_BattleWithTeamNum:
			UnchartedUITask.StartTask(_1);
			if (_1 != null)
			{
				UIManager.Instance.PauseUITask(_1.TargetTaskName);
			}
			break;
		case MissionCompleteCondType.MissionCompleteCondType_SelectRecipeNums:
		case MissionCompleteCondType.MissionCompleteCondType_AccSelectRecipeNums:
			ComposeUITask.StartTask(_1, null);
			if (_1 != null)
			{
				UIManager.Instance.PauseUITask(_1.TargetTaskName);
			}
			break;
		case MissionCompleteCondType.MissionCompleteCondType_ComposeItemNums:
		case MissionCompleteCondType.MissionCompleteCondType_AccComposeItemNums:
			ComposeUITask.StartTask(_1, null, ComposeUIMode.Compose);
			if (_1 != null)
			{
				UIManager.Instance.PauseUITask(_1.TargetTaskName);
			}
			break;
		case MissionCompleteCondType.MissionCompleteCondType_AccDecomposeItemHeavenDustCount:
			ComposeUITask.StartTask(_1, null, ComposeUIMode.DeCompose);
			if (_1 != null)
			{
				UIManager.Instance.PauseUITask(_1.TargetTaskName);
			}
			break;
		case MissionCompleteCondType.MissionCompleteCondType_SoulStoneUpTimes:
		case MissionCompleteCondType.MissionCompleteCondType_AccSoulStoneUpTimes:
			BagUITask.StartTask(_1, BagType.BagType_Soul);
			if (_1 != null)
			{
				UIManager.Instance.PauseUITask(_1.TargetTaskName);
			}
			break;
		case MissionCompleteCondType.MissionCompleteCondType_AccBattleAchievementNums:
			JumpToRiftWithFade(_1);
			break;
		case MissionCompleteCondType.MissionCompleteCondType_JoinGuild:
		case MissionCompleteCondType.MissionCompleteCondType_JoinGuildExpeditionNums:
		case MissionCompleteCondType.MissionCompleteCondType_GuildSharedAssistNums:
		case MissionCompleteCondType.MissionCompleteCondType_AccJoinGuildExpeditionNums:
		case MissionCompleteCondType.MissionCompleteCondType_AccGuildSharedAssistNums:
			JumpToGuildWithFade(_1, GuildPipelineMask.UpdateLayer);
			break;
		case MissionCompleteCondType.MissionCompleteCondType_CompleteMountainChapterTimes:
			CaveRaidSelectUITask.StartTask(_1);
			if (_1 != null)
			{
				UIManager.Instance.PauseUITask(_1.TargetTaskName);
			}
			break;
		case MissionCompleteCondType.MissionCompleteCondType_HaveSoulStone:
			BagUITask.StartTask(_1, BagType.BagType_Soul);
			if (_1 != null)
			{
				UIManager.Instance.PauseUITask(_1.TargetTaskName);
			}
			break;
		case MissionCompleteCondType.MissionCompleteCondType_ComposeSeal:
			ComposeUITask.StartTask(_1, null, ComposeUIMode.Compose, ComposeDisplayType.Enchant);
			if (_1 != null)
			{
				UIManager.Instance.PauseUITask(_1.TargetTaskName);
			}
			break;
		case MissionCompleteCondType.MissionCompleteCondType_CompleteCliqueMission:
			if (!CampMapTask.IsActive)
			{
				CommonUITask.Instance.EnterCamp(() =>
				{
					CampCliqueManualUITask.StartUITask(_1, () =>
					{
						CampBookUITask.StartUITask(_1, GameFunctionType.GameFunctionType_BambooRoom);
						if (WorldMapUITask.Instance != null)
						{
							WorldMapUITask.Instance.Pause();
						}
						UIUtility.FindUITaskWithType(typeof(CampCliqueManualUITask))?.ReturnFromRedirectPipLineOnLoadAllResCompleted();
						if (_1 != null)
						{
							UIManager.Instance.PauseUITask(_1.TargetTaskName);
						}
					});
					return true;
				});
				break;
			}
			CampCliqueManualUITask.StartUITask(_1, () =>
			{
				CampBookUITask.StartUITask(_1, GameFunctionType.GameFunctionType_BambooRoom);
				if (WorldMapUITask.Instance != null)
				{
					WorldMapUITask.Instance.Pause();
				}
				UIUtility.FindUITaskWithType(typeof(CampCliqueManualUITask))?.ReturnFromRedirectPipLineOnLoadAllResCompleted();
				if (_1 != null)
				{
					UIManager.Instance.PauseUITask(_1.TargetTaskName);
				}
			});
			break;
		case MissionCompleteCondType.MissionCompleteCondType_ShareNum:
			if (!CampMapTask.IsActive)
			{
				CommonUITask.Instance.EnterCamp(() =>
				{
					CampLifeRecordUITask.StartUITask(_1, () =>
					{
						CampBookUITask.StartUITask(_1, GameFunctionType.GameFunctionType_ShareBook);
						if (WorldMapUITask.Instance != null)
						{
							WorldMapUITask.Instance.Pause();
						}
						UIUtility.FindUITaskWithType(typeof(CampLifeRecordUITask))?.ReturnFromRedirectPipLineOnLoadAllResCompleted();
						if (_1 != null)
						{
							UIManager.Instance.PauseUITask(_1.TargetTaskName);
						}
					});
					return true;
				});
				break;
			}
			CampLifeRecordUITask.StartUITask(_1, () =>
			{
				CampBookUITask.StartUITask(_1, GameFunctionType.GameFunctionType_ShareBook);
				if (WorldMapUITask.Instance != null)
				{
					WorldMapUITask.Instance.Pause();
				}
				UIUtility.FindUITaskWithType(typeof(CampLifeRecordUITask))?.ReturnFromRedirectPipLineOnLoadAllResCompleted();
				if (_1 != null)
				{
					UIManager.Instance.PauseUITask(_1.TargetTaskName);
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
			if (_1 != null)
			{
				UIManager.Instance.PauseUITask(_1.TargetTaskName);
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
			if (_1 != null)
			{
				UIManager.Instance.PauseUITask(_1.TargetTaskName);
			}
			break;
		case MissionCompleteCondType.MissionCompleteCondType_FriendAidUseComplete:
		{
			if (!projectUPlayerContext.GamePlayer._0024lpD(GameFunctionType.GameFunctionType_Rift, out var _))
			{
				CommonUtility.ShoGameFunctionOpenMessage(GameFunctionType.GameFunctionType_Rift);
			}
			else
			{
				JumpToRiftWithFade(_1);
			}
			break;
		}
		}
	}

	public static void JumpToRiftWithFade(UIIntent _1, ConfigDataRiftChapterInfo _1, ConfigDataRiftSectionInfo _1, ItemGetApproachData _1)
	{
		CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
		{
			CommonUITask.Instance.HideFadeOutLoadingFadeIn();
			if (_1 != null)
			{
				UIManager.Instance.PauseUITask(_1.TargetTaskName);
			}
			RiftMapUITask.StartTaskFromItemGetApproach(_1, _1, _1, _1);
		});
	}

	public static void JumpToRiftWithFade(UIIntent _1)
	{
		if (_1 != null)
		{
			UIManager.Instance.PauseUITask(_1.TargetTaskName);
		}
		RiftUITask.StartTask(_1, () =>
		{
			UIUtility.UITaskLoadAllResCompleted(typeof(RiftUITask));
		});
	}

	public static void JumpToRiftWithBookId(UIIntent _1, int _1)
	{
		CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
		{
			if (_1 != null)
			{
				UIManager.Instance.PauseUITask(_1.TargetTaskName);
			}
			RiftUITask.StartTaskWithBookId(_1, _1, () =>
			{
				UIUtility.UITaskLoadAllResCompleted(typeof(RiftUITask));
			});
		});
	}

	public static void JumpToRiftWithFade(UIIntent _1, int _1, int _1)
	{
		ConfigDataRiftChapterInfo configDataRiftChapterInfo = ConfigDataLoader.Instance.GetConfigDataRiftChapterInfo(_1);
		ConfigDataRiftSectionInfo configDataRiftSectionInfo = ConfigDataLoader.Instance.GetConfigDataRiftSectionInfo(_1);
		if (configDataRiftSectionInfo == null && configDataRiftChapterInfo == null)
		{
			Debug.LogError("JumpToRiftWithFade: confRiftSectionInfo and chapterCnf are null, chapterId=" + _1 + ", sectionId=" + _1);
			return;
		}
		if (!GameStaticVar.gamePlayer._0024yrD(_1, out var _2))
		{
			_1 = ((_1 <= 0) ? configDataRiftChapterInfo.RiftSectionIds.get_Item(0) : _1);
			CommonUtility.ShowDetailLevelLockTip(GameFunctionType.GameFunctionType_RiftChapter, _1);
			return;
		}
		if (configDataRiftSectionInfo != null && !GameStaticVar.gamePlayer._0024XrD(_1, out _2))
		{
			CommonUtility.ShowErrorCodeStringInfo(_2);
			return;
		}
		if (_1 != null)
		{
			UIManager.Instance.PauseUITask(_1.TargetTaskName);
		}
		ConfigDataRiftChapterInfo configDataRiftChapterInfo2 = ((configDataRiftSectionInfo != null) ? configDataRiftSectionInfo.ChapterInfo : configDataRiftChapterInfo);
		RiftMapUITask.StartTaskAndOpenStageInfoPanel(_1, configDataRiftChapterInfo2, configDataRiftSectionInfo);
	}

	public static void JumpToRaffleWithFade(UIIntent _1, int _1)
	{
		int cardPoolID = _1;
		if (ConfigDataLoader.Instance.GetConfigDataCharacterInfo(_1) != null)
		{
			cardPoolID = SelectCardUITask.GetCardPoolIdByCharacterId(_1);
		}
		CardPoolInfo cardPoolInfo = GameStaticVar.gamePlayer._0024IRD(cardPoolID);
		if (cardPoolInfo != null && cardPoolInfo.Config.IsCustom && cardPoolInfo.Config.CustomActivePool.Count > 0)
		{
			DateTime curDateTime = GameStaticVar.gamePlayer._0024Jpd();
			int num = cardPoolInfo.Config.CustomActivePool.FirstOrDefault((int num2) => GameStaticVar.gamePlayer._0024eRD(num2, _1: true, curDateTime, out var _, out var _));
			if (num > 0)
			{
				cardPoolID = num;
			}
		}
		CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
		{
			if (_1 != null)
			{
				UIManager.Instance.PauseUITask(_1.TargetTaskName);
			}
			SelectCardUITask.StartTask(_1, () =>
			{
				UIUtility.UITaskLoadAllResCompleted(typeof(SelectCardUITask));
			}, cardPoolID);
		});
	}

	public static void JumpToArenaWithFade(UIIntent _1)
	{
		CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
		{
			if (_1 != null)
			{
				UIManager.Instance.PauseUITask(_1.TargetTaskName);
			}
			ArenaUITask.StartUITask(ArenaPanelType.ArenaMain, () =>
			{
				UIUtility.UITaskLoadAllResCompleted(typeof(ArenaUITask));
			}, _1);
		});
	}

	public static void JumpToGuildWithFade(UIIntent _1, GuildPipelineMask _1, string _1 = "")
	{
		CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
		{
			if (_1 != null)
			{
				UIManager.Instance.PauseUITask(_1.TargetTaskName);
			}
			GuildUITask.StartTask(_1, _1, () =>
			{
				UIUtility.UITaskLoadAllResCompleted(typeof(GuildUITask));
			}, _1);
		});
	}

	public static void JumpToDestinyWithFade(UIIntent _1)
	{
		CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
		{
			if (_1 != null)
			{
				UIManager.Instance.PauseUITask(_1.TargetTaskName);
			}
			DestinyUITask.StartUITask(_1, () =>
			{
				UIUtility.UITaskLoadAllResCompleted(typeof(DestinyUITask));
			});
		});
	}

	public static void JumpToCatDiceTableWithFade(UIIntent _1)
	{
		CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
		{
			CommonUITask.Instance.HideFadeOutLoadingFadeIn();
			RotaryTableUtils.StartUITask(_1);
		});
	}

	public static void JumpToSoulAbyss(UIIntent _1, int _1)
	{
		if (!UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_AbysslChallenge))
		{
			return;
		}
		CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
		{
			SoulAbyssUITask.StartTask(_1, _1, null, () =>
			{
				if (_1 != null)
				{
					UIManager.Instance.PauseUITask(_1.TargetTaskName);
				}
				CommonUITask.Instance.HideFadeOutLoadingFadeIn();
				UIUtility.UITaskLoadAllResCompleted(typeof(SoulAbyssUITask));
			});
		});
	}

	public static void JumpToFabao(UIIntent _1)
	{
		if (!UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_FaBao))
		{
			return;
		}
		CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
		{
			FaBaoMainUITask.StartUITask(_1, () =>
			{
				if (_1 != null)
				{
					UIManager.Instance.PauseUITask(_1.TargetTaskName);
				}
				CommonUITask.Instance.HideFadeOutLoadingFadeIn();
				UIUtility.UITaskLoadAllResCompleted(typeof(FaBaoMainUITask));
			});
		});
	}

	public static void JumpToFlopGame(UIIntent _1, int _1 = 0)
	{
		if (!FlopGameUtils.CheckFlopOpen(_1: true))
		{
			return;
		}
		CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
		{
			FlopGameEntryUITask.StartUITask(_1, () =>
			{
				if (_1 != null)
				{
					UIManager.Instance.PauseUITask(_1.TargetTaskName);
				}
				CommonUITask.Instance.HideFadeOutLoadingFadeIn();
				UIUtility.UITaskLoadAllResCompleted(typeof(FlopGameEntryUITask));
			}, _1);
		});
	}

	public static void JumpToInnerForce(UIIntent _1)
	{
		if (!UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_InnerForce))
		{
			return;
		}
		IStaticActor actor = GameStaticVar.gamePlayer._0024AhD().FirstOrDefault((IStaticActor staticActor) => GameStaticVar.gamePlayer._0024EhD(staticActor._0024QeC(), InnerPowerBranch.InnerPowerBranch_Main, out var _));
		if (actor == null)
		{
			Debug.LogError("JumpToInnerForce: CanLearnInnerPower actor is null");
			actor = GameStaticVar.gamePlayer._0024AhD().FirstOrDefault();
			if (actor == null)
			{
				Debug.LogError("JumpToInnerForce: actor is null");
				return;
			}
		}
		CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
		{
			InnerUpgradeUITask.StartTask(actor._0024QeC(), _1, InnerPowerBranch.InnerPowerBranch_Unknow, null, () =>
			{
				if (_1 != null)
				{
					UIManager.Instance.PauseUITask(_1.TargetTaskName);
				}
				CommonUITask.Instance.HideFadeOutLoadingFadeIn();
				UIUtility.UITaskLoadAllResCompleted(typeof(InnerUpgradeUITask));
			});
		});
	}

	public static void JumpToCharaterList(UIIntent _1)
	{
		CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
		{
			CharacterListUITask.StartTask(_1, () =>
			{
				if (_1 != null)
				{
					UIManager.Instance.PauseUITask(_1.TargetTaskName);
				}
				CommonUITask.Instance.HideFadeOutLoadingFadeIn();
				UIUtility.UITaskLoadAllResCompleted(typeof(CharacterListUITask));
			});
		});
	}

	public static void JumpToYiJianLu(UIIntent _1)
	{
		if (!UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_YiJianLu) || !YiJianLuHelper.CheckOpen(_1: true))
		{
			return;
		}
		CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
		{
			CommonUITask.Instance.HideFadeOutLoadingFadeIn();
			YiJianLuMainUITask.StartTask(_1, YiJianLuPage.Entry, -1, () =>
			{
				if (_1 != null)
				{
					UIManager.Instance.PauseUITask(_1.TargetTaskName);
				}
				CommonUITask.Instance.HideFadeOutLoadingFadeIn();
				UIUtility.UITaskLoadAllResCompleted(typeof(YiJianLuMainUITask));
			});
		});
	}

	public static void JumpToUnchart(UIIntent _1, int _1 = 0)
	{
		if (!UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_Uncharted))
		{
			return;
		}
		CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
		{
			SecretsTopType secretsTopType = SecretsTopType.SecretsTopType_Unknow;
			if (Enum.IsDefined(typeof(SecretsTopType), _1))
			{
				secretsTopType = (SecretsTopType)_1;
			}
			UnchartedUITask.StartTask(_1, secretsTopType, () =>
			{
				if (_1 != null)
				{
					UIManager.Instance.PauseUITask(_1.TargetTaskName);
				}
				CommonUITask.Instance.HideFadeOutLoadingFadeIn();
				UIUtility.UITaskLoadAllResCompleted(typeof(UnchartedUITask));
			});
		});
	}
}
