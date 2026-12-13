using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class ArenaTopRankPlayer : PlayerSimpleInfo
{
	[CompilerGenerated]
	private ushort _0024KY;

	[CompilerGenerated]
	private byte _0024lY;

	public ushort ArenaPoints
	{
		[CompilerGenerated]
		get
		{
			return _0024KY;
		}
		[CompilerGenerated]
		set
		{
			_0024KY = value;
		}
	}

	public byte LevelId
	{
		[CompilerGenerated]
		get
		{
			return _0024lY;
		}
		[CompilerGenerated]
		set
		{
			_0024lY = value;
		}
	}
}
