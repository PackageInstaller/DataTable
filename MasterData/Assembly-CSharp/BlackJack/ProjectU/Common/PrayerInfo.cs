using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class PrayerInfo
{
	[CompilerGenerated]
	private bool _0024AKA;

	[CompilerGenerated]
	private Dictionary<int, List<int>> _0024bKA;

	public bool IsPrayerBoxRewarded
	{
		[CompilerGenerated]
		get
		{
			return _0024AKA;
		}
		[CompilerGenerated]
		set
		{
			_0024AKA = value;
		}
	}

	public Dictionary<int, List<int>> AcceptedMissions
	{
		[CompilerGenerated]
		get
		{
			return _0024bKA;
		}
		[CompilerGenerated]
		set
		{
			_0024bKA = value;
		}
	}

	public PrayerInfo()
	{
		AcceptedMissions = new Dictionary<int, List<int>>();
	}
}
