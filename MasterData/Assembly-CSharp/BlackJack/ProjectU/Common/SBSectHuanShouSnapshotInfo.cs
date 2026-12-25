using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class SBSectHuanShouSnapshotInfo
{
	[CompilerGenerated]
	private int _0024srA;

	[CompilerGenerated]
	private int _0024SrA;

	public List<SBSectHuanShouCrystalInfo> CrystalSlotSnapshots = new List<SBSectHuanShouCrystalInfo>();

	[CompilerGenerated]
	private int _0024trA;

	public int HuanShouId
	{
		[CompilerGenerated]
		get
		{
			return _0024srA;
		}
		[CompilerGenerated]
		set
		{
			_0024srA = value;
		}
	}

	public int CrystalPlateId
	{
		[CompilerGenerated]
		get
		{
			return _0024SrA;
		}
		[CompilerGenerated]
		set
		{
			_0024SrA = value;
		}
	}

	public int SavedSeason
	{
		[CompilerGenerated]
		get
		{
			return _0024trA;
		}
		[CompilerGenerated]
		set
		{
			_0024trA = value;
		}
	}
}
