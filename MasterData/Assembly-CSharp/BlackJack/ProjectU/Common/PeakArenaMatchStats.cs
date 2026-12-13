using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class PeakArenaMatchStats
{
	[CompilerGenerated]
	private int _0024DlA;

	[CompilerGenerated]
	private int _0024elA;

	[CompilerGenerated]
	private int _0024ElA;

	[CompilerGenerated]
	private List<bool> _0024flA;

	[CompilerGenerated]
	private List<string> _0024FlA;

	public int Matches
	{
		[CompilerGenerated]
		get
		{
			return _0024DlA;
		}
		[CompilerGenerated]
		set
		{
			_0024DlA = value;
		}
	}

	public int Wins
	{
		[CompilerGenerated]
		get
		{
			return _0024elA;
		}
		[CompilerGenerated]
		set
		{
			_0024elA = value;
		}
	}

	public int ConsecutiveWins
	{
		[CompilerGenerated]
		get
		{
			return _0024ElA;
		}
		[CompilerGenerated]
		set
		{
			_0024ElA = value;
		}
	}

	public List<bool> RecentMatchResults
	{
		[CompilerGenerated]
		get
		{
			return _0024flA;
		}
		[CompilerGenerated]
		set
		{
			_0024flA = value;
		}
	}

	public List<string> IgnorePlayers
	{
		[CompilerGenerated]
		get
		{
			return _0024FlA;
		}
		[CompilerGenerated]
		set
		{
			_0024FlA = value;
		}
	}

	public PeakArenaMatchStats()
	{
		RecentMatchResults = new List<bool>();
		IgnorePlayers = new List<string>();
	}

	public override string ToString()
	{
		string text = "[" + string.Join(",", IgnorePlayers.ToArray()) + "]";
		List<string> list = new List<string>();
		foreach (bool recentMatchResult in RecentMatchResults)
		{
			list.Add(recentMatchResult.ToString());
		}
		string text2 = "[" + string.Join(",", list.ToArray()) + "]";
		return $"Matches:{Matches}, Wins:{Wins}, ConsecutiveWins:{ConsecutiveWins}, RecentMatchResults:{text2}, IgnorePlayers:{text}";
	}
}
