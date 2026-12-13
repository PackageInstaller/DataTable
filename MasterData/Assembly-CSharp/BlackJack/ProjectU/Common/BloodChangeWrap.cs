using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public struct BloodChangeWrap
{
	[CompilerGenerated]
	private int _0024UZA;

	[CompilerGenerated]
	private int _0024vZA;

	[CompilerGenerated]
	private int _0024VZA;

	[CompilerGenerated]
	private int _0024wZA;

	[CompilerGenerated]
	private int _0024WZA;

	[CompilerGenerated]
	private bool _0024xZA;

	[CompilerGenerated]
	private bool _0024XZA;

	[CompilerGenerated]
	private int _0024yZA;

	[CompilerGenerated]
	private bool _0024YZA;

	[CompilerGenerated]
	private bool _0024zZA;

	[CompilerGenerated]
	private bool _0024ZZA;

	[CompilerGenerated]
	private int _0024aab;

	[CompilerGenerated]
	private int _0024Aab;

	[CompilerGenerated]
	private int _0024bab;

	[CompilerGenerated]
	private Grid2D _0024Bab;

	public int ActorId
	{
		[CompilerGenerated]
		readonly get
		{
			return _0024UZA;
		}
		[CompilerGenerated]
		set
		{
			_0024UZA = value;
		}
	}

	public int BloodChange
	{
		[CompilerGenerated]
		readonly get
		{
			return _0024vZA;
		}
		[CompilerGenerated]
		set
		{
			_0024vZA = value;
		}
	}

	public int ShieldChange
	{
		[CompilerGenerated]
		readonly get
		{
			return _0024VZA;
		}
		[CompilerGenerated]
		set
		{
			_0024VZA = value;
		}
	}

	public int ShowBloodChange
	{
		[CompilerGenerated]
		readonly get
		{
			return _0024wZA;
		}
		[CompilerGenerated]
		set
		{
			_0024wZA = value;
		}
	}

	public int ShowShieldChange
	{
		[CompilerGenerated]
		readonly get
		{
			return _0024WZA;
		}
		[CompilerGenerated]
		set
		{
			_0024WZA = value;
		}
	}

	public bool ShieldRestoreFlag
	{
		[CompilerGenerated]
		readonly get
		{
			return _0024xZA;
		}
		[CompilerGenerated]
		set
		{
			_0024xZA = value;
		}
	}

	public bool IsCritical
	{
		[CompilerGenerated]
		readonly get
		{
			return _0024XZA;
		}
		[CompilerGenerated]
		set
		{
			_0024XZA = value;
		}
	}

	public int Restraint
	{
		[CompilerGenerated]
		readonly get
		{
			return _0024yZA;
		}
		[CompilerGenerated]
		set
		{
			_0024yZA = value;
		}
	}

	public bool IsDamage
	{
		[CompilerGenerated]
		readonly get
		{
			return _0024YZA;
		}
		[CompilerGenerated]
		set
		{
			_0024YZA = value;
		}
	}

	public bool IsDodge
	{
		[CompilerGenerated]
		readonly get
		{
			return _0024zZA;
		}
		[CompilerGenerated]
		set
		{
			_0024zZA = value;
		}
	}

	public bool IsScenePerformance
	{
		[CompilerGenerated]
		readonly get
		{
			return _0024ZZA;
		}
		[CompilerGenerated]
		set
		{
			_0024ZZA = value;
		}
	}

	public int HitIndex
	{
		[CompilerGenerated]
		readonly get
		{
			return _0024aab;
		}
		[CompilerGenerated]
		set
		{
			_0024aab = value;
		}
	}

	public int HitCount
	{
		[CompilerGenerated]
		readonly get
		{
			return _0024Aab;
		}
		[CompilerGenerated]
		set
		{
			_0024Aab = value;
		}
	}

	public int ExtraHpBarCurIndex
	{
		[CompilerGenerated]
		readonly get
		{
			return _0024bab;
		}
		[CompilerGenerated]
		set
		{
			_0024bab = value;
		}
	}

	public bool IsLastHit => HitIndex == HitCount - 1;

	public Grid2D TargetGrid
	{
		[CompilerGenerated]
		readonly get
		{
			return _0024Bab;
		}
		[CompilerGenerated]
		set
		{
			_0024Bab = value;
		}
	}
}
