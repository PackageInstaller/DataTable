using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public class ActorBufEffectTargetsCollectorByTeleportToFarPassThrough : ActorBufEffectTargetsCollector
{
	private readonly int _0024Mi;

	private readonly int _0024ni;

	public ActorBufEffectTargetsCollectorByTeleportToFarPassThrough(ActorBufBase _1, int _1, int _1 = 0, int _1 = 0, int _1 = 0)
		: base(_1, _1, _1)
	{
		_0024Mi = _1;
		_0024ni = _1;
	}

	public override void _0024RkC()
	{
		TeleportToFarPassThroughInfo teleportToFarPassThrough = m_buf._0024El()._0024Udd().TeleportToFarPassThrough;
		List<BattleActorBase> list = new List<BattleActorBase>();
		if (_0024ni == 0)
		{
			list.AddRange(teleportToFarPassThrough.m_passThroughActors);
		}
		else if (_0024ni == 1)
		{
			list.AddRange(teleportToFarPassThrough.m_passThroughFacilities);
		}
		else
		{
			list.AddRange(teleportToFarPassThrough.m_passThroughActors);
			list.AddRange(teleportToFarPassThrough.m_passThroughFacilities);
		}
		List<BattleActorBase> list2 = new List<BattleActorBase>();
		if (_0024Mi == 0)
		{
			list2 = list;
		}
		else
		{
			foreach (BattleActorBase item in list)
			{
				if (m_buf._0024al() == null)
				{
					break;
				}
				if (_0024Mi == 2 && BattleTeamTypeRelationship._0024hyA(m_buf._0024al(), item))
				{
					list2.Add(item);
				}
				if (_0024Mi == 1 && !BattleTeamTypeRelationship._0024hyA(m_buf._0024al(), item))
				{
					list2.Add(item);
				}
			}
		}
		_0024zo(list2);
	}
}
