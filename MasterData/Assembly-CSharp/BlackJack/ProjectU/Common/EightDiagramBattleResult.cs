using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public struct EightDiagramBattleResult
{
	[CompilerGenerated]
	private int _0024zeA;

	[CompilerGenerated]
	private List<BagItem> _0024ZeA;

	public int ErrCode
	{
		[CompilerGenerated]
		readonly get
		{
			return _0024zeA;
		}
		[CompilerGenerated]
		set
		{
			_0024zeA = value;
		}
	}

	public List<BagItem> Rewards
	{
		[CompilerGenerated]
		readonly get
		{
			return _0024ZeA;
		}
		[CompilerGenerated]
		set
		{
			_0024ZeA = value;
		}
	}
}
