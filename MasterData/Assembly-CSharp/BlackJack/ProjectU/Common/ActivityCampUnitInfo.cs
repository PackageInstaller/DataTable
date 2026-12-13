using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class ActivityCampUnitInfo
{
	[CompilerGenerated]
	private int _0024Ey;

	[CompilerGenerated]
	private int _0024fy;

	[CompilerGenerated]
	private int _0024Fy;

	[CompilerGenerated]
	private int _0024gy;

	public int Id
	{
		[CompilerGenerated]
		get
		{
			return _0024Ey;
		}
		[CompilerGenerated]
		set
		{
			_0024Ey = value;
		}
	}

	public int Level
	{
		[CompilerGenerated]
		get
		{
			return _0024fy;
		}
		[CompilerGenerated]
		set
		{
			_0024fy = value;
		}
	}

	public int LastLevelRank
	{
		[CompilerGenerated]
		get
		{
			return _0024Fy;
		}
		[CompilerGenerated]
		set
		{
			_0024Fy = value;
		}
	}

	public int Exp
	{
		[CompilerGenerated]
		get
		{
			return _0024gy;
		}
		[CompilerGenerated]
		set
		{
			_0024gy = value;
		}
	}

	public ActivityCampUnitInfo(int _1)
	{
		Id = _1;
	}

	public void _0024BDb()
	{
		Level = 1;
		LastLevelRank = 0;
		Exp = 0;
	}
}
