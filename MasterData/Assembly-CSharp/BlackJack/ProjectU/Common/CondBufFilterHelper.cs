using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public static class CondBufFilterHelper
{
	public static ICondBufFilter _0024DzA(IBattleCompOwner _1, CondBufFilterType _1, List<int> _1)
	{
		if (_1 == null || _1.Count == 0)
		{
			return null;
		}
		if (_1 == CondBufFilterType.CondBufFilterType_FormationFetter)
		{
			return new CondBufFormationFetterFilter(_1, _1);
		}
		return null;
	}
}
