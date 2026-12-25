using System.Collections.Generic;
using BlackJack.UtilityTools;

namespace BlackJack.ProjectU.Common;

public class TearlessGateReviveCharacterEventResultInfo(Grid2D p1, int p2) : TearlessGateEventResultInfo(TearlessGateResultType.ReviveCharacter, p1, p2)
{
	public List<int> ReviveCharIdList = new List<int>();

	public override string ToString()
	{
		return $"ResultType:{ResultType} Pos:{Pos.ToString()} EventId:{EventId} ReviveCharIdList:{ReviveCharIdList.ToString('/')}";
	}
}
