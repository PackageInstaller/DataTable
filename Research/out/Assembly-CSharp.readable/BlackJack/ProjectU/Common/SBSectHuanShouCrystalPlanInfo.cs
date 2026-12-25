using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class SBSectHuanShouCrystalPlanInfo
{
	[CompilerGenerated]
	private int _0024orA;

	[CompilerGenerated]
	private string _0024OrA;

	[CompilerGenerated]
	private int _0024prA;

	public List<long> SlotCrystalIdList = new List<long>();

	public int PlanIdx
	{
		[CompilerGenerated]
		get
		{
			return _0024orA;
		}
		[CompilerGenerated]
		set
		{
			_0024orA = value;
		}
	}

	public string Name
	{
		[CompilerGenerated]
		get
		{
			return _0024OrA;
		}
		[CompilerGenerated]
		set
		{
			_0024OrA = value;
		}
	}

	public int PlateId
	{
		[CompilerGenerated]
		get
		{
			return _0024prA;
		}
		[CompilerGenerated]
		set
		{
			_0024prA = value;
		}
	}

	public bool _0024Emb()
	{
		if (PlateId == 0)
		{
			return false;
		}
		return true;
	}
}
