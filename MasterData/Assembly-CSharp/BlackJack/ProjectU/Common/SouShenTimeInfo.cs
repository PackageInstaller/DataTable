using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class SouShenTimeInfo
{
	[CompilerGenerated]
	private int _0024TQA;

	[CompilerGenerated]
	private SouShenDayPeriod _0024uQA;

	public int Day
	{
		[CompilerGenerated]
		get
		{
			return _0024TQA;
		}
		[CompilerGenerated]
		set
		{
			_0024TQA = value;
		}
	}

	public SouShenDayPeriod DayPeriod
	{
		[CompilerGenerated]
		get
		{
			return _0024uQA;
		}
		[CompilerGenerated]
		set
		{
			_0024uQA = value;
		}
	}

	public static SouShenTimeInfo _0024Xlb()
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

	public SouShenTimeInfo(int _1)
	{
		Day = (_1 & 0xFFF0) >> 15;
		int dayPeriod = _1 & 0xF;
		DayPeriod = (SouShenDayPeriod)dayPeriod;
	}

	public int _0024ylb()
	{
		int dayPeriod = (int)DayPeriod;
		return ((Day << 15) & 0xFFF0) + (dayPeriod & 0xF);
	}

	public bool _0024Ylb()
	{
		if (DayPeriod != SouShenDayPeriod.SouShenDayPeriod_Evening)
		{
			return DayPeriod == SouShenDayPeriod.SouShenDayPeriod_MidNight;
		}
		return true;
	}
}
