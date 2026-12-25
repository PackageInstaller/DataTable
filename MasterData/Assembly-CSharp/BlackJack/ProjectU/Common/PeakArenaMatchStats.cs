using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class PeakArenaMatchStats
{
	[CompilerGenerated]
	private int _0024hmA;

	[CompilerGenerated]
	private int _0024HmA;

	[CompilerGenerated]
	private int _0024imA;

	[CompilerGenerated]
	private List<bool> _0024ImA;

	[CompilerGenerated]
	private List<string> _0024jmA;

	public int Matches
	{
		[CompilerGenerated]
		get
		{
			return _0024hmA;
		}
		[CompilerGenerated]
		set
		{
			_0024hmA = value;
		}
	}

	public int Wins
	{
		[CompilerGenerated]
		get
		{
			return _0024HmA;
		}
		[CompilerGenerated]
		set
		{
			_0024HmA = value;
		}
	}

	public int ConsecutiveWins
	{
		[CompilerGenerated]
		get
		{
			return _0024imA;
		}
		[CompilerGenerated]
		set
		{
			_0024imA = value;
		}
	}

	public List<bool> RecentMatchResults
	{
		[CompilerGenerated]
		get
		{
			return _0024ImA;
		}
		[CompilerGenerated]
		set
		{
			_0024ImA = value;
		}
	}

	public List<string> IgnorePlayers
	{
		[CompilerGenerated]
		get
		{
			return _0024jmA;
		}
		[CompilerGenerated]
		set
		{
			_0024jmA = value;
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
