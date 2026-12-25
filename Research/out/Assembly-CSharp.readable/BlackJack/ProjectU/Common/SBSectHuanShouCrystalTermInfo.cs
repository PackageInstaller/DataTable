using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class SBSectHuanShouCrystalTermInfo
{
	[CompilerGenerated]
	private int _0024krA;

	[CompilerGenerated]
	private int _0024KrA;

	[CompilerGenerated]
	private SBSectHuanShouCrystalTermRarity _0024lrA;

	[CompilerGenerated]
	private int _0024LrA;

	public int SlotIdx
	{
		[CompilerGenerated]
		get
		{
			return _0024krA;
		}
		[CompilerGenerated]
		set
		{
			_0024krA = value;
		}
	}

	public int TermType
	{
		[CompilerGenerated]
		get
		{
			return _0024KrA;
		}
		[CompilerGenerated]
		set
		{
			_0024KrA = value;
		}
	}

	public SBSectHuanShouCrystalTermRarity Rarity
	{
		[CompilerGenerated]
		get
		{
			return _0024lrA;
		}
		[CompilerGenerated]
		set
		{
			_0024lrA = value;
		}
	}

	public int CachedValue
	{
		[CompilerGenerated]
		get
		{
			return _0024LrA;
		}
		[CompilerGenerated]
		set
		{
			_0024LrA = value;
		}
	}

	public SBSectHuanShouCrystalTermInfo _0024Dmb()
	{
		return new SBSectHuanShouCrystalTermInfo
		{
			SlotIdx = SlotIdx,
			Rarity = Rarity,
			TermType = TermType,
			CachedValue = CachedValue
		};
	}
}
