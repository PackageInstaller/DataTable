using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class BossChallengeExSignFormationInfo
{
	[CompilerGenerated]
	private Dictionary<int, List<int>> _0024oAA;

	public Dictionary<int, List<int>> IndexFormationInfos
	{
		[CompilerGenerated]
		get
		{
			return _0024oAA;
		}
		[CompilerGenerated]
		private set
		{
			_0024oAA = value;
		}
	}

	public BossChallengeExSignFormationInfo()
	{
		IndexFormationInfos = new Dictionary<int, List<int>>();
	}
}
