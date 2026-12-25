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
	public static bool IsApproachShow(GetPathData p1, int p2 = 0)
	{
		if (p1.PathType == GetPathType.GetPathType_CommonMaterial)
		{
			return UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_OmnipotentExchangeStore, p2: false);
		}
		if (p1.PathType == GetPathType.GetPathType_JianghuPractice)
		{
			return CanOpenJumpFunction(p1, p2: false);
		}
		if (p1.PathType == GetPathType.GetPathType_Store && p1.ID == 0)
		{
			return false;
		}
		return true;
	}

	public static bool IsApproachHaveEnter(GetPathData p1)
	{
		switch (p1.PathType)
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

	public static bool IsApproachCanSweep(GetPathData p1, bool p2, bool p3, ItemGetApproachData p4)
	{
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		if (p1 == null || projectUPlayerContext == null || projectUPlayerContext.GamePlayer == null)
		{
			return false;
		}
		if (!CanOpenJumpFunction(p1, p2))
		{
			return false;
		}
		int p5 = 0;
		bool p6 = false;
		bool flag = false;
		switch (p1.PathType)
		{
		case GetPathType.GetPathType_Rift:
			flag = projectUPlayerContext.GamePlayer._0024QXD(p1.P1, 1, out p5);
			break;
		case GetPathType.GetPathType_Mountain:
			flag = p1.P1 > 0 && UnchartedUIUtility.CanSweepSecretsDailyCopy(SecretsCopyType.SecretsCopyType_CaveRaid, p1.P1, out p6, out p5);
			break;
		case GetPathType.GetPathType_JiuRuTower:
		{
			JiuruTowerType iD = (JiuruTowerType)p1.ID;
			int jiuRuTowerSweepMaterialIndex = JiuRuTowerUtil.GetJiuRuTowerSweepMaterialIndex(iD, p4.NeedItemId);
			if (jiuRuTowerSweepMaterialIndex >= 0)
			{
				flag = projectUPlayerContext.GamePlayer._0024hBe(iD, jiuRuTowerSweepMaterialIndex, out p5);
			}
			break;
		}
		case GetPathType.GetPathType_JianghuPractice:
		{
			if (p1.P1 != 1)
			{
				return false;
			}
			List<JianghuSweepItemInfo> sweepItemInfoList = JianghuPracticeUtil.GetSweepItemInfoList(p4.NeedItemId);
			if (!sweepItemInfoList.IsNullOrEmpty() && sweepItemInfoList.get_Item(0).GetCurStoryLevelItemCount() > 0)
			{
				flag = true;
			}
			break;
		}
		case GetPathType.GetPathType_SpiritLight:
			if (p1.P1 != 0)
			{
				ConfigDataStoreSweepInfo configDataStoreSweepInfo = ConfigDataLoader.Instance.GetConfigDataStoreSweepInfo(p1.P1);
				if (configDataStoreSweepInfo != null && !configDataStoreSweepInfo.OpenCondition.IsNullOrEmpty())
				{
					flag = GameStaticVar.gamePlayer._0024cQD(configDataStoreSweepInfo.OpenCondition, out var _);
				}
			}
			break;
		}
		if (!p3 && p5 != 0)
		{
			flag = ((p5 == 2005 || p5 == 5105) ? true : false);
		}
		if (p2 && !flag)
		{
			CommonUtility.ShowErroCodesStringInfoAndSpecial(p5);
		}
		return flag;
	}

	public static void StartApproachSweep(GetPathData p1, ItemGetApproachData p2, Action p3 = null)
	{
		if (!IsApproachCanSweep(p1, p2: true, p3: true, p2))
		{
			return;
		}
		switch (p1.PathType)
		{
		case GetPathType.GetPathType_Rift:
			RiftUtils.StartRiftBattleSectionRaidNetTask(p1.P1, 1, p3, p2);
			break;
		case GetPathType.GetPathType_Mountain:
			UnchartedUIUtility.SendSweepSecretsDailyCopyNetTask(SecretsCopyType.SecretsCopyType_CaveRaid, p1.P1, p2, p3);
			break;
		case GetPathType.GetPathType_JiuRuTower:
		{
			JiuruTowerType iD = (JiuruTowerType)p1.ID;
			int jiuRuTowerSweepMaterialIndex = JiuRuTowerUtil.GetJiuRuTowerSweepMaterialIndex(iD, p2.NeedItemId);
			if (jiuRuTowerSweepMaterialIndex >= 0)
			{
				JiuRuTowerUtil.SweepJiuRuTower(iD, jiuRuTowerSweepMaterialIndex, p2, null, null);
			}
			break;
		}
		case GetPathType.GetPathType_JianghuPractice:
		{
			List<JianghuSweepItemInfo> sweepItemInfoList = JianghuPracticeUtil.GetSweepItemInfoList(p2.NeedItemId);
			JianghuPracticeUtil.SweepJiangHu(sweepItemInfoList.IsNullOrEmpty() ? null : sweepItemInfoList.get_Item(0), p2: true);
			break;
		}
		case GetPathType.GetPathType_SpiritLight:
			UnchartedUIUtility.SpiritLightSweep(p1.ID, p2);
			break;
		}
	}

	public static GameFunctionType ItemApproachType2FunctionType(this GetPathType p1)
	{
		switch (p1)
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

	public static bool StartUITaskByItemApproachData(GetPathData p1, UIIntent p2 = null, ItemGetApproachData p3 = null)
	{
		WindowJumpIntent windowJumpIntent = new WindowJumpIntent();
		StoreId storeId = GetStoreId(p1);
		if (storeId > StoreId.StoreId_None)
		{
			int p4 = p3?.NeedItemId ?? 0;
			int p5 = p3?.NeedCount ?? 0;
			return WindowJump.JumpToStore(storeId, GetGoodId(p1), p2, p4: false, p4, p5);
		}
		windowJumpIntent.PushParam(p1.ID).PushParam(p1.P1).PushParam(p3);
		windowJumpIntent.m_prevIntent = p2;
		return WindowJump.JumpTo(p1.PathType.ItemApproachType2FunctionType(), windowJumpIntent);
	}

	public static bool IsJumpFunctionUnlock(GetPathData p1, bool p2)
	{
		StoreId storeId = GetStoreId(p1);
		if (storeId == StoreId.StoreId_UniversalMaterialStore)
		{
			return IsCommonStoreOpen(p1);
		}
		if (storeId > StoreId.StoreId_None)
		{
			return WindowJump.IsStoreOpen(storeId, p2, GetGoodId(p1));
		}
		return WindowJump.isJumpFunctionUnlock(p1.PathType.ItemApproachType2FunctionType(), p1.ID, p1.P1, p2);
	}

	public static bool CanOpenJumpFunction(GetPathData p1, bool p2)
	{
		StoreId storeId = GetStoreId(p1);
		if (storeId > StoreId.StoreId_None)
		{
			return WindowJump.IsStoreOpen(storeId, p2, GetGoodId(p1));
		}
		return WindowJump.CanOpenJumpFunction(p1.PathType.ItemApproachType2FunctionType(), p1.ID, p1.P1, p2);
	}

	public static bool IsCommonStoreOpen(GetPathData p1)
	{
		int p2 = 9901;
		int iD = p1.ID;
		ExchangeStore exchangeStore = GameStaticVar.gamePlayer._0024Axd(p2);
		if (exchangeStore == null)
		{
			Debug.LogError("ActivityCampUICtrl storeInfo is null !!!" + p2);
			return false;
		}
		foreach (ExchangeStoreItem item in exchangeStore._0024bib())
		{
			if (item._0024nHb() == iD && item._0024uHb() == StoreItemUnlockType.StoreItemUnlockType_None)
			{
				return true;
			}
		}
		return false;
	}

	public static StoreId GetStoreId(GetPathData p1, int p2 = 0)
	{
		StoreId result = StoreId.StoreId_None;
		switch (p1.PathType)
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
			int num = p1.ID;
			if (num == 0)
			{
				num = (int)StoreGiftUtility.GetGiftStoreIdOfContainFilterItem(p2);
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

	public static int GetGoodId(GetPathData p1)
	{
		switch (p1.PathType)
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
			return p1.ID;
		case GetPathType.GetPathType_Store:
			return p1.P1;
		default:
			return 0;
		}
	}

	public static string GetApproachChallengeNumStr(GetPathData p1)
	{
		return string.Empty;
	}

	public static string GetApproachName(GetPathData p1)
	{
		ConfigDataNameForGetPathType configDataNameForGetPathType = ConfigDataLoader.Instance.GetConfigDataNameForGetPathType(p1.Name);
		string text = ((configDataNameForGetPathType != null) ? configDataNameForGetPathType.Content : string.Empty);
		if (p1.PathType == GetPathType.GetPathType_ActivityStore)
		{
			ILBOperationalActivityBase activityInfo = OperateActivityUIUtil.GetActivityInfo(p1.ID);
			if (activityInfo != null)
			{
				return string.Format(text, activityInfo._0024Fke().Title);
			}
		}
		else if (p1.PathType == GetPathType.GetPathType_Appoint)
		{
			ConfigDataAppointInfo configDataAppointInfo = ConfigDataLoader.Instance.GetConfigDataAppointInfo(p1.ID);
			if (configDataAppointInfo != null)
			{
				text = string.Format(text, configDataAppointInfo.GoTOStr);
			}
		}
		return text;
	}

	public static bool CheckHaveValidItemInActivityStore(int p1, int p2)
	{
		ILBOperationalActivityBase activityInfo = OperateActivityUIUtil.GetActivityInfo(p1);
		if (!OperateActivityUIUtil.IsValidActivity(activityInfo))
		{
			return false;
		}
		if (activityInfo._0024fke() == OperationalActivityType.OperationalActivityType_BotGame)
		{
			BotGameGSEntryInfo botGameGSEntryInfo = GameStaticVar.gamePlayer._0024WlD();
			if (botGameGSEntryInfo == null)
			{
				return false;
			}
			if (botGameGSEntryInfo._0024zFb(GameStaticVar.gamePlayer._0024PUd()) < BotGameSeasonStage.BattleStage)
			{
				return false;
			}
		}
		int? recycleStoreInstanceId = ConfigDataExchangeStoreHelper.GetRecycleStoreInstanceId(p1);
		if (!recycleStoreInstanceId.HasValue)
		{
			return false;
		}
		int p3 = GameStaticVar.gamePlayer._0024wjD();
		ExchangeStore exchangeStore = GameStaticVar.gamePlayer._0024Axd(recycleStoreInstanceId.Value);
		if (exchangeStore == null || exchangeStore.Conf.StoreID == StoreId.StoreId_BackFlowExchange)
		{
			return false;
		}
		foreach (ExchangeStoreItem item in exchangeStore._0024bib())
		{
			int p4 = 0;
			if (item._0024NHb().ItemId == p2 && item._0024ZHb(p3, 1, out p4))
			{
				return true;
			}
		}
		return false;
	}

	public static GetPathData ProcessGetPathData(GetPathData p1, int p2)
	{
		if (p1.PathType == GetPathType.GetPathType_Store && p1.ID == 0)
		{
			return new GetPathData(p1)
			{
				ID = (int)StoreGiftUtility.GetGiftStoreIdOfContainFilterItem(p2),
				P1 = -p2
			};
		}
		if (p1.PathType == GetPathType.GetPathType_ActivityStore)
		{
			if (p1.ID != 0)
			{
				if (CheckHaveValidItemInActivityStore(p1.ID, p2))
				{
					return p1;
				}
			}
			else
			{
				GetPathData getPathData = null;
				DateTime dateTime = DateTime.MaxValue;
				foreach (int allRecycleStoreActivityId in ConfigDataExchangeStoreHelper.GetAllRecycleStoreActivityIds())
				{
					if (!CheckHaveValidItemInActivityStore(allRecycleStoreActivityId, p2))
					{
						continue;
					}
					DateTime dateTime2 = OperateActivityUIUtil.GetActivityInfo(allRecycleStoreActivityId)._0024Hke();
					if (!(dateTime2 > dateTime))
					{
						dateTime = dateTime2;
						if (getPathData == null)
						{
							getPathData = new GetPathData(p1);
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
		return p1;
	}
}
