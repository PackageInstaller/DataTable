using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class MotseTheoryUnit
{
	[CompilerGenerated]
	private int _0024RJA;

	[CompilerGenerated]
	private int _0024sJA;

	[CompilerGenerated]
	private int _0024SJA;

	[CompilerGenerated]
	private int _0024tJA;

	public HashSet<int> ReceivedRewardIds = new HashSet<int>();

	[CompilerGenerated]
	private int _0024TJA;

	public HashSet<int> ReceivedMissionScoreRewardIds = new HashSet<int>();

	public int Id
	{
		[CompilerGenerated]
		get
		{
			return _0024RJA;
		}
		[CompilerGenerated]
		set
		{
			_0024RJA = value;
		}
	}

	public int MissionScores
	{
		[CompilerGenerated]
		get
		{
			return _0024sJA;
		}
		[CompilerGenerated]
		set
		{
			_0024sJA = value;
		}
	}

	public int Complete2ScenarioId
	{
		[CompilerGenerated]
		get
		{
			return _0024SJA;
		}
		[CompilerGenerated]
		set
		{
			_0024SJA = value;
		}
	}

	public int GotHighestScore
	{
		[CompilerGenerated]
		get
		{
			return _0024tJA;
		}
		[CompilerGenerated]
		set
		{
			_0024tJA = value;
		}
	}

	public int DailyChallengeTimes
	{
		[CompilerGenerated]
		get
		{
			return _0024TJA;
		}
		[CompilerGenerated]
		set
		{
			_0024TJA = value;
		}
	}
}
