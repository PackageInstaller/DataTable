using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class FaBaoChallengeBattleResultInfo
{
	[CompilerGenerated]
	private int _0024dFA;

	public List<int> AchievementIds = new List<int>(0);

	public int ErrCode
	{
		[CompilerGenerated]
		get
		{
			return _0024dFA;
		}
		[CompilerGenerated]
		set
		{
			_0024dFA = value;
		}
	}
}
