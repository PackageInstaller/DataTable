using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class TearlessGateReplaceGridResultInfo : TearlessGateResultInfo
{
	[CompilerGenerated]
	private TearlessGateGridInfo _0024QuA;

	public TearlessGateGridInfo GridInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024QuA;
		}
		[CompilerGenerated]
		set
		{
			_0024QuA = value;
		}
	}

	public TearlessGateReplaceGridResultInfo(Grid2D p1, TearlessGateGridInfo p2)
		: base(TearlessGateResultType.ReplaceGrid, p1)
	{
		GridInfo = p2;
	}

	public override string ToString()
	{
		return $"ResultType:{ResultType} Pos:{Pos.ToString()} GridInfo:{GridInfo}";
	}
}
