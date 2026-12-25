using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class SBSectDefenceCharInfo
{
	[CompilerGenerated]
	private CharInstanceInfo _0024rqA;

	[CompilerGenerated]
	private Grid2D _0024RqA;

	[CompilerGenerated]
	private int _0024sqA;

	[CompilerGenerated]
	private int _0024SqA;

	public List<int> Bufs = new List<int>();

	public CharInstanceInfo InstanceInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024rqA;
		}
		[CompilerGenerated]
		set
		{
			_0024rqA = value;
		}
	}

	public Grid2D Position
	{
		[CompilerGenerated]
		get
		{
			return _0024RqA;
		}
		[CompilerGenerated]
		set
		{
			_0024RqA = value;
		}
	}

	public int ActionValue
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

	public int AiTacticId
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

	public SBSectDefenceCharInfo _0024vLb()
	{
		SBSectDefenceCharInfo sBSectDefenceCharInfo = new SBSectDefenceCharInfo();
		if (InstanceInfo != null)
		{
			sBSectDefenceCharInfo.InstanceInfo = InstanceInfo._0024tgb();
		}
		sBSectDefenceCharInfo.Position = Position;
		sBSectDefenceCharInfo.ActionValue = ActionValue;
		sBSectDefenceCharInfo.AiTacticId = AiTacticId;
		return sBSectDefenceCharInfo;
	}
}
