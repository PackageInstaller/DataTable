using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class SBSectHuanShouCrystalInfo
{
	[CompilerGenerated]
	private int _0024IqA;

	[CompilerGenerated]
	private int _0024jqA;

	[CompilerGenerated]
	private bool _0024JqA;

	[CompilerGenerated]
	private int _0024kqA;

	public List<SBSectHuanShouCrystalTermInfo> TermList = new List<SBSectHuanShouCrystalTermInfo>();

	public SBSectHuanShouCrystalTermInfo ReforgeTerm;

	public List<int> RemovedTermTypes = new List<int>();

	public ActorSign OriginElement;

	public int CrystalId
	{
		[CompilerGenerated]
		get
		{
			return _0024IqA;
		}
		[CompilerGenerated]
		set
		{
			_0024IqA = value;
		}
	}

	public int TotalExp
	{
		[CompilerGenerated]
		get
		{
			return _0024jqA;
		}
		[CompilerGenerated]
		set
		{
			_0024jqA = value;
		}
	}

	public bool IsReset
	{
		[CompilerGenerated]
		get
		{
			return _0024JqA;
		}
		[CompilerGenerated]
		set
		{
			_0024JqA = value;
		}
	}

	public int EvolveTimes
	{
		[CompilerGenerated]
		get
		{
			return _0024kqA;
		}
		[CompilerGenerated]
		set
		{
			_0024kqA = value;
		}
	}

	public SBSectHuanShouCrystalInfo _0024Ulb()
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
				sBSectHuanShouCrystalInfo.TermList.Add(term._0024ulb());
			}
		}
		if (ReforgeTerm != null)
		{
			sBSectHuanShouCrystalInfo.ReforgeTerm = ReforgeTerm._0024ulb();
		}
		sBSectHuanShouCrystalInfo.RemovedTermTypes.AddRange(RemovedTermTypes);
		return sBSectHuanShouCrystalInfo;
	}
}
