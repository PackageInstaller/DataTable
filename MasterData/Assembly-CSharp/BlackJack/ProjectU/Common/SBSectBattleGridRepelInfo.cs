using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class SBSectBattleGridRepelInfo
{
	[CompilerGenerated]
	private SBSectBattleGrid _0024VrA;

	[CompilerGenerated]
	private HashSet<int> _0024wrA;

	public SBSectBattleGrid Pos
	{
		[CompilerGenerated]
		get
		{
			return _0024VrA;
		}
		[CompilerGenerated]
		set
		{
			_0024VrA = value;
		}
	}

	public HashSet<int> RepelTypes
	{
		[CompilerGenerated]
		get
		{
			return _0024wrA;
		}
		[CompilerGenerated]
		set
		{
			_0024wrA = value;
		}
	}
}
