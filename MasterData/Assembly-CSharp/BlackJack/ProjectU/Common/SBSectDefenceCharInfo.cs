using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class SBSectDefenceCharInfo
{
	[CompilerGenerated]
	private CharInstanceInfo _0024NpA;

	[CompilerGenerated]
	private Grid2D _0024opA;

	[CompilerGenerated]
	private int _0024OpA;

	[CompilerGenerated]
	private int _0024ppA;

	public List<int> Bufs = new List<int>();

	public CharInstanceInfo InstanceInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024NpA;
		}
		[CompilerGenerated]
		set
		{
			_0024NpA = value;
		}
	}

	public Grid2D Position
	{
		[CompilerGenerated]
		get
		{
			return _0024opA;
		}
		[CompilerGenerated]
		set
		{
			_0024opA = value;
		}
	}

	public int ActionValue
	{
		[CompilerGenerated]
		get
		{
			return _0024OpA;
		}
		[CompilerGenerated]
		set
		{
			_0024OpA = value;
		}
	}

	public int AiTacticId
	{
		[CompilerGenerated]
		get
		{
			return _0024ppA;
		}
		[CompilerGenerated]
		set
		{
			_0024ppA = value;
		}
	}

	public SBSectDefenceCharInfo _0024Llb()
	{
		SBSectDefenceCharInfo sBSectDefenceCharInfo = new SBSectDefenceCharInfo();
		if (InstanceInfo != null)
		{
			sBSectDefenceCharInfo.InstanceInfo = InstanceInfo._0024LFb();
		}
		sBSectDefenceCharInfo.Position = Position;
		sBSectDefenceCharInfo.ActionValue = ActionValue;
		sBSectDefenceCharInfo.AiTacticId = AiTacticId;
		return sBSectDefenceCharInfo;
	}
}
