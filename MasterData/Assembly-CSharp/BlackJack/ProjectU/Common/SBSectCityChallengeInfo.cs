using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class SBSectCityChallengeInfo
{
	[CompilerGenerated]
	private int _0024eQA;

	[CompilerGenerated]
	private SBSectCityChallengeStatus _0024EQA;

	[CompilerGenerated]
	private int _0024fQA;

	public HashSet<int> GainAchievements = new HashSet<int>();

	public int Id
	{
		[CompilerGenerated]
		get
		{
			return _0024eQA;
		}
		[CompilerGenerated]
		set
		{
			_0024eQA = value;
		}
	}

	public SBSectCityChallengeStatus Status
	{
		[CompilerGenerated]
		get
		{
			return _0024EQA;
		}
		[CompilerGenerated]
		set
		{
			_0024EQA = value;
		}
	}

	public int Reputation
	{
		[CompilerGenerated]
		get
		{
			return _0024fQA;
		}
		[CompilerGenerated]
		set
		{
			_0024fQA = value;
		}
	}
}
