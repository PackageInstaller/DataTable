using System.Collections.Generic;
using BlackJack.UtilityTools;

namespace BlackJack.ProjectU.Common;

public class TearlessGatePerfectExplorationEventResultInfo(Grid2D p1, int p2) : TearlessGateEventResultInfo(TearlessGateResultType.PerfectExploration, p1, p2)
{
	public List<BagItem> RewardItems = new List<BagItem>();

	public List<TearlessGateGridInfo> RevealedGridInfos = new List<TearlessGateGridInfo>();

	public override string ToString()
	{
		return $"ResultType:{ResultType} Pos:{Pos.ToString()} EventId:{EventId} RewardItems:{RewardItems.ToString('/')} RevealedGridInfos:{RevealedGridInfos.ToString('/')}";
	}
}
