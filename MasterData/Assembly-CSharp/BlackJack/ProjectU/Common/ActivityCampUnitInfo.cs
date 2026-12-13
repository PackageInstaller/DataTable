using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class ActivityCampUnitInfo
{
	[CompilerGenerated]
	private int _0024By;

	[CompilerGenerated]
	private int _0024cy;

	[CompilerGenerated]
	private int _0024Cy;

	[CompilerGenerated]
	private int _0024dy;

	public int Id
	{
		[CompilerGenerated]
		get
		{
			return _0024By;
		}
		[CompilerGenerated]
		set
		{
			_0024By = value;
		}
	}

	public int Level
	{
		[CompilerGenerated]
		get
		{
			return _0024cy;
		}
		[CompilerGenerated]
		set
		{
			_0024cy = value;
		}
	}

	public int LastLevelRank
	{
		[CompilerGenerated]
		get
		{
			return _0024Cy;
		}
		[CompilerGenerated]
		set
		{
			_0024Cy = value;
		}
	}

	public int Exp
	{
		[CompilerGenerated]
		get
		{
			return _0024dy;
		}
		[CompilerGenerated]
		set
		{
			_0024dy = value;
		}
	}

	public ActivityCampUnitInfo(int _1)
	{
		Id = _1;
	}

	public void _0024aDb()
	{
		Level = 1;
		LastLevelRank = 0;
		Exp = 0;
	}
}
