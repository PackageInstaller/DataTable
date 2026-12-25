using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class TearlessGateResultInfo
{
	[CompilerGenerated]
	private TearlessGateResultType _0024JuA;

	[CompilerGenerated]
	private Grid2D _0024kuA;

	public TearlessGateResultType ResultType
	{
		[CompilerGenerated]
		get
		{
			return _0024JuA;
		}
		[CompilerGenerated]
		set
		{
			_0024JuA = value;
		}
	}

	public Grid2D Pos
	{
		[CompilerGenerated]
		get
		{
			return _0024kuA;
		}
		[CompilerGenerated]
		set
		{
			_0024kuA = value;
		}
	}

	public TearlessGateResultInfo(TearlessGateResultType p1, Grid2D p2)
	{
		ResultType = p1;
		Pos = p2;
	}

	public override string ToString()
	{
		return $"ResultType:{ResultType} Pos:{Pos.ToString()}";
	}
}
