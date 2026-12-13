using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufActiveCondMoveRoute : ActorBufActiveCondBase
{
	public ActorBufActiveCondMoveRoute(ConfigDataActorBufActiveCondInfo _1)
		: base(_1)
	{
	}

	public override bool _0024EkC(ActorBufBase _1)
	{
		BattleActorChar battleActorChar = _1._0024al();
		MovePassThroughInfo movePassThroughInfo = _1._0024El()._0024vdd();
		List<BattleGrid> path = movePassThroughInfo.m_path;
		if (path.Count < 2 || movePassThroughInfo.m_actorId != battleActorChar._0024AFC())
		{
			return false;
		}
		bool flag = path.get_Item(0)._0024ueC() == path.get_Item(1)._0024ueC();
		bool flag2 = path.get_Item(0)._0024UeC() == path.get_Item(1)._0024UeC();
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
			if (flag && battleGrid._0024ueC() != battleGrid2._0024ueC())
			{
				return false;
			}
			if (flag2 && battleGrid._0024UeC() != battleGrid2._0024UeC())
			{
				return false;
			}
		}
		return true;
	}
}
