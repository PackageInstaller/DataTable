using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class SBSectCityChallengeInfo
{
	[CompilerGenerated]
	private int _0024APA;

	[CompilerGenerated]
	private SBSectCityChallengeStatus _0024bPA;

	[CompilerGenerated]
	private int _0024BPA;

	public HashSet<int> GainAchievements = new HashSet<int>();

	public int Id
	{
		[CompilerGenerated]
		get
		{
			return _0024APA;
		}
		[CompilerGenerated]
		set
		{
			_0024APA = value;
		}
	}

	public SBSectCityChallengeStatus Status
	{
		[CompilerGenerated]
		get
		{
			return _0024bPA;
		}
		[CompilerGenerated]
		set
		{
			_0024bPA = value;
		}
	}

	public int Reputation
	{
		[CompilerGenerated]
		get
		{
			return _0024BPA;
		}
		[CompilerGenerated]
		set
		{
			_0024BPA = value;
		}
	}
}
