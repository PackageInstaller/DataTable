using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class MinBattlePowerCharJewelryInfo
{
	[CompilerGenerated]
	private int _0024SjA;

	[CompilerGenerated]
	private long _0024tjA;

	public int MinBattlePowerChar
	{
		[CompilerGenerated]
		get
		{
			return _0024SjA;
		}
		[CompilerGenerated]
		set
		{
			_0024SjA = value;
		}
	}

	public long JewelryInstanceIdOfMinBattlePowerChar
	{
		[CompilerGenerated]
		get
		{
			return _0024tjA;
		}
		[CompilerGenerated]
		set
		{
			_0024tjA = value;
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
