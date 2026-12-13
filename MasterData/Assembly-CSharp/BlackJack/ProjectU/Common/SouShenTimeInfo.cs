using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class SouShenTimeInfo
{
	[CompilerGenerated]
	private int _0024eRA;

	[CompilerGenerated]
	private SouShenDayPeriod _0024ERA;

	public int Day
	{
		[CompilerGenerated]
		get
		{
			return _0024eRA;
		}
		[CompilerGenerated]
		set
		{
			_0024eRA = value;
		}
	}

	public SouShenDayPeriod DayPeriod
	{
		[CompilerGenerated]
		get
		{
			return _0024ERA;
		}
		[CompilerGenerated]
		set
		{
			_0024ERA = value;
		}
	}

	public static SouShenTimeInfo _0024bLb()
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

	public int _0024BLb()
	{
		int dayPeriod = (int)DayPeriod;
		return ((Day << 15) & 0xFFF0) + (dayPeriod & 0xF);
	}

	public bool _0024cLb()
	{
		if (DayPeriod != SouShenDayPeriod.SouShenDayPeriod_Evening)
		{
			return DayPeriod == SouShenDayPeriod.SouShenDayPeriod_MidNight;
		}
		return true;
	}
}
