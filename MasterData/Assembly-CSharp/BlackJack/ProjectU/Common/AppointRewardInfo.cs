using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class AppointRewardInfo
{
	public List<BagItem> Rewards = new List<BagItem>();

	[CompilerGenerated]
	private bool _0024gy;

	public bool IsDailyReward
	{
		[CompilerGenerated]
		get
		{
			return _0024gy;
		}
		[CompilerGenerated]
		set
		{
			_0024gy = value;
		}
	}
}
