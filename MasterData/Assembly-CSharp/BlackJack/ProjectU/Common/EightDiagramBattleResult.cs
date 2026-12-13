using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public struct EightDiagramBattleResult
{
	[CompilerGenerated]
	private int _0024weA;

	[CompilerGenerated]
	private List<BagItem> _0024WeA;

	public int ErrCode
	{
		[CompilerGenerated]
		readonly get
		{
			return _0024weA;
		}
		[CompilerGenerated]
		set
		{
			_0024weA = value;
		}
	}

	public List<BagItem> Rewards
	{
		[CompilerGenerated]
		readonly get
		{
			return _0024WeA;
		}
		[CompilerGenerated]
		set
		{
			_0024WeA = value;
		}
	}
}
