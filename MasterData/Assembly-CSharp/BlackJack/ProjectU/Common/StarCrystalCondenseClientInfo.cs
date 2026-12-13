using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class StarCrystalCondenseClientInfo
{
	[CompilerGenerated]
	private int _0024WCA;

	[CompilerGenerated]
	private int _0024xCA;

	[CompilerGenerated]
	private int _0024XCA;

	[CompilerGenerated]
	private int _0024yCA;

	public int RawStarCrystalId
	{
		[CompilerGenerated]
		get
		{
			return _0024WCA;
		}
		[CompilerGenerated]
		set
		{
			_0024WCA = value;
		}
	}

	public int SparkleLevelUpStarCrystalId
	{
		[CompilerGenerated]
		get
		{
			return _0024xCA;
		}
		[CompilerGenerated]
		set
		{
			_0024xCA = value;
		}
	}

	public int SlotType
	{
		[CompilerGenerated]
		get
		{
			return _0024XCA;
		}
		[CompilerGenerated]
		set
		{
			_0024XCA = value;
		}
	}

	public int SlotSparkValue
	{
		[CompilerGenerated]
		get
		{
			return _0024yCA;
		}
		[CompilerGenerated]
		set
		{
			_0024yCA = value;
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
