using System.Collections.Generic;
using BlackJack.UtilityTools;

namespace BlackJack.ProjectU.Common;

public class TearlessGateDropEventResultInfo(Grid2D p1, int p2) : TearlessGateEventResultInfo(TearlessGateResultType.Drop, p1, p2)
{
	public List<BagItem> DropItems = new List<BagItem>();

	public override string ToString()
	{
		return $"ResultType:{ResultType} Pos:{Pos.ToString()} EventId:{EventId} DropItems:{DropItems.ToString('/')}";
	}
}
