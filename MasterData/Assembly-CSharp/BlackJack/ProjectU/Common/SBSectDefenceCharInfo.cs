using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class SBSectDefenceCharInfo
{
	[CompilerGenerated]
	private CharInstanceInfo _0024yPA;

	[CompilerGenerated]
	private Grid2D _0024YPA;

	[CompilerGenerated]
	private int _0024zPA;

	[CompilerGenerated]
	private int _0024ZPA;

	public List<int> Bufs = new List<int>();

	public CharInstanceInfo InstanceInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024yPA;
		}
		[CompilerGenerated]
		set
		{
			_0024yPA = value;
		}
	}

	public Grid2D Position
	{
		[CompilerGenerated]
		get
		{
			return _0024YPA;
		}
		[CompilerGenerated]
		set
		{
			_0024YPA = value;
		}
	}

	public int ActionValue
	{
		[CompilerGenerated]
		get
		{
			return _0024zPA;
		}
		[CompilerGenerated]
		set
		{
			_0024zPA = value;
		}
	}

	public int AiTacticId
	{
		[CompilerGenerated]
		get
		{
			return _0024ZPA;
		}
		[CompilerGenerated]
		set
		{
			_0024ZPA = value;
		}
	}

	public SBSectDefenceCharInfo _0024plb()
	{
		SBSectDefenceCharInfo sBSectDefenceCharInfo = new SBSectDefenceCharInfo();
		if (InstanceInfo != null)
		{
			sBSectDefenceCharInfo.InstanceInfo = InstanceInfo._0024nFb();
		}
		sBSectDefenceCharInfo.Position = Position;
		sBSectDefenceCharInfo.ActionValue = ActionValue;
		sBSectDefenceCharInfo.AiTacticId = AiTacticId;
		return sBSectDefenceCharInfo;
	}
}
