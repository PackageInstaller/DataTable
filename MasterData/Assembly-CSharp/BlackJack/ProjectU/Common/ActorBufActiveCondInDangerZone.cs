using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufActiveCondInDangerZone : ActorBufActiveCondBase
{
	public ActorBufActiveCondInDangerZone(ConfigDataActorBufActiveCondInfo _1)
		: base(_1)
	{
	}

	public override bool _0024iFC(ActorBufBase _1)
	{
		List<BattleActorChar> list = _1._0024El()._0024NqC();
		BattleGrid battleGrid = _1._0024al()._0024WbC();
		foreach (BattleActorChar item in list)
		{
			if (item._0024QbC() || BattleTeamTypeRelationship._0024FyA(item, _1._0024al()))
			{
				continue;
			}
			foreach (BattleGridInfo4Select item2 in item._0024lEC())
			{
				if (item2.m_battleGrid.Equals(battleGrid))
				{
					return true;
				}
			}
		}
		return false;
	}
}
