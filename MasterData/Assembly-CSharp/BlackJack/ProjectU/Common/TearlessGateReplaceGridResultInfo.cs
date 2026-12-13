using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class TearlessGateReplaceGridResultInfo : TearlessGateResultInfo
{
	[CompilerGenerated]
	private TearlessGateGridInfo _0024XTA;

	public TearlessGateGridInfo GridInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024XTA;
		}
		[CompilerGenerated]
		set
		{
			_0024XTA = value;
		}
	}

	public TearlessGateReplaceGridResultInfo(Grid2D _1, TearlessGateGridInfo _1)
		: base(TearlessGateResultType.ReplaceGrid, _1)
	{
		GridInfo = _1;
	}

	public override string ToString()
	{
		return $"ResultType:{ResultType} Pos:{Pos.ToString()} GridInfo:{GridInfo}";
	}
}
