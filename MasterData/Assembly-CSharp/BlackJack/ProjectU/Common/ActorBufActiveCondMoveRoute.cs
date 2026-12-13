using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufActiveCondMoveRoute : ActorBufActiveCondBase
{
	public ActorBufActiveCondMoveRoute(ConfigDataActorBufActiveCondInfo _1)
		: base(_1)
	{
	}

	public override bool _0024iFC(ActorBufBase _1)
	{
		BattleActorChar battleActorChar = _1._0024al();
		MovePassThroughInfo movePassThroughInfo = _1._0024El()._0024tYC();
		List<BattleGrid> path = movePassThroughInfo.m_path;
		if (path.Count < 2 || movePassThroughInfo.m_actorId != battleActorChar._0024EbC())
		{
			return false;
		}
		bool flag = path.get_Item(0)._0024YZc() == path.get_Item(1)._0024YZc();
		bool flag2 = path.get_Item(0)._0024zZc() == path.get_Item(1)._0024zZc();
		if (!(flag ^ flag2))
		{
			return false;
		}
		if (path.Count == 2)
		{
			return true;
		}
		BattleGrid battleGrid = path.get_Item(0);
		for (int i = 2; i < path.Count; i++)
		{
			BattleGrid battleGrid2 = path.get_Item(i);
			if (flag && battleGrid._0024YZc() != battleGrid2._0024YZc())
			{
				return false;
			}
			if (flag2 && battleGrid._0024zZc() != battleGrid2._0024zZc())
			{
				return false;
			}
		}
		return true;
	}
}
