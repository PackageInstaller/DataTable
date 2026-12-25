using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public struct BloodChangeWrap
{
	[CompilerGenerated]
	private int _0024Ncb;

	[CompilerGenerated]
	private int _0024ocb;

	[CompilerGenerated]
	private int _0024Ocb;

	[CompilerGenerated]
	private int _0024pcb;

	[CompilerGenerated]
	private int _0024Pcb;

	[CompilerGenerated]
	private bool _0024qcb;

	[CompilerGenerated]
	private bool _0024Qcb;

	[CompilerGenerated]
	private int _0024rcb;

	[CompilerGenerated]
	private bool _0024Rcb;

	[CompilerGenerated]
	private bool _0024scb;

	[CompilerGenerated]
	private bool _0024Scb;

	[CompilerGenerated]
	private int _0024tcb;

	[CompilerGenerated]
	private int _0024Tcb;

	[CompilerGenerated]
	private int _0024ucb;

	[CompilerGenerated]
	private Grid2D _0024Ucb;

	public int ActorId
	{
		[CompilerGenerated]
		readonly get
		{
			return _0024Ncb;
		}
		[CompilerGenerated]
		set
		{
			_0024Ncb = value;
		}
	}

	public int BloodChange
	{
		[CompilerGenerated]
		readonly get
		{
			return _0024ocb;
		}
		[CompilerGenerated]
		set
		{
			_0024ocb = value;
		}
	}

	public int ShieldChange
	{
		[CompilerGenerated]
		readonly get
		{
			return _0024Ocb;
		}
		[CompilerGenerated]
		set
		{
			_0024Ocb = value;
		}
	}

	public int ShowBloodChange
	{
		[CompilerGenerated]
		readonly get
		{
			return _0024pcb;
		}
		[CompilerGenerated]
		set
		{
			_0024pcb = value;
		}
	}

	public int ShowShieldChange
	{
		[CompilerGenerated]
		readonly get
		{
			return _0024Pcb;
		}
		[CompilerGenerated]
		set
		{
			_0024Pcb = value;
		}
	}

	public bool ShieldRestoreFlag
	{
		[CompilerGenerated]
		readonly get
		{
			return _0024qcb;
		}
		[CompilerGenerated]
		set
		{
			_0024qcb = value;
		}
	}

	public bool IsCritical
	{
		[CompilerGenerated]
		readonly get
		{
			return _0024Qcb;
		}
		[CompilerGenerated]
		set
		{
			_0024Qcb = value;
		}
	}

	public int Restraint
	{
		[CompilerGenerated]
		readonly get
		{
			return _0024rcb;
		}
		[CompilerGenerated]
		set
		{
			_0024rcb = value;
		}
	}

	public bool IsDamage
	{
		[CompilerGenerated]
		readonly get
		{
			return _0024Rcb;
		}
		[CompilerGenerated]
		set
		{
			_0024Rcb = value;
		}
	}

	public bool IsDodge
	{
		[CompilerGenerated]
		readonly get
		{
			return _0024scb;
		}
		[CompilerGenerated]
		set
		{
			_0024scb = value;
		}
	}

	public bool IsScenePerformance
	{
		[CompilerGenerated]
		readonly get
		{
			return _0024Scb;
		}
		[CompilerGenerated]
		set
		{
			_0024Scb = value;
		}
	}

	public int HitIndex
	{
		[CompilerGenerated]
		readonly get
		{
			return _0024tcb;
		}
		[CompilerGenerated]
		set
		{
			_0024tcb = value;
		}
	}

	public int HitCount
	{
		[CompilerGenerated]
		readonly get
		{
			return _0024Tcb;
		}
		[CompilerGenerated]
		set
		{
			_0024Tcb = value;
		}
	}

	public int ExtraHpBarCurIndex
	{
		[CompilerGenerated]
		readonly get
		{
			return _0024ucb;
		}
		[CompilerGenerated]
		set
		{
			_0024ucb = value;
		}
	}

	public bool IsLastHit => HitIndex == HitCount - 1;

	public Grid2D TargetGrid
	{
		[CompilerGenerated]
		readonly get
		{
			return _0024Ucb;
		}
		[CompilerGenerated]
		set
		{
			_0024Ucb = value;
		}
	}
}
