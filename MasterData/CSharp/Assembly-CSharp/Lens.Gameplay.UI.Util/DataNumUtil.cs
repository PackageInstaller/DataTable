using Azur.Gameplay.Table;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Managers.I18NManager;
using Lens.Gameplay.Modules.Azur;

namespace Lens.Gameplay.UI.Util;

public static class DataNumUtil
{
	private const long NumThousand = 1000L;

	private const long NumTenThousand = 10000L;

	private const long NumMillion = 1000000L;

	private const long NumHundredMillion = 100000000L;

	private const long NumBillion = 1000000000L;

	private static string GetTruncatedString(long num, long divisor)
	{
		long num2 = num / divisor;
		long num3 = num % divisor / (divisor / 10);
		if (num3 != 0L)
		{
			return $"{num2}.{num3}";
		}
		return num2.ToString();
	}

	public static string GetNumString(long num, bool needShowUnEnough = false)
	{
		if (num <= 0)
		{
			return num.ToString();
		}
		string text = "";
		I18NConst.ELanguage curLanguage = I18NManager.CurLanguage;
		if (curLanguage == I18NConst.ELanguage.Chs || curLanguage == I18NConst.ELanguage.Cht)
		{
			if (num >= 100000000)
			{
				text = string.Format(TDWordsTable.GetValue("ui_count_format_yi"), GetTruncatedString(num, 100000000L));
			}
			else
			{
				text = ((num < 10000) ? num.ToString() : string.Format(TDWordsTable.GetValue("ui_count_format_wan"), GetTruncatedString(num, 10000L)));
			}
		}
		else if (num >= 1000000000)
		{
			text = string.Format(TDWordsTable.GetValue("ui_count_format_b"), GetTruncatedString(num, 1000000000L));
		}
		else if (num >= 1000000)
		{
			text = string.Format(TDWordsTable.GetValue("ui_count_format_m"), GetTruncatedString(num, 1000000L));
		}
		else
		{
			text = ((num < 1000) ? num.ToString() : string.Format(TDWordsTable.GetValue("ui_count_format_k"), GetTruncatedString(num, 1000L)));
		}
		if (!needShowUnEnough)
		{
			return text;
		}
		return string.Format(TDWordsTable.GetValue("ui_common_parameter_03"), text);
	}

	public static string GetNumRatioString(long num, long needNum)
	{
		if (num >= needNum)
		{
			return string.Format(TDWordsTable.GetValue("ui_common_parameter_02"), GetNumString(num), GetNumString(needNum));
		}
		return string.Format(TDWordsTable.GetValue("ui_common_parameter_01"), GetNumString(num), GetNumString(needNum));
	}

	public static string GetItemNumRatio(int itemId, long needNum)
	{
		return GetNumRatioString(AzurWorld.ItemMgr.GetItemNum(3, itemId), needNum);
	}

	public static string GetItemNumRatio(int itemType, int itemId, long needNum)
	{
		return GetNumRatioString(AzurWorld.ItemMgr.GetItemNum(itemType, itemId), needNum);
	}

	public static string GetItemNumRatio(RewardData rewardData, long needNum)
	{
		return GetNumRatioString(AzurWorld.ItemMgr.GetItemNum(rewardData.itemType, rewardData.itemId), needNum);
	}

	public static string GetItemNumRatio(CommonItem itemData, long needNum)
	{
		return GetNumRatioString(AzurWorld.ItemMgr.GetItemNum((int)itemData.itemType, (int)itemData.itemId), needNum);
	}

	public static string GetItemNum(int itemId, long needNum)
	{
		int itemNum = AzurWorld.ItemMgr.GetItemNum(3, itemId);
		return GetNumString(itemNum, itemNum < needNum);
	}

	public static string GetItemNum(int itemType, int itemId, long needNum)
	{
		int itemNum = AzurWorld.ItemMgr.GetItemNum(itemType, itemId);
		return GetNumString(itemNum, itemNum < needNum);
	}

	public static string GetItemNum(RewardData rewardData, long needNum)
	{
		int itemNum = AzurWorld.ItemMgr.GetItemNum(rewardData.itemType, rewardData.itemId);
		return GetNumString(itemNum, itemNum < needNum);
	}

	public static string GetItemNum(CommonItem itemData, long needNum)
	{
		int itemNum = AzurWorld.ItemMgr.GetItemNum((int)itemData.itemType, (int)itemData.itemId);
		return GetNumString(itemNum, itemNum < needNum);
	}

	public static string GetNeedItemNum(int itemId, long needNum)
	{
		int itemNum = AzurWorld.ItemMgr.GetItemNum(3, itemId);
		return GetNumString(needNum, itemNum < needNum);
	}

	public static string GetNeedItemNum(int itemType, int itemId, long needNum)
	{
		int itemNum = AzurWorld.ItemMgr.GetItemNum(itemType, itemId);
		return GetNumString(needNum, itemNum < needNum);
	}

	public static string GetNeedItemNum(RewardData rewardData, long needNum)
	{
		int itemNum = AzurWorld.ItemMgr.GetItemNum(rewardData.itemType, rewardData.itemId);
		return GetNumString(needNum, itemNum < needNum);
	}

	public static string GetNeedItemNum(CommonItem itemData, long needNum)
	{
		int itemNum = AzurWorld.ItemMgr.GetItemNum((int)itemData.itemType, (int)itemData.itemId);
		return GetNumString(needNum, itemNum < needNum);
	}

	public static string GetNumPercentString(long num, bool needShowUnEnough = false)
	{
		if (!needShowUnEnough)
		{
			return string.Format(TDWordsTable.GetValue("ui_common_parameter_04"), GetNumString(num));
		}
		return string.Format(TDWordsTable.GetValue("ui_common_parameter_05"), GetNumString(num));
	}
}
