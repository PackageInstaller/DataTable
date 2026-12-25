using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class SBSectHuanShouCrystalInfo
{
	[CompilerGenerated]
	private int _0024mrA;

	[CompilerGenerated]
	private int _0024MrA;

	[CompilerGenerated]
	private bool _0024nrA;

	[CompilerGenerated]
	private int _0024NrA;

	public List<SBSectHuanShouCrystalTermInfo> TermList = new List<SBSectHuanShouCrystalTermInfo>();

	public SBSectHuanShouCrystalTermInfo ReforgeTerm;

	public List<int> RemovedTermTypes = new List<int>();

	public ActorSign OriginElement;

	public int CrystalId
	{
		[CompilerGenerated]
		get
		{
			return _0024mrA;
		}
		[CompilerGenerated]
		set
		{
			_0024mrA = value;
		}
	}

	public int TotalExp
	{
		[CompilerGenerated]
		get
		{
			return _0024MrA;
		}
		[CompilerGenerated]
		set
		{
			_0024MrA = value;
		}
	}

	public bool IsReset
	{
		[CompilerGenerated]
		get
		{
			return _0024nrA;
		}
		[CompilerGenerated]
		set
		{
			_0024nrA = value;
		}
	}

	public int EvolveTimes
	{
		[CompilerGenerated]
		get
		{
			return _0024NrA;
		}
		[CompilerGenerated]
		set
		{
			_0024NrA = value;
		}
	}

	public SBSectHuanShouCrystalInfo _0024emb()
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
				sBSectHuanShouCrystalInfo.TermList.Add(term._0024Dmb());
			}
		}
		if (ReforgeTerm != null)
		{
			sBSectHuanShouCrystalInfo.ReforgeTerm = ReforgeTerm._0024Dmb();
		}
		sBSectHuanShouCrystalInfo.RemovedTermTypes.AddRange(RemovedTermTypes);
		return sBSectHuanShouCrystalInfo;
	}
}
