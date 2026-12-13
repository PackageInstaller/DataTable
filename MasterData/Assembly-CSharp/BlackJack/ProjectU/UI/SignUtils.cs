using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public static class SignUtils
{
	public static List<List<ItemInfo>> GetMonthReward(int _1)
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext))
		{
			return null;
		}
		List<List<ItemInfo>> list = new List<List<ItemInfo>>();
		if (ConfigDataLoader.Instance.GetSignRewardDataInfo().MonthRewards.TryGetValue(_1, out var value))
		{
			DateTime currServerTime = projectUPlayerContext.GetCurrServerTime();
			for (int i = 1; i <= DateTime.DaysInMonth(currServerTime.Year, currServerTime.Month); i++)
			{
				if (value.SignRewards.TryGetValue(i, out var _))
				{
					list.Add(value.SignRewards.get_Item(i));
				}
			}
			return list;
		}
		Debug.LogError("have not sign Reward !");
		return null;
	}

	public static List<ItemInfo> GetSignRewardMonthList(int _1)
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext))
		{
			return null;
		}
		List<ItemInfo> list = new List<ItemInfo>();
		DateTime currServerTime = projectUPlayerContext.GetCurrServerTime();
		for (int i = 1; i <= DateTime.DaysInMonth(currServerTime.Year, currServerTime.Month); i++)
		{
			ItemInfo oneDaySignReward = GetOneDaySignReward(_1, i);
			list.Add(oneDaySignReward);
		}
		return list;
	}

	public static ItemInfo GetOneDaySignReward(int _1, int _1)
	{
		List<List<ItemInfo>> monthReward = GetMonthReward(_1);
		if (_1 <= monthReward.Count)
		{
			int index = _1 - 1;
			return monthReward.get_Item(index).get_Item(0);
		}
		Debug.LogError("Don't have SignDayReward!");
		return null;
	}

	public static string GetNumStr(int _1)
	{
		string empty = string.Empty;
		switch (_1)
		{
		default:
			return _1.ToString();
		case 0:
		case 1:
		case 2:
		case 3:
		case 4:
		case 5:
		case 6:
		case 7:
		case 8:
		case 9:
			return UIUtility.GetSingleChineseNumber(_1);
		case 10:
			return ConfigDataUtils._0024nGb(StringTableId.StringTableId_SignTip2);
		case 11:
		case 12:
		case 13:
		case 14:
		case 15:
		case 16:
		case 17:
		case 18:
		case 19:
		case 20:
		case 21:
		case 22:
		case 23:
		case 24:
		case 25:
		case 26:
		case 27:
		case 28:
		case 29:
		case 30:
		case 31:
		case 32:
		case 33:
		case 34:
		case 35:
		case 36:
		case 37:
		case 38:
		case 39:
		case 40:
		case 41:
		case 42:
		case 43:
		case 44:
		case 45:
		case 46:
		case 47:
		case 48:
		case 49:
		case 50:
		case 51:
		case 52:
		case 53:
		case 54:
		case 55:
		case 56:
		case 57:
		case 58:
		case 59:
		case 60:
		case 61:
		case 62:
		case 63:
		case 64:
		case 65:
		case 66:
		case 67:
		case 68:
		case 69:
		case 70:
		case 71:
		case 72:
		case 73:
		case 74:
		case 75:
		case 76:
		case 77:
		case 78:
		case 79:
		case 80:
		case 81:
		case 82:
		case 83:
		case 84:
		case 85:
		case 86:
		case 87:
		case 88:
		case 89:
		case 90:
		case 91:
		case 92:
		case 93:
		case 94:
		case 95:
		case 96:
		case 97:
		case 98:
		case 99:
		case 100:
		{
			int num = _1 / 10;
			int num2 = _1 % 10;
			empty = UIUtility.GetSingleChineseNumber(num) + "\n" + ConfigDataUtils._0024nGb(StringTableId.StringTableId_SignTip2);
			if (num2 != 0)
			{
				empty = empty + "\n" + UIUtility.GetSingleChineseNumber(num2);
			}
			return empty;
		}
		}
	}
}
