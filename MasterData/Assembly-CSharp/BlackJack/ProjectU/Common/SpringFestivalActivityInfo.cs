using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public sealed class SpringFestivalActivityInfo : OperationalActivityInfoBase
{
	[CompilerGenerated]
	private DecorateHouseInfo _0024BKA;

	[CompilerGenerated]
	private PrayerInfo _0024cKA;

	public DecorateHouseInfo DecorateHouseInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024BKA;
		}
		[CompilerGenerated]
		set
		{
			_0024BKA = value;
		}
	}

	public PrayerInfo PrayerInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024cKA;
		}
		[CompilerGenerated]
		set
		{
			_0024cKA = value;
		}
	}

	public SpringFestivalActivityInfo()
	{
		DecorateHouseInfo = new DecorateHouseInfo();
		PrayerInfo = new PrayerInfo();
	}
}
