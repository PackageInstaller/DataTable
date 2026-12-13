using System.Collections.Generic;
using BlackJack.UtilityTools;

namespace BlackJack.ProjectU.Common;

public class TearlessGateBattleEventResultInfo(Grid2D _1, int _1) : TearlessGateEventResultInfo(TearlessGateResultType.Battle, _1, _1)
{
	public List<BagItem> RewardItems = new List<BagItem>();

	public override string ToString()
	{
		return $"ResultType:{ResultType} Pos:{Pos.ToString()} EventId:{EventId} RewardItems:{RewardItems.ToString('/')}";
	}
}
