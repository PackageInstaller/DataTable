using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public class BackFlowRecommendPowerItemInfo(int p1) : BackFlowRecommendItemInfo(p1)
{
	public List<int> CharacterIds = new List<int>();
}
