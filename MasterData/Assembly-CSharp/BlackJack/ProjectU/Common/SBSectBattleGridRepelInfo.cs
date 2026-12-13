using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class SBSectBattleGridRepelInfo
{
	[CompilerGenerated]
	private SBSectBattleGrid _0024sqA;

	[CompilerGenerated]
	private HashSet<int> _0024SqA;

	public SBSectBattleGrid Pos
	{
		[CompilerGenerated]
		get
		{
			return _0024sqA;
		}
		[CompilerGenerated]
		set
		{
			_0024sqA = value;
		}
	}

	public HashSet<int> RepelTypes
	{
		[CompilerGenerated]
		get
		{
			return _0024SqA;
		}
		[CompilerGenerated]
		set
		{
			_0024SqA = value;
		}
	}
}
