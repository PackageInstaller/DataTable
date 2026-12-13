using System.Collections.Generic;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class RedPointSystemE_UIListComparer : IEqualityComparer<RedPointSystem.E_UIList>
{
	public bool Equals(RedPointSystem.E_UIList _1, RedPointSystem.E_UIList _1)
	{
		return _1 == _1;
	}

	public int GetHashCode(RedPointSystem.E_UIList _1)
	{
		return (int)_1;
	}
}
