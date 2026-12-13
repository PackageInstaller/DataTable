using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class TurntableOperationalActivityInfo : OperationalActivityInfoBase
{
	public List<int> RewardIds = new List<int>();

	[CompilerGenerated]
	private int _0024alA;

	public int AccLotteryTimes
	{
		[CompilerGenerated]
		get
		{
			return _0024alA;
		}
		[CompilerGenerated]
		set
		{
			_0024alA = value;
		}
	}
}
