using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class StarCrystalCondenseClientInfo
{
	[CompilerGenerated]
	private int _0024RdA;

	[CompilerGenerated]
	private int _0024sdA;

	[CompilerGenerated]
	private int _0024SdA;

	[CompilerGenerated]
	private int _0024tdA;

	public int RawStarCrystalId
	{
		[CompilerGenerated]
		get
		{
			return _0024RdA;
		}
		[CompilerGenerated]
		set
		{
			_0024RdA = value;
		}
	}

	public int SparkleLevelUpStarCrystalId
	{
		[CompilerGenerated]
		get
		{
			return _0024sdA;
		}
		[CompilerGenerated]
		set
		{
			_0024sdA = value;
		}
	}

	public int SlotType
	{
		[CompilerGenerated]
		get
		{
			return _0024SdA;
		}
		[CompilerGenerated]
		set
		{
			_0024SdA = value;
		}
	}

	public int SlotSparkValue
	{
		[CompilerGenerated]
		get
		{
			return _0024tdA;
		}
		[CompilerGenerated]
		set
		{
			_0024tdA = value;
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
