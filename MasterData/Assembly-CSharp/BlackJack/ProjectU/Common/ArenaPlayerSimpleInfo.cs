using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class ArenaPlayerSimpleInfo : PlayerSimpleInfo
{
	[CompilerGenerated]
	private ushort _0024MY;

	[CompilerGenerated]
	private int _0024nY;

	public ushort ArenaPoints
	{
		[CompilerGenerated]
		get
		{
			return _0024MY;
		}
		[CompilerGenerated]
		set
		{
			_0024MY = value;
		}
	}

	public int DefensiveBattlePower
	{
		[CompilerGenerated]
		get
		{
			return _0024nY;
		}
		[CompilerGenerated]
		set
		{
			_0024nY = value;
		}
	}
}
