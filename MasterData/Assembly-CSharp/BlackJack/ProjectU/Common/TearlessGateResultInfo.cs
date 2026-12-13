using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class TearlessGateResultInfo
{
	[CompilerGenerated]
	private TearlessGateResultType _0024QTA;

	[CompilerGenerated]
	private Grid2D _0024rTA;

	public TearlessGateResultType ResultType
	{
		[CompilerGenerated]
		get
		{
			return _0024QTA;
		}
		[CompilerGenerated]
		set
		{
			_0024QTA = value;
		}
	}

	public Grid2D Pos
	{
		[CompilerGenerated]
		get
		{
			return _0024rTA;
		}
		[CompilerGenerated]
		set
		{
			_0024rTA = value;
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
