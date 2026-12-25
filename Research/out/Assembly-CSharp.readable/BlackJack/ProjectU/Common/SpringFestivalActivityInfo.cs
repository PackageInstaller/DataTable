using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public sealed class SpringFestivalActivityInfo : OperationalActivityInfoBase
{
	[CompilerGenerated]
	private DecorateHouseInfo _0024fLA;

	[CompilerGenerated]
	private PrayerInfo _0024FLA;

	public DecorateHouseInfo DecorateHouseInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024fLA;
		}
		[CompilerGenerated]
		set
		{
			_0024fLA = value;
		}
	}

	public PrayerInfo PrayerInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024FLA;
		}
		[CompilerGenerated]
		set
		{
			_0024FLA = value;
		}
	}

	public SpringFestivalActivityInfo()
	{
		DecorateHouseInfo = new DecorateHouseInfo();
		PrayerInfo = new PrayerInfo();
	}
}
