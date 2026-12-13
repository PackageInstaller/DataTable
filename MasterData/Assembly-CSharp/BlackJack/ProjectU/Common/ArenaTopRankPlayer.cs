using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class ArenaTopRankPlayer : PlayerSimpleInfo
{
	[CompilerGenerated]
	private ushort _0024NY;

	[CompilerGenerated]
	private byte _0024oY;

	public ushort ArenaPoints
	{
		[CompilerGenerated]
		get
		{
			return _0024NY;
		}
		[CompilerGenerated]
		set
		{
			_0024NY = value;
		}
	}

	public byte LevelId
	{
		[CompilerGenerated]
		get
		{
			return _0024oY;
		}
		[CompilerGenerated]
		set
		{
			_0024oY = value;
		}
	}
}
