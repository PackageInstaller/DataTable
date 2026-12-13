using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public struct BloodChangeWrap
{
	[CompilerGenerated]
	private int _0024qBb;

	[CompilerGenerated]
	private int _0024QBb;

	[CompilerGenerated]
	private int _0024rBb;

	[CompilerGenerated]
	private int _0024RBb;

	[CompilerGenerated]
	private int _0024sBb;

	[CompilerGenerated]
	private bool _0024SBb;

	[CompilerGenerated]
	private bool _0024tBb;

	[CompilerGenerated]
	private int _0024TBb;

	[CompilerGenerated]
	private bool _0024uBb;

	[CompilerGenerated]
	private bool _0024UBb;

	[CompilerGenerated]
	private bool _0024vBb;

	[CompilerGenerated]
	private int _0024VBb;

	[CompilerGenerated]
	private int _0024wBb;

	[CompilerGenerated]
	private int _0024WBb;

	[CompilerGenerated]
	private Grid2D _0024xBb;

	public int ActorId
	{
		[CompilerGenerated]
		readonly get
		{
			return _0024qBb;
		}
		[CompilerGenerated]
		set
		{
			_0024qBb = value;
		}
	}

	public int BloodChange
	{
		[CompilerGenerated]
		readonly get
		{
			return _0024QBb;
		}
		[CompilerGenerated]
		set
		{
			_0024QBb = value;
		}
	}

	public int ShieldChange
	{
		[CompilerGenerated]
		readonly get
		{
			return _0024rBb;
		}
		[CompilerGenerated]
		set
		{
			_0024rBb = value;
		}
	}

	public int ShowBloodChange
	{
		[CompilerGenerated]
		readonly get
		{
			return _0024RBb;
		}
		[CompilerGenerated]
		set
		{
			_0024RBb = value;
		}
	}

	public int ShowShieldChange
	{
		[CompilerGenerated]
		readonly get
		{
			return _0024sBb;
		}
		[CompilerGenerated]
		set
		{
			_0024sBb = value;
		}
	}

	public bool ShieldRestoreFlag
	{
		[CompilerGenerated]
		readonly get
		{
			return _0024SBb;
		}
		[CompilerGenerated]
		set
		{
			_0024SBb = value;
		}
	}

	public bool IsCritical
	{
		[CompilerGenerated]
		readonly get
		{
			return _0024tBb;
		}
		[CompilerGenerated]
		set
		{
			_0024tBb = value;
		}
	}

	public int Restraint
	{
		[CompilerGenerated]
		readonly get
		{
			return _0024TBb;
		}
		[CompilerGenerated]
		set
		{
			_0024TBb = value;
		}
	}

	public bool IsDamage
	{
		[CompilerGenerated]
		readonly get
		{
			return _0024uBb;
		}
		[CompilerGenerated]
		set
		{
			_0024uBb = value;
		}
	}

	public bool IsDodge
	{
		[CompilerGenerated]
		readonly get
		{
			return _0024UBb;
		}
		[CompilerGenerated]
		set
		{
			_0024UBb = value;
		}
	}

	public bool IsScenePerformance
	{
		[CompilerGenerated]
		readonly get
		{
			return _0024vBb;
		}
		[CompilerGenerated]
		set
		{
			_0024vBb = value;
		}
	}

	public int HitIndex
	{
		[CompilerGenerated]
		readonly get
		{
			return _0024VBb;
		}
		[CompilerGenerated]
		set
		{
			_0024VBb = value;
		}
	}

	public int HitCount
	{
		[CompilerGenerated]
		readonly get
		{
			return _0024wBb;
		}
		[CompilerGenerated]
		set
		{
			_0024wBb = value;
		}
	}

	public int ExtraHpBarCurIndex
	{
		[CompilerGenerated]
		readonly get
		{
			return _0024WBb;
		}
		[CompilerGenerated]
		set
		{
			_0024WBb = value;
		}
	}

	public bool IsLastHit => HitIndex == HitCount - 1;

	public Grid2D TargetGrid
	{
		[CompilerGenerated]
		readonly get
		{
			return _0024xBb;
		}
		[CompilerGenerated]
		set
		{
			_0024xBb = value;
		}
	}
}
