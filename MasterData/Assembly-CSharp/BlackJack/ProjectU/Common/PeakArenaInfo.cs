using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class PeakArenaInfo
{
	[CompilerGenerated]
	private int _0024uFA;

	[CompilerGenerated]
	private int _0024UFA;

	[CompilerGenerated]
	private int _0024vFA;

	[CompilerGenerated]
	private int _0024VFA;

	[CompilerGenerated]
	private int _0024wFA;

	public int SeasonId
	{
		[CompilerGenerated]
		get
		{
			return _0024uFA;
		}
		[CompilerGenerated]
		set
		{
			_0024uFA = value;
		}
	}

	public int Grade
	{
		[CompilerGenerated]
		get
		{
			return _0024UFA;
		}
		[CompilerGenerated]
		set
		{
			_0024UFA = value;
		}
	}

	public int Score
	{
		[CompilerGenerated]
		get
		{
			return _0024vFA;
		}
		[CompilerGenerated]
		set
		{
			_0024vFA = value;
		}
	}

	public int Wins
	{
		[CompilerGenerated]
		get
		{
			return _0024VFA;
		}
		[CompilerGenerated]
		set
		{
			_0024VFA = value;
		}
	}

	public int PlayOffRank
	{
		[CompilerGenerated]
		get
		{
			return _0024wFA;
		}
		[CompilerGenerated]
		set
		{
			_0024wFA = value;
		}
	}

	public PeakArenaInfo _0024uib()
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
