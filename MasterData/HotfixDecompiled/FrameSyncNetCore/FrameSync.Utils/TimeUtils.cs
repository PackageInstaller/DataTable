namespace FrameSync.Utils
{
	public class TimeUtils
	{
		public static readonly DateTime DateTime_1970_01_01_08_00_00 = new DateTime(1970, 1, 1, 8, 0, 0);

		public const uint OnDaySecond = 86400u;

		public const uint OnHourSecond = 3600u;

		private static uint DAY_PER_YEAR = 365u;

		private static uint DAY_PER_MONTH = 30u;

		private static uint DAY_PER_WEEK = 7u;

		public static double GetTotalMillisecondsSince1970()
		{
			return DateTime.Now.ToLocalTime().Subtract(DateTime_1970_01_01_08_00_00).TotalMilliseconds;
		}

		public static double GetTotalSecondsSince1970()
		{
			return DateTime.Now.ToLocalTime().Subtract(DateTime_1970_01_01_08_00_00).TotalSeconds;
		}

		public static TimeSpan GetTimeSpanSince1970()
		{
			return DateTime.Now.Subtract(DateTime_1970_01_01_08_00_00);
		}

		public static string FormatShowTime(ulong timeInSec)
		{
			string text = "";
			if (timeInSec / 86400 != 0)
			{
				return timeInSec / 86400 + "天";
			}
			if (timeInSec / 3600 != 0)
			{
				return timeInSec / 3600 + "小时";
			}
			if (timeInSec / 60 != 0)
			{
				return timeInSec / 60 + "分钟";
			}
			return "1分钟";
		}

		public static string GetTimeString(string format, long seconds)
		{
			string text = format;
			int num = (int)(seconds * 1000);
			int num2 = (int)seconds;
			int num3 = num2 / 60;
			int num4 = num3 / 60;
			int num5 = num4 / 24;
			string text2 = "";
			if (text.IndexOf("%dd") >= 0)
			{
				text2 = ((num5 >= 10) ? num5.ToString() : ("0" + num5));
				text = text.Replace("%dd", text2);
				num4 %= 24;
			}
			else if (text.IndexOf("%d") >= 0)
			{
				text = text.Replace("%d", num5.ToString());
				num4 %= 24;
			}
			if (text.IndexOf("%hh") >= 0)
			{
				text2 = ((num4 >= 10) ? num4.ToString() : ("0" + num4));
				text = text.Replace("%hh", text2);
				num3 %= 60;
			}
			else if (text.IndexOf("%h") >= 0)
			{
				text = text.Replace("%h", num4.ToString());
				num3 %= 60;
			}
			if (text.IndexOf("%mm") >= 0)
			{
				text2 = ((num3 >= 10) ? num3.ToString() : ("0" + num3));
				text = text.Replace("%mm", text2);
				num2 %= 60;
			}
			else if (text.IndexOf("%m") >= 0)
			{
				text = text.Replace("%m", num3.ToString());
				num2 %= 60;
			}
			if (text.IndexOf("%ss") >= 0)
			{
				text2 = ((num2 >= 10) ? num2.ToString() : ("0" + num2));
				text = text.Replace("%ss", text2);
				num %= 1000;
			}
			else if (text.IndexOf("%s") >= 0)
			{
				text = text.Replace("%s", num2.ToString());
				num %= 1000;
			}
			if (text.IndexOf("ms") >= 0)
			{
				text2 = num.ToString();
				text = text.Replace("%ms", text2);
			}
			return text;
		}

		public static string GetTimeStringV2(string format, long seconds)
		{
			string text = format;
			int num = (int)(seconds * 1000);
			int num2 = (int)seconds;
			int num3 = num2 / 60;
			int num4 = num3 / 60;
			int num5 = num4 / 24;
			string text2 = "";
			if (text.IndexOf("%dd") >= 0)
			{
				text2 = ((num5 >= 10) ? num5.ToString() : ("0" + num5));
				text = text.Replace("%dd", text2);
			}
			else if (text.IndexOf("%d") >= 0)
			{
				text = text.Replace("%d", num5.ToString());
			}
			num4 %= 24;
			if (text.IndexOf("%hh") >= 0)
			{
				text2 = ((num4 >= 10) ? num4.ToString() : ("0" + num4));
				text = text.Replace("%hh", text2);
			}
			else if (text.IndexOf("%h") >= 0)
			{
				text = text.Replace("%h", num4.ToString());
			}
			num3 %= 60;
			if (text.IndexOf("%mm") >= 0)
			{
				text2 = ((num3 >= 10) ? num3.ToString() : ("0" + num3));
				text = text.Replace("%mm", text2);
			}
			else if (text.IndexOf("%m") >= 0)
			{
				text = text.Replace("%m", num3.ToString());
			}
			num2 %= 60;
			if (text.IndexOf("%ss") >= 0)
			{
				text2 = ((num2 >= 10) ? num2.ToString() : ("0" + num2));
				text = text.Replace("%ss", text2);
			}
			else if (text.IndexOf("%s") >= 0)
			{
				text = text.Replace("%s", num2.ToString());
			}
			num %= 1000;
			if (text.IndexOf("ms") >= 0)
			{
				text2 = num.ToString();
				text = text.Replace("%ms", text2);
			}
			return text;
		}

		public static DateTime GetLocalTime(uint timeStamp)
		{
			DateTime dateTime = TimeZone.CurrentTimeZone.ToLocalTime(new DateTime(1970, 1, 1));
			long ticks = long.Parse(timeStamp + "0000000");
			TimeSpan value = new TimeSpan(ticks);
			return dateTime.Add(value);
		}

		public static string DateStringFromNow(DateTime dt)
		{
			TimeSpan timeSpan = DateTime.Now - dt;
			double num = timeSpan.TotalDays / (double)DAY_PER_YEAR;
			double num2 = timeSpan.TotalDays / (double)DAY_PER_MONTH;
			double num3 = timeSpan.TotalDays / (double)DAY_PER_WEEK;
			if (num > 1.0)
			{
				return $"{(int)Math.Floor(num)}年前";
			}
			if (num2 > 1.0)
			{
				return $"{(int)Math.Floor(num2)}个月前";
			}
			if (num3 > 1.0)
			{
				return $"{(int)Math.Floor(num3)}周前";
			}
			if (timeSpan.TotalDays > 1.0)
			{
				return $"{(int)Math.Floor(timeSpan.TotalDays)}天前";
			}
			if (timeSpan.TotalHours > 1.0)
			{
				return $"{(int)Math.Floor(timeSpan.TotalHours)}小时前";
			}
			if (timeSpan.TotalMinutes > 1.0)
			{
				return $"{(int)Math.Floor(timeSpan.TotalMinutes)}分钟前";
			}
			return "刚才";
		}

		public static double GetMillisecondsFromTicks(long ticks)
		{
			return (float)ticks / 10000f;
		}

		public static double GetSecondsFromTicks(long ticks)
		{
			return (float)ticks / 10000f / 1000f;
		}
	}
}
