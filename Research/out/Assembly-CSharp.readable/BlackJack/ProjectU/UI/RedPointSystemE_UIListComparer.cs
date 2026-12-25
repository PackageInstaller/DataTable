using System.Collections.Generic;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class RedPointSystemE_UIListComparer : IEqualityComparer<RedPointSystem.E_UIList>
{
	public bool Equals(RedPointSystem.E_UIList p1, RedPointSystem.E_UIList p2)
	{
		return p1 == p2;
	}

	public int GetHashCode(RedPointSystem.E_UIList p1)
	{
		return (int)p1;
	}
}
