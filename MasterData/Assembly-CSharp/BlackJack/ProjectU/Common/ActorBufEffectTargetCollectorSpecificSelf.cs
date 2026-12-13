using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public class ActorBufEffectTargetCollectorSpecificSelf : IActorBufEffectTargetsCollector
{
	protected BattleActorBase m_targetSpecific;

	protected List<BattleActorBase> m_targets = new List<BattleActorBase>();

	protected List<Grid2D> m_targetGrids = new List<Grid2D>();

	protected int m_targetFilterId;

	public ActorBufEffectTargetCollectorSpecificSelf(BattleActorBase _1, int _1 = 0)
	{
		m_targetSpecific = _1;
		m_targetFilterId = _1;
	}

	public void _0024RkC()
	{
	}

	public virtual void _0024UlC()
	{
		m_targets.Clear();
		if (m_targetFilterId != 0)
		{
			if (ActorBufTargetFilter._0024vT(m_targetSpecific, m_targetSpecific, m_targetFilterId, null))
			{
				m_targets.Add(m_targetSpecific);
			}
		}
		else
		{
			m_targets.Add(m_targetSpecific);
		}
	}

	public List<BattleActorBase> _0024vlC()
	{
		return m_targets;
	}

	public List<Grid2D> _0024ZkC()
	{
		m_targetGrids.Clear();
		foreach (BattleActorBase target in m_targets)
		{
			m_targetGrids.Add(target._0024lFC());
		}
		return m_targetGrids;
	}
}
