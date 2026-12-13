using System.Collections.Generic;

namespace BlackJack.ConfigData;

public class InnerPowerBranchComparer : IEqualityComparer<InnerPowerBranch>
{
	public bool Equals(InnerPowerBranch _1, InnerPowerBranch _1)
	{
		return _1 == _1;
	}

	public int GetHashCode(InnerPowerBranch _1)
	{
		return (int)_1;
	}
}
