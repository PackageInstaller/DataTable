using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class PeakArenaPlayerSimpleInfo : PlayerSimpleInfo
{
	[CompilerGenerated]
	private int _0024DMA;

	[CompilerGenerated]
	private int _0024eMA;

	[CompilerGenerated]
	private int _0024EMA;

	[CompilerGenerated]
	private int _0024fMA;

	[CompilerGenerated]
	private int _0024FMA;

	[CompilerGenerated]
	private int _0024gMA;

	public List<int> AchieveTagIds = new List<int>();

	public int Rank
	{
		[CompilerGenerated]
		get
		{
			return _0024DMA;
		}
		[CompilerGenerated]
		set
		{
			_0024DMA = value;
		}
	}

	public int Grade
	{
		[CompilerGenerated]
		get
		{
			return _0024eMA;
		}
		[CompilerGenerated]
		set
		{
			_0024eMA = value;
		}
	}

	public int Score
	{
		[CompilerGenerated]
		get
		{
			return _0024EMA;
		}
		[CompilerGenerated]
		set
		{
			_0024EMA = value;
		}
	}

	public int TotalDamage
	{
		[CompilerGenerated]
		get
		{
			return _0024fMA;
		}
		[CompilerGenerated]
		set
		{
			_0024fMA = value;
		}
	}

	public int Star
	{
		[CompilerGenerated]
		get
		{
			return _0024FMA;
		}
		[CompilerGenerated]
		set
		{
			_0024FMA = value;
		}
	}

	public int MatchWinCount
	{
		[CompilerGenerated]
		get
		{
			return _0024gMA;
		}
		[CompilerGenerated]
		set
		{
			_0024gMA = value;
		}
	}
}
