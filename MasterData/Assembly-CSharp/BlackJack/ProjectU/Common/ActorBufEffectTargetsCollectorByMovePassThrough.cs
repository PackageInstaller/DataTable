using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public class ActorBufEffectTargetsCollectorByMovePassThrough : ActorBufEffectTargetsCollector
{
	private readonly int _0024mi;

	public ActorBufEffectTargetsCollectorByMovePassThrough(ActorBufBase _1, int _1, int _1 = 0, int _1 = 0)
		: base(_1, _1, _1)
	{
		_0024mi = _1;
	}

	public override void _0024vFC()
	{
		MovePassThroughInfo movePassThroughInfo = m_buf._0024El()._0024tYC();
		List<BattleActorBase> list = new List<BattleActorBase>();
		if (_0024mi == 0)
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
				if (_0024mi == 2 && BattleTeamTypeRelationship._0024FyA(m_buf._0024al(), passThroughActor))
				{
					list.Add(passThroughActor);
				}
				if (_0024mi == 1 && !BattleTeamTypeRelationship._0024FyA(m_buf._0024al(), passThroughActor))
				{
					list.Add(passThroughActor);
				}
			}
		}
		_0024zo(list);
	}
}
