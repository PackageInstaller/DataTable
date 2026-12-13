using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class SBSectHuanShouCrystalTermInfo
{
	[CompilerGenerated]
	private int _0024GqA;

	[CompilerGenerated]
	private int _0024hqA;

	[CompilerGenerated]
	private SBSectHuanShouCrystalTermRarity _0024HqA;

	[CompilerGenerated]
	private int _0024iqA;

	public int SlotIdx
	{
		[CompilerGenerated]
		get
		{
			return _0024GqA;
		}
		[CompilerGenerated]
		set
		{
			_0024GqA = value;
		}
	}

	public int TermType
	{
		[CompilerGenerated]
		get
		{
			return _0024hqA;
		}
		[CompilerGenerated]
		set
		{
			_0024hqA = value;
		}
	}

	public SBSectHuanShouCrystalTermRarity Rarity
	{
		[CompilerGenerated]
		get
		{
			return _0024HqA;
		}
		[CompilerGenerated]
		set
		{
			_0024HqA = value;
		}
	}

	public int CachedValue
	{
		[CompilerGenerated]
		get
		{
			return _0024iqA;
		}
		[CompilerGenerated]
		set
		{
			_0024iqA = value;
		}
	}

	public SBSectHuanShouCrystalTermInfo _0024ulb()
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
