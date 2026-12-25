using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class PrayerInfo
{
	[CompilerGenerated]
	private bool _0024eLA;

	[CompilerGenerated]
	private Dictionary<int, List<int>> _0024ELA;

	public bool IsPrayerBoxRewarded
	{
		[CompilerGenerated]
		get
		{
			return _0024eLA;
		}
		[CompilerGenerated]
		set
		{
			_0024eLA = value;
		}
	}

	public Dictionary<int, List<int>> AcceptedMissions
	{
		[CompilerGenerated]
		get
		{
			return _0024ELA;
		}
		[CompilerGenerated]
		set
		{
			_0024ELA = value;
		}
	}

	public PrayerInfo()
	{
		AcceptedMissions = new Dictionary<int, List<int>>();
	}
}
