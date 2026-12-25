using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public static class CondBufFilterHelper
{
	public static ICondBufFilter _0024JZA(IBattleCompOwner p1, CondBufFilterType p2, List<int> p3)
	{
		if (p3 == null || p3.Count == 0)
		{
			return null;
		}
		if (p2 == CondBufFilterType.CondBufFilterType_FormationFetter)
		{
			return new CondBufFormationFetterFilter(p1, p3);
		}
		return null;
	}
}
