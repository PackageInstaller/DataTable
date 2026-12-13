using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public sealed class LionDanceInfo : OperationalActivityInfoBase
{
	[CompilerGenerated]
	private readonly List<LionDanceSongInfo> _0024VkA;

	[CompilerGenerated]
	private int _0024wkA;

	[CompilerGenerated]
	private int _0024WkA;

	public List<LionDanceSongInfo> LionDanceSongInfos
	{
		[CompilerGenerated]
		get
		{
			return _0024VkA;
		}
	}

	public int AccumulateCompletedCount
	{
		[CompilerGenerated]
		get
		{
			return _0024wkA;
		}
		[CompilerGenerated]
		set
		{
			_0024wkA = value;
		}
	}

	public int TodayLionDanceTimes
	{
		[CompilerGenerated]
		get
		{
			return _0024WkA;
		}
		[CompilerGenerated]
		set
		{
			_0024WkA = value;
		}
	}

	public LionDanceInfo()
	{
		_0024VkA = new List<LionDanceSongInfo>();
	}
}
