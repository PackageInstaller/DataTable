using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class SBSectBattleGridRepelInfo
{
	[CompilerGenerated]
	private SBSectBattleGrid _0024CrA;

	[CompilerGenerated]
	private HashSet<int> _0024drA;

	public SBSectBattleGrid Pos
	{
		[CompilerGenerated]
		get
		{
			return _0024CrA;
		}
		[CompilerGenerated]
		set
		{
			_0024CrA = value;
		}
	}

	public HashSet<int> RepelTypes
	{
		[CompilerGenerated]
		get
		{
			return _0024drA;
		}
		[CompilerGenerated]
		set
		{
			_0024drA = value;
		}
	}
}
