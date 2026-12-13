using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class FaBaoChallengeBattleResultInfo
{
	[CompilerGenerated]
	private int _0024ifA;

	public List<int> AchievementIds = new List<int>(0);

	public int ErrCode
	{
		[CompilerGenerated]
		get
		{
			return _0024ifA;
		}
		[CompilerGenerated]
		set
		{
			_0024ifA = value;
		}
	}
}
