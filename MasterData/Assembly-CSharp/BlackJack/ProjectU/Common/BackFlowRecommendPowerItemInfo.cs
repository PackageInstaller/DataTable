using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public class BackFlowRecommendPowerItemInfo(int _1) : BackFlowRecommendItemInfo(_1)
{
	public List<int> CharacterIds = new List<int>();
}
