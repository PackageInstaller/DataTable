using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public struct EightDiagramBattleResult
{
	[CompilerGenerated]
	private int _0024rEA;

	[CompilerGenerated]
	private List<BagItem> _0024REA;

	public int ErrCode
	{
		[CompilerGenerated]
		readonly get
		{
			return _0024rEA;
		}
		[CompilerGenerated]
		set
		{
			_0024rEA = value;
		}
	}

	public List<BagItem> Rewards
	{
		[CompilerGenerated]
		readonly get
		{
			return _0024REA;
		}
		[CompilerGenerated]
		set
		{
			_0024REA = value;
		}
	}
}
