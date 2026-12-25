using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufActiveCondMoveRoute : ActorBufActiveCondBase
{
	public ActorBufActiveCondMoveRoute(ConfigDataActorBufActiveCondInfo p1)
		: base(p1)
	{
	}

	public override bool _0024clC(ActorBufBase p1)
	{
		BattleActorChar battleActorChar = p1._0024al();
		MovePassThroughInfo movePassThroughInfo = p1._0024El()._0024xed();
		List<BattleGrid> path = movePassThroughInfo.m_path;
		if (path.Count < 2 || movePassThroughInfo.m_actorId != battleActorChar._0024wgC())
		{
			return false;
		}
		bool flag = path.get_Item(0)._0024PfC() == path.get_Item(1)._0024PfC();
		bool flag2 = path.get_Item(0)._0024qfC() == path.get_Item(1)._0024qfC();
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
			if (flag && battleGrid._0024PfC() != battleGrid2._0024PfC())
			{
				return false;
			}
			if (flag2 && battleGrid._0024qfC() != battleGrid2._0024qfC())
			{
				return false;
			}
		}
		return true;
	}
}
