using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class SBSectHuanShouCrystalPlanInfo
{
	[CompilerGenerated]
	private int _0024vQA;

	[CompilerGenerated]
	private string _0024VQA;

	[CompilerGenerated]
	private int _0024wQA;

	public List<long> SlotCrystalIdList = new List<long>();

	public int PlanIdx
	{
		[CompilerGenerated]
		get
		{
			return _0024vQA;
		}
		[CompilerGenerated]
		set
		{
			_0024vQA = value;
		}
	}

	public string Name
	{
		[CompilerGenerated]
		get
		{
			return _0024VQA;
		}
		[CompilerGenerated]
		set
		{
			_0024VQA = value;
		}
	}

	public int PlateId
	{
		[CompilerGenerated]
		get
		{
			return _0024wQA;
		}
		[CompilerGenerated]
		set
		{
			_0024wQA = value;
		}
	}

	public bool _0024Ylb()
	{
		if (PlateId == 0)
		{
			return false;
		}
		return true;
	}
}
