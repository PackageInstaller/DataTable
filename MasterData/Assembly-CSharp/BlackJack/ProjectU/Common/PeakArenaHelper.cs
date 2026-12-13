using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using BlackJack.UtilityTools;

namespace BlackJack.ProjectU.Common;

public static class PeakArenaHelper
{
	private static readonly Dictionary<int, int> _0024WmA = new Dictionary<int, int>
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

	private static readonly int[] _0024xmA = new int[128]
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

	private static readonly int[] _0024XmA = new int[64]
	{
		6, 11, 12, 17, 20, 25, 26, 31, 36, 41,
		42, 47, 50, 55, 56, 61, 68, 73, 74, 79,
		82, 87, 88, 93, 98, 103, 104, 109, 112, 117,
		118, 123, 132, 137, 138, 143, 146, 151, 152, 157,
		162, 167, 168, 173, 176, 181, 182, 187, 194, 199,
		200, 205, 208, 213, 214, 219, 224, 229, 230, 235,
		238, 243, 244, 249
	};

	private static readonly int[] _0024ymA = new int[32]
	{
		5, 18, 19, 32, 35, 48, 49, 62, 67, 80,
		81, 94, 97, 110, 111, 124, 131, 144, 145, 158,
		161, 174, 175, 188, 193, 206, 207, 220, 223, 236,
		237, 250
	};

	private static readonly int[] _0024YmA = new int[16]
	{
		4, 33, 34, 63, 66, 95, 96, 125, 130, 159,
		160, 189, 192, 221, 222, 251
	};

	private static readonly int[] _0024zmA = new int[8] { 3, 64, 65, 126, 129, 190, 191, 252 };

	private static readonly int[] _0024ZmA = new int[4] { 2, 127, 128, 253 };

	private static readonly int[] _0024aMA = new int[2] { 1, 254 };

	private static readonly int[] _0024AMA = new int[1];

	private static readonly Dictionary<int, int[]> _0024bMA = new Dictionary<int, int[]>
	{
		{ 1, _0024xmA },
		{ 2, _0024XmA },
		{ 3, _0024ymA },
		{ 4, _0024YmA },
		{ 5, _0024zmA },
		{ 6, _0024ZmA },
		{ 7, _0024aMA },
		{ 8, _0024AMA }
	};

	public static int _0024BJb(DateTime _1)
	{
		foreach (KeyValuePair<int, ConfigDataPeakArenaSeasonInfo> item in ConfigDataLoader.Instance.GetAllConfigDataPeakArenaSeasonInfo())
		{
			ConfigDataPeakArenaSeasonInfo value = item.Value;
			if (value.StartDate <= _1 && _1 < value.FinishDate)
			{
				return item.Key;
			}
		}
		return -1;
	}

	public static int _0024cJb(DateTime _1)
	{
		foreach (KeyValuePair<int, ConfigDataPeakArenaSeasonInfo> item in ConfigDataLoader.Instance.GetAllConfigDataPeakArenaSeasonInfo())
		{
			ConfigDataPeakArenaSeasonInfo value = item.Value;
			if (value.StartDate <= _1 && _1 < value.FinishDate)
			{
				return value.PlayOffSeasonNum;
			}
		}
		return -1;
	}

	public static int _0024CJb(DateTime _1)
	{
		int result = -1;
		DateTime dateTime = DateTime.MinValue;
		foreach (KeyValuePair<int, ConfigDataPeakArenaSeasonInfo> item in ConfigDataLoader.Instance.GetAllConfigDataPeakArenaSeasonInfo())
		{
			ConfigDataPeakArenaSeasonInfo value = item.Value;
			DateTime finishDate = value.FinishDate;
			if (!(_1 <= finishDate) && (dateTime == DateTime.MinValue || finishDate > dateTime))
			{
				result = value.ID;
				dateTime = finishDate;
			}
		}
		return result;
	}

	public static bool _0024dJb(DateTime _1, DateTime _1)
	{
		return _1.StartOfWeek(DayOfWeek.Monday) != _1.StartOfWeek(DayOfWeek.Monday);
	}

	public static ConfigDataPeakArenaSeasonInfo _0024DJb(DateTime _1)
	{
		foreach (KeyValuePair<int, ConfigDataPeakArenaSeasonInfo> item in ConfigDataLoader.Instance.GetAllConfigDataPeakArenaSeasonInfo())
		{
			ConfigDataPeakArenaSeasonInfo value = item.Value;
			if (value.StartDate <= _1 && _1 < value.FinishDate)
			{
				return value;
			}
		}
		return null;
	}

	public static bool _0024eJb(DateTime _1)
	{
		ConfigDataPeakArenaSeasonInfo configDataPeakArenaSeasonInfo = _0024DJb(_1);
		if (configDataPeakArenaSeasonInfo == null)
		{
			return true;
		}
		return configDataPeakArenaSeasonInfo.StartDate.AddDays(configDataPeakArenaSeasonInfo.PointRaceWeeks * 7) <= _1;
	}

	public static int _0024EJb(DateTime _1)
	{
		ConfigDataPeakArenaSeasonInfo configDataPeakArenaSeasonInfo = _0024DJb(_1);
		if (configDataPeakArenaSeasonInfo == null)
		{
			return -1;
		}
		if (configDataPeakArenaSeasonInfo.PlayOff256StartDateTime <= _1 && _1 < configDataPeakArenaSeasonInfo.PlayOff128StartDateTime)
		{
			return 1;
		}
		if (configDataPeakArenaSeasonInfo.PlayOff128StartDateTime <= _1 && _1 < configDataPeakArenaSeasonInfo.PlayOff64StartDateTime)
		{
			return 2;
		}
		if (configDataPeakArenaSeasonInfo.PlayOff64StartDateTime <= _1 && _1 < configDataPeakArenaSeasonInfo.PlayOff32StartDateTime)
		{
			return 3;
		}
		if (configDataPeakArenaSeasonInfo.PlayOff32StartDateTime <= _1 && _1 < configDataPeakArenaSeasonInfo.PlayOff16StartDateTime)
		{
			return 4;
		}
		if (configDataPeakArenaSeasonInfo.PlayOff16StartDateTime <= _1 && _1 < configDataPeakArenaSeasonInfo.PlayOff8StartDateTime)
		{
			return 5;
		}
		if (configDataPeakArenaSeasonInfo.PlayOff8StartDateTime <= _1 && _1 < configDataPeakArenaSeasonInfo.PlayOff4StartDateTime)
		{
			return 6;
		}
		if (configDataPeakArenaSeasonInfo.PlayOff4StartDateTime <= _1 && _1 < configDataPeakArenaSeasonInfo.PlayOff2StartDateTime)
		{
			return 7;
		}
		if (configDataPeakArenaSeasonInfo.PlayOff2StartDateTime <= _1 && _1 < configDataPeakArenaSeasonInfo.FinishDate)
		{
			return 8;
		}
		return 0;
	}

	public static DateTime _0024fJb(DateTime _1, int _1)
	{
		ConfigDataPeakArenaSeasonInfo configDataPeakArenaSeasonInfo = _0024DJb(_1);
		if (configDataPeakArenaSeasonInfo == null)
		{
			return DateTime.MaxValue;
		}
		return _1 switch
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

	public static bool _0024FJb(this string _1)
	{
		return !string.IsNullOrEmpty(_1);
	}

	public static bool _0024gJb(this string _1)
	{
		if (!string.IsNullOrEmpty(_1))
		{
			return _1 != "0";
		}
		return false;
	}

	public static int _0024GJb(int _1, bool _1)
	{
		if (_1)
		{
			if (_1 == 8)
			{
				return 0;
			}
			return MiscExtensions.Pow(2, 8 - _1);
		}
		if (_1 == 8)
		{
			return 1;
		}
		return MiscExtensions.Pow(2, 8 - _1 + 1);
	}

	public static ConfigDataPeakArenaSeasonInfo _0024hJb(DateTime _1)
	{
		TimeSpan timeSpan = TimeSpan.MaxValue;
		ConfigDataPeakArenaSeasonInfo result = null;
		foreach (KeyValuePair<int, ConfigDataPeakArenaSeasonInfo> item in ConfigDataLoader.Instance.GetAllConfigDataPeakArenaSeasonInfo())
		{
			if (!(_1 >= item.Value.StartDate))
			{
				TimeSpan timeSpan2 = item.Value.StartDate - _1;
				if (timeSpan2 < timeSpan)
				{
					timeSpan = timeSpan2;
					result = item.Value;
				}
			}
		}
		return result;
	}

	public static ConfigDataPeakArenaSeasonInfo _0024HJb(DateTime _1)
	{
		TimeSpan timeSpan = TimeSpan.MaxValue;
		ConfigDataPeakArenaSeasonInfo result = null;
		foreach (KeyValuePair<int, ConfigDataPeakArenaSeasonInfo> item in ConfigDataLoader.Instance.GetAllConfigDataPeakArenaSeasonInfo())
		{
			if (!(_1 < item.Value.StartDate))
			{
				TimeSpan timeSpan2 = _1 - item.Value.StartDate;
				if (timeSpan2 < timeSpan)
				{
					timeSpan = timeSpan2;
					result = item.Value;
				}
			}
		}
		return result;
	}

	public static bool _0024iJb(this ConfigDataPeakArenaSeasonInfo _1, int _1, DateTime _1)
	{
		DebugUtility._0024qdb("SetCurrentPlayOffStartTime, stage:{0}, time:{1}", _1, _1);
		switch (_1)
		{
		case 256:
			if (_1 > _1.PlayOff128StartDateTime)
			{
				return false;
			}
			_1.PointRaceWeeks = 0;
			_1.PlayOff256StartDateTime = _1;
			break;
		case 128:
			if (_1 > _1.PlayOff64StartDateTime || _1 < _1.PlayOff256StartDateTime)
			{
				return false;
			}
			_1.PlayOff128StartDateTime = _1;
			break;
		case 64:
			if (_1 > _1.PlayOff32StartDateTime || _1 < _1.PlayOff128StartDateTime)
			{
				return false;
			}
			_1.PlayOff64StartDateTime = _1;
			break;
		case 32:
			if (_1 > _1.PlayOff16StartDateTime || _1 < _1.PlayOff64StartDateTime)
			{
				return false;
			}
			_1.PlayOff32StartDateTime = _1;
			break;
		case 16:
			if (_1 > _1.PlayOff8StartDateTime || _1 < _1.PlayOff32StartDateTime)
			{
				return false;
			}
			_1.PlayOff16StartDateTime = _1;
			break;
		case 8:
			if (_1 > _1.PlayOff4StartDateTime || _1 < _1.PlayOff16StartDateTime)
			{
				return false;
			}
			_1.PlayOff8StartDateTime = _1;
			break;
		case 4:
			if (_1 > _1.PlayOff2StartDateTime || _1 < _1.PlayOff8StartDateTime)
			{
				return false;
			}
			_1.PlayOff4StartDateTime = _1;
			break;
		case 2:
			if (_1 < _1.PlayOff4StartDateTime)
			{
				return false;
			}
			_1.PlayOff2StartDateTime = _1;
			break;
		default:
			return false;
		}
		return true;
	}

	public static int _0024IJb(int _1)
	{
		if (_0024WmA.TryGetValue(_1, out var value))
		{
			return value;
		}
		DebugUtility._0024rdb("GetPlayOffRoundByStage, Invalid stage {0}", _1);
		return -1;
	}

	public static int _0024jJb(int _1)
	{
		foreach (KeyValuePair<int, int> item in _0024WmA)
		{
			if (item.Value == _1)
			{
				return item.Key;
			}
		}
		DebugUtility._0024rdb("GetRankByRound, Invalid round {0}", _1);
		return -1;
	}

	public static int _0024JJb(PeakArenaGlobalSeasonInfo _1, string _1)
	{
		PeakArenaPlayOffMatchupInfo peakArenaPlayOffMatchupInfo = _1.MatchupInfos.FirstOrDefault((PeakArenaPlayOffMatchupInfo peakArenaPlayOffMatchupInfo2) =>
		{
			if (peakArenaPlayOffMatchupInfo2.PlayerOnLeft != null && peakArenaPlayOffMatchupInfo2.PlayerOnLeft.UserId == _1)
			{
				return true;
			}
			return (peakArenaPlayOffMatchupInfo2.PlayerOnRight != null && peakArenaPlayOffMatchupInfo2.PlayerOnRight.UserId == _1) ? true : false;
		});
		if (peakArenaPlayOffMatchupInfo == null)
		{
			return 0;
		}
		return _0024kJb(peakArenaPlayOffMatchupInfo, _1, _1);
	}

	private static int _0024kJb(PeakArenaPlayOffMatchupInfo _1, PeakArenaGlobalSeasonInfo _1, string _1)
	{
		if (!_1.WinnerId._0024FJb())
		{
			return _0024jJb(_1.Round);
		}
		if (_1.Round == 8 && _1.WinnerId == _1)
		{
			return 1;
		}
		if (_1.WinnerId == _1)
		{
			return _0024kJb(_1.MatchupInfos.get_Item(_1.NextMatchupId), _1, _1);
		}
		return _0024jJb(_1.Round);
	}

	public static int _0024KJb(int _1)
	{
		int num = _0024lJb(_1);
		if (num > 0)
		{
			return _0024jJb(num);
		}
		return 0;
	}

	public static int _0024lJb(int _1)
	{
		foreach (KeyValuePair<int, int[]> item in _0024bMA)
		{
			if (Array.IndexOf(item.Value, _1) >= 0)
			{
				return item.Key;
			}
		}
		return 0;
	}

	private static DateTime _0024LJb(ConfigDataPeakArenaSeasonInfo _1, int _1)
	{
		DateTime result = DateTime.MinValue;
		switch (_1)
		{
		case 1:
			result = _1.PlayOff256StartDateTime;
			break;
		case 2:
			result = _1.PlayOff128StartDateTime;
			break;
		case 3:
			result = _1.PlayOff64StartDateTime;
			break;
		case 4:
			result = _1.PlayOff32StartDateTime;
			break;
		case 5:
			result = _1.PlayOff16StartDateTime;
			break;
		case 6:
			result = _1.PlayOff8StartDateTime;
			break;
		case 7:
			result = _1.PlayOff4StartDateTime;
			break;
		case 8:
			result = _1.PlayOff2StartDateTime;
			break;
		}
		return result;
	}

	public static bool _0024mJb(DateTime _1, int _1)
	{
		ConfigDataPeakArenaSeasonInfo configDataPeakArenaSeasonInfo = _0024DJb(_1);
		if (configDataPeakArenaSeasonInfo == null)
		{
			return false;
		}
		int num = _0024IJb(ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_PeakArenaStakeStartRound));
		if (_1 < num)
		{
			return false;
		}
		DateTime dateTime = _0024LJb(configDataPeakArenaSeasonInfo, _1);
		if (dateTime == DateTime.MinValue)
		{
			return false;
		}
		DateTime initialTimeInOneDay = TimeCaculate.GetInitialTimeInOneDay(dateTime);
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_PeakArenaStakeStartTime);
		int configDataConfigableConstInt2 = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_PeakArenaStakeEndTime);
		DateTime dateTime2 = initialTimeInOneDay.AddHours(configDataConfigableConstInt);
		DateTime dateTime3 = initialTimeInOneDay.AddHours(configDataConfigableConstInt2);
		if (dateTime2 <= _1)
		{
			return _1 < dateTime3;
		}
		return false;
	}

	public static bool _0024MJb(DateTime _1)
	{
		int num = _0024nJb(_1);
		if (num <= 0)
		{
			return false;
		}
		return _0024mJb(_1, num);
	}

	public static int _0024nJb(DateTime _1)
	{
		ConfigDataPeakArenaSeasonInfo configDataPeakArenaSeasonInfo = _0024DJb(_1);
		if (configDataPeakArenaSeasonInfo == null)
		{
			return -1;
		}
		DateTime date = _1.Date;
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

	public static ArenaKnockoutsGroupType _0024NJb(PeakArenaGlobalSeasonInfo _1, PeakArenaPlayOffMatchupInfo _1)
	{
		if (_1.Round >= 5)
		{
			return ArenaKnockoutsGroupType.Finals;
		}
		PeakArenaPlayOffMatchupInfo peakArenaPlayOffMatchupInfo = _1;
		while (peakArenaPlayOffMatchupInfo != null && peakArenaPlayOffMatchupInfo.Round < 5)
		{
			int matchId = peakArenaPlayOffMatchupInfo.NextMatchupId;
			if (matchId < 0)
			{
				break;
			}
			peakArenaPlayOffMatchupInfo = _1.MatchupInfos.Find((PeakArenaPlayOffMatchupInfo peakArenaPlayOffMatchupInfo2) => peakArenaPlayOffMatchupInfo2.MatchupId == matchId);
		}
		if (peakArenaPlayOffMatchupInfo == null || peakArenaPlayOffMatchupInfo.Round < 5)
		{
			return ArenaKnockoutsGroupType.GroupNone;
		}
		List<PeakArenaPlayOffMatchupInfo> list = _1.MatchupInfos.FindAll((PeakArenaPlayOffMatchupInfo peakArenaPlayOffMatchupInfo2) => peakArenaPlayOffMatchupInfo2.Round == 5);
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

	public static string _0024oJb(ArenaKnockoutsGroupType _1)
	{
		string result = "";
		switch (_1)
		{
		case ArenaKnockoutsGroupType.Finals:
			result = ConfigDataUtils._0024nGb(StringTableId.StringTableId_PeakArenaPlayOff2);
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

	public static bool _0024OJb(this PeakArenaGlobalSeasonInfo _1, int _1, string _1)
	{
		foreach (PeakArenaPlayOffMatchupInfo item in _1.MatchupInfos.FindAll((PeakArenaPlayOffMatchupInfo peakArenaPlayOffMatchupInfo) => peakArenaPlayOffMatchupInfo.Round == _1))
		{
			if ((item.PlayerOnLeft != null && item.PlayerOnLeft.UserId == _1) || (item.PlayerOnRight != null && item.PlayerOnRight.UserId == _1))
			{
				return true;
			}
		}
		return false;
	}

	public static bool _0024pJb(this PeakArenaGlobalSeasonInfo _1, int _1, string _1, string _1, out int _1)
	{
		PeakArenaPlayOffMatchupInfo peakArenaPlayOffMatchupInfo = _1.MatchupInfos.Find((PeakArenaPlayOffMatchupInfo peakArenaPlayOffMatchupInfo2) => peakArenaPlayOffMatchupInfo2.MatchupId == _1);
		if (peakArenaPlayOffMatchupInfo == null)
		{
			_1 = 8941;
			return false;
		}
		if (!string.IsNullOrEmpty(peakArenaPlayOffMatchupInfo.WinnerId))
		{
			_1 = 8951;
			return false;
		}
		if (peakArenaPlayOffMatchupInfo.PlayerOnLeft == null || peakArenaPlayOffMatchupInfo.PlayerOnRight == null || peakArenaPlayOffMatchupInfo.PlayerOnLeft.UserId == "0" || peakArenaPlayOffMatchupInfo.PlayerOnRight.UserId == "0")
		{
			_1 = 8952;
			return false;
		}
		if (peakArenaPlayOffMatchupInfo.PlayerOnLeft.UserId != _1 && peakArenaPlayOffMatchupInfo.PlayerOnRight.UserId != _1)
		{
			_1 = 8953;
			return false;
		}
		if (_1._0024OJb(peakArenaPlayOffMatchupInfo.Round, _1))
		{
			_1 = 8955;
			return false;
		}
		_1 = 0;
		return true;
	}

	public static bool _0024PJb(this PeakArenaPlayOffMatchupInfo _1)
	{
		if (_1.BattleInfos.Count > 0)
		{
			PeakArenaPlayOffBattleInfo peakArenaPlayOffBattleInfo = _1.BattleInfos.get_Item(0);
			if (!peakArenaPlayOffBattleInfo.PlayerOnLeftReady || !peakArenaPlayOffBattleInfo.PlayerOnRightReady)
			{
				return true;
			}
		}
		return false;
	}
}
