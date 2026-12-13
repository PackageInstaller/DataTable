using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public sealed class SpringFestivalActivityInfo : OperationalActivityInfoBase
{
	[CompilerGenerated]
	private DecorateHouseInfo _0024mlA;

	[CompilerGenerated]
	private PrayerInfo _0024MlA;

	public DecorateHouseInfo DecorateHouseInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024mlA;
		}
		[CompilerGenerated]
		set
		{
			_0024mlA = value;
		}
	}

	public PrayerInfo PrayerInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024MlA;
		}
		[CompilerGenerated]
		set
		{
			_0024MlA = value;
		}
	}

	public SpringFestivalActivityInfo()
	{
		DecorateHouseInfo = new DecorateHouseInfo();
		PrayerInfo = new PrayerInfo();
	}
}
