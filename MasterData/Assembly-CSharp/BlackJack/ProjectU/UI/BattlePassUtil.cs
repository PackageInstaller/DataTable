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
		if (PlayerContext.GamePlayer._0024lpD(GameFunctionType.GameFunctionType_BattlePass, out var _) && activityInfo != null && activityInfo._0024jCe(PlayerContext.GetCurrServerTime()) && !UIUtility.CheckFunctionGMTClose(ClientFuncEntry.ClientFuncEntry_BattlePass, _1: false))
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

	public static string GetRealMoneySymbol(int _1)
	{
		string result = string.Format(ConfigDataUtils._0024KGb(StringTableId.StringTableId_RealMoneySymbol), string.Empty);
		ConfigDataLoader.Instance.GetConfigDataGiftStoreItemInfo(_1);
		return result;
	}

	public static double GetShowPrice(int _1)
	{
		return ConfigDataLoader.Instance.GetConfigDataGiftStoreItemInfo(_1).Price;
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
		if (PlayerContext.GamePlayer._0024PED() < 0)
		{
			Debug.LogError("BattlePassUtil.IsBattlePassStatueLegal BattlePass Level error");
		}
		return true;
	}

	public static bool IsBattlePassEnd()
	{
		return GetActivityInfo()?._0024iCe(PlayerContext.GetCurrServerTime()) ?? true;
	}

	public static bool CanGetRewardButtonShow(out int _1)
	{
		if (!PlayerContext.GamePlayer._0024OED(out var _, out _1))
		{
			return _1 == 3001;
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

	public static string TimeSpanToString(TimeSpan _1)
	{
		string value = ConfigDataUtils._0024KGb(StringTableId.StringTableId_Time_Day);
		string value2 = ConfigDataUtils._0024KGb(StringTableId.StringTableId_Time_Hour);
		string value3 = ConfigDataUtils._0024KGb(StringTableId.StringTableId_Time_Minute);
		StringBuilder stringBuilder = new StringBuilder();
		if (_1.Days > 0)
		{
			stringBuilder.Append(_1.Days.ToString());
			stringBuilder.Append(value);
			stringBuilder.Append(_1.Hours.ToString());
			stringBuilder.Append(value2);
			stringBuilder.Append(_1.Minutes.ToString());
			stringBuilder.Append(value3);
		}
		else if (_1.Hours > 0)
		{
			stringBuilder.Append(_1.Hours.ToString());
			stringBuilder.Append(value2);
			stringBuilder.Append(_1.Minutes.ToString());
			stringBuilder.Append(value3);
		}
		else
		{
			if (_1.Minutes < 1)
			{
				stringBuilder.Append("1");
			}
			else
			{
				stringBuilder.Append(_1.Minutes.ToString());
			}
			stringBuilder.Append(value3);
		}
		return stringBuilder.ToString();
	}

	public static List<ItemInfo> GetLevelRewardItemList(int _1, ConfigDataBattlePassLevelInfo _1, bool _1)
	{
		List<ItemInfo> list = new List<ItemInfo>();
		List<ItemInfo> dropGroupRewardList = GetDropGroupRewardList(_1.NormalReward);
		list.AddRange(dropGroupRewardList);
		if (_1 && !IsPremiumPassActivated(_1))
		{
			return list;
		}
		list.AddRange(GetDropGroupRewardList(_1.AdvanceReward));
		return list;
	}

	public static List<ItemInfo> GetDropGroupRewardList(int _1)
	{
		List<ItemInfo> list = new List<ItemInfo>();
		ConfigDataDropGroupInfo configDataDropGroupInfo = ConfigDataLoader.Instance.GetConfigDataDropGroupInfo(_1);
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

	public static bool IsPremiumPassActivated(int _1)
	{
		if (!IsNormalActivationBought(_1) && !IsAdvanceActivationBought(_1))
		{
			return PlayerContext.GamePlayer._0024RED();
		}
		return true;
	}

	public static bool IsAdvancePassActivated(int _1)
	{
		if (!HasAdvanceActivation())
		{
			return false;
		}
		if (!IsNormalActivationBought(_1) || !IsDifferencePriceActivationBought(_1))
		{
			return IsAdvanceActivationBought(_1);
		}
		return true;
	}

	public static bool IsNormalActivationBought(int _1)
	{
		return IsActivationBought(ConfigDataLoader.Instance.GetConfigDataBattlePassInfo(_1).NormalActivation);
	}

	public static bool IsAdvanceActivationBought(int _1)
	{
		if (!HasAdvanceActivation())
		{
			return false;
		}
		return IsActivationBought(ConfigDataLoader.Instance.GetConfigDataBattlePassInfo(_1).AdvanceActivition);
	}

	public static bool IsDifferencePriceActivationBought(int _1)
	{
		if (!HasAdvanceActivation())
		{
			return false;
		}
		return IsActivationBought(ConfigDataLoader.Instance.GetConfigDataBattlePassInfo(_1).DiffencePriceActivition);
	}

	public static bool IsActivationBought(int _1)
	{
		GiftStoreItem giftStoreItem = PlayerContext.GamePlayer._0024TTD(_1);
		if (giftStoreItem != null && giftStoreItem.BoughtNum > 0)
		{
			return true;
		}
		return false;
	}

	public static double GetActivationPrice(int _1)
	{
		return ConfigDataLoader.Instance.GetConfigDataGiftStoreItemInfo(_1).Price;
	}

	public static int GetCurBattlePassId()
	{
		return PlayerContext.GamePlayer._0024pED();
	}

	public static int GetBattlePassMissionComCount(MissionType _1)
	{
		int num = 0;
		if (_1 != MissionType.MissionType_BattlePass)
		{
			int totalWeeklyExp = GetTotalWeeklyExp();
			int num2 = ConfigDataUtils._0024mGb(ConfigableConstId.ConfigableConstId_BattlePassMaxExpPerWeek);
			if (totalWeeklyExp >= num2)
			{
				return num;
			}
		}
		foreach (ILBGamePlayerProcessingMissionBase item in PlayerContext.GamePlayer._0024TRD(_1))
		{
			if (item._0024hBe())
			{
				num++;
			}
		}
		return num;
	}

	public static int RewardComparer(BagItem _1, BagItem _1)
	{
		ItemFunType funType = _1.ItemConfig.FunType;
		ItemFunType funType2 = _1.ItemConfig.FunType;
		int sortNumByFunType = GetSortNumByFunType(funType);
		int num = GetSortNumByFunType(funType2) - sortNumByFunType;
		int num2 = _1.ItemConfig.Rarity - _1.ItemConfig.Rarity;
		int result = _1.m_itemId - _1.m_itemId;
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

	private static int GetSortNumByFunType(ItemFunType _1)
	{
		return _1 switch
		{
			ItemFunType.ItemFunType_SelfSkinBox => 10, 
			ItemFunType.ItemFunType_TreasureBox => 9, 
			ItemFunType.ItemFunType_SelfTreasureBox => 8, 
			ItemFunType.ItemFunType_AddEnergy => 7, 
			ItemFunType.ItemFunType_SoulParticle => 6, 
			_ => 0, 
		};
	}

	public static DateTime GetNextMissionRefreshTime(MissionType _1)
	{
		ILBOperationalActivityBase activityInfo = GetActivityInfo();
		if (activityInfo == null)
		{
			return DateTime.MaxValue;
		}
		DateTime dateTime = activityInfo._0024gCe();
		switch (_1)
		{
		case MissionType.MissionType_BattlePassWeekly:
		{
			PlayerContext.GetCurrServerTime();
			DateTime dateTime2 = PlayerContext.GamePlayer._0024BSD();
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

	public static int GetVoucherItemCount(ConfigDataGiftStoreItemInfo _1)
	{
		return 0;
	}

	public static int GetTotalWeeklyExp()
	{
		return ((GamePlayerBase)GameStaticVar.gamePlayer)._0024RLd()._0024Wne();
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
		return (GetActivityInfo()._0024gCe() - PlayerContext.GetCurrServerTime()).Days <= 7;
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
