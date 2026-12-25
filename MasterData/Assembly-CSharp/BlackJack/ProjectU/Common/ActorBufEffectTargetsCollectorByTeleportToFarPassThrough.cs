using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public class ActorBufEffectTargetsCollectorByTeleportToFarPassThrough : ActorBufEffectTargetsCollector
{
	private readonly int _0024ni;

	private readonly int _0024Ni;

	public ActorBufEffectTargetsCollectorByTeleportToFarPassThrough(ActorBufBase p1, int p2, int p3 = 0, int p4 = 0, int p5 = 0)
		: base(p1, p3, p4)
	{
		_0024ni = p2;
		_0024Ni = p5;
	}

	public override void _0024plC()
	{
		TeleportToFarPassThroughInfo teleportToFarPassThrough = m_buf._0024El()._0024Wed().TeleportToFarPassThrough;
		List<BattleActorBase> list = new List<BattleActorBase>();
		if (_0024Ni == 0)
		{
			list.AddRange(teleportToFarPassThrough.m_passThroughActors);
		}
		else if (_0024Ni == 1)
		{
			list.AddRange(teleportToFarPassThrough.m_passThroughFacilities);
		}
		else
		{
			list.AddRange(teleportToFarPassThrough.m_passThroughActors);
			list.AddRange(teleportToFarPassThrough.m_passThroughFacilities);
		}
		List<BattleActorBase> list2 = new List<BattleActorBase>();
		if (_0024ni == 0)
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
				if (_0024ni == 2 && BattleTeamTypeRelationship._0024bYA(m_buf._0024al(), item))
				{
					list2.Add(item);
				}
				if (_0024ni == 1 && !BattleTeamTypeRelationship._0024bYA(m_buf._0024al(), item))
				{
					list2.Add(item);
				}
			}
		}
		_0024zo(list2);
	}
}
