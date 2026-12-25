using System.Collections.Generic;
using BlackJack.UtilityTools;

namespace BlackJack.ProjectU.Common;

public class TearlessGateRevealGridEventResultInfo : TearlessGateEventResultInfo
{
	public List<TearlessGateGridInfo> RevealedGridInfos = new List<TearlessGateGridInfo>();

	public TearlessGateRevealGridEventResultInfo(Grid2D p1, int p2)
		: base(TearlessGateResultType.RevealGrid, p1, p2)
	{
	}

	public TearlessGateRevealGridEventResultInfo(Grid2D p1, int p2, TearlessGateGridInfo p3)
		: base(TearlessGateResultType.RevealGrid, p1, p2)
	{
		RevealedGridInfos.Add(p3);
	}

	public override string ToString()
	{
		return $"ResultType:{ResultType} Pos:{Pos.ToString()} EventId:{EventId} RevealedGridInfos:{RevealedGridInfos.ToString('/')}";
	}
}
