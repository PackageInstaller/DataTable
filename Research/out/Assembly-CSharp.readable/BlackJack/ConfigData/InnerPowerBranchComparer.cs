using System.Collections.Generic;

namespace BlackJack.ConfigData;

public class InnerPowerBranchComparer : IEqualityComparer<InnerPowerBranch>
{
	public bool Equals(InnerPowerBranch p1, InnerPowerBranch p2)
	{
		return p1 == p2;
	}

	public int GetHashCode(InnerPowerBranch p1)
	{
		return (int)p1;
	}
}
