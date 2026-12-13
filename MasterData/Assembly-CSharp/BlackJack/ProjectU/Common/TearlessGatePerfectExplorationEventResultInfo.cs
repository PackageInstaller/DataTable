using System.Collections.Generic;
using BlackJack.UtilityTools;

namespace BlackJack.ProjectU.Common;

public class TearlessGatePerfectExplorationEventResultInfo(Grid2D _1, int _1) : TearlessGateEventResultInfo(TearlessGateResultType.PerfectExploration, _1, _1)
{
	public List<BagItem> RewardItems = new List<BagItem>();

	public List<TearlessGateGridInfo> RevealedGridInfos = new List<TearlessGateGridInfo>();

	public override string ToString()
	{
		return $"ResultType:{ResultType} Pos:{Pos.ToString()} EventId:{EventId} RewardItems:{RewardItems.ToString('/')} RevealedGridInfos:{RevealedGridInfos.ToString('/')}";
	}
}
