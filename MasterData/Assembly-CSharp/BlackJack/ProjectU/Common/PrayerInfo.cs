using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class PrayerInfo
{
	[CompilerGenerated]
	private bool _0024llA;

	[CompilerGenerated]
	private Dictionary<int, List<int>> _0024LlA;

	public bool IsPrayerBoxRewarded
	{
		[CompilerGenerated]
		get
		{
			return _0024llA;
		}
		[CompilerGenerated]
		set
		{
			_0024llA = value;
		}
	}

	public Dictionary<int, List<int>> AcceptedMissions
	{
		[CompilerGenerated]
		get
		{
			return _0024LlA;
		}
		[CompilerGenerated]
		set
		{
			_0024LlA = value;
		}
	}

	public PrayerInfo()
	{
		AcceptedMissions = new Dictionary<int, List<int>>();
	}
}
