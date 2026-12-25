using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class ArenaPlayerSimpleInfo : PlayerSimpleInfo
{
	[CompilerGenerated]
	private ushort _0024dz;

	[CompilerGenerated]
	private int _0024Dz;

	public ushort ArenaPoints
	{
		[CompilerGenerated]
		get
		{
			return _0024dz;
		}
		[CompilerGenerated]
		set
		{
			_0024dz = value;
		}
	}

	public int DefensiveBattlePower
	{
		[CompilerGenerated]
		get
		{
			return _0024Dz;
		}
		[CompilerGenerated]
		set
		{
			_0024Dz = value;
		}
	}
}
