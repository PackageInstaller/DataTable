using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class ArenaTopRankPlayer : PlayerSimpleInfo
{
	[CompilerGenerated]
	private ushort _0024ez;

	[CompilerGenerated]
	private byte _0024Ez;

	public ushort ArenaPoints
	{
		[CompilerGenerated]
		get
		{
			return _0024ez;
		}
		[CompilerGenerated]
		set
		{
			_0024ez = value;
		}
	}

	public byte LevelId
	{
		[CompilerGenerated]
		get
		{
			return _0024Ez;
		}
		[CompilerGenerated]
		set
		{
			_0024Ez = value;
		}
	}
}
