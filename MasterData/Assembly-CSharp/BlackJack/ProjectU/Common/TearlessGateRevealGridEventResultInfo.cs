using System.Collections.Generic;
using BlackJack.UtilityTools;

namespace BlackJack.ProjectU.Common;

public class TearlessGateRevealGridEventResultInfo : TearlessGateEventResultInfo
{
	public List<TearlessGateGridInfo> RevealedGridInfos = new List<TearlessGateGridInfo>();

	public TearlessGateRevealGridEventResultInfo(Grid2D _1, int _1)
		: base(TearlessGateResultType.RevealGrid, _1, _1)
	{
	}

	public TearlessGateRevealGridEventResultInfo(Grid2D _1, int _1, TearlessGateGridInfo _1)
		: base(TearlessGateResultType.RevealGrid, _1, _1)
	{
		RevealedGridInfos.Add(_1);
	}

	public override string ToString()
	{
		return $"ResultType:{ResultType} Pos:{Pos.ToString()} EventId:{EventId} RevealedGridInfos:{RevealedGridInfos.ToString('/')}";
	}
}
