using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class PeakArenaInfo
{
	[CompilerGenerated]
	private int _0024mgA;

	[CompilerGenerated]
	private int _0024MgA;

	[CompilerGenerated]
	private int _0024ngA;

	[CompilerGenerated]
	private int _0024NgA;

	[CompilerGenerated]
	private int _0024ogA;

	public int SeasonId
	{
		[CompilerGenerated]
		get
		{
			return _0024mgA;
		}
		[CompilerGenerated]
		set
		{
			_0024mgA = value;
		}
	}

	public int Grade
	{
		[CompilerGenerated]
		get
		{
			return _0024MgA;
		}
		[CompilerGenerated]
		set
		{
			_0024MgA = value;
		}
	}

	public int Score
	{
		[CompilerGenerated]
		get
		{
			return _0024ngA;
		}
		[CompilerGenerated]
		set
		{
			_0024ngA = value;
		}
	}

	public int Wins
	{
		[CompilerGenerated]
		get
		{
			return _0024NgA;
		}
		[CompilerGenerated]
		set
		{
			_0024NgA = value;
		}
	}

	public int PlayOffRank
	{
		[CompilerGenerated]
		get
		{
			return _0024ogA;
		}
		[CompilerGenerated]
		set
		{
			_0024ogA = value;
		}
	}

	public PeakArenaInfo _0024ajb()
	{
		return new PeakArenaInfo
		{
			SeasonId = SeasonId,
			Grade = Grade,
			Score = Score,
			Wins = Wins,
			PlayOffRank = PlayOffRank
		};
	}
}
