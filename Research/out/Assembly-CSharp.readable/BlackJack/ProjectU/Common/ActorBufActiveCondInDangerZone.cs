using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufActiveCondInDangerZone : ActorBufActiveCondBase
{
	public ActorBufActiveCondInDangerZone(ConfigDataActorBufActiveCondInfo p1)
		: base(p1)
	{
	}

	public override bool _0024clC(ActorBufBase p1)
	{
		List<BattleActorChar> list = p1._0024El()._0024QVC();
		BattleGrid p2 = p1._0024al()._0024oGC();
		foreach (BattleActorChar item in list)
		{
			if (item._0024iGC() || BattleTeamTypeRelationship._0024bYA(item, p1._0024al()))
			{
				continue;
			}
			foreach (BattleGridInfo4Select item2 in item._0024dkC())
			{
				if (item2.m_battleGrid.Equals(p2))
				{
					return true;
				}
			}
		}
		return false;
	}
}
