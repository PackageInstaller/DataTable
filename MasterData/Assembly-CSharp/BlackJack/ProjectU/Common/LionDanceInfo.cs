using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public sealed class LionDanceInfo : OperationalActivityInfoBase
{
	[CompilerGenerated]
	private readonly List<LionDanceSongInfo> _0024glA;

	[CompilerGenerated]
	private int _0024GlA;

	[CompilerGenerated]
	private int _0024hlA;

	public List<LionDanceSongInfo> LionDanceSongInfos
	{
		[CompilerGenerated]
		get
		{
			return _0024glA;
		}
	}

	public int AccumulateCompletedCount
	{
		[CompilerGenerated]
		get
		{
			return _0024GlA;
		}
		[CompilerGenerated]
		set
		{
			_0024GlA = value;
		}
	}

	public int TodayLionDanceTimes
	{
		[CompilerGenerated]
		get
		{
			return _0024hlA;
		}
		[CompilerGenerated]
		set
		{
			_0024hlA = value;
		}
	}

	public LionDanceInfo()
	{
		_0024glA = new List<LionDanceSongInfo>();
	}
}
