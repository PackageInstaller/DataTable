using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class PeakArenaInfo
{
	[CompilerGenerated]
	private int _0024rFA;

	[CompilerGenerated]
	private int _0024RFA;

	[CompilerGenerated]
	private int _0024sFA;

	[CompilerGenerated]
	private int _0024SFA;

	[CompilerGenerated]
	private int _0024tFA;

	public int SeasonId
	{
		[CompilerGenerated]
		get
		{
			return _0024rFA;
		}
		[CompilerGenerated]
		set
		{
			_0024rFA = value;
		}
	}

	public int Grade
	{
		[CompilerGenerated]
		get
		{
			return _0024RFA;
		}
		[CompilerGenerated]
		set
		{
			_0024RFA = value;
		}
	}

	public int Score
	{
		[CompilerGenerated]
		get
		{
			return _0024sFA;
		}
		[CompilerGenerated]
		set
		{
			_0024sFA = value;
		}
	}

	public int Wins
	{
		[CompilerGenerated]
		get
		{
			return _0024SFA;
		}
		[CompilerGenerated]
		set
		{
			_0024SFA = value;
		}
	}

	public int PlayOffRank
	{
		[CompilerGenerated]
		get
		{
			return _0024tFA;
		}
		[CompilerGenerated]
		set
		{
			_0024tFA = value;
		}
	}

	public PeakArenaInfo _0024Rib()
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
