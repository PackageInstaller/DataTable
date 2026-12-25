using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufEffectTargetsCollector : IActorBufEffectTargetsCollector
{
	public enum SortProp
	{
		eSortProp_PhyDef = 1,
		eSortProp_MagDef,
		eSortProp_PhyAtt,
		eSortProp_MagAtt,
		eSortProp_CurHp,
		eSortProp_MaxHp,
		eSortProp_HpRate,
		eSortProp_CrRate,
		eSortProp_PhyAttOrMagAtt,
		eSortProp_Distance
	}

	protected readonly ActorBufBase m_buf;

	protected readonly int m_targetFilterId;

	protected readonly int m_targetCountMaxLimit;

	protected readonly List<BattleActorBase> m_srcTargets = new List<BattleActorBase>();

	protected List<BattleActorBase> m_targets = new List<BattleActorBase>();

	protected List<Grid2D> m_targetGrids = new List<Grid2D>();

	public ActorBufEffectTargetsCollector(ActorBufBase p1, int p2 = 0, int p3 = 0)
	{
		m_buf = p1;
		m_targetFilterId = p2;
		m_targetCountMaxLimit = p3;
	}

	public virtual void _0024plC()
	{
		ActorSkillBase currentContextSkill = m_buf._0024al()._0024ghC().CurrentContextSkill;
		if (currentContextSkill != null)
		{
			if (currentContextSkill._0024WtC() == m_buf._0024al())
			{
				_0024zo(m_buf._0024al()._0024ghC().CurrentAffectTargets);
			}
			else
			{
				_0024Zo(currentContextSkill._0024WtC());
			}
		}
		else
		{
			_0024zo(m_buf._0024al()._0024ghC().CurrentAffectTargets);
		}
	}

	protected void _0024zo(List<BattleActorBase> p1)
	{
		if (p1 != null && !_0024bO(p1))
		{
			m_srcTargets.Clear();
			m_srcTargets.AddRange(p1);
		}
	}

	protected void _0024Zo(BattleActorBase p1)
	{
		m_srcTargets.Clear();
		m_srcTargets.Add(p1);
	}

	private void _0024aO()
	{
		if (m_srcTargets.Count != 0)
		{
			BattleActorCollector._0024zCb(m_buf._0024al(), m_buf._0024El(), m_srcTargets, m_targetFilterId, m_targetCountMaxLimit);
		}
	}

	public virtual void _0024smC()
	{
		m_targets.Clear();
		_0024aO();
		foreach (BattleActorBase srcTarget in m_srcTargets)
		{
			_0024AO(srcTarget);
			if (m_targetCountMaxLimit > 0 && m_targets.Count >= m_targetCountMaxLimit)
			{
				break;
			}
		}
	}

	public List<BattleActorBase> _0024SmC()
	{
		return m_targets;
	}

	public virtual List<Grid2D> _0024xlC()
	{
		m_targetGrids.Clear();
		foreach (BattleActorBase target in m_targets)
		{
			m_targetGrids.Add(target._0024GGC());
		}
		return m_targetGrids;
	}

	protected virtual bool _0024tmC(BattleActorBase p1)
	{
		if (p1._0024iGC())
		{
			if (m_targetFilterId != 0)
			{
				ConfigDataActorBufTargetFilterInfo configDataActorBufTargetFilterInfo = ConfigDataLoader.Instance.GetConfigDataActorBufTargetFilterInfo(m_targetFilterId);
				if (configDataActorBufTargetFilterInfo != null && configDataActorBufTargetFilterInfo.IgnoreDead)
				{
					return true;
				}
			}
			return false;
		}
		return true;
	}

	protected bool _0024AO(BattleActorBase p1)
	{
		if (m_targets.Contains(p1))
		{
			return true;
		}
		if (m_targetFilterId != 0 && !ActorBufTargetFilter._0024vx(m_buf._0024al(), p1, m_targetFilterId, m_buf))
		{
			return false;
		}
		if (!_0024tmC(p1))
		{
			return false;
		}
		m_targets.Add(p1);
		return true;
	}

	private bool _0024bO(List<BattleActorBase> p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1.Count != m_srcTargets.Count)
		{
			return false;
		}
		for (int i = 0; i < p1.Count; i++)
		{
			if (m_srcTargets.get_Item(i) != p1.get_Item(i))
			{
				return false;
			}
		}
		return true;
	}
}
