using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class MinBattlePowerCharJewelryInfo
{
	[CompilerGenerated]
	private int _0024KJA;

	[CompilerGenerated]
	private long _0024lJA;

	public int MinBattlePowerChar
	{
		[CompilerGenerated]
		get
		{
			return _0024KJA;
		}
		[CompilerGenerated]
		set
		{
			_0024KJA = value;
		}
	}

	public long JewelryInstanceIdOfMinBattlePowerChar
	{
		[CompilerGenerated]
		get
		{
			return _0024lJA;
		}
		[CompilerGenerated]
		set
		{
			_0024lJA = value;
		}
	}

	public MinBattlePowerCharJewelryInfo()
	{
		MinBattlePowerChar = 0;
		JewelryInstanceIdOfMinBattlePowerChar = 0L;
	}

	public MinBattlePowerCharJewelryInfo(int p1, long p2)
	{
		MinBattlePowerChar = p1;
		JewelryInstanceIdOfMinBattlePowerChar = p2;
	}
}
