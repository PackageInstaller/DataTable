using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public static class ItemApproachExtension
{
	public static bool IsApproachShow(GetPathData _1, int _1 = 0)
	{
		if (_1.PathType == GetPathType.GetPathType_CommonMaterial)
		{
			return UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_OmnipotentExchangeStore, _1: false);
		}
		if (_1.PathType == GetPathType.GetPathType_JianghuPractice)
		{
			return CanOpenJumpFunction(_1, _1: false);
		}
		if (_1.PathType == GetPathType.GetPathType_Store && _1.ID == 0)
		{
			return false;
		}
		return true;
	}

	public static bool IsApproachHaveEnter(GetPathData _1)
	{
		switch (_1.PathType)
		{
		case GetPathType.GetPathType_Rift:
		case GetPathType.GetPathType_CreateLife:
		case GetPathType.GetPathType_SpiritLight:
		case GetPathType.GetPathType_BlackMarket:
		case GetPathType.GetPathType_Honor:
		case GetPathType.GetPathType_Card:
		case GetPathType.GetPathType_Delegate:
		case GetPathType.GetPathType_SoulStoneSelect:
		case GetPathType.GetPathType_OfflineArena:
		case GetPathType.GetPathType_PrestigeShop:
		case GetPathType.GetPathType_CharacterStargazing:
		case GetPathType.GetPathType_Mountain:
		case GetPathType.GetPathType_GuildExpedition:
		case GetPathType.GetPathType_GuildShop:
		case GetPathType.GetPathType_FriendshipShop:
		case GetPathType.GetPathType_Crystal:
		case GetPathType.GetPathType_Recharge:
		case GetPathType.GetPathType_SpGift:
		case GetPathType.GetPathType_JiuRuTower:
		case GetPathType.GetPathType_Store:
		case GetPathType.GetPathType_JianghuPractice:
		case GetPathType.GetPathType_AbysslChallenge:
		case GetPathType.GetPathType_TearlessGate:
		case GetPathType.GetPathType_ExpInstance:
		case GetPathType.GetPathType_Appoint:
		case GetPathType.GetPathType_SoulAbyssNewHard:
			return true;
		default:
			return false;
		}
	}

	public static bool IsApproachCanSweep(GetPathData _1, bool _1, bool _1, ItemGetApproachData _1)
	{
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		if (_1 == null || projectUPlayerContext == null || projectUPlayerContext.GamePlayer == null)
		{
			return false;
		}
		if (!CanOpenJumpFunction(_1, _1))
		{
			return false;
		}
		int _2 = 0;
		bool _3 = false;
		bool flag = false;
		switch (_1.PathType)
		{
		case GetPathType.GetPathType_Rift:
			flag = projectUPlayerContext.GamePlayer._0024OWD(_1.P1, 1, out _2);
			break;
		case GetPathType.GetPathType_Mountain:
			flag = _1.P1 > 0 && UnchartedUIUtility.CanSweepSecretsDailyCopy(SecretsCopyType.SecretsCopyType_CaveRaid, _1.P1, out _3, out _2);
			break;
		case GetPathType.GetPathType_JiuRuTower:
		{
			JiuruTowerType iD = (JiuruTowerType)_1.ID;
			int jiuRuTowerSweepMaterialIndex = JiuRuTowerUtil.GetJiuRuTowerSweepMaterialIndex(iD, _1.NeedItemId);
			if (jiuRuTowerSweepMaterialIndex >= 0)
			{
				flag = projectUPlayerContext.GamePlayer._0024fAe(iD, jiuRuTowerSweepMaterialIndex, out _2);
			}
			break;
		}
		case GetPathType.GetPathType_JianghuPractice:
		{
			if (_1.P1 != 1)
			{
				return false;
			}
			List<JianghuSweepItemInfo> sweepItemInfoList = JianghuPracticeUtil.GetSweepItemInfoList(_1.NeedItemId);
			if (!sweepItemInfoList.IsNullOrEmpty() && sweepItemInfoList.get_Item(0).GetCurStoryLevelItemCount() > 0)
			{
				flag = true;
			}
			break;
		}
		case GetPathType.GetPathType_SpiritLight:
			if (_1.P1 != 0)
			{
				ConfigDataStoreSweepInfo configDataStoreSweepInfo = ConfigDataLoader.Instance.GetConfigDataStoreSweepInfo(_1.P1);
				if (configDataStoreSweepInfo != null && !configDataStoreSweepInfo.OpenCondition.IsNullOrEmpty())
				{
					flag = GameStaticVar.gamePlayer._0024aPD(configDataStoreSweepInfo.OpenCondition, out var _);
				}
			}
			break;
		}
		if (!_1 && _2 != 0)
		{
			flag = ((_2 == 2005 || _2 == 5105) ? true : false);
		}
		if (_1 && !flag)
		{
			CommonUtility.ShowErroCodesStringInfoAndSpecial(_2);
		}
		return flag;
	}

	public static void StartApproachSweep(GetPathData _1, ItemGetApproachData _1, Action _1 = null)
	{
		if (!IsApproachCanSweep(_1, _1: true, _1: true, _1))
		{
			return;
		}
		switch (_1.PathType)
		{
		case GetPathType.GetPathType_Rift:
			RiftUtils.StartRiftBattleSectionRaidNetTask(_1.P1, 1, _1, _1);
			break;
		case GetPathType.GetPathType_Mountain:
			UnchartedUIUtility.SendSweepSecretsDailyCopyNetTask(SecretsCopyType.SecretsCopyType_CaveRaid, _1.P1, _1, _1);
			break;
		case GetPathType.GetPathType_JiuRuTower:
		{
			JiuruTowerType iD = (JiuruTowerType)_1.ID;
			int jiuRuTowerSweepMaterialIndex = JiuRuTowerUtil.GetJiuRuTowerSweepMaterialIndex(iD, _1.NeedItemId);
			if (jiuRuTowerSweepMaterialIndex >= 0)
			{
				JiuRuTowerUtil.SweepJiuRuTower(iD, jiuRuTowerSweepMaterialIndex, _1, null, null);
			}
			break;
		}
		case GetPathType.GetPathType_JianghuPractice:
		{
			List<JianghuSweepItemInfo> sweepItemInfoList = JianghuPracticeUtil.GetSweepItemInfoList(_1.NeedItemId);
			JianghuPracticeUtil.SweepJiangHu(sweepItemInfoList.IsNullOrEmpty() ? null : sweepItemInfoList.get_Item(0), true);
			break;
		}
		case GetPathType.GetPathType_SpiritLight:
			UnchartedUIUtility.SpiritLightSweep(_1.ID, _1);
			break;
		}
	}

	public static GameFunctionType ItemApproachType2FunctionType(this GetPathType _1)
	{
		switch (_1)
		{
		case GetPathType.GetPathType_Card:
		case GetPathType.GetPathType_CardByHero:
			return GameFunctionType.GameFunctionType_Raffle;
		case GetPathType.GetPathType_CreateLife:
			return GameFunctionType.GameFunctionType_CreateLife;
		case GetPathType.GetPathType_Delegate:
			return GameFunctionType.GameFunctionType_DelegateMission;
		case GetPathType.GetPathType_Rift:
			return GameFunctionType.GameFunctionType_Rift;
		case GetPathType.GetPathType_SoulStoneSelect:
			return GameFunctionType.GameFunctionType_SoulStoneSelect;
		case GetPathType.GetPathType_SpiritLight:
			return GameFunctionType.GameFunctionType_SpiritLight;
		case GetPathType.GetPathType_OfflineArena:
			return GameFunctionType.GameFunctionType_Arena;
		case GetPathType.GetPathType_BlackMarket:
		case GetPathType.GetPathType_Honor:
		case GetPathType.GetPathType_PrestigeShop:
		case GetPathType.GetPathType_GuildShop:
		case GetPathType.GetPathType_FriendshipShop:
		case GetPathType.GetPathType_Crystal:
		case GetPathType.GetPathType_Recharge:
		case GetPathType.GetPathType_SpGift:
		case GetPathType.GetPathType_Store:
			return GameFunctionType.GameFunctionType_FriendshipShop;
		case GetPathType.GetPathType_GuildExpedition:
			return GameFunctionType.GameFunctionType_GuildExpedition;
		case GetPathType.GetPathType_CharacterStargazing:
			return GameFunctionType.GameFunctionType_CharacterStargazingUI;
		case GetPathType.GetPathType_Mountain:
			return GameFunctionType.GameFunctionType_Mountain;
		case GetPathType.GetPathType_JiuRuTower:
			return GameFunctionType.GameFunctionType_JiuruTower;
		case GetPathType.GetPathType_JianghuPractice:
			return GameFunctionType.GameFunctionType_CliqueChallenge;
		case GetPathType.GetPathType_AbysslChallenge:
			return GameFunctionType.GameFunctionType_AbysslChallenge;
		case GetPathType.GetPathType_TearlessGate:
			return GameFunctionType.GameFunctionType_TearlessGate;
		case GetPathType.GetPathType_ActivityStore:
			return GameFunctionType.GameFunctionType_ExchangeStore;
		case GetPathType.GetPathType_ExpInstance:
			return GameFunctionType.GameFunctionType_ExpInstance;
		case GetPathType.GetPathType_SouShenMission:
			return GameFunctionType.GameFunctionType_SouShenAchievement;
		case GetPathType.GetPathType_SouShenCardCompound:
			return GameFunctionType.GameFunctionType_SouShenRoll;
		case GetPathType.GetPathType_SouShenBattle:
			return GameFunctionType.GameFunctionType_SouShenMentorVolume;
		case GetPathType.GetPathType_Appoint:
			return GameFunctionType.GameFunctionType_AppointGetItem;
		case GetPathType.GetPathType_SoulAbyssNewHard:
			return GameFunctionType.GameFunctionType_AbysslChallengeNewHard;
		default:
			return GameFunctionType.GameFunctionType_None;
		}
	}

	public static bool StartUITaskByItemApproachData(GetPathData _1, UIIntent _1 = null, ItemGetApproachData _1 = null)
	{
		WindowJumpIntent windowJumpIntent = new WindowJumpIntent();
		StoreId storeId = GetStoreId(_1);
		if (storeId > StoreId.StoreId_None)
		{
			int num = _1?.NeedItemId ?? 0;
			int num2 = _1?.NeedCount ?? 0;
			return WindowJump.JumpToStore(storeId, GetGoodId(_1), _1, _1: false, num, num2);
		}
		windowJumpIntent.PushParam(_1.ID).PushParam(_1.P1).PushParam(_1);
		windowJumpIntent.m_prevIntent = _1;
		return WindowJump.JumpTo(_1.PathType.ItemApproachType2FunctionType(), windowJumpIntent);
	}

	public static bool IsJumpFunctionUnlock(GetPathData _1, bool _1)
	{
		StoreId storeId = GetStoreId(_1);
		if (storeId == StoreId.StoreId_UniversalMaterialStore)
		{
			return IsCommonStoreOpen(_1);
		}
		if (storeId > StoreId.StoreId_None)
		{
			return WindowJump.IsStoreOpen(storeId, _1, GetGoodId(_1));
		}
		return WindowJump.isJumpFunctionUnlock(_1.PathType.ItemApproachType2FunctionType(), _1.ID, _1.P1, _1);
	}

	public static bool CanOpenJumpFunction(GetPathData _1, bool _1)
	{
		StoreId storeId = GetStoreId(_1);
		if (storeId > StoreId.StoreId_None)
		{
			return WindowJump.IsStoreOpen(storeId, _1, GetGoodId(_1));
		}
		return WindowJump.CanOpenJumpFunction(_1.PathType.ItemApproachType2FunctionType(), _1.ID, _1.P1, _1);
	}

	public static bool IsCommonStoreOpen(GetPathData _1)
	{
		int num = 9901;
		int iD = _1.ID;
		ExchangeStore exchangeStore = GameStaticVar.gamePlayer._0024YVd(num);
		if (exchangeStore == null)
		{
			Debug.LogError("ActivityCampUICtrl storeInfo is null !!!" + num);
			return false;
		}
		foreach (ExchangeStoreItem item in exchangeStore._0024vhb())
		{
			if (item._0024hhb() == iD && item._0024ohb() == StoreItemUnlockType.StoreItemUnlockType_None)
			{
				return true;
			}
		}
		return false;
	}

	public static StoreId GetStoreId(GetPathData _1, int _1 = 0)
	{
		StoreId result = StoreId.StoreId_None;
		switch (_1.PathType)
		{
		case GetPathType.GetPathType_PrestigeShop:
			result = StoreId.StoreId_PrestigeShop;
			break;
		case GetPathType.GetPathType_Honor:
			result = StoreId.StoreId_Honor;
			break;
		case GetPathType.GetPathType_GuildShop:
			result = StoreId.StoreId_Union;
			break;
		case GetPathType.GetPathType_BlackMarket:
		case GetPathType.GetPathType_FriendshipShop:
			result = StoreId.StoreId_Friendship;
			break;
		case GetPathType.GetPathType_Crystal:
			result = StoreId.StoreId_Crystal;
			break;
		case GetPathType.GetPathType_SpGift:
			result = StoreId.StoreId_SpGift;
			break;
		case GetPathType.GetPathType_Recharge:
			result = StoreId.StoreId_Recharge;
			break;
		case GetPathType.GetPathType_Store:
		{
			int num = _1.ID;
			if (num == 0)
			{
				num = (int)StoreGiftUtility.GetGiftStoreIdOfContainFilterItem(_1);
			}
			result = StoreId.StoreId_SpGift;
			if (Enum.IsDefined(typeof(StoreId), num))
			{
				result = (StoreId)num;
			}
			break;
		}
		case GetPathType.GetPathType_CommonMaterial:
			result = StoreId.StoreId_UniversalMaterialStore;
			break;
		}
		return result;
	}

	public static int GetGoodId(GetPathData _1)
	{
		switch (_1.PathType)
		{
		case GetPathType.GetPathType_BlackMarket:
		case GetPathType.GetPathType_Honor:
		case GetPathType.GetPathType_PrestigeShop:
		case GetPathType.GetPathType_GuildShop:
		case GetPathType.GetPathType_FriendshipShop:
		case GetPathType.GetPathType_Crystal:
		case GetPathType.GetPathType_Recharge:
		case GetPathType.GetPathType_SpGift:
		case GetPathType.GetPathType_CommonMaterial:
			return _1.ID;
		case GetPathType.GetPathType_Store:
			return _1.P1;
		default:
			return 0;
		}
	}

	public static string GetApproachChallengeNumStr(GetPathData _1)
	{
		return string.Empty;
	}

	public static string GetApproachName(GetPathData _1)
	{
		ConfigDataNameForGetPathType configDataNameForGetPathType = ConfigDataLoader.Instance.GetConfigDataNameForGetPathType(_1.Name);
		string text = ((configDataNameForGetPathType != null) ? configDataNameForGetPathType.Content : string.Empty);
		if (_1.PathType == GetPathType.GetPathType_ActivityStore)
		{
			ILBOperationalActivityBase activityInfo = OperateActivityUIUtil.GetActivityInfo(_1.ID);
			if (activityInfo != null)
			{
				return string.Format(text, activityInfo._0024QIe().Title);
			}
		}
		else if (_1.PathType == GetPathType.GetPathType_Appoint)
		{
			ConfigDataAppointInfo configDataAppointInfo = ConfigDataLoader.Instance.GetConfigDataAppointInfo(_1.ID);
			if (configDataAppointInfo != null)
			{
				text = string.Format(text, configDataAppointInfo.GoTOStr);
			}
		}
		return text;
	}

	public static bool CheckHaveValidItemInActivityStore(int _1, int _1)
	{
		ILBOperationalActivityBase activityInfo = OperateActivityUIUtil.GetActivityInfo(_1);
		if (!OperateActivityUIUtil.IsValidActivity(activityInfo))
		{
			return false;
		}
		if (activityInfo._0024qIe() == OperationalActivityType.OperationalActivityType_BotGame)
		{
			BotGameGSEntryInfo botGameGSEntryInfo = GameStaticVar.gamePlayer._0024UkD();
			if (botGameGSEntryInfo == null)
			{
				return false;
			}
			if (botGameGSEntryInfo._0024tfb(GameStaticVar.gamePlayer._0024NTd()) < BotGameSeasonStage.BattleStage)
			{
				return false;
			}
		}
		int? recycleStoreInstanceId = ConfigDataExchangeStoreHelper.GetRecycleStoreInstanceId(_1);
		if (!recycleStoreInstanceId.HasValue)
		{
			return false;
		}
		int num = GameStaticVar.gamePlayer._0024uiD();
		ExchangeStore exchangeStore = GameStaticVar.gamePlayer._0024YVd(recycleStoreInstanceId.Value);
		if (exchangeStore == null || exchangeStore.Conf.StoreID == StoreId.StoreId_BackFlowExchange)
		{
			return false;
		}
		foreach (ExchangeStoreItem item in exchangeStore._0024vhb())
		{
			int _2 = 0;
			if (item._0024Hhb().ItemId == _1 && item._0024Thb(num, 1, out _2))
			{
				return true;
			}
		}
		return false;
	}

	public static GetPathData ProcessGetPathData(GetPathData _1, int _1)
	{
		if (_1.PathType == GetPathType.GetPathType_Store && _1.ID == 0)
		{
			return new GetPathData(_1)
			{
				ID = (int)StoreGiftUtility.GetGiftStoreIdOfContainFilterItem(_1),
				P1 = -_1
			};
		}
		if (_1.PathType == GetPathType.GetPathType_ActivityStore)
		{
			if (_1.ID != 0)
			{
				if (CheckHaveValidItemInActivityStore(_1.ID, _1))
				{
					return _1;
				}
			}
			else
			{
				GetPathData getPathData = null;
				DateTime dateTime = DateTime.MaxValue;
				foreach (int allRecycleStoreActivityId in ConfigDataExchangeStoreHelper.GetAllRecycleStoreActivityIds())
				{
					if (!CheckHaveValidItemInActivityStore(allRecycleStoreActivityId, _1))
					{
						continue;
					}
					DateTime dateTime2 = OperateActivityUIUtil.GetActivityInfo(allRecycleStoreActivityId)._0024SIe();
					if (!(dateTime2 > dateTime))
					{
						dateTime = dateTime2;
						if (getPathData == null)
						{
							getPathData = new GetPathData(_1);
						}
						getPathData.ID = allRecycleStoreActivityId;
					}
				}
				if (getPathData != null)
				{
					return getPathData;
				}
			}
			return null;
		}
		return _1;
	}
}
