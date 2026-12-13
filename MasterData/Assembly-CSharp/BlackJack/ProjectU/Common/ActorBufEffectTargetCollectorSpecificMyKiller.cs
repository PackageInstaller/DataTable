using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public class ActorBufEffectTargetCollectorSpecificMyKiller : IActorBufEffectTargetsCollector
{
	protected readonly ActorBufBase m_buf;

	protected List<BattleActorBase> m_targets = new List<BattleActorBase>();

	protected List<Grid2D> m_targetGrids = new List<Grid2D>();

	public ActorBufEffectTargetCollectorSpecificMyKiller(ActorBufBase _1)
	{
		m_buf = _1;
	}

	public void _0024vFC()
	{
		m_targets.Clear();
		foreach (DamageInfo item in m_buf._0024al()._0024OBC().ListDeadDamageInfo)
		{
			if (item.m_destActor != null && item.m_destActor == m_buf._0024al())
			{
				BattleActorBase battleActorBase = m_buf._0024al()._0024Ji();
				if (battleActorBase != null && !m_targets.Contains(battleActorBase))
				{
					m_targets.Add(battleActorBase);
				}
				BattleActorBase battleActorBase2 = m_buf._0024al()._0024ki();
				if (battleActorBase2 != null && !m_targets.Contains(battleActorBase2))
				{
					m_targets.Add(battleActorBase2);
				}
			}
		}
	}

	public virtual void _0024yGC()
	{
	}

	public List<BattleActorBase> _0024YGC()
	{
		return m_targets;
	}

	public List<Grid2D> _0024dgC()
	{
		m_targetGrids.Clear();
		foreach (BattleActorBase target in m_targets)
		{
			m_targetGrids.Add(target._0024pbC());
		}
		return m_targetGrids;
	}
}
