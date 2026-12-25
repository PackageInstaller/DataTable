using System;
using System.Collections.Generic;
using System.Text;
using BlackJack.BJFramework.Runtime;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public static class BattlePassUtil
{
	private static ProjectUPlayerContext PlayerContext => GameManager.Instance.PlayerContext as ProjectUPlayerContext;

	public static bool IsBattlePassOpen()
	{
		ILBOperationalActivityBase activityInfo = GetActivityInfo();
		if (PlayerContext.GamePlayer._0024dVD(GameFunctionType.GameFunctionType_BattlePass, out var _) && activityInfo != null && activityInfo._0024kke(PlayerContext.GetCurrServerTime()) && !UIUtility.CheckFunctionGMTClose(ClientFuncEntry.ClientFuncEntry_BattlePass, p2: false))
		{
			return IsBattlePassStatueLegal();
		}
		return false;
	}

	public static bool IsActiveButtonShow()
	{
		int curBattlePassId = GetCurBattlePassId();
		if (HasAdvanceActivation())
		{
			if (!IsAdvanceActivationBought(curBattlePassId))
			{
				if (IsNormalActivationBought(curBattlePassId))
				{
					return !IsDifferencePriceActivationBought(curBattlePassId);
				}
				return true;
			}
			return false;
		}
		return !IsNormalActivationBought(curBattlePassId);
	}

	public static bool HasAdvanceActivation()
	{
		ConfigDataBattlePassInfo configDataBattlePassInfo = ConfigDataLoader.Instance.GetConfigDataBattlePassInfo(GetCurBattlePassId());
		if (configDataBattlePassInfo == null)
		{
			return false;
		}
		if (ConfigDataLoader.Instance.GetConfigDataGiftStoreItemInfo(configDataBattlePassInfo.AdvanceActivition) == null)
		{
			return false;
		}
		if (ConfigDataLoader.Instance.GetConfigDataBattlePassActivationShowInfo(configDataBattlePassInfo.AdvanceActivationShowID) == null)
		{
			return false;
		}
		return true;
	}

	public static string GetRealMoneySymbol(int p1)
	{
		string result = string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_RealMoneySymbol), string.Empty);
		ConfigDataLoader.Instance.GetConfigDataGiftStoreItemInfo(p1);
		return result;
	}

	public static double GetShowPrice(int p1)
	{
		return ConfigDataLoader.Instance.GetConfigDataGiftStoreItemInfo(p1).Price;
	}

	public static double GetAdvanceOrginalPrice()
	{
		if (!HasAdvanceActivation())
		{
			return 0.0;
		}
		ConfigDataBattlePassInfo configDataBattlePassInfo = ConfigDataLoader.Instance.GetConfigDataBattlePassInfo(GetCurBattlePassId());
		return GetShowPrice(configDataBattlePassInfo.NormalActivation) + GetShowPrice(configDataBattlePassInfo.DiffencePriceActivition);
	}

	public static bool IsBattlePassStatueLegal()
	{
		if (PlayerContext.GamePlayer._0024qKD() < 0)
		{
			Debug.LogError("BattlePassUtil.IsBattlePassStatueLegal BattlePass Level error");
		}
		return true;
	}

	public static bool IsBattlePassEnd()
	{
		return GetActivityInfo()?._0024jke(PlayerContext.GetCurrServerTime()) ?? true;
	}

	public static bool CanGetRewardButtonShow(out int p1)
	{
		if (!PlayerContext.GamePlayer._0024pKD(out var _, out p1))
		{
			return p1 == 3001;
		}
		return true;
	}

	public static ILBOperationalActivityBase GetActivityInfo()
	{
		ConfigDataBattlePassInfo configDataBattlePassInfo = ConfigDataLoader.Instance.GetConfigDataBattlePassInfo(GetCurBattlePassId());
		if (configDataBattlePassInfo == null)
		{
			return null;
		}
		return OperateActivityUIUtil.GetActivityInfo(configDataBattlePassInfo.ActivityId);
	}

	public static string TimeSpanToString(TimeSpan p1)
	{
		string value = ConfigDataUtils._0024thb(StringTableId.StringTableId_Time_Day);
		string value2 = ConfigDataUtils._0024thb(StringTableId.StringTableId_Time_Hour);
		string value3 = ConfigDataUtils._0024thb(StringTableId.StringTableId_Time_Minute);
		StringBuilder stringBuilder = new StringBuilder();
		if (p1.Days > 0)
		{
			stringBuilder.Append(p1.Days.ToString());
			stringBuilder.Append(value);
			stringBuilder.Append(p1.Hours.ToString());
			stringBuilder.Append(value2);
			stringBuilder.Append(p1.Minutes.ToString());
			stringBuilder.Append(value3);
		}
		else if (p1.Hours > 0)
		{
			stringBuilder.Append(p1.Hours.ToString());
			stringBuilder.Append(value2);
			stringBuilder.Append(p1.Minutes.ToString());
			stringBuilder.Append(value3);
		}
		else
		{
			if (p1.Minutes < 1)
			{
				stringBuilder.Append("1");
			}
			else
			{
				stringBuilder.Append(p1.Minutes.ToString());
			}
			stringBuilder.Append(value3);
		}
		return stringBuilder.ToString();
	}

	public static List<ItemInfo> GetLevelRewardItemList(int p1, ConfigDataBattlePassLevelInfo p2, bool p3)
	{
		List<ItemInfo> list = new List<ItemInfo>();
		List<ItemInfo> dropGroupRewardList = GetDropGroupRewardList(p2.NormalReward);
		list.AddRange(dropGroupRewardList);
		if (p3 && !IsPremiumPassActivated(p1))
		{
			return list;
		}
		list.AddRange(GetDropGroupRewardList(p2.AdvanceReward));
		return list;
	}

	public static List<ItemInfo> GetDropGroupRewardList(int p1)
	{
		List<ItemInfo> list = new List<ItemInfo>();
		ConfigDataDropGroupInfo configDataDropGroupInfo = ConfigDataLoader.Instance.GetConfigDataDropGroupInfo(p1);
		if (configDataDropGroupInfo == null || configDataDropGroupInfo.ConstantDropIds.Count <= 0)
		{
			return list;
		}
		ConfigDataDropRewardInfo configDataDropRewardInfo = ConfigDataLoader.Instance.GetConfigDataDropRewardInfo(configDataDropGroupInfo.ConstantDropIds.get_Item(0));
		if (configDataDropRewardInfo != null)
		{
			list.AddRange(configDataDropRewardInfo.DropRewards);
		}
		return list;
	}

	public static bool IsPremiumPassActivated(int p1)
	{
		if (!IsNormalActivationBought(p1) && !IsAdvanceActivationBought(p1))
		{
			return PlayerContext.GamePlayer._0024sKD();
		}
		return true;
	}

	public static bool IsAdvancePassActivated(int p1)
	{
		if (!HasAdvanceActivation())
		{
			return false;
		}
		if (!IsNormalActivationBought(p1) || !IsDifferencePriceActivationBought(p1))
		{
			return IsAdvanceActivationBought(p1);
		}
		return true;
	}

	public static bool IsNormalActivationBought(int p1)
	{
		return IsActivationBought(ConfigDataLoader.Instance.GetConfigDataBattlePassInfo(p1).NormalActivation);
	}

	public static bool IsAdvanceActivationBought(int p1)
	{
		if (!HasAdvanceActivation())
		{
			return false;
		}
		return IsActivationBought(ConfigDataLoader.Instance.GetConfigDataBattlePassInfo(p1).AdvanceActivition);
	}

	public static bool IsDifferencePriceActivationBought(int p1)
	{
		if (!HasAdvanceActivation())
		{
			return false;
		}
		return IsActivationBought(ConfigDataLoader.Instance.GetConfigDataBattlePassInfo(p1).DiffencePriceActivition);
	}

	public static bool IsActivationBought(int p1)
	{
		GiftStoreItem giftStoreItem = PlayerContext.GamePlayer._0024nae(p1);
		if (giftStoreItem != null && giftStoreItem.BoughtNum > 0)
		{
			return true;
		}
		return false;
	}

	public static double GetActivationPrice(int p1)
	{
		return ConfigDataLoader.Instance.GetConfigDataGiftStoreItemInfo(p1).Price;
	}

	public static int GetCurBattlePassId()
	{
		return PlayerContext.GamePlayer._0024PKD();
	}

	public static int GetBattlePassMissionComCount(MissionType p1)
	{
		int num = 0;
		if (p1 != MissionType.MissionType_BattlePass)
		{
			int totalWeeklyExp = GetTotalWeeklyExp();
			int num2 = ConfigDataUtils._0024Uhb(ConfigableConstId.ConfigableConstId_BattlePassMaxExpPerWeek);
			if (totalWeeklyExp >= num2)
			{
				return num;
			}
		}
		foreach (ILBGamePlayerProcessingMissionBase item in PlayerContext.GamePlayer._0024nyD(p1))
		{
			if (item._0024ije())
			{
				num++;
			}
		}
		return num;
	}

	public static int RewardComparer(BagItem p1, BagItem p2)
	{
		ItemFunType funType = p1.ItemConfig.FunType;
		ItemFunType funType2 = p2.ItemConfig.FunType;
		int sortNumByFunType = GetSortNumByFunType(funType);
		int num = GetSortNumByFunType(funType2) - sortNumByFunType;
		int num2 = p2.ItemConfig.Rarity - p1.ItemConfig.Rarity;
		int result = p1.m_itemId - p2.m_itemId;
		int num3 = 0;
		if (num != 0)
		{
			return num;
		}
		if (num2 != 0)
		{
			return num2;
		}
		return result;
	}

	private static int GetSortNumByFunType(ItemFunType p1)
	{
		return p1 switch
		{
			ItemFunType.ItemFunType_SelfSkinBox => 10, 
			ItemFunType.ItemFunType_TreasureBox => 9, 
			ItemFunType.ItemFunType_SelfTreasureBox => 8, 
			ItemFunType.ItemFunType_AddEnergy => 7, 
			ItemFunType.ItemFunType_SoulParticle => 6, 
			_ => 0, 
		};
	}

	public static DateTime GetNextMissionRefreshTime(MissionType p1)
	{
		ILBOperationalActivityBase activityInfo = GetActivityInfo();
		if (activityInfo == null)
		{
			return DateTime.MaxValue;
		}
		DateTime dateTime = activityInfo._0024hke();
		switch (p1)
		{
		case MissionType.MissionType_BattlePassWeekly:
		{
			PlayerContext.GetCurrServerTime();
			DateTime dateTime2 = PlayerContext.GamePlayer._0024vYD();
			if (!(dateTime2 > dateTime))
			{
				return dateTime2;
			}
			return dateTime;
		}
		case MissionType.MissionType_BattlePass:
			return dateTime;
		default:
			return PlayerContext.GetCurrServerTime();
		}
	}

	public static int GetVoucherItemCount(ConfigDataGiftStoreItemInfo p1)
	{
		return 0;
	}

	public static int GetTotalWeeklyExp()
	{
		return ((GamePlayerBase)GameStaticVar.gamePlayer)._0024Wrd()._0024Fve();
	}

	public static bool CanShowBugLevelTip()
	{
		int curBattlePassId = GetCurBattlePassId();
		if (!IsPremiumPassActivated(curBattlePassId))
		{
			return false;
		}
		if (IsAdvancePassActivated(curBattlePassId))
		{
			return false;
		}
		return (GetActivityInfo()._0024hke() - PlayerContext.GetCurrServerTime()).Days <= 7;
	}

	public static string GetBattlePassWeekExpGetProgressStr()
	{
		ConfigDataBattlePassInfo configDataBattlePassInfo = ConfigDataLoader.Instance.GetConfigDataBattlePassInfo(GetCurBattlePassId());
		if (configDataBattlePassInfo == null)
		{
			return null;
		}
		int weekExpLimit = configDataBattlePassInfo.WeekExpLimit;
		int num = GetTotalWeeklyExp();
		string format = "{0}/{1}";
		if (num >= weekExpLimit)
		{
			num = weekExpLimit;
			format = "<color=red>{0}/{1}</color>";
		}
		return string.Format(format, num, weekExpLimit);
	}
}
