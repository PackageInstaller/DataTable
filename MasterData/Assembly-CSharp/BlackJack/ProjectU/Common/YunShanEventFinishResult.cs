using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class YunShanEventFinishResult
{
	[CompilerGenerated]
	private int _0024ixA;

	[CompilerGenerated]
	private List<BagItem> _0024IxA;

	[CompilerGenerated]
	private YunShanEventBattleResult _0024jxA;

	public int ErrCode
	{
		[CompilerGenerated]
		get
		{
			return _0024ixA;
		}
		[CompilerGenerated]
		set
		{
			_0024ixA = value;
		}
	}

	public List<BagItem> Rewards
	{
		[CompilerGenerated]
		get
		{
			return _0024IxA;
		}
		[CompilerGenerated]
		set
		{
			_0024IxA = value;
		}
	}

	public YunShanEventBattleResult BattleResult
	{
		[CompilerGenerated]
		get
		{
			return _0024jxA;
		}
		[CompilerGenerated]
		set
		{
			_0024jxA = value;
		}
	}
}
