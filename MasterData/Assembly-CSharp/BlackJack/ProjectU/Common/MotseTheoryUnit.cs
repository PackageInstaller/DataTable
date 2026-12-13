using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class MotseTheoryUnit
{
	[CompilerGenerated]
	private int _0024cKA;

	[CompilerGenerated]
	private int _0024CKA;

	[CompilerGenerated]
	private int _0024dKA;

	[CompilerGenerated]
	private int _0024DKA;

	public HashSet<int> ReceivedRewardIds = new HashSet<int>();

	[CompilerGenerated]
	private int _0024eKA;

	public HashSet<int> ReceivedMissionScoreRewardIds = new HashSet<int>();

	public int Id
	{
		[CompilerGenerated]
		get
		{
			return _0024cKA;
		}
		[CompilerGenerated]
		set
		{
			_0024cKA = value;
		}
	}

	public int MissionScores
	{
		[CompilerGenerated]
		get
		{
			return _0024CKA;
		}
		[CompilerGenerated]
		set
		{
			_0024CKA = value;
		}
	}

	public int Complete2ScenarioId
	{
		[CompilerGenerated]
		get
		{
			return _0024dKA;
		}
		[CompilerGenerated]
		set
		{
			_0024dKA = value;
		}
	}

	public int GotHighestScore
	{
		[CompilerGenerated]
		get
		{
			return _0024DKA;
		}
		[CompilerGenerated]
		set
		{
			_0024DKA = value;
		}
	}

	public int DailyChallengeTimes
	{
		[CompilerGenerated]
		get
		{
			return _0024eKA;
		}
		[CompilerGenerated]
		set
		{
			_0024eKA = value;
		}
	}
}
