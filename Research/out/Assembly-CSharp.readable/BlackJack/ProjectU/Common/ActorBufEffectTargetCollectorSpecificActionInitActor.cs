using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public class ActorBufEffectTargetCollectorSpecificActionInitActor : IActorBufEffectTargetsCollector
{
	protected BattleActorBase m_targetSpecific;

	protected List<BattleActorBase> m_targets = new List<BattleActorBase>();

	protected List<Grid2D> m_targetGrids = new List<Grid2D>();

	protected readonly ActorBufBase m_buf;

	public ActorBufEffectTargetCollectorSpecificActionInitActor(ActorBufBase p1)
	{
		m_buf = p1;
	}

	public void _0024plC()
	{
		m_targetSpecific = m_buf._0024al()._0024ghC().ActionInitiator;
	}

	public virtual void _0024smC()
	{
		m_targets.Clear();
		if (m_targetSpecific != null)
		{
			m_targets.Add(m_targetSpecific);
		}
	}

	public List<BattleActorBase> _0024SmC()
	{
		return m_targets;
	}

	public List<Grid2D> _0024xlC()
	{
		m_targetGrids.Clear();
		foreach (BattleActorBase target in m_targets)
		{
			m_targetGrids.Add(target._0024GGC());
		}
		return m_targetGrids;
	}
}
