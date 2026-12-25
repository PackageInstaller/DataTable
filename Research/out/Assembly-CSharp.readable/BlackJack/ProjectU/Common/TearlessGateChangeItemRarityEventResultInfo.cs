using System.Collections.Generic;
using BlackJack.UtilityTools;

namespace BlackJack.ProjectU.Common;

public class TearlessGateChangeItemRarityEventResultInfo(Grid2D p1, int p2) : TearlessGateEventResultInfo(TearlessGateResultType.ChangeItemRarity, p1, p2)
{
	public List<int> FromItemIdList = new List<int>();

	public List<BagItem> ToItemList = new List<BagItem>();

	public override string ToString()
	{
		return $"ResultType:{ResultType} Pos:{Pos.ToString()} EventId:{EventId} FromItemIdList:{FromItemIdList.ToString('/')} FromItemIdList:{ToItemList.ToString('/')}";
	}
}
