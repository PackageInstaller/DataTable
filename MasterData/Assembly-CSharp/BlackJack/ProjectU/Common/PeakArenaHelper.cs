using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using BlackJack.UtilityTools;

namespace BlackJack.ProjectU.Common;

public static class PeakArenaHelper
{
	private static readonly Dictionary<int, int> _0024PMA = new Dictionary<int, int>
	{
		{ 256, 1 },
		{ 128, 2 },
		{ 64, 3 },
		{ 32, 4 },
		{ 16, 5 },
		{ 8, 6 },
		{ 4, 7 },
		{ 2, 8 }
	};

	private static readonly int[] _0024qMA = new int[128]
	{
		7, 8, 9, 10, 13, 14, 15, 16, 21, 22,
		23, 24, 27, 28, 29, 30, 37, 38, 39, 40,
		43, 44, 45, 46, 51, 52, 53, 54, 57, 58,
		59, 60, 69, 70, 71, 72, 75, 76, 77, 78,
		83, 84, 85, 86, 89, 90, 91, 92, 99, 100,
		101, 102, 105, 106, 107, 108, 113, 114, 115, 116,
		119, 120, 121, 122, 133, 134, 135, 136, 139, 140,
		141, 142, 147, 148, 149, 150, 153, 154, 155, 156,
		163, 164, 165, 166, 169, 170, 171, 172, 177, 178,
		179, 180, 183, 184, 185, 186, 195, 196, 197, 198,
		201, 202, 203, 204, 209, 210, 211, 212, 215, 216,
		217, 218, 225, 226, 227, 228, 231, 232, 233, 234,
		239, 240, 241, 242, 245, 246, 247, 248
	};

	private static readonly int[] _0024QMA = new int[64]
	{
		6, 11, 12, 17, 20, 25, 26, 31, 36, 41,
		42, 47, 50, 55, 56, 61, 68, 73, 74, 79,
		82, 87, 88, 93, 98, 103, 104, 109, 112, 117,
		118, 123, 132, 137, 138, 143, 146, 151, 152, 157,
		162, 167, 168, 173, 176, 181, 182, 187, 194, 199,
		200, 205, 208, 213, 214, 219, 224, 229, 230, 235,
		238, 243, 244, 249
	};

	private static readonly int[] _0024rMA = new int[32]
	{
		5, 18, 19, 32, 35, 48, 49, 62, 67, 80,
		81, 94, 97, 110, 111, 124, 131, 144, 145, 158,
		161, 174, 175, 188, 193, 206, 207, 220, 223, 236,
		237, 250
	};

	private static readonly int[] _0024RMA = new int[16]
	{
		4, 33, 34, 63, 66, 95, 96, 125, 130, 159,
		160, 189, 192, 221, 222, 251
	};

	private static readonly int[] _0024sMA = new int[8] { 3, 64, 65, 126, 129, 190, 191, 252 };

	private static readonly int[] _0024SMA = new int[4] { 2, 127, 128, 253 };

	private static readonly int[] _0024tMA = new int[2] { 1, 254 };

	private static readonly int[] _0024TMA = new int[1];

	private static readonly Dictionary<int, int[]> _0024uMA = new Dictionary<int, int[]>
	{
		{ 1, _0024qMA },
		{ 2, _0024QMA },
		{ 3, _0024rMA },
		{ 4, _0024RMA },
		{ 5, _0024sMA },
		{ 6, _0024SMA },
		{ 7, _0024tMA },
		{ 8, _0024TMA }
	};

	public static int _0024Hkb(DateTime p1)
	{
		foreach (KeyValuePair<int, ConfigDataPeakArenaSeasonInfo> item in ConfigDataLoader.Instance.GetAllConfigDataPeakArenaSeasonInfo())
		{
			ConfigDataPeakArenaSeasonInfo value = item.Value;
			if (value.StartDate <= p1 && p1 < value.FinishDate)
			{
				return item.Key;
			}
		}
		return -1;
	}

	public static int _0024ikb(DateTime p1)
	{
		foreach (KeyValuePair<int, ConfigDataPeakArenaSeasonInfo> item in ConfigDataLoader.Instance.GetAllConfigDataPeakArenaSeasonInfo())
		{
			ConfigDataPeakArenaSeasonInfo value = item.Value;
			if (value.StartDate <= p1 && p1 < value.FinishDate)
			{
				return value.PlayOffSeasonNum;
			}
		}
		return -1;
	}

	public static int _0024Ikb(DateTime p1)
	{
		int result = -1;
		DateTime dateTime = DateTime.MinValue;
		foreach (KeyValuePair<int, ConfigDataPeakArenaSeasonInfo> item in ConfigDataLoader.Instance.GetAllConfigDataPeakArenaSeasonInfo())
		{
			ConfigDataPeakArenaSeasonInfo value = item.Value;
			DateTime finishDate = value.FinishDate;
			if (!(p1 <= finishDate) && (dateTime == DateTime.MinValue || finishDate > dateTime))
			{
				result = value.ID;
				dateTime = finishDate;
			}
		}
		return result;
	}

	public static bool _0024jkb(DateTime p1, DateTime p2)
	{
		return p1.StartOfWeek(DayOfWeek.Monday) != p2.StartOfWeek(DayOfWeek.Monday);
	}

	public static ConfigDataPeakArenaSeasonInfo _0024Jkb(DateTime p1)
	{
		foreach (KeyValuePair<int, ConfigDataPeakArenaSeasonInfo> item in ConfigDataLoader.Instance.GetAllConfigDataPeakArenaSeasonInfo())
		{
			ConfigDataPeakArenaSeasonInfo value = item.Value;
			if (value.StartDate <= p1 && p1 < value.FinishDate)
			{
				return value;
			}
		}
		return null;
	}

	public static bool _0024kkb(DateTime p1)
	{
		ConfigDataPeakArenaSeasonInfo configDataPeakArenaSeasonInfo = _0024Jkb(p1);
		if (configDataPeakArenaSeasonInfo == null)
		{
			return true;
		}
		return configDataPeakArenaSeasonInfo.StartDate.AddDays(configDataPeakArenaSeasonInfo.PointRaceWeeks * 7) <= p1;
	}

	public static int _0024Kkb(DateTime p1)
	{
		ConfigDataPeakArenaSeasonInfo configDataPeakArenaSeasonInfo = _0024Jkb(p1);
		if (configDataPeakArenaSeasonInfo == null)
		{
			return -1;
		}
		if (configDataPeakArenaSeasonInfo.PlayOff256StartDateTime <= p1 && p1 < configDataPeakArenaSeasonInfo.PlayOff128StartDateTime)
		{
			return 1;
		}
		if (configDataPeakArenaSeasonInfo.PlayOff128StartDateTime <= p1 && p1 < configDataPeakArenaSeasonInfo.PlayOff64StartDateTime)
		{
			return 2;
		}
		if (configDataPeakArenaSeasonInfo.PlayOff64StartDateTime <= p1 && p1 < configDataPeakArenaSeasonInfo.PlayOff32StartDateTime)
		{
			return 3;
		}
		if (configDataPeakArenaSeasonInfo.PlayOff32StartDateTime <= p1 && p1 < configDataPeakArenaSeasonInfo.PlayOff16StartDateTime)
		{
			return 4;
		}
		if (configDataPeakArenaSeasonInfo.PlayOff16StartDateTime <= p1 && p1 < configDataPeakArenaSeasonInfo.PlayOff8StartDateTime)
		{
			return 5;
		}
		if (configDataPeakArenaSeasonInfo.PlayOff8StartDateTime <= p1 && p1 < configDataPeakArenaSeasonInfo.PlayOff4StartDateTime)
		{
			return 6;
		}
		if (configDataPeakArenaSeasonInfo.PlayOff4StartDateTime <= p1 && p1 < configDataPeakArenaSeasonInfo.PlayOff2StartDateTime)
		{
			return 7;
		}
		if (configDataPeakArenaSeasonInfo.PlayOff2StartDateTime <= p1 && p1 < configDataPeakArenaSeasonInfo.FinishDate)
		{
			return 8;
		}
		return 0;
	}

	public static DateTime _0024lkb(DateTime p1, int p2)
	{
		ConfigDataPeakArenaSeasonInfo configDataPeakArenaSeasonInfo = _0024Jkb(p1);
		if (configDataPeakArenaSeasonInfo == null)
		{
			return DateTime.MaxValue;
		}
		return p2 switch
		{
			1 => configDataPeakArenaSeasonInfo.PlayOff256StartDateTime, 
			2 => configDataPeakArenaSeasonInfo.PlayOff128StartDateTime, 
			3 => configDataPeakArenaSeasonInfo.PlayOff64StartDateTime, 
			4 => configDataPeakArenaSeasonInfo.PlayOff32StartDateTime, 
			5 => configDataPeakArenaSeasonInfo.PlayOff16StartDateTime, 
			6 => configDataPeakArenaSeasonInfo.PlayOff8StartDateTime, 
			7 => configDataPeakArenaSeasonInfo.PlayOff4StartDateTime, 
			8 => configDataPeakArenaSeasonInfo.PlayOff2StartDateTime, 
			_ => DateTime.MaxValue, 
		};
	}

	public static bool _0024Lkb(this string p1)
	{
		return !string.IsNullOrEmpty(p1);
	}

	public static bool _0024mkb(this string p1)
	{
		if (!string.IsNullOrEmpty(p1))
		{
			return p1 != "0";
		}
		return false;
	}

	public static int _0024Mkb(int p1, bool p2)
	{
		if (p2)
		{
			if (p1 == 8)
			{
				return 0;
			}
			return MiscExtensions.Pow(2, 8 - p1);
		}
		if (p1 == 8)
		{
			return 1;
		}
		return MiscExtensions.Pow(2, 8 - p1 + 1);
	}

	public static ConfigDataPeakArenaSeasonInfo _0024nkb(DateTime p1)
	{
		TimeSpan timeSpan = TimeSpan.MaxValue;
		ConfigDataPeakArenaSeasonInfo result = null;
		foreach (KeyValuePair<int, ConfigDataPeakArenaSeasonInfo> item in ConfigDataLoader.Instance.GetAllConfigDataPeakArenaSeasonInfo())
		{
			if (!(p1 >= item.Value.StartDate))
			{
				TimeSpan timeSpan2 = item.Value.StartDate - p1;
				if (timeSpan2 < timeSpan)
				{
					timeSpan = timeSpan2;
					result = item.Value;
				}
			}
		}
		return result;
	}

	public static ConfigDataPeakArenaSeasonInfo _0024Nkb(DateTime p1)
	{
		TimeSpan timeSpan = TimeSpan.MaxValue;
		ConfigDataPeakArenaSeasonInfo result = null;
		foreach (KeyValuePair<int, ConfigDataPeakArenaSeasonInfo> item in ConfigDataLoader.Instance.GetAllConfigDataPeakArenaSeasonInfo())
		{
			if (!(p1 < item.Value.StartDate))
			{
				TimeSpan timeSpan2 = p1 - item.Value.StartDate;
				if (timeSpan2 < timeSpan)
				{
					timeSpan = timeSpan2;
					result = item.Value;
				}
			}
		}
		return result;
	}

	public static bool _0024okb(this ConfigDataPeakArenaSeasonInfo p1, int p2, DateTime p3)
	{
		DebugUtility._0024VDb("SetCurrentPlayOffStartTime, stage:{0}, time:{1}", p2, p3);
		switch (p2)
		{
		case 256:
			if (p3 > p1.PlayOff128StartDateTime)
			{
				return false;
			}
			p1.PointRaceWeeks = 0;
			p1.PlayOff256StartDateTime = p3;
			break;
		case 128:
			if (p3 > p1.PlayOff64StartDateTime || p3 < p1.PlayOff256StartDateTime)
			{
				return false;
			}
			p1.PlayOff128StartDateTime = p3;
			break;
		case 64:
			if (p3 > p1.PlayOff32StartDateTime || p3 < p1.PlayOff128StartDateTime)
			{
				return false;
			}
			p1.PlayOff64StartDateTime = p3;
			break;
		case 32:
			if (p3 > p1.PlayOff16StartDateTime || p3 < p1.PlayOff64StartDateTime)
			{
				return false;
			}
			p1.PlayOff32StartDateTime = p3;
			break;
		case 16:
			if (p3 > p1.PlayOff8StartDateTime || p3 < p1.PlayOff32StartDateTime)
			{
				return false;
			}
			p1.PlayOff16StartDateTime = p3;
			break;
		case 8:
			if (p3 > p1.PlayOff4StartDateTime || p3 < p1.PlayOff16StartDateTime)
			{
				return false;
			}
			p1.PlayOff8StartDateTime = p3;
			break;
		case 4:
			if (p3 > p1.PlayOff2StartDateTime || p3 < p1.PlayOff8StartDateTime)
			{
				return false;
			}
			p1.PlayOff4StartDateTime = p3;
			break;
		case 2:
			if (p3 < p1.PlayOff4StartDateTime)
			{
				return false;
			}
			p1.PlayOff2StartDateTime = p3;
			break;
		default:
			return false;
		}
		return true;
	}

	public static int _0024Okb(int p1)
	{
		if (_0024PMA.TryGetValue(p1, out var value))
		{
			return value;
		}
		DebugUtility._0024WDb("GetPlayOffRoundByStage, Invalid stage {0}", p1);
		return -1;
	}

	public static int _0024pkb(int p1)
	{
		foreach (KeyValuePair<int, int> item in _0024PMA)
		{
			if (item.Value == p1)
			{
				return item.Key;
			}
		}
		DebugUtility._0024WDb("GetRankByRound, Invalid round {0}", p1);
		return -1;
	}

	public static int _0024Pkb(PeakArenaGlobalSeasonInfo p1, string p2)
	{
		PeakArenaPlayOffMatchupInfo peakArenaPlayOffMatchupInfo = p1.MatchupInfos.FirstOrDefault((PeakArenaPlayOffMatchupInfo peakArenaPlayOffMatchupInfo2) =>
		{
			if (peakArenaPlayOffMatchupInfo2.PlayerOnLeft != null && peakArenaPlayOffMatchupInfo2.PlayerOnLeft.UserId == p2)
			{
				return true;
			}
			return (peakArenaPlayOffMatchupInfo2.PlayerOnRight != null && peakArenaPlayOffMatchupInfo2.PlayerOnRight.UserId == p2) ? true : false;
		});
		if (peakArenaPlayOffMatchupInfo == null)
		{
			return 0;
		}
		return _0024qkb(peakArenaPlayOffMatchupInfo, p1, p2);
	}

	private static int _0024qkb(PeakArenaPlayOffMatchupInfo p1, PeakArenaGlobalSeasonInfo p2, string p3)
	{
		if (!p1.WinnerId._0024Lkb())
		{
			return _0024pkb(p1.Round);
		}
		if (p1.Round == 8 && p1.WinnerId == p3)
		{
			return 1;
		}
		if (p1.WinnerId == p3)
		{
			return _0024qkb(p2.MatchupInfos.get_Item(p1.NextMatchupId), p2, p3);
		}
		return _0024pkb(p1.Round);
	}

	public static int _0024Qkb(int p1)
	{
		int num = _0024rkb(p1);
		if (num > 0)
		{
			return _0024pkb(num);
		}
		return 0;
	}

	public static int _0024rkb(int p1)
	{
		foreach (KeyValuePair<int, int[]> item in _0024uMA)
		{
			if (Array.IndexOf(item.Value, p1) >= 0)
			{
				return item.Key;
			}
		}
		return 0;
	}

	private static DateTime _0024Rkb(ConfigDataPeakArenaSeasonInfo p1, int p2)
	{
		DateTime result = DateTime.MinValue;
		switch (p2)
		{
		case 1:
			result = p1.PlayOff256StartDateTime;
			break;
		case 2:
			result = p1.PlayOff128StartDateTime;
			break;
		case 3:
			result = p1.PlayOff64StartDateTime;
			break;
		case 4:
			result = p1.PlayOff32StartDateTime;
			break;
		case 5:
			result = p1.PlayOff16StartDateTime;
			break;
		case 6:
			result = p1.PlayOff8StartDateTime;
			break;
		case 7:
			result = p1.PlayOff4StartDateTime;
			break;
		case 8:
			result = p1.PlayOff2StartDateTime;
			break;
		}
		return result;
	}

	public static bool _0024skb(DateTime p1, int p2)
	{
		ConfigDataPeakArenaSeasonInfo configDataPeakArenaSeasonInfo = _0024Jkb(p1);
		if (configDataPeakArenaSeasonInfo == null)
		{
			return false;
		}
		int num = _0024Okb(ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_PeakArenaStakeStartRound));
		if (p2 < num)
		{
			return false;
		}
		DateTime dateTime = _0024Rkb(configDataPeakArenaSeasonInfo, p2);
		if (dateTime == DateTime.MinValue)
		{
			return false;
		}
		DateTime initialTimeInOneDay = TimeCaculate.GetInitialTimeInOneDay(dateTime);
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_PeakArenaStakeStartTime);
		int configDataConfigableConstInt2 = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_PeakArenaStakeEndTime);
		DateTime dateTime2 = initialTimeInOneDay.AddHours(configDataConfigableConstInt);
		DateTime dateTime3 = initialTimeInOneDay.AddHours(configDataConfigableConstInt2);
		if (dateTime2 <= p1)
		{
			return p1 < dateTime3;
		}
		return false;
	}

	public static bool _0024Skb(DateTime p1)
	{
		int num = _0024tkb(p1);
		if (num <= 0)
		{
			return false;
		}
		return _0024skb(p1, num);
	}

	public static int _0024tkb(DateTime p1)
	{
		ConfigDataPeakArenaSeasonInfo configDataPeakArenaSeasonInfo = _0024Jkb(p1);
		if (configDataPeakArenaSeasonInfo == null)
		{
			return -1;
		}
		DateTime date = p1.Date;
		if (date == configDataPeakArenaSeasonInfo.PlayOff256StartDateTime.Date)
		{
			return 1;
		}
		if (date == configDataPeakArenaSeasonInfo.PlayOff128StartDateTime.Date)
		{
			return 2;
		}
		if (date == configDataPeakArenaSeasonInfo.PlayOff64StartDateTime.Date)
		{
			return 3;
		}
		if (date == configDataPeakArenaSeasonInfo.PlayOff32StartDateTime.Date)
		{
			return 4;
		}
		if (date == configDataPeakArenaSeasonInfo.PlayOff16StartDateTime.Date)
		{
			return 5;
		}
		if (date == configDataPeakArenaSeasonInfo.PlayOff8StartDateTime.Date)
		{
			return 6;
		}
		if (date == configDataPeakArenaSeasonInfo.PlayOff4StartDateTime.Date)
		{
			return 7;
		}
		if (date == configDataPeakArenaSeasonInfo.PlayOff2StartDateTime.Date)
		{
			return 8;
		}
		return 0;
	}

	public static ArenaKnockoutsGroupType _0024Tkb(PeakArenaGlobalSeasonInfo p1, PeakArenaPlayOffMatchupInfo p2)
	{
		if (p2.Round >= 5)
		{
			return ArenaKnockoutsGroupType.Finals;
		}
		PeakArenaPlayOffMatchupInfo peakArenaPlayOffMatchupInfo = p2;
		while (peakArenaPlayOffMatchupInfo != null && peakArenaPlayOffMatchupInfo.Round < 5)
		{
			int matchId = peakArenaPlayOffMatchupInfo.NextMatchupId;
			if (matchId < 0)
			{
				break;
			}
			peakArenaPlayOffMatchupInfo = p1.MatchupInfos.Find((PeakArenaPlayOffMatchupInfo peakArenaPlayOffMatchupInfo2) => peakArenaPlayOffMatchupInfo2.MatchupId == matchId);
		}
		if (peakArenaPlayOffMatchupInfo == null || peakArenaPlayOffMatchupInfo.Round < 5)
		{
			return ArenaKnockoutsGroupType.GroupNone;
		}
		List<PeakArenaPlayOffMatchupInfo> list = p1.MatchupInfos.FindAll((PeakArenaPlayOffMatchupInfo peakArenaPlayOffMatchupInfo2) => peakArenaPlayOffMatchupInfo2.Round == 5);
		list.Sort((PeakArenaPlayOffMatchupInfo peakArenaPlayOffMatchupInfo2, PeakArenaPlayOffMatchupInfo peakArenaPlayOffMatchupInfo3) => peakArenaPlayOffMatchupInfo2.MatchupId.CompareTo(peakArenaPlayOffMatchupInfo3.MatchupId));
		int num = 0;
		foreach (PeakArenaPlayOffMatchupInfo item in list)
		{
			num++;
			if (item.PrevLeftMatchupId == peakArenaPlayOffMatchupInfo.MatchupId)
			{
				break;
			}
			num++;
			if (item.PrevRightMatchupId == peakArenaPlayOffMatchupInfo.MatchupId)
			{
				break;
			}
		}
		if (num >= 1 && num <= 16)
		{
			return (ArenaKnockoutsGroupType)num;
		}
		return ArenaKnockoutsGroupType.GroupNone;
	}

	public static string _0024ukb(ArenaKnockoutsGroupType p1)
	{
		string result = "";
		switch (p1)
		{
		case ArenaKnockoutsGroupType.Finals:
			result = ConfigDataUtils._0024thb(StringTableId.StringTableId_PeakArenaPlayOff2);
			break;
		case ArenaKnockoutsGroupType.GroupA:
			result = "A";
			break;
		case ArenaKnockoutsGroupType.GroupB:
			result = "B";
			break;
		case ArenaKnockoutsGroupType.GroupC:
			result = "C";
			break;
		case ArenaKnockoutsGroupType.GroupD:
			result = "D";
			break;
		case ArenaKnockoutsGroupType.GroupE:
			result = "E";
			break;
		case ArenaKnockoutsGroupType.GroupF:
			result = "F";
			break;
		case ArenaKnockoutsGroupType.GroupG:
			result = "G";
			break;
		case ArenaKnockoutsGroupType.GroupH:
			result = "H";
			break;
		case ArenaKnockoutsGroupType.GroupI:
			result = "I";
			break;
		case ArenaKnockoutsGroupType.GroupJ:
			result = "J";
			break;
		case ArenaKnockoutsGroupType.GroupK:
			result = "K";
			break;
		case ArenaKnockoutsGroupType.GroupL:
			result = "L";
			break;
		case ArenaKnockoutsGroupType.GroupM:
			result = "M";
			break;
		case ArenaKnockoutsGroupType.GroupN:
			result = "N";
			break;
		case ArenaKnockoutsGroupType.GroupO:
			result = "O";
			break;
		case ArenaKnockoutsGroupType.GroupP:
			result = "P";
			break;
		}
		return result;
	}

	public static bool _0024Ukb(this PeakArenaGlobalSeasonInfo p1, int p2, string p3)
	{
		foreach (PeakArenaPlayOffMatchupInfo item in p1.MatchupInfos.FindAll((PeakArenaPlayOffMatchupInfo peakArenaPlayOffMatchupInfo) => peakArenaPlayOffMatchupInfo.Round == p2))
		{
			if ((item.PlayerOnLeft != null && item.PlayerOnLeft.UserId == p3) || (item.PlayerOnRight != null && item.PlayerOnRight.UserId == p3))
			{
				return true;
			}
		}
		return false;
	}

	public static bool _0024vkb(this PeakArenaGlobalSeasonInfo p1, int p2, string p3, string p4, out int p5)
	{
		PeakArenaPlayOffMatchupInfo peakArenaPlayOffMatchupInfo = p1.MatchupInfos.Find((PeakArenaPlayOffMatchupInfo peakArenaPlayOffMatchupInfo2) => peakArenaPlayOffMatchupInfo2.MatchupId == p2);
		if (peakArenaPlayOffMatchupInfo == null)
		{
			p5 = 8941;
			return false;
		}
		if (!string.IsNullOrEmpty(peakArenaPlayOffMatchupInfo.WinnerId))
		{
			p5 = 8951;
			return false;
		}
		if (peakArenaPlayOffMatchupInfo.PlayerOnLeft == null || peakArenaPlayOffMatchupInfo.PlayerOnRight == null || peakArenaPlayOffMatchupInfo.PlayerOnLeft.UserId == "0" || peakArenaPlayOffMatchupInfo.PlayerOnRight.UserId == "0")
		{
			p5 = 8952;
			return false;
		}
		if (peakArenaPlayOffMatchupInfo.PlayerOnLeft.UserId != p3 && peakArenaPlayOffMatchupInfo.PlayerOnRight.UserId != p3)
		{
			p5 = 8953;
			return false;
		}
		if (p1._0024Ukb(peakArenaPlayOffMatchupInfo.Round, p4))
		{
			p5 = 8955;
			return false;
		}
		p5 = 0;
		return true;
	}

	public static bool _0024Vkb(this PeakArenaPlayOffMatchupInfo p1)
	{
		if (p1.BattleInfos.Count > 0)
		{
			PeakArenaPlayOffBattleInfo peakArenaPlayOffBattleInfo = p1.BattleInfos.get_Item(0);
			if (!peakArenaPlayOffBattleInfo.PlayerOnLeftReady || !peakArenaPlayOffBattleInfo.PlayerOnRightReady)
			{
				return true;
			}
		}
		return false;
	}
}
