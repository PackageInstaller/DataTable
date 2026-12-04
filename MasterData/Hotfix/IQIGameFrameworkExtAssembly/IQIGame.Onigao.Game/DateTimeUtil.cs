using System;

namespace IQIGame.Onigao.Game;

public static class DateTimeUtil
{
	public const int SecondsPerMinute = 60;

	public const int SecondsPerHour = 3600;

	public const int SecondsPerDay = 86400;

	public const long MillisPerSecond = 1000L;

	public const long MillisPerMinute = 60000L;

	public const long MillisPerHour = 3600000L;

	public const long MillisPerDay = 86400000L;

	public static DateTime GetDateTime(long timestampMillis, int timeRawOffset)
	{
		DateTime unixEpoch = DateTime.UnixEpoch;
		return DateTime.SpecifyKind(unixEpoch.AddMilliseconds(timestampMillis + (long)timeRawOffset * 3600000L), DateTimeKind.Unspecified);
	}

	public static DateTime ConvertToUTC(this DateTime serverLocalTime, int timeRawOffset)
	{
		return DateTime.SpecifyKind(serverLocalTime.AddMilliseconds((long)(-timeRawOffset) * 3600000L), DateTimeKind.Utc);
	}

	public static double GetTimeStampSec(this DateTime serverLocalTime, int timeRawOffset)
	{
		return serverLocalTime.ConvertToUTC(timeRawOffset).Subtract(DateTime.UnixEpoch).TotalSeconds;
	}

	public static DateTime GetDateTimeUTC(long ticks)
	{
		DateTime unixEpoch = DateTime.UnixEpoch;
		return DateTime.SpecifyKind(unixEpoch.AddMilliseconds(ticks), DateTimeKind.Utc);
	}

	public static bool TryParseDateStr(string dateTimeFormat, out DateTime outTime)
	{
		if (!DateTime.TryParse(dateTimeFormat, out outTime))
		{
			return false;
		}
		return true;
	}

	public static long CurrentTimeMillis()
	{
		return (DateTime.UtcNow.Ticks - 621355968000000000L) / 10000;
	}

	public static int CurrentTimeSeconds()
	{
		return (int)((DateTime.UtcNow.Ticks - 621355968000000000L) / 10000000);
	}

	public static DateTime LocalDateTimeOfMillis(long timestamp)
	{
		return DateTimeOffset.FromUnixTimeMilliseconds(timestamp).LocalDateTime;
	}

	public static DateTime LocalDateTimeOfSeconds(int timestamp)
	{
		return DateTimeOffset.FromUnixTimeSeconds(timestamp).LocalDateTime;
	}
}
