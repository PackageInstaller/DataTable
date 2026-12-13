using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class SBSectHuanShouSnapshotInfo
{
	[CompilerGenerated]
	private int _0024OqA;

	[CompilerGenerated]
	private int _0024pqA;

	public List<SBSectHuanShouCrystalInfo> CrystalSlotSnapshots = new List<SBSectHuanShouCrystalInfo>();

	[CompilerGenerated]
	private int _0024PqA;

	public int HuanShouId
	{
		[CompilerGenerated]
		get
		{
			return _0024OqA;
		}
		[CompilerGenerated]
		set
		{
			_0024OqA = value;
		}
	}

	public int CrystalPlateId
	{
		[CompilerGenerated]
		get
		{
			return _0024pqA;
		}
		[CompilerGenerated]
		set
		{
			_0024pqA = value;
		}
	}

	public int SavedSeason
	{
		[CompilerGenerated]
		get
		{
			return _0024PqA;
		}
		[CompilerGenerated]
		set
		{
			_0024PqA = value;
		}
	}
}
