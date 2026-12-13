using System;

namespace BlackJack.UtilityTools;

public static class GameDateTime
{
	public static readonly long TicksPerSecond = DateTime.MinValue.AddSeconds(1.0).Ticks - DateTime.MinValue.Ticks;

	public static readonly long TicksPerMinute = TicksPerSecond * 60;

	public static readonly long TicksPerHour = TicksPerMinute * 60;

	public static readonly long TicksPerDay = TicksPerHour * 24;

	private static TimeSpan? _Offset = null;

	public static TimeSpan Offset
	{
		get
		{
			if (_Offset.HasValue)
			{
				return _Offset.Value;
			}
			return new TimeSpan(0L);
		}
		set
		{
			if (!_Offset.HasValue)
			{
				_Offset = value;
				return;
			}
			throw new ArgumentException("Offset for the game is only allowed to set once!");
		}
	}

	public static DateTime BeginOfToday
	{
		get
		{
			DateTime now = DateTime.Now;
			if (Offset.Ticks == 0L)
			{
				return now.Date;
			}
			DateTime date = now.Date;
			if (IsSameDay(date, now) == 0L)
			{
				return date.AddTicks(Offset.Ticks - TicksPerDay);
			}
			return date.Add(Offset);
		}
	}

	public static DateTime BeginOfTomorrow => BeginOfToday.AddDays(1.0);

	public static DateTime BeginOfYesterday => BeginOfToday.AddDays(-1.0);

	public static long IsSameDay(DateTime _1, DateTime _1)
	{
		if (Offset.Ticks == 0L)
		{
			return (_1.Date.Ticks - _1.Date.Ticks) / TicksPerDay;
		}
		DateTime dateTime = _1.Add(-Offset);
		DateTime dateTime2 = _1.Add(-Offset);
		if (dateTime.Date == dateTime2.Date)
		{
			return 0L;
		}
		long num = dateTime.Ticks - dateTime2.Ticks;
		if (num % TicksPerDay == 0L)
		{
			return num / TicksPerDay;
		}
		if (num > 0)
		{
			return num / TicksPerDay + 1;
		}
		return num / TicksPerDay - 1;
	}
}
