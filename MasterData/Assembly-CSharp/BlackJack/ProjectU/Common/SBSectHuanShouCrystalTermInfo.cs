using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class SBSectHuanShouCrystalTermInfo
{
	[CompilerGenerated]
	private int _0024rQA;

	[CompilerGenerated]
	private int _0024RQA;

	[CompilerGenerated]
	private SBSectHuanShouCrystalTermRarity _0024sQA;

	[CompilerGenerated]
	private int _0024SQA;

	public int SlotIdx
	{
		[CompilerGenerated]
		get
		{
			return _0024rQA;
		}
		[CompilerGenerated]
		set
		{
			_0024rQA = value;
		}
	}

	public int TermType
	{
		[CompilerGenerated]
		get
		{
			return _0024RQA;
		}
		[CompilerGenerated]
		set
		{
			_0024RQA = value;
		}
	}

	public SBSectHuanShouCrystalTermRarity Rarity
	{
		[CompilerGenerated]
		get
		{
			return _0024sQA;
		}
		[CompilerGenerated]
		set
		{
			_0024sQA = value;
		}
	}

	public int CachedValue
	{
		[CompilerGenerated]
		get
		{
			return _0024SQA;
		}
		[CompilerGenerated]
		set
		{
			_0024SQA = value;
		}
	}

	public SBSectHuanShouCrystalTermInfo _0024Xlb()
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
