using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class SBSectHuanShouCrystalInfo
{
	[CompilerGenerated]
	private int _0024tQA;

	[CompilerGenerated]
	private int _0024TQA;

	[CompilerGenerated]
	private bool _0024uQA;

	[CompilerGenerated]
	private int _0024UQA;

	public List<SBSectHuanShouCrystalTermInfo> TermList = new List<SBSectHuanShouCrystalTermInfo>();

	public SBSectHuanShouCrystalTermInfo ReforgeTerm;

	public List<int> RemovedTermTypes = new List<int>();

	public ActorSign OriginElement;

	public int CrystalId
	{
		[CompilerGenerated]
		get
		{
			return _0024tQA;
		}
		[CompilerGenerated]
		set
		{
			_0024tQA = value;
		}
	}

	public int TotalExp
	{
		[CompilerGenerated]
		get
		{
			return _0024TQA;
		}
		[CompilerGenerated]
		set
		{
			_0024TQA = value;
		}
	}

	public bool IsReset
	{
		[CompilerGenerated]
		get
		{
			return _0024uQA;
		}
		[CompilerGenerated]
		set
		{
			_0024uQA = value;
		}
	}

	public int EvolveTimes
	{
		[CompilerGenerated]
		get
		{
			return _0024UQA;
		}
		[CompilerGenerated]
		set
		{
			_0024UQA = value;
		}
	}

	public SBSectHuanShouCrystalInfo _0024ylb()
	{
		SBSectHuanShouCrystalInfo sBSectHuanShouCrystalInfo = new SBSectHuanShouCrystalInfo();
		sBSectHuanShouCrystalInfo.CrystalId = CrystalId;
		sBSectHuanShouCrystalInfo.TotalExp = TotalExp;
		sBSectHuanShouCrystalInfo.IsReset = IsReset;
		sBSectHuanShouCrystalInfo.EvolveTimes = EvolveTimes;
		sBSectHuanShouCrystalInfo.OriginElement = OriginElement;
		foreach (SBSectHuanShouCrystalTermInfo term in TermList)
		{
			if (term == null)
			{
				sBSectHuanShouCrystalInfo.TermList.Add(null);
			}
			else
			{
				sBSectHuanShouCrystalInfo.TermList.Add(term._0024Xlb());
			}
		}
		if (ReforgeTerm != null)
		{
			sBSectHuanShouCrystalInfo.ReforgeTerm = ReforgeTerm._0024Xlb();
		}
		sBSectHuanShouCrystalInfo.RemovedTermTypes.AddRange(RemovedTermTypes);
		return sBSectHuanShouCrystalInfo;
	}
}
