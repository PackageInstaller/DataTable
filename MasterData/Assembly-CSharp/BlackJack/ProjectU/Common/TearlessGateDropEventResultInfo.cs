using System.Collections.Generic;
using BlackJack.UtilityTools;

namespace BlackJack.ProjectU.Common;

public class TearlessGateDropEventResultInfo(Grid2D _1, int _1) : TearlessGateEventResultInfo(TearlessGateResultType.Drop, _1, _1)
{
	public List<BagItem> DropItems = new List<BagItem>();

	public override string ToString()
	{
		return $"ResultType:{ResultType} Pos:{Pos.ToString()} EventId:{EventId} DropItems:{DropItems.ToString('/')}";
	}
}
