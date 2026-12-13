using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class TearlessGateResultInfo
{
	[CompilerGenerated]
	private TearlessGateResultType _0024gtA;

	[CompilerGenerated]
	private Grid2D _0024GtA;

	public TearlessGateResultType ResultType
	{
		[CompilerGenerated]
		get
		{
			return _0024gtA;
		}
		[CompilerGenerated]
		set
		{
			_0024gtA = value;
		}
	}

	public Grid2D Pos
	{
		[CompilerGenerated]
		get
		{
			return _0024GtA;
		}
		[CompilerGenerated]
		set
		{
			_0024GtA = value;
		}
	}

	public TearlessGateResultInfo(TearlessGateResultType _1, Grid2D _1)
	{
		ResultType = _1;
		Pos = _1;
	}

	public override string ToString()
	{
		return $"ResultType:{ResultType} Pos:{Pos.ToString()}";
	}
}
