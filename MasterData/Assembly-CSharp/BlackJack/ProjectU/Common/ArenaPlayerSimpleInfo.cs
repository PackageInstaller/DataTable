using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class ArenaPlayerSimpleInfo : PlayerSimpleInfo
{
	[CompilerGenerated]
	private ushort _0024JY;

	[CompilerGenerated]
	private int _0024kY;

	public ushort ArenaPoints
	{
		[CompilerGenerated]
		get
		{
			return _0024JY;
		}
		[CompilerGenerated]
		set
		{
			_0024JY = value;
		}
	}

	public int DefensiveBattlePower
	{
		[CompilerGenerated]
		get
		{
			return _0024kY;
		}
		[CompilerGenerated]
		set
		{
			_0024kY = value;
		}
	}
}
