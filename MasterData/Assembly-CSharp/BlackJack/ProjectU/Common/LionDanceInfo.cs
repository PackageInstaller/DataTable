using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public sealed class LionDanceInfo : OperationalActivityInfoBase
{
	[CompilerGenerated]
	private readonly List<LionDanceSongInfo> _0024zlA;

	[CompilerGenerated]
	private int _0024ZlA;

	[CompilerGenerated]
	private int _0024aLA;

	public List<LionDanceSongInfo> LionDanceSongInfos
	{
		[CompilerGenerated]
		get
		{
			return _0024zlA;
		}
	}

	public int AccumulateCompletedCount
	{
		[CompilerGenerated]
		get
		{
			return _0024ZlA;
		}
		[CompilerGenerated]
		set
		{
			_0024ZlA = value;
		}
	}

	public int TodayLionDanceTimes
	{
		[CompilerGenerated]
		get
		{
			return _0024aLA;
		}
		[CompilerGenerated]
		set
		{
			_0024aLA = value;
		}
	}

	public LionDanceInfo()
	{
		_0024zlA = new List<LionDanceSongInfo>();
	}
}
