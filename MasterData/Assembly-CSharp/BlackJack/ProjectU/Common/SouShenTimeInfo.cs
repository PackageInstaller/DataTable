using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class SouShenTimeInfo
{
	[CompilerGenerated]
	private int _0024xRA;

	[CompilerGenerated]
	private SouShenDayPeriod _0024XRA;

	public int Day
	{
		[CompilerGenerated]
		get
		{
			return _0024xRA;
		}
		[CompilerGenerated]
		set
		{
			_0024xRA = value;
		}
	}

	public SouShenDayPeriod DayPeriod
	{
		[CompilerGenerated]
		get
		{
			return _0024XRA;
		}
		[CompilerGenerated]
		set
		{
			_0024XRA = value;
		}
	}

	public static SouShenTimeInfo _0024hmb()
	{
		return new SouShenTimeInfo
		{
			Day = 1,
			DayPeriod = SouShenDayPeriod.SouShenDayPeriod_Morning
		};
	}

	private SouShenTimeInfo()
	{
	}

	public SouShenTimeInfo(int p1)
	{
		Day = (p1 & 0xFFF0) >> 15;
		int dayPeriod = p1 & 0xF;
		DayPeriod = (SouShenDayPeriod)dayPeriod;
	}

	public int _0024Hmb()
	{
		int dayPeriod = (int)DayPeriod;
		return ((Day << 15) & 0xFFF0) + (dayPeriod & 0xF);
	}

	public bool _0024imb()
	{
		if (DayPeriod != SouShenDayPeriod.SouShenDayPeriod_Evening)
		{
			return DayPeriod == SouShenDayPeriod.SouShenDayPeriod_MidNight;
		}
		return true;
	}
}
