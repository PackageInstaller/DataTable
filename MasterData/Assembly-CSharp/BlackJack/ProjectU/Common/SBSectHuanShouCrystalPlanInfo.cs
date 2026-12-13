using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class SBSectHuanShouCrystalPlanInfo
{
	[CompilerGenerated]
	private int _0024KqA;

	[CompilerGenerated]
	private string _0024lqA;

	[CompilerGenerated]
	private int _0024LqA;

	public List<long> SlotCrystalIdList = new List<long>();

	public int PlanIdx
	{
		[CompilerGenerated]
		get
		{
			return _0024KqA;
		}
		[CompilerGenerated]
		set
		{
			_0024KqA = value;
		}
	}

	public string Name
	{
		[CompilerGenerated]
		get
		{
			return _0024lqA;
		}
		[CompilerGenerated]
		set
		{
			_0024lqA = value;
		}
	}

	public int PlateId
	{
		[CompilerGenerated]
		get
		{
			return _0024LqA;
		}
		[CompilerGenerated]
		set
		{
			_0024LqA = value;
		}
	}

	public bool _0024vlb()
	{
		if (PlateId == 0)
		{
			return false;
		}
		return true;
	}
}
