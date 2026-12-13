using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class YunShanEventFinishResult
{
	[CompilerGenerated]
	private int _0024rvA;

	[CompilerGenerated]
	private List<BagItem> _0024RvA;

	[CompilerGenerated]
	private YunShanEventBattleResult _0024svA;

	public int ErrCode
	{
		[CompilerGenerated]
		get
		{
			return _0024rvA;
		}
		[CompilerGenerated]
		set
		{
			_0024rvA = value;
		}
	}

	public List<BagItem> Rewards
	{
		[CompilerGenerated]
		get
		{
			return _0024RvA;
		}
		[CompilerGenerated]
		set
		{
			_0024RvA = value;
		}
	}

	public YunShanEventBattleResult BattleResult
	{
		[CompilerGenerated]
		get
		{
			return _0024svA;
		}
		[CompilerGenerated]
		set
		{
			_0024svA = value;
		}
	}
}
