using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.UI.BackFlow;

public class OperateLongTimeBackFlowTypeComparer : IEqualityComparer<BackFlowType>
{
	public bool Equals(BackFlowType _1, BackFlowType _1)
	{
		return _1 == _1;
	}

	public int GetHashCode(BackFlowType _1)
	{
		return (int)_1;
	}
}
