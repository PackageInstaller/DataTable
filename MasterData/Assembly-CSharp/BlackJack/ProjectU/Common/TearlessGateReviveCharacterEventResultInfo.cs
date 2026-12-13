using System.Collections.Generic;
using BlackJack.UtilityTools;

namespace BlackJack.ProjectU.Common;

public class TearlessGateReviveCharacterEventResultInfo(Grid2D _1, int _1) : TearlessGateEventResultInfo(TearlessGateResultType.ReviveCharacter, _1, _1)
{
	public List<int> ReviveCharIdList = new List<int>();

	public override string ToString()
	{
		return $"ResultType:{ResultType} Pos:{Pos.ToString()} EventId:{EventId} ReviveCharIdList:{ReviveCharIdList.ToString('/')}";
	}
}
