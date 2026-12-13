using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class ArenaSeasonHistoryInfo
{
	[CompilerGenerated]
	private int _0024sY;

	[CompilerGenerated]
	private int _0024SY;

	[CompilerGenerated]
	private int _0024tY;

	[CompilerGenerated]
	private ushort _0024TY;

	public int SeasonId
	{
		[CompilerGenerated]
		get
		{
			return _0024sY;
		}
		[CompilerGenerated]
		set
		{
			_0024sY = value;
		}
	}

	public int Round
	{
		[CompilerGenerated]
		get
		{
			return _0024SY;
		}
		[CompilerGenerated]
		set
		{
			_0024SY = value;
		}
	}

	public int LevelId
	{
		[CompilerGenerated]
		get
		{
			return _0024tY;
		}
		[CompilerGenerated]
		set
		{
			_0024tY = value;
		}
	}

	public ushort ArenaPoints
	{
		[CompilerGenerated]
		get
		{
			return _0024TY;
		}
		[CompilerGenerated]
		set
		{
			_0024TY = value;
		}
	}
}
