using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class YunShanEventFinishResult
{
	[CompilerGenerated]
	private int _0024DXA;

	[CompilerGenerated]
	private List<BagItem> _0024eXA;

	[CompilerGenerated]
	private YunShanEventBattleResult _0024EXA;

	public int ErrCode
	{
		[CompilerGenerated]
		get
		{
			return _0024DXA;
		}
		[CompilerGenerated]
		set
		{
			_0024DXA = value;
		}
	}

	public List<BagItem> Rewards
	{
		[CompilerGenerated]
		get
		{
			return _0024eXA;
		}
		[CompilerGenerated]
		set
		{
			_0024eXA = value;
		}
	}

	public YunShanEventBattleResult BattleResult
	{
		[CompilerGenerated]
		get
		{
			return _0024EXA;
		}
		[CompilerGenerated]
		set
		{
			_0024EXA = value;
		}
	}
}
