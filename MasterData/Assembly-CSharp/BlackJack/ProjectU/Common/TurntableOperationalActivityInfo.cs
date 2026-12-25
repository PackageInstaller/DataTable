using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class TurntableOperationalActivityInfo : OperationalActivityInfoBase
{
	public List<int> RewardIds = new List<int>();

	[CompilerGenerated]
	private int _0024tlA;

	public int AccLotteryTimes
	{
		[CompilerGenerated]
		get
		{
			return _0024tlA;
		}
		[CompilerGenerated]
		set
		{
			_0024tlA = value;
		}
	}
}
