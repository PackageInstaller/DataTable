using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.UI.BackFlow;

public class OperateLongTimeBackFlowTypeComparer : IEqualityComparer<BackFlowType>
{
	public bool Equals(BackFlowType p1, BackFlowType p2)
	{
		return p1 == p2;
	}

	public int GetHashCode(BackFlowType p1)
	{
		return (int)p1;
	}
}
