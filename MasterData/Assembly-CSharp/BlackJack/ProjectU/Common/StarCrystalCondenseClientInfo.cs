using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class StarCrystalCondenseClientInfo
{
	[CompilerGenerated]
	private int _0024ZCA;

	[CompilerGenerated]
	private int _0024adA;

	[CompilerGenerated]
	private int _0024AdA;

	[CompilerGenerated]
	private int _0024bdA;

	public int RawStarCrystalId
	{
		[CompilerGenerated]
		get
		{
			return _0024ZCA;
		}
		[CompilerGenerated]
		set
		{
			_0024ZCA = value;
		}
	}

	public int SparkleLevelUpStarCrystalId
	{
		[CompilerGenerated]
		get
		{
			return _0024adA;
		}
		[CompilerGenerated]
		set
		{
			_0024adA = value;
		}
	}

	public int SlotType
	{
		[CompilerGenerated]
		get
		{
			return _0024AdA;
		}
		[CompilerGenerated]
		set
		{
			_0024AdA = value;
		}
	}

	public int SlotSparkValue
	{
		[CompilerGenerated]
		get
		{
			return _0024bdA;
		}
		[CompilerGenerated]
		set
		{
			_0024bdA = value;
		}
	}

	public StarCrystalCondenseClientInfo()
	{
		RawStarCrystalId = 0;
		SparkleLevelUpStarCrystalId = 0;
		SlotType = 0;
		SlotSparkValue = 0;
	}
}
