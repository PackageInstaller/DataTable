using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class ActivityCampUnitInfo
{
	[CompilerGenerated]
	private int _0024vy;

	[CompilerGenerated]
	private int _0024Vy;

	[CompilerGenerated]
	private int _0024wy;

	[CompilerGenerated]
	private int _0024Wy;

	public int Id
	{
		[CompilerGenerated]
		get
		{
			return _0024vy;
		}
		[CompilerGenerated]
		set
		{
			_0024vy = value;
		}
	}

	public int Level
	{
		[CompilerGenerated]
		get
		{
			return _0024Vy;
		}
		[CompilerGenerated]
		set
		{
			_0024Vy = value;
		}
	}

	public int LastLevelRank
	{
		[CompilerGenerated]
		get
		{
			return _0024wy;
		}
		[CompilerGenerated]
		set
		{
			_0024wy = value;
		}
	}

	public int Exp
	{
		[CompilerGenerated]
		get
		{
			return _0024Wy;
		}
		[CompilerGenerated]
		set
		{
			_0024Wy = value;
		}
	}

	public ActivityCampUnitInfo(int p1)
	{
		Id = p1;
	}

	public void _0024heb()
	{
		Level = 1;
		LastLevelRank = 0;
		Exp = 0;
	}
}
