using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class SBSectCityChallengeInfo
{
	[CompilerGenerated]
	private int _0024lqA;

	[CompilerGenerated]
	private SBSectCityChallengeStatus _0024LqA;

	[CompilerGenerated]
	private int _0024mqA;

	public HashSet<int> GainAchievements = new HashSet<int>();

	public int Id
	{
		[CompilerGenerated]
		get
		{
			return _0024lqA;
		}
		[CompilerGenerated]
		set
		{
			_0024lqA = value;
		}
	}

	public SBSectCityChallengeStatus Status
	{
		[CompilerGenerated]
		get
		{
			return _0024LqA;
		}
		[CompilerGenerated]
		set
		{
			_0024LqA = value;
		}
	}

	public int Reputation
	{
		[CompilerGenerated]
		get
		{
			return _0024mqA;
		}
		[CompilerGenerated]
		set
		{
			_0024mqA = value;
		}
	}
}
