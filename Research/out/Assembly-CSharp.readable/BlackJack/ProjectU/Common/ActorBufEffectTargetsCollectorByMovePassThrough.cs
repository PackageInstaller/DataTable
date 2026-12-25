using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public class ActorBufEffectTargetsCollectorByMovePassThrough : ActorBufEffectTargetsCollector
{
	private readonly int _0024Mi;

	public ActorBufEffectTargetsCollectorByMovePassThrough(ActorBufBase p1, int p2, int p3 = 0, int p4 = 0)
		: base(p1, p3, p4)
	{
		_0024Mi = p2;
	}

	public override void _0024plC()
	{
		MovePassThroughInfo movePassThroughInfo = m_buf._0024El()._0024xed();
		List<BattleActorBase> list = new List<BattleActorBase>();
		if (_0024Mi == 0)
		{
			list = movePassThroughInfo.m_passThroughActors;
		}
		else
		{
			foreach (BattleActorBase passThroughActor in movePassThroughInfo.m_passThroughActors)
			{
				if (m_buf._0024al() == null)
				{
					break;
				}
				if (_0024Mi == 2 && BattleTeamTypeRelationship._0024bYA(m_buf._0024al(), passThroughActor))
				{
					list.Add(passThroughActor);
				}
				if (_0024Mi == 1 && !BattleTeamTypeRelationship._0024bYA(m_buf._0024al(), passThroughActor))
				{
					list.Add(passThroughActor);
				}
			}
		}
		_0024zo(list);
	}
}
