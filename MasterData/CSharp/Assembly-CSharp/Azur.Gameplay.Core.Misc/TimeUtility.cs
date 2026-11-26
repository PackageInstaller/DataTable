using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Table;
using Lens.Framework.Managers;
using Lens.Gameplay.UI.Util;
using UnityEngine;

namespace Azur.Gameplay.Core.Misc;

public static class TimeUtility
{
	public enum LeftCountdownShowType
	{
		NORMAL,
		TWO_UNIT_WORD,
		DAY_WORD,
		TWO_UNIT_DAY_WORD,
		MALL_WORD,
		LEFT_DAYS_CEIL
	}

	public struct TimeInfo
	{
		public int day;

		public int hour;

		public int minute;

		public int second;
	}

	private static double s_timestamp = DateTimeUtcToTimestamp(DateTime.UtcNow);

	private const string c_defaultTimeFormat = "yyyy-MM-dd HH:mm:ss";

	private const string c_timeFormat1 = "HH:mm:ss";

	private const string c_dateFormat1 = "yyyy-MM-dd";

	private static readonly string[] s_leftTimeString2WordKeys = new string[4] { "ui_timeUtil_08", "ui_timeUtil_09", "ui_timeUtil_10", "ui_timeUtil_11" };

	private static TimeZoneInfo s_timeZoneInfo = TimeZoneInfo.Local;

	private static TimeZoneInfo s_clientTimeZoneInfo = TimeZoneInfo.Local;

	private static int s_timeZoneId = 8;

	private static int s_clientTimeZoneId = 8;

	private const int SECONDS_PER_DAY = 86400;

	public static readonly DateTime BaseDateTimeUtc = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);

	private static DateTime s_baseDateTimeLocal = TimeZoneInfo.ConvertTimeFromUtc(BaseDateTimeUtc, s_timeZoneInfo);

	private static DateTime s_baseDateTimeClient = TimeZoneInfo.ConvertTimeFromUtc(BaseDateTimeUtc, s_clientTimeZoneInfo);

	private static readonly bool s_isHighResolutionStopwatch = Stopwatch.IsHighResolution;

	private static readonly double s_stopwatchSecondsScale = 1.0 / (double)Stopwatch.Frequency;

	private static readonly uint s_tickCountStart = (uint)Environment.TickCount;

	private static double s_serverTimeAtSync = 0.0;

	private static double s_monotonicTimeAtSync = GetMonotonicNowSeconds();

	private static double s_lastNowServer = 0.0;

	public static int BusinessHour = TDGameExtend.intVal(TDGameTable.GetData("DAILY_REFRESH_TIME"));

	private static bool s_isSetClientTimeZone = false;

	private static double s_lastSyncedServerTime;

	private const int BACKWARD_TOLERANCE_SEC = 10;

	private static double s_TempTimestamp;

	private static DateTime s_TempDateTime;

	public static TimeZoneInfo TimeZoneInfo => s_timeZoneInfo;

	public static int TimeZoneId => s_timeZoneId;

	public static int ClientTimeZoneId => s_clientTimeZoneId;

	public static double NowClient => DateTimeUtcToTimestamp(DateTime.UtcNow);

	public static double NowServer
	{
		get
		{
			if (s_serverTimeAtSync == 0.0)
			{
				return NowClient;
			}
			double rawNowServer = GetRawNowServer(GetMonotonicNowSeconds());
			if (rawNowServer < s_lastNowServer)
			{
				return s_lastNowServer;
			}
			s_lastNowServer = rawNowServer;
			return rawNowServer;
		}
	}

	public static double MonotonicNowSeconds => GetMonotonicNowSeconds();

	public static double NowServerCorrectableMS => ((s_serverTimeAtSync == 0.0) ? NowClient : GetRawNowServer(GetMonotonicNowSeconds())) * 1000.0;

	public static double Now => NowServer;

	public static double NowMillisecond => NowServer * 1000.0;

	public static DateTime TodayDateTime => TimestampToDateTime(Now).Date;

	public static double Today => DateTimeToTimestamp(TodayDateTime);

	public static DateTime TomorrowDateTime => TodayDateTime.AddDays(1.0);

	public static double Tomorrow => DateTimeToTimestamp(TomorrowDateTime);

	public static double NowMS => NowServer * 1000.0;

	public static double TempTimestamp
	{
		get
		{
			return s_TempTimestamp;
		}
		set
		{
			SetTempTime(value);
		}
	}

	public static DateTime TempDateTime
	{
		get
		{
			return s_TempDateTime;
		}
		set
		{
			SetTempTime(value);
		}
	}

	public static int TempYear => s_TempDateTime.Year;

	public static int TempMonth => s_TempDateTime.Month;

	public static int TempDay => s_TempDateTime.Day;

	public static int TempHour => s_TempDateTime.Hour;

	public static int TempMinute => s_TempDateTime.Minute;

	public static int TempSecond => s_TempDateTime.Second;

	public static int TempMillisecond => s_TempDateTime.Millisecond;

	public static long TempTicks => s_TempDateTime.Ticks;

	public static int TempDayOfYear => s_TempDateTime.DayOfYear;

	public static DayOfWeek TempDayOfWeek => s_TempDateTime.DayOfWeek;

	public static int TempDayOfWeekInt => (int)s_TempDateTime.DayOfWeek;

	public static void ResetServerTimeForNewSession()
	{
		s_lastNowServer = 0.0;
	}

	public static void SetClientTimeZoneId(int timeZoneId, bool forceUpdate = false)
	{
		if (!s_isSetClientTimeZone | forceUpdate)
		{
			s_clientTimeZoneId = timeZoneId;
			s_clientTimeZoneInfo = TimeZoneInfo.CreateCustomTimeZone("ClientTimeZone", TimeSpan.FromHours(timeZoneId), null, null);
			s_baseDateTimeClient = TimeZoneInfo.ConvertTimeFromUtc(BaseDateTimeUtc, s_clientTimeZoneInfo);
			s_isSetClientTimeZone = true;
		}
	}

	public static void SyncServerTime(uint timestampSecPart, uint timestampMsPart, int timeZone = 0, bool forceUpdate = false)
	{
		double timestamp = (double)timestampSecPart + (double)timestampMsPart / 1000.0;
		double timeMS = (double)timestampSecPart * 1000.0 + (double)timestampMsPart;
		SyncServerTime(timestamp, timeZone, timeMS, forceUpdate);
		SetClientTimeZoneId(Convert.ToInt32(AppConfigManager.ClientTimeZoneId));
	}

	public static void SyncServerTime(double timestamp, int timeZoneId = 8, double timeMS = 0.0, bool forceSync = false)
	{
		double num = ((timeMS > 0.0) ? (timeMS / 1000.0) : timestamp);
		if (forceSync || !(num - s_lastSyncedServerTime < -10.0))
		{
			SetTimeZoneId(timeZoneId, forceSync);
			double monotonicNowSeconds = GetMonotonicNowSeconds();
			s_serverTimeAtSync = num;
			s_monotonicTimeAtSync = monotonicNowSeconds;
			s_lastSyncedServerTime = num;
			EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.OnServerTimeSync);
		}
	}

	public static void LogOperationTimeDiagnostic(string operation, ulong opTime)
	{
		double monotonicNowSeconds = GetMonotonicNowSeconds();
		DateTimeUtcToTimestamp(DateTime.UtcNow);
		GetRawNowServer(monotonicNowSeconds);
		Math.Max(0.0, monotonicNowSeconds - s_monotonicTimeAtSync);
	}

	private static double GetMonotonicNowSeconds()
	{
		if (!s_isHighResolutionStopwatch)
		{
			return (double)((uint)Environment.TickCount - s_tickCountStart) * 0.001;
		}
		return (double)Stopwatch.GetTimestamp() * s_stopwatchSecondsScale;
	}

	private static double GetRawNowServer(double monotonicNow)
	{
		double num = monotonicNow - s_monotonicTimeAtSync;
		if (num < 0.0)
		{
			num = 0.0;
		}
		return s_serverTimeAtSync + num;
	}

	private static void SetTimeZoneId(int timeZoneId, bool forceSync)
	{
		if ((s_timeZoneId != timeZoneId) | forceSync)
		{
			s_timeZoneId = timeZoneId;
			s_timeZoneInfo = TimeZoneInfo.CreateCustomTimeZone(timeZoneId.ToString(), TimeSpan.FromHours(timeZoneId), null, null);
			s_baseDateTimeLocal = TimeZoneInfo.ConvertTimeFromUtc(BaseDateTimeUtc, s_timeZoneInfo);
		}
	}

	public static DateTime TimestampToDateTime(double timestamp)
	{
		return s_baseDateTimeLocal.AddSeconds(timestamp);
	}

	public static DateTime TimestampToLocalDateTime(double timestamp)
	{
		return s_baseDateTimeClient.AddSeconds(timestamp);
	}

	public static DateTime TimestampMSToDateTime(double timestamp)
	{
		return s_baseDateTimeLocal.AddMilliseconds(timestamp);
	}

	public static DateTime TimestampToDateTimeUtc(double timestamp)
	{
		DateTime baseDateTimeUtc = BaseDateTimeUtc;
		return baseDateTimeUtc.AddSeconds(timestamp);
	}

	public static double DateTimeToTimestamp(DateTime dateTime)
	{
		return (dateTime - s_baseDateTimeLocal).TotalSeconds;
	}

	public static double DateTimeToTimestampMs(DateTime dateTime)
	{
		return (dateTime - s_baseDateTimeLocal).TotalMilliseconds;
	}

	public static double DateTimeUtcToTimestamp(DateTime dateTimeUtc)
	{
		return (dateTimeUtc - BaseDateTimeUtc).TotalSeconds;
	}

	public static string GetTimeStringWithFormat(double timeStamp, string format = "yyyy-MM-dd HH:mm:ss")
	{
		return TimestampToLocalDateTime(timeStamp).ToString(format);
	}

	public static DateTime TimeStringToDateTime(string timeStr, string format = "yyyy-MM-dd HH:mm:ss")
	{
		DateTime.TryParseExact(timeStr, format, null, DateTimeStyles.None, out var result);
		return result;
	}

	public static double TimeStringToTimestamp(string timeStr, string format = "yyyy-MM-dd HH:mm:ss")
	{
		if (DateTime.TryParseExact(timeStr, format, null, DateTimeStyles.None, out var result))
		{
			return DateTimeToTimestamp(result);
		}
		return 0.0;
	}

	public static bool IsSameDay(DateTime time1, DateTime time2)
	{
		return time1.Date == time2.Date;
	}

	public static bool IsSameBusinessDay(DateTime time1, DateTime time2)
	{
		return time1.AddHours(-BusinessHour).Date == time2.AddHours(-BusinessHour).Date;
	}

	public static bool IsCrossDay(string key)
	{
		ulong localUlongVal = GameUtil.GetLocalUlongVal(key, 0uL);
		return !IsSameBusinessDay(TimestampToDateTime(NowServer), TimestampToDateTime(localUlongVal));
	}

	public static void UpdateCrossDay(string key)
	{
		GameUtil.SetLocalValue(key, (ulong)NowServer);
	}

	public static bool IsSameDay(double timestamp1, double timestamp2)
	{
		return IsSameDay(TimestampToDateTime(timestamp1), TimestampToDateTime(timestamp2));
	}

	public static DateTime DateTimeOfDate(double timestamp)
	{
		return TimestampToDateTime(timestamp).Date;
	}

	public static double TimestampOfDate(double timestamp)
	{
		return DateTimeToTimestamp(DateTimeOfDate(timestamp));
	}

	public static DateTime DateTimeOfToday()
	{
		return TimestampToDateTime(Now).Date;
	}

	public static double TimestampOfToday()
	{
		return DateTimeToTimestamp(DateTimeOfDate(Now));
	}

	public static double TimestampOfGameDatetime()
	{
		return DateTimeToTimestamp(DateTimeOfDate(Now + 86400.0)) + (double)(TDGameExtend.intVal(TDGameTable.GetData("DAILY_REFRESH_TIME")) * 3600);
	}

	public static double TimestampOfNDaysGameDatetime(float N)
	{
		return DateTimeToTimestamp(DateTimeOfDate(Now + (double)(86400f * N))) + (double)(TDGameExtend.intVal(TDGameTable.GetData("DAILY_REFRESH_TIME")) * 3600);
	}

	public static double TimestampOfNextDailyRefresh()
	{
		double num = TimestampOfToday() + (double)(BusinessHour * 3600);
		if (Now < num)
		{
			return num;
		}
		return num + 86400.0;
	}

	public static string LeftCountdownShow(double endTime, LeftCountdownShowType showType = LeftCountdownShowType.NORMAL)
	{
		int num = (int)endTime - (int)Now;
		if (num <= 0)
		{
			if (showType == LeftCountdownShowType.DAY_WORD)
			{
				return TDWordsTable.Get("home_order_count_down_1");
			}
			return TDWordsTable.Get("home_order_count_down_3");
		}
		int num2 = num / 86400;
		int num3 = num % 86400 / 3600;
		int num4 = num % 3600 / 60;
		int num5 = num % 60;
		switch (showType)
		{
		case LeftCountdownShowType.TWO_UNIT_WORD:
			if (num2 > 0)
			{
				return TDWordsTable.Get("ui_common_time_01", $"{num2:D2}", $"{num3:D2}");
			}
			if (num3 > 0)
			{
				return TDWordsTable.Get("ui_common_time_02", $"{num3:D2}", $"{num4:D2}");
			}
			if (num4 > 0)
			{
				return TDWordsTable.Get("ui_common_time_03", $"{num4:D2}", $"{num5:D2}");
			}
			return TDWordsTable.Get("ui_common_time_04", $"{num5:D2}");
		case LeftCountdownShowType.DAY_WORD:
			if (num2 > 0)
			{
				return TDWordsTable.Get("home_order_count_down_2", $"{num2}");
			}
			if (num3 > 0)
			{
				return TDWordsTable.Get("ui_common_time_02", $"{num3}", $"{num4}", $"{num5}");
			}
			if (num4 > 0)
			{
				return TDWordsTable.Get("ui_common_time_03", $"{num4}", $"{num5}");
			}
			return TDWordsTable.Get("ui_common_time_04", $"{num5}");
		case LeftCountdownShowType.TWO_UNIT_DAY_WORD:
			if (num2 > 0)
			{
				return TDWordsTable.Get("ui_timeUtil_05", $"{num2}", $"{num3}");
			}
			if (num3 > 0 || num4 > 0)
			{
				return TDWordsTable.Get("ui_timeUtil_06", $"{num3}", $"{num4}");
			}
			if (num5 > 0)
			{
				return TDWordsTable.Get("ui_timeUtil_11", $"{num5}");
			}
			break;
		}
		switch (showType)
		{
		case LeftCountdownShowType.MALL_WORD:
			if (num2 > 0)
			{
				return TDWordsTable.Get("ui_timeUtil_05", $"{num2:D2}", $"{num3:D2}");
			}
			if (num3 > 0)
			{
				return TDWordsTable.Get("ui_timeUtil_06", $"{num3:D2}", $"{num4:D2}");
			}
			if (num4 > 0)
			{
				return TDWordsTable.Get("ui_timeUtil_07", $"{num4:D2}", $"{num5:D2}");
			}
			return TDWordsTable.Get("ui_timeUtil_11", $"{num5:D2}");
		case LeftCountdownShowType.LEFT_DAYS_CEIL:
			return TDWordsTable.Get("ui_timeUtil_08", $"{num2 + 1:D2}");
		default:
			if (num2 <= 0)
			{
				return $"{num3:D2}:{num4:D2}:{num5:D2}";
			}
			return $"{num2}:{num3:D2}:{num4:D2}:{num5:D2}";
		}
	}

	public static TimeInfo GetSecondInfo(float second)
	{
		TimeInfo result = new TimeInfo
		{
			day = Mathf.FloorToInt(second / 86400f)
		};
		second %= 86400f;
		result.hour = Mathf.FloorToInt(second / 3600f);
		second %= 3600f;
		result.minute = Mathf.FloorToInt(second / 60f);
		result.second = Mathf.FloorToInt(second % 60f);
		return result;
	}

	public static string SecondToString(float second, LeftCountdownShowType showType = LeftCountdownShowType.NORMAL)
	{
		TimeInfo secondInfo = GetSecondInfo(second);
		switch (showType)
		{
		case LeftCountdownShowType.TWO_UNIT_WORD:
			if (secondInfo.day > 0)
			{
				return TDWordsTable.Get("ui_common_time_01", $"{secondInfo.day:D2}", $"{secondInfo.hour:D2}");
			}
			if (secondInfo.hour > 0)
			{
				return TDWordsTable.Get("ui_common_time_02", $"{secondInfo.hour:D2}", $"{secondInfo.minute:D2}");
			}
			if (secondInfo.minute > 0)
			{
				return TDWordsTable.Get("ui_common_time_03", $"{secondInfo.minute:D2}", $"{secondInfo.second:D2}");
			}
			return TDWordsTable.Get("ui_common_time_04", $"{secondInfo.second:D2}");
		case LeftCountdownShowType.NORMAL:
			if (secondInfo.day > 0)
			{
				return $"{secondInfo.day}d {secondInfo.hour:00}:{secondInfo.minute:00}:{secondInfo.second:00}";
			}
			if (secondInfo.hour > 0)
			{
				return $"{secondInfo.hour}:{secondInfo.minute:00}:{secondInfo.second:00}";
			}
			return $"{secondInfo.minute:00}:{secondInfo.second:00}";
		default:
			return string.Empty;
		}
	}

	public static string SecondToLangString(float second)
	{
		TimeInfo secondInfo = GetSecondInfo(second);
		if (second >= 86400f)
		{
			return TDWordsTable.Get("ui_timeUtil_05", $"{secondInfo.day}", $"{secondInfo.hour}");
		}
		if (second >= 3600f)
		{
			return TDWordsTable.Get("ui_timeUtil_06", $"{secondInfo.hour}", $"{secondInfo.minute}");
		}
		if (second >= 60f)
		{
			return TDWordsTable.Get("ui_timeUtil_07", $"{secondInfo.minute}", $"{Mathf.FloorToInt(secondInfo.second)}");
		}
		return TDWordsTable.Get("ui_timeUtil_11", $"{Mathf.FloorToInt(secondInfo.second)}");
	}

	public static (bool, int, float) GetLeftDayAndHour(double endTime)
	{
		float num = (float)(endTime - NowServer);
		if (num < 0f)
		{
			return (false, -1, num);
		}
		if (num >= 86400f)
		{
			int item = Mathf.FloorToInt(num / 86400f);
			return (true, item, num);
		}
		if (num >= 3600f)
		{
			int item2 = Mathf.FloorToInt(num / 3600f);
			return (false, item2, num);
		}
		return (false, 1, num);
	}

	public static string GetLeftTimeString2(double endTime)
	{
		TimeInfo secondInfo = GetSecondInfo(Mathf.Max(0, Mathf.CeilToInt((float)(endTime - NowServer))));
		List<string> list = new List<string>(2);
		if (secondInfo.day > 0)
		{
			list.Add(TDWordsTable.Get(s_leftTimeString2WordKeys[0], secondInfo.day.ToString()));
		}
		if (secondInfo.hour > 0 && list.Count < 2)
		{
			list.Add(TDWordsTable.Get(s_leftTimeString2WordKeys[1], secondInfo.hour.ToString()));
		}
		if (secondInfo.minute > 0 && list.Count < 2)
		{
			list.Add(TDWordsTable.Get(s_leftTimeString2WordKeys[2], secondInfo.minute.ToString()));
		}
		if (secondInfo.second > 0 && list.Count < 2)
		{
			list.Add(TDWordsTable.Get(s_leftTimeString2WordKeys[3], secondInfo.second.ToString()));
		}
		if (list.Count == 0)
		{
			return TDWordsTable.Get(s_leftTimeString2WordKeys[3], "0");
		}
		return string.Concat(list);
	}

	public static string GetDeadlineLeftTimeString(double endTime)
	{
		int num = Mathf.Max(0, Mathf.CeilToInt((float)(endTime - NowServer)));
		int num2 = num / 86400;
		int num3 = num % 86400 / 3600;
		int num4 = num % 3600 / 60;
		int num5 = num % 60;
		if (num2 >= 1)
		{
			return TDWordsTable.Get(s_leftTimeString2WordKeys[0], num2.ToString()) + TDWordsTable.Get(s_leftTimeString2WordKeys[1], num3.ToString());
		}
		if (num >= 60)
		{
			return TDWordsTable.Get(s_leftTimeString2WordKeys[1], num3.ToString()) + TDWordsTable.Get(s_leftTimeString2WordKeys[2], num4.ToString());
		}
		return TDWordsTable.Get(s_leftTimeString2WordKeys[2], "0") + TDWordsTable.Get(s_leftTimeString2WordKeys[3], num5.ToString());
	}

	public static string SecondsToReadable(int totalSeconds)
	{
		if (totalSeconds <= 0)
		{
			return TDWordsTable.Get("misc_time_zero_seconds_1");
		}
		int num = totalSeconds / 3600;
		int num2 = totalSeconds % 3600 / 60;
		int num3 = totalSeconds % 60;
		List<string> list = new List<string>();
		if (num > 0)
		{
			list.Add(TDWordsTable.Get("misc_time_hours", num));
		}
		if (num2 > 0)
		{
			list.Add(TDWordsTable.Get("misc_time_minutes", num2));
		}
		if (num3 > 0 || list.Count == 0)
		{
			list.Add(TDWordsTable.Get("misc_time_seconds", num3));
		}
		return string.Join("", list);
	}

	public static string MillisecondsToReadable(long totalMs)
	{
		if (totalMs <= 0)
		{
			return TDWordsTable.Get("misc_time_zero_seconds_2");
		}
		long num = totalMs / 3600000;
		long num2 = totalMs % 3600000 / 60000;
		long num3 = totalMs % 60000 / 1000;
		long num4 = totalMs % 1000;
		List<string> list = new List<string>();
		if (num > 0)
		{
			list.Add(TDWordsTable.Get("misc_time_hours_2", num));
			if (num2 > 0)
			{
				list.Add(TDWordsTable.Get("misc_time_minutes_2", num2));
			}
		}
		else if (num2 > 0)
		{
			list.Add(TDWordsTable.Get("misc_time_minutes_3", num2));
			if (num3 > 0)
			{
				list.Add(TDWordsTable.Get("misc_time_seconds_2", num3));
			}
		}
		else if (num3 > 0)
		{
			list.Add(TDWordsTable.Get("misc_time_seconds_3", num3));
			if (num4 > 0)
			{
				list.Add(TDWordsTable.Get("misc_time_milliseconds", num4));
			}
		}
		else
		{
			list.Add(TDWordsTable.Get("misc_time_milliseconds_2", num4));
		}
		return string.Join("", list);
	}

	public static void SetTempTime(double timestamp)
	{
		s_TempTimestamp = timestamp;
		s_TempDateTime = TimestampToDateTime(timestamp);
	}

	public static void SetTempTime(DateTime dateTime)
	{
		s_TempDateTime = dateTime;
		s_TempTimestamp = DateTimeToTimestamp(dateTime);
	}
}
