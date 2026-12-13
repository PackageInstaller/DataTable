using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class MinBattlePowerCharJewelryInfo
{
	[CompilerGenerated]
	private int _0024PjA;

	[CompilerGenerated]
	private long _0024qjA;

	public int MinBattlePowerChar
	{
		[CompilerGenerated]
		get
		{
			return _0024PjA;
		}
		[CompilerGenerated]
		set
		{
			_0024PjA = value;
		}
	}

	public long JewelryInstanceIdOfMinBattlePowerChar
	{
		[CompilerGenerated]
		get
		{
			return _0024qjA;
		}
		[CompilerGenerated]
		set
		{
			_0024qjA = value;
		}
	}

	public MinBattlePowerCharJewelryInfo()
	{
		MinBattlePowerChar = 0;
		JewelryInstanceIdOfMinBattlePowerChar = 0L;
	}

	public MinBattlePowerCharJewelryInfo(int _1, long _1)
	{
		MinBattlePowerChar = _1;
		JewelryInstanceIdOfMinBattlePowerChar = _1;
	}
}
