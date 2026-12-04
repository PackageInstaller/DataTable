#define LOG_PUBLISH
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Net;
using System.Net.Sockets;
using System.Security.Cryptography;
using System.Text;
using CSnap.Core;
using CustomGamePlay;
using UnityEngine;

namespace CSnap.Client;

public static class Util
{
	public enum TimeFormatEnum
	{
		Default,
		DHM,
		HMS,
		DH,
		MS,
		S
	}

	private static long serverTimeStamp = 0L;

	private static long serverTimeOffset = 0L;

	private static Stopwatch _stopwatch = new Stopwatch();

	private static long serverTimeZone = 0L;

	private static long serverOpenTime = 0L;

	public static string DateYear;

	public static string DateMonth;

	public static string DateDay;

	public static string DateHour;

	public static string DateMinute;

	public static string Day;

	public static string Hour;

	public static string Minute;

	public static string Second;

	public static string fullDateStr;

	public static readonly DateTime UnixEpoch = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);

	public static ulong EnumValue<T>(T enumValue) where T : Enum
	{
		return Convert.ToUInt64(enumValue);
	}

	public static string ReturnMd5(string code)
	{
		MD5CryptoServiceProvider mD5CryptoServiceProvider = new MD5CryptoServiceProvider();
		byte[] bytes = Encoding.Default.GetBytes(code);
		byte[] array = mD5CryptoServiceProvider.ComputeHash(bytes);
		string text = "";
		byte[] array2 = array;
		foreach (byte b in array2)
		{
			text += b.ToString("x2");
		}
		return text;
	}

	public static void SetServerTime(long serverTime)
	{
		UnityEngine.Debug.Log($"##### SetServerTime : {serverTimeStamp}---{serverTime}");
		serverTimeStamp = serverTime;
		_stopwatch.Restart();
		serverTimeOffset = serverTime - _stopwatch.ElapsedMilliseconds;
	}

	public static void SetServerTimeZone(int timeZone)
	{
		serverTimeZone = timeZone;
	}

	public static long GetServerTimeZone()
	{
		return serverTimeZone;
	}

	public static void SetServerOpenTime(long openTime)
	{
		serverOpenTime = openTime;
	}

	public static long GetServerOpenTime()
	{
		return serverOpenTime;
	}

	public static DateTime GetServerTime()
	{
		return default(DateTime).AddMilliseconds(GetServerTimeStampMs());
	}

	public static long GetServerTimeStampMs()
	{
		long num = _stopwatch.ElapsedMilliseconds + serverTimeOffset;
		if (num <= 0)
		{
			num = GetLocalTimestampMs();
		}
		return num;
	}

	public static long GetServerTimeStamp()
	{
		return GetServerTimeStampMs() / 1000;
	}

	public static long GetLocalTimestampMs()
	{
		return (long)DateTime.UtcNow.Subtract(new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc)).TotalMilliseconds;
	}

	public static long TBConvertToUnixTimestampMs(string dateTimeString, bool isLocalTime)
	{
		if (isLocalTime)
		{
			return ConvertToUnixTimestampMs(dateTimeString, -(int)(GetServerTimeZone() / 3600));
		}
		return ConvertToUnixTimestampMs(dateTimeString, -8);
	}

	public static long ConvertToUnixTimestampMs(string dateTimeString, int utcDiff = 0)
	{
		if (string.IsNullOrWhiteSpace(dateTimeString))
		{
			return -1L;
		}
		if (!DateTime.TryParseExact(dateTimeString, "yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture, DateTimeStyles.None, out var result))
		{
			return -1L;
		}
		return new DateTimeOffset(result, TimeSpan.Zero).ToUnixTimeMilliseconds() + utcDiff * 3600 * 1000;
	}

	public static DateTime TickTimeStamp2DateTime(long timeStamp)
	{
		return new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc).AddTicks(timeStamp);
	}

	public static DateTime TimeStamp2DateTime(long timeStamp)
	{
		return new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc).AddMilliseconds(timeStamp);
	}

	public static DateTime TimeStamp2DateTimeLocal(long timeStamp)
	{
		return new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc).AddMilliseconds(timeStamp).ToLocalTime();
	}

	public static DateTime TimeStampSecond2DateTime(long timeStamp)
	{
		return new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc).AddSeconds(timeStamp);
	}

	public static string GetLocalUTC()
	{
		int num = TimeZoneInfo.Local.DisplayName.IndexOf(')');
		if (num != -1)
		{
			return TimeZoneInfo.Local.DisplayName.Substring(0, num + 1).Replace(":00", "");
		}
		return string.Empty;
	}

	public static void ResetStaticStr()
	{
		DateYear = string.Empty;
		DateMonth = string.Empty;
		DateDay = string.Empty;
		DateHour = string.Empty;
		DateMinute = string.Empty;
		Day = string.Empty;
		Hour = string.Empty;
		Minute = string.Empty;
		fullDateStr = string.Empty;
		DateYear = string.Empty;
		DateYear = string.Empty;
	}

	private static void InitTimeStr()
	{
		if (string.IsNullOrEmpty(Day))
		{
			LocalizationManager.Instance.TryGetLanguage(208uL, out Day);
			LocalizationManager.Instance.TryGetLanguage(209uL, out Hour);
			LocalizationManager.Instance.TryGetLanguage(210uL, out Minute);
			LocalizationManager.Instance.TryGetLanguage(211uL, out Second);
		}
	}

	private static void InitDateStr()
	{
		if (string.IsNullOrEmpty(DateDay))
		{
			LocalizationManager.Instance.TryGetLanguage(343uL, out DateYear);
			LocalizationManager.Instance.TryGetLanguage(342uL, out DateMonth);
			LocalizationManager.Instance.TryGetLanguage(341uL, out DateDay);
			LocalizationManager.Instance.TryGetLanguage(946uL, out DateHour);
			LocalizationManager.Instance.TryGetLanguage(947uL, out DateMinute);
		}
	}

	public static string TimeStampSecond2DateStr(long timeStamp)
	{
		DateTime dateTime = TimeStamp2DateTimeLocal(timeStamp);
		InitDateStr();
		StringBuilder stringBuilder = new StringBuilder(20);
		stringBuilder.Append(dateTime.Year).Append(DateYear).Append(dateTime.Month)
			.Append(DateMonth)
			.Append(dateTime.Day)
			.Append(DateDay)
			.Append(dateTime.Hour.ToString("D2"))
			.Append(DateHour)
			.Append(dateTime.Minute.ToString("D2"))
			.Append(DateMinute)
			.Append(GetLocalUTC());
		return stringBuilder.ToString();
	}

	private static void InitFullDateStr()
	{
		if (string.IsNullOrEmpty(fullDateStr))
		{
			LocalizationManager.Instance.TryGetLanguage(528uL, out fullDateStr);
		}
	}

	public static string TimeStampSecond2FullDateStr(long timeStamp)
	{
		DateTime dateTime = TimeStamp2DateTimeLocal(timeStamp);
		InitFullDateStr();
		return string.Format(fullDateStr, dateTime.Year, GetMonthStr(dateTime.Month), dateTime.Day, dateTime.Hour.ToString("D2"), dateTime.Minute.ToString("D2"), GetLocalUTC());
	}

	public static string GetMonthStr(int month)
	{
		ulong key = (ulong)month + 515uL;
		return LocalizationManager.Instance.GetLanguage(key);
	}

	public static string TimeFormatParse(int lessTime, string sign = null, TimeFormatEnum formatEnum = TimeFormatEnum.Default, string defaultStr = "")
	{
		if (lessTime > 0)
		{
			InitTimeStr();
			TimeFormatEnum timeFormatEnum = formatEnum;
			int num = lessTime % 60;
			int num2 = lessTime / 86400;
			int num3 = lessTime % 86400 / 3600;
			int num4 = lessTime % 3600 / 60;
			if (timeFormatEnum == TimeFormatEnum.Default)
			{
				timeFormatEnum = ((num2 > 0) ? TimeFormatEnum.DHM : ((num3 <= 0) ? TimeFormatEnum.MS : TimeFormatEnum.HMS));
			}
			switch (timeFormatEnum)
			{
			case TimeFormatEnum.DHM:
			{
				int num5 = num2;
				int num6 = num3;
				int num7 = num4;
				if (string.IsNullOrEmpty(sign))
				{
					return string.Format("{0:00}{3}{1:00}{4}{2:00}{5}", num5, num6, num7, Day, Hour, Minute);
				}
				return string.Format("{0:00}{3}{1:00}{4}{2:00}", num5, num6, num7, sign, sign);
			}
			case TimeFormatEnum.HMS:
			{
				int num5 = num3;
				int num6 = num4;
				int num7 = num;
				if (string.IsNullOrEmpty(sign))
				{
					return string.Format("{0:00}{3}{1:00}{4}{2:00}{5}", num5, num6, num7, Hour, Minute, Second);
				}
				return string.Format("{0:00}{3}{1:00}{4}{2:00}", num5, num6, num7, sign, sign);
			}
			case TimeFormatEnum.DH:
			{
				int num5 = num2;
				int num6 = num3;
				if (string.IsNullOrEmpty(sign))
				{
					return string.Format("{0:00}{2}{1:00}{3}", num5, num6, Day, Hour);
				}
				return string.Format("{0:00}{2}{1:00}", num5, num6, sign);
			}
			case TimeFormatEnum.MS:
			{
				int num5 = num4;
				int num6 = num;
				if (string.IsNullOrEmpty(sign))
				{
					return string.Format("{0:00}{2}{1:00}{3}", num5, num6, Minute, Second);
				}
				return string.Format("{0:00}{2}{1:00}", num5, num6, sign);
			}
			case TimeFormatEnum.S:
			{
				int num5 = num;
				return $"{num5:00}{Second}";
			}
			}
		}
		return defaultStr;
	}

	public static long GetCurrentDayKeyTimestamp(int hour, int minute, int second, long timestamp = -1L)
	{
		long num = timestamp;
		if (num == -1)
		{
			num = GetServerTimeStamp();
		}
		long num2 = (num + serverTimeZone) % 86400;
		return num - num2 + hour * 3600 + minute * 60 + second;
	}

	public static long GetNextServerRefreshUtc(long timeStamp = -1L)
	{
		if (timeStamp == -1)
		{
			timeStamp = GetServerTimeStamp();
		}
		long currentDayKeyTimestamp = GetCurrentDayKeyTimestamp(4, 0, 0, timeStamp);
		if (timeStamp < currentDayKeyTimestamp)
		{
			return currentDayKeyTimestamp;
		}
		return GetCurrentDayKeyTimestamp(28, 0, 0, timeStamp);
	}

	public static long GetNextFullHourUtcMs(long timeStamp = -1L)
	{
		if (timeStamp == -1)
		{
			timeStamp = GetServerTimeStampMs();
		}
		DateTime utcDateTime = DateTimeOffset.FromUnixTimeMilliseconds(timeStamp).UtcDateTime;
		return new DateTimeOffset(new DateTime(utcDateTime.Year, utcDateTime.Month, utcDateTime.Day, utcDateTime.Hour, 0, 0, DateTimeKind.Utc).AddHours(1.0)).ToUnixTimeMilliseconds();
	}

	public static long GetNextMondayRefreshUtc(long timeStamp = -1L)
	{
		if (timeStamp == -1)
		{
			timeStamp = GetServerTimeStampMs();
		}
		DateTimeOffset dateTimeOffset = DateTimeOffset.FromUnixTimeMilliseconds(timeStamp);
		TimeSpan offset = TimeSpan.FromSeconds(serverTimeZone);
		DateTime dateTime = dateTimeOffset.ToOffset(offset).DateTime;
		DateTime dateTime2 = dateTime.Date.AddDays((int)(8 - dateTime.DayOfWeek) % 7).Date.AddHours(4.0);
		if (dateTime2 <= dateTime)
		{
			dateTime2 = dateTime2.AddDays(7.0);
		}
		return new DateTimeOffset(dateTime2).ToUnixTimeMilliseconds();
	}

	public static long GetNextMonthRefreshUtc(long timeStamp = -1L)
	{
		if (timeStamp == -1)
		{
			timeStamp = GetServerTimeStamp();
		}
		DateTime utcDateTime = DateTimeOffset.FromUnixTimeSeconds(timeStamp).UtcDateTime;
		DateTime dateTime = new DateTime(utcDateTime.Year, utcDateTime.Month, 1, 4, 0, 0, DateTimeKind.Utc).AddMonths(1);
		DateTime dateTime2 = new DateTime(utcDateTime.Year, utcDateTime.Month, 1, 4, 0, 0, DateTimeKind.Utc);
		if (utcDateTime < dateTime2)
		{
			return new DateTimeOffset(dateTime2).ToUnixTimeMilliseconds();
		}
		return new DateTimeOffset(dateTime).ToUnixTimeMilliseconds();
	}

	public static string GetPlayerOutlineTime(long lastTime)
	{
		DateTime dateTime = TimeStamp2DateTime(lastTime);
		TimeSpan timeSpan = TimeStamp2DateTime(GetServerTimeStampMs()) - dateTime;
		int num = (int)timeSpan.TotalDays;
		int num2 = timeSpan.Hours % 24;
		int num3 = timeSpan.Minutes % 60;
		_ = timeSpan.Seconds % 60;
		string text = "";
		if (num == 0)
		{
			if (num2 > 0)
			{
				return string.Format(LocalizationManager.Instance.GetLanguage(371uL), num2);
			}
			if (num3 > 0)
			{
				return string.Format(LocalizationManager.Instance.GetLanguage(370uL), num3);
			}
			return string.Format(LocalizationManager.Instance.GetLanguage(370uL), 1);
		}
		return string.Format(LocalizationManager.Instance.GetLanguage(372uL), num);
	}

	public static string SecondsToMMSS(float totalSeconds)
	{
		return SecondsToMMSS((int)totalSeconds);
	}

	public static string SecondsToMMSS(int totalSeconds)
	{
		if (totalSeconds > 0)
		{
			int num = totalSeconds / 60;
			int num2 = totalSeconds % 60;
			return $"{num:D2}:{num2:D2}";
		}
		return "00:00";
	}

	public static string SecondsToHHMMSS(int totalSeconds)
	{
		if (totalSeconds > 0)
		{
			int num = totalSeconds % 60;
			int num2 = totalSeconds / 60 / 60;
			int num3 = totalSeconds / 60 % 60;
			return $"{num2:D2}:{num3:D2}:{num:D2}";
		}
		return "00:00:00";
	}

	public static string SecondsToMMSSFFF(float totalSeconds)
	{
		if (totalSeconds > 0f)
		{
			int num = Mathf.FloorToInt(totalSeconds);
			int num2 = num / 60;
			int num3 = num % 60;
			int num4 = Mathf.FloorToInt((totalSeconds - (float)num) * 100f);
			return $"{num2:D2}:{num3:D2}:{num4:D2}";
		}
		return "00:00:00";
	}

	public static string GetLocalIPv4()
	{
		string result = "";
		try
		{
			IPAddress[] addressList = Dns.GetHostEntry(Dns.GetHostName()).AddressList;
			foreach (IPAddress iPAddress in addressList)
			{
				if (iPAddress.AddressFamily == AddressFamily.InterNetwork)
				{
					result = iPAddress.ToString();
					break;
				}
			}
		}
		catch (Exception arg)
		{
			CSnapLogInstance.Error($"[Util] GetLocalIPv4 Failed {arg}");
		}
		return result;
	}

	public static bool ListNotEqual<TSource>(this List<TSource> first, List<TSource> second, IEqualityComparer<TSource> comparer = null)
	{
		if (first == null && second == null)
		{
			return false;
		}
		int num = first?.Count ?? 0;
		int num2 = second?.Count ?? 0;
		if (num != num2)
		{
			return true;
		}
		if (num == 0)
		{
			return false;
		}
		if (first == second)
		{
			return false;
		}
		if (comparer == null)
		{
			comparer = EqualityComparer<TSource>.Default;
		}
		for (int i = 0; i < num; i++)
		{
			if (!comparer.Equals(first.get_Item(i), second.get_Item(i)))
			{
				return true;
			}
		}
		return false;
	}

	public static void SetAnimationRoot(Transform parent, Transform AnimationRoot, BaseCameraAnimSpawnParam param)
	{
		if (!(AnimationRoot == null))
		{
			AnimationRoot.parent = ((param.attachedTransform != null) ? param.attachedTransform : parent);
			Vector3 position = param.position;
			Quaternion quaternion = Quaternion.Euler(param.rotationEuler);
			if (param.attachedTransform == null)
			{
				AnimationRoot.position = position;
			}
			else
			{
				AnimationRoot.localPosition = position;
			}
			if (param.attachedTransform == null)
			{
				AnimationRoot.rotation = quaternion;
			}
			else
			{
				AnimationRoot.localRotation = quaternion;
			}
		}
	}
}
