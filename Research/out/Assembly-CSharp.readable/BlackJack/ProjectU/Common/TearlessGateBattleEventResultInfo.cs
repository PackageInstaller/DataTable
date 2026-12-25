using System.Collections.Generic;
using BlackJack.UtilityTools;

namespace BlackJack.ProjectU.Common;

public class TearlessGateBattleEventResultInfo(Grid2D p1, int p2) : TearlessGateEventResultInfo(TearlessGateResultType.Battle, p1, p2)
{
	public List<BagItem> RewardItems = new List<BagItem>();

	public override string ToString()
	{
		return $"ResultType:{ResultType} Pos:{Pos.ToString()} EventId:{EventId} RewardItems:{RewardItems.ToString('/')}";
	}
}
