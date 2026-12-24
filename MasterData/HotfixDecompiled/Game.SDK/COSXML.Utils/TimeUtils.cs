namespace COSXML.Utils
{
	public sealed class TimeUtils
	{
		public static readonly DateTime UTC_START_TIME = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);

		public static long GetCurrentTimeSecond()
		{
			return GetCurrentTime(TimeUnit.Seconds);
		}

		public static long GetCurrentTime(TimeUnit timeUnit)
		{
			TimeSpan timeSpan = DateTime.UtcNow - UTC_START_TIME;
			long result = -1L;
			switch (timeUnit)
			{
			case TimeUnit.Days:
				result = (long)timeSpan.TotalDays;
				break;
			case TimeUnit.Hours:
				result = (long)timeSpan.TotalHours;
				break;
			case TimeUnit.Minutes:
				result = (long)timeSpan.TotalMinutes;
				break;
			case TimeUnit.Seconds:
				result = (long)timeSpan.TotalSeconds;
				break;
			case TimeUnit.Milliseconds:
				result = (long)timeSpan.TotalMilliseconds;
				break;
			}
			return result;
		}

		public static string GetFormatTime(string format, long time, TimeUnit timeUnit)
		{
			DateTime time2 = DateTime.MinValue;
			DateTime uTC_START_TIME = UTC_START_TIME;
			switch (timeUnit)
			{
			case TimeUnit.Days:
				time2 = uTC_START_TIME.AddDays(time);
				break;
			case TimeUnit.Hours:
				time2 = uTC_START_TIME.AddHours(time);
				break;
			case TimeUnit.Minutes:
				time2 = uTC_START_TIME.AddMinutes(time);
				break;
			case TimeUnit.Seconds:
				time2 = uTC_START_TIME.AddSeconds(time);
				break;
			case TimeUnit.Milliseconds:
				time2 = uTC_START_TIME.AddMilliseconds(time);
				break;
			}
			return TimeZone.CurrentTimeZone.ToLocalTime(time2).ToString(format);
		}
	}
}
