using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class PeakArenaMatchStats
{
	[CompilerGenerated]
	private int _0024oLA;

	[CompilerGenerated]
	private int _0024OLA;

	[CompilerGenerated]
	private int _0024pLA;

	[CompilerGenerated]
	private List<bool> _0024PLA;

	[CompilerGenerated]
	private List<string> _0024qLA;

	public int Matches
	{
		[CompilerGenerated]
		get
		{
			return _0024oLA;
		}
		[CompilerGenerated]
		set
		{
			_0024oLA = value;
		}
	}

	public int Wins
	{
		[CompilerGenerated]
		get
		{
			return _0024OLA;
		}
		[CompilerGenerated]
		set
		{
			_0024OLA = value;
		}
	}

	public int ConsecutiveWins
	{
		[CompilerGenerated]
		get
		{
			return _0024pLA;
		}
		[CompilerGenerated]
		set
		{
			_0024pLA = value;
		}
	}

	public List<bool> RecentMatchResults
	{
		[CompilerGenerated]
		get
		{
			return _0024PLA;
		}
		[CompilerGenerated]
		set
		{
			_0024PLA = value;
		}
	}

	public List<string> IgnorePlayers
	{
		[CompilerGenerated]
		get
		{
			return _0024qLA;
		}
		[CompilerGenerated]
		set
		{
			_0024qLA = value;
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
