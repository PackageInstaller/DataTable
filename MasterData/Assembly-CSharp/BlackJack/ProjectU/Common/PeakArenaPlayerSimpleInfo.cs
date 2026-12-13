using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class PeakArenaPlayerSimpleInfo : PlayerSimpleInfo
{
	[CompilerGenerated]
	private int _0024aLA;

	[CompilerGenerated]
	private int _0024ALA;

	[CompilerGenerated]
	private int _0024bLA;

	[CompilerGenerated]
	private int _0024BLA;

	[CompilerGenerated]
	private int _0024cLA;

	[CompilerGenerated]
	private int _0024CLA;

	public List<int> AchieveTagIds = new List<int>();

	public int Rank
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

	public int Grade
	{
		[CompilerGenerated]
		get
		{
			return _0024ALA;
		}
		[CompilerGenerated]
		set
		{
			_0024ALA = value;
		}
	}

	public int Score
	{
		[CompilerGenerated]
		get
		{
			return _0024bLA;
		}
		[CompilerGenerated]
		set
		{
			_0024bLA = value;
		}
	}

	public int TotalDamage
	{
		[CompilerGenerated]
		get
		{
			return _0024BLA;
		}
		[CompilerGenerated]
		set
		{
			_0024BLA = value;
		}
	}

	public int Star
	{
		[CompilerGenerated]
		get
		{
			return _0024cLA;
		}
		[CompilerGenerated]
		set
		{
			_0024cLA = value;
		}
	}

	public int MatchWinCount
	{
		[CompilerGenerated]
		get
		{
			return _0024CLA;
		}
		[CompilerGenerated]
		set
		{
			_0024CLA = value;
		}
	}
}
