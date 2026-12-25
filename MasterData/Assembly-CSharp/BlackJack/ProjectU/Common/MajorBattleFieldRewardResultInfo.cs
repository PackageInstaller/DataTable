using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public sealed class MajorBattleFieldRewardResultInfo
{
	[CompilerGenerated]
	private int _0024oKA;

	[CompilerGenerated]
	private List<BagItem> _0024OKA = new List<BagItem>();

	public int RewardConfId
	{
		[CompilerGenerated]
		get
		{
			return _0024oKA;
		}
		[CompilerGenerated]
		set
		{
			_0024oKA = value;
		}
	}

	public List<BagItem> Rewards
	{
		[CompilerGenerated]
		get
		{
			return _0024OKA;
		}
		[CompilerGenerated]
		set
		{
			_0024OKA = value;
		}
	}
}
