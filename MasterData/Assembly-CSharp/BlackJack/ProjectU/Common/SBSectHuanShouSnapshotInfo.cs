using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class SBSectHuanShouSnapshotInfo
{
	[CompilerGenerated]
	private int _0024zQA;

	[CompilerGenerated]
	private int _0024ZQA;

	public List<SBSectHuanShouCrystalInfo> CrystalSlotSnapshots = new List<SBSectHuanShouCrystalInfo>();

	[CompilerGenerated]
	private int _0024arA;

	public int HuanShouId
	{
		[CompilerGenerated]
		get
		{
			return _0024zQA;
		}
		[CompilerGenerated]
		set
		{
			_0024zQA = value;
		}
	}

	public int CrystalPlateId
	{
		[CompilerGenerated]
		get
		{
			return _0024ZQA;
		}
		[CompilerGenerated]
		set
		{
			_0024ZQA = value;
		}
	}

	public int SavedSeason
	{
		[CompilerGenerated]
		get
		{
			return _0024arA;
		}
		[CompilerGenerated]
		set
		{
			_0024arA = value;
		}
	}
}
