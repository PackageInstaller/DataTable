using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class AppointRewardInfo
{
	public List<BagItem> Rewards = new List<BagItem>();

	[CompilerGenerated]
	private bool _0024Zy;

	public bool IsDailyReward
	{
		[CompilerGenerated]
		get
		{
			return _0024Zy;
		}
		[CompilerGenerated]
		set
		{
			_0024Zy = value;
		}
	}
}
