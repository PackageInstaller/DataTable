using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

[DebuggerDisplay("({Pos.X},{Pos.Y}) {GridType} {GridState} {EventId} {GridFlag}")]
public class TearlessGateGridInfo : IGrid
{
	[CompilerGenerated]
	private Grid2D _0024atA;

	[CompilerGenerated]
	private int _0024AtA;

	[CompilerGenerated]
	private TearlessGateGridState _0024btA;

	[CompilerGenerated]
	private int _0024BtA;

	[CompilerGenerated]
	private TearlessGateGridType _0024ctA;

	[CompilerGenerated]
	private TearlessGateGridFlag _0024CtA;

	public Grid2D Pos
	{
		[CompilerGenerated]
		get
		{
			return _0024atA;
		}
		[CompilerGenerated]
		set
		{
			_0024atA = value;
		}
	}

	public int EventId
	{
		[CompilerGenerated]
		get
		{
			return _0024AtA;
		}
		[CompilerGenerated]
		set
		{
			_0024AtA = value;
		}
	}

	public TearlessGateGridState GridState
	{
		[CompilerGenerated]
		get
		{
			return _0024btA;
		}
		[CompilerGenerated]
		set
		{
			_0024btA = value;
		}
	}

	public int StateParam
	{
		[CompilerGenerated]
		get
		{
			return _0024BtA;
		}
		[CompilerGenerated]
		set
		{
			_0024BtA = value;
		}
	}

	public TearlessGateGridType GridType
	{
		[CompilerGenerated]
		get
		{
			return _0024ctA;
		}
		[CompilerGenerated]
		set
		{
			_0024ctA = value;
		}
	}

	public TearlessGateGridFlag GridFlag
	{
		[CompilerGenerated]
		get
		{
			return _0024CtA;
		}
		[CompilerGenerated]
		set
		{
			_0024CtA = value;
		}
	}

	public virtual bool _0024ODd()
	{
		return false;
	}

	public bool _0024Vmb()
	{
		return (GridFlag & TearlessGateGridFlag.ForbidPlaceEvent) == 0;
	}

	public bool _0024wmb()
	{
		return (GridFlag & TearlessGateGridFlag.CanSkip) > TearlessGateGridFlag.None;
	}

	public bool _0024Wmb()
	{
		return GridState == TearlessGateGridState.Complete;
	}

	public void _0024xmb(TearlessGateGridFlag _1)
	{
		GridFlag |= _1;
	}

	public void _0024Xmb(TearlessGateGridFlag _1)
	{
		GridFlag &= ~_1;
	}

	public override string ToString()
	{
		return $"Pos:{Pos} GridType:{GridType} GridState:{GridState} EventId:{EventId} GridFlag:{GridFlag}";
	}

	public int _0024YZc()
	{
		return Pos.X;
	}

	public int _0024zZc()
	{
		return Pos.Y;
	}
}
