using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

[DebuggerDisplay("({Pos.X},{Pos.Y}) {GridType} {GridState} {EventId} {GridFlag}")]
public class TearlessGateGridInfo : IGrid
{
	[CompilerGenerated]
	private Grid2D _0024KTA;

	[CompilerGenerated]
	private int _0024lTA;

	[CompilerGenerated]
	private TearlessGateGridState _0024LTA;

	[CompilerGenerated]
	private int _0024mTA;

	[CompilerGenerated]
	private TearlessGateGridType _0024MTA;

	[CompilerGenerated]
	private TearlessGateGridFlag _0024nTA;

	public Grid2D Pos
	{
		[CompilerGenerated]
		get
		{
			return _0024KTA;
		}
		[CompilerGenerated]
		set
		{
			_0024KTA = value;
		}
	}

	public int EventId
	{
		[CompilerGenerated]
		get
		{
			return _0024lTA;
		}
		[CompilerGenerated]
		set
		{
			_0024lTA = value;
		}
	}

	public TearlessGateGridState GridState
	{
		[CompilerGenerated]
		get
		{
			return _0024LTA;
		}
		[CompilerGenerated]
		set
		{
			_0024LTA = value;
		}
	}

	public int StateParam
	{
		[CompilerGenerated]
		get
		{
			return _0024mTA;
		}
		[CompilerGenerated]
		set
		{
			_0024mTA = value;
		}
	}

	public TearlessGateGridType GridType
	{
		[CompilerGenerated]
		get
		{
			return _0024MTA;
		}
		[CompilerGenerated]
		set
		{
			_0024MTA = value;
		}
	}

	public TearlessGateGridFlag GridFlag
	{
		[CompilerGenerated]
		get
		{
			return _0024nTA;
		}
		[CompilerGenerated]
		set
		{
			_0024nTA = value;
		}
	}

	public virtual bool _0024Qid()
	{
		return false;
	}

	public bool _0024zmb()
	{
		return (GridFlag & TearlessGateGridFlag.ForbidPlaceEvent) == 0;
	}

	public bool _0024Zmb()
	{
		return (GridFlag & TearlessGateGridFlag.CanSkip) > TearlessGateGridFlag.None;
	}

	public bool _0024aMb()
	{
		return GridState == TearlessGateGridState.Complete;
	}

	public void _0024AMb(TearlessGateGridFlag _1)
	{
		GridFlag |= _1;
	}

	public void _0024bMb(TearlessGateGridFlag _1)
	{
		GridFlag &= ~_1;
	}

	public override string ToString()
	{
		return $"Pos:{Pos} GridType:{GridType} GridState:{GridState} EventId:{EventId} GridFlag:{GridFlag}";
	}

	public int _0024ueC()
	{
		return Pos.X;
	}

	public int _0024UeC()
	{
		return Pos.Y;
	}
}
