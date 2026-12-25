using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

[DebuggerDisplay("({Pos.X},{Pos.Y}) {GridType} {GridState} {EventId} {GridFlag}")]
public class TearlessGateGridInfo : IGrid
{
	[CompilerGenerated]
	private Grid2D _0024DuA;

	[CompilerGenerated]
	private int _0024euA;

	[CompilerGenerated]
	private TearlessGateGridState _0024EuA;

	[CompilerGenerated]
	private int _0024fuA;

	[CompilerGenerated]
	private TearlessGateGridType _0024FuA;

	[CompilerGenerated]
	private TearlessGateGridFlag _0024guA;

	public Grid2D Pos
	{
		[CompilerGenerated]
		get
		{
			return _0024DuA;
		}
		[CompilerGenerated]
		set
		{
			_0024DuA = value;
		}
	}

	public int EventId
	{
		[CompilerGenerated]
		get
		{
			return _0024euA;
		}
		[CompilerGenerated]
		set
		{
			_0024euA = value;
		}
	}

	public TearlessGateGridState GridState
	{
		[CompilerGenerated]
		get
		{
			return _0024EuA;
		}
		[CompilerGenerated]
		set
		{
			_0024EuA = value;
		}
	}

	public int StateParam
	{
		[CompilerGenerated]
		get
		{
			return _0024fuA;
		}
		[CompilerGenerated]
		set
		{
			_0024fuA = value;
		}
	}

	public TearlessGateGridType GridType
	{
		[CompilerGenerated]
		get
		{
			return _0024FuA;
		}
		[CompilerGenerated]
		set
		{
			_0024FuA = value;
		}
	}

	public TearlessGateGridFlag GridFlag
	{
		[CompilerGenerated]
		get
		{
			return _0024guA;
		}
		[CompilerGenerated]
		set
		{
			_0024guA = value;
		}
	}

	public virtual bool _0024Sjd()
	{
		return false;
	}

	public bool _0024fnb()
	{
		return (GridFlag & TearlessGateGridFlag.ForbidPlaceEvent) == 0;
	}

	public bool _0024Fnb()
	{
		return (GridFlag & TearlessGateGridFlag.CanSkip) > TearlessGateGridFlag.None;
	}

	public bool _0024gnb()
	{
		return GridState == TearlessGateGridState.Complete;
	}

	public void _0024Gnb(TearlessGateGridFlag p1)
	{
		GridFlag |= p1;
	}

	public void _0024hnb(TearlessGateGridFlag p1)
	{
		GridFlag &= ~p1;
	}

	public override string ToString()
	{
		return $"Pos:{Pos} GridType:{GridType} GridState:{GridState} EventId:{EventId} GridFlag:{GridFlag}";
	}

	public int _0024PfC()
	{
		return Pos.X;
	}

	public int _0024qfC()
	{
		return Pos.Y;
	}
}
